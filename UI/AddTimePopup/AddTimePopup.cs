using Godot;
using Timmier.Models;

public partial class AddTimePopup : MarginContainer
{

	[ExportCategory("External Links")]
	[Export]
	private TimerEditorLink link;

	[ExportCategory("Internal Links")]

	[Export]
	private Container generalCon;

	[Export]
	private Slider slider;

	[Export]
	private OptionButton AddedTimeType;

	[Export]
	private Label addTimeLabel;

	[Export]
	private Button submitButton;

	private TimerCard? currentEditing = null;


	public override void _Ready()
	{
		this.Visible = false;
		submitButton.Pressed += Submit;
		link.Requested += Setup;
		link.Cancelled += Cancel;
		AddedTimeType.AddItem(Tr("time_type_seconds"), (int)TimeType.Seconds);
		AddedTimeType.AddItem(Tr("time_type_minutes"), (int)TimeType.Minutes);
		AddedTimeType.AddItem(Tr("time_type_hours"), (int)TimeType.Hours);
		AddedTimeType.Select((int)TimeType.Minutes);
		slider.ValueChanged += _ => UpdateAddTimeLabel();
	}

	public void Cancel()
	{
		this.Hide();
		currentEditing = null;
	}


   public override void _Input(InputEvent @event)
    {
    	if (!this.Visible)
		{
			return;
		}
    	
        if (@event is InputEventKey eventKey)
		{
			if (eventKey.IsPressed() && eventKey.Keycode == Key.Enter)
			{
				return;
			}
			else if (!eventKey.IsPressed() && eventKey.Keycode == Key.Enter)
			{
				Submit();
			}
			else if (eventKey.Keycode == Key.Escape)
			{
				Cancel();
			}


			if (eventKey.IsPressed() && eventKey.Keycode == Key.Left)
			{
				slider.Value--;
			}
			else if (eventKey.IsPressed() && eventKey.Keycode == Key.Right)
			{
				slider.Value++;
			}

		}

		else if (@event is InputEventMouseButton eventMouseButton)
		{
			var clickedControl = GetViewport().GuiGetHoveredControl();
			if (eventMouseButton.IsPressed() && !clickedControl.GetPath().ToString().Contains(generalCon.Name))
			{
				Cancel();
			}
		}
    }



	public void Setup(TimerCard card)
	{
		slider.Value = 1;
		UpdateAddTimeLabel();
		currentEditing = card;
		this.Show();
	}
	
	private void UpdateAddTimeLabel()
	{
		addTimeLabel.Text = $"{(int)slider.Value}";
	}

	private void Submit()
	{
		var data = currentEditing.data;
		data.AnchorTime = (TimeType)AddedTimeType.GetSelectedId() switch
		{
			TimeType.Seconds => data.AnchorTime.AddSeconds(slider.Value),
			TimeType.Minutes => data.AnchorTime.AddMinutes(slider.Value),
			TimeType.Hours => data.AnchorTime.AddHours(slider.Value),
			_ => throw new System.InvalidOperationException("Unsupported added time type.")
		};

		link.CompleteRequest(data);
		currentEditing = null;
		this.Hide();
	}
}
