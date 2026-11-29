using Godot;

public partial class TextEditorPopup : MarginContainer
{

	[ExportCategory("External Links")]
	[Export]
	private TextEditorLink link;

	[ExportCategory("Internal Links")]
	[Export]
	private TextEdit textEdit;

	[Export]
	private Container textEditHolder;

	[Export]
	private Button submitButton;

	private TimerCard? currentEditing = null;
	private TimerCard.EditableLabelType? currentEditingLabelType = null;
	
	public override void _Ready()
	{
		this.Hide();
		link.Requested += OnRequested;
		// Отвязка стандартного функционала от Enter.
		// Нужно чтобы была возможность привязать свой функционал. А именно Submit()
		textEdit.GuiInput += (InputEvent @event) =>
		{
			if (@event is InputEventKey keyEvent
				&& keyEvent.Pressed
				&& (keyEvent.Keycode == Key.Enter || keyEvent.Keycode == Key.KpEnter)
				&& !keyEvent.ShiftPressed
				)
			{
				textEdit.AcceptEvent();
			}
		};
		submitButton.Pressed += Submit;
	}


	public override void _Input(InputEvent @event)
	{
		if (!this.Visible)
		{
			return;
		}

		if (@event is InputEventKey eventKey)
		{
			if (eventKey.Keycode == Key.Enter && !eventKey.ShiftPressed)
			{
				Submit();
			}
			else if (eventKey.Keycode == Key.Escape)
			{
				Cancel();
			}
		}

		else if (@event is InputEventMouseButton eventMouseButton)
		{
			var clickedControl = GetViewport().GuiGetHoveredControl();
			if (eventMouseButton.IsPressed() && !clickedControl.GetPath().ToString().Contains(textEditHolder.Name))
			{
				Cancel();
			}
		}
	}


	public void Submit()
	{
		switch (currentEditingLabelType)
		{
			case TimerCard.EditableLabelType.Name:
				currentEditing.data.Name = textEdit.Text;
				break;

			case TimerCard.EditableLabelType.Description:
				currentEditing.data.Description = textEdit.Text;
				break;
		}
		link.CompleteRequest(currentEditing.data);

		this.Hide();
		currentEditing = null;
		currentEditingLabelType = null;
	}
	

	public void Cancel()
	{
		this.Hide();
		currentEditing = null;
		currentEditingLabelType = null;
	}
	
    
    private void OnRequested(TimerCard card, TimerCard.EditableLabelType labelType, RichTextLabel selectedLabel)
	{
		currentEditing = card;
		currentEditingLabelType = labelType;

		textEditHolder.GlobalPosition =
			new Vector2(selectedLabel.GlobalPosition.X, GetGlobalMousePosition().Y - textEdit.Size.Y / 2)
			/ GetWindow().ContentScaleFactor;
		textEdit.Text = currentEditingLabelType == TimerCard.EditableLabelType.Name ? card.data.Name : card.data.Description ;
		
		this.Show();
		textEdit.GrabFocus();
		textEdit.SetCaretLine(int.MaxValue);
		textEdit.SetCaretColumn(int.MaxValue);
		textEdit.SelectAll();
	}
}
