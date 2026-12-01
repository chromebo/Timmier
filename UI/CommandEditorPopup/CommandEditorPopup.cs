using System.Collections.Generic;
using Godot;

public partial class CommandEditorPopup : MarginContainer
{

	[ExportCategory("External Links")]
	[Export]
	private TimerEditorLink link;

	[ExportCategory("Internal Links")]
	[Export]
	private Container generalCon;
	[Export]
	private Button closeButton;
	[Export]
	private Button getPathButton;
	[Export]
	private Button copyToClipBoardButton;
	[Export]
	private LineEdit getPathView;
	[Export]
	private Button setCwdButton;
	[Export]
	private LineEdit setCwdEdit;
	[Export]
	private TextEdit commandEdit;
	[Export]
	private Button submitButton;
	[Export]
	private Button setExeFilePathButton;
	[Export]
	private LineEdit exeFileEdit;

	[Export]
	private Container expandableCon;
	[Export]
	private Button expandButton;
	[Export]
	private Container presetCon;
	[Export]
	private Texture2D collapseTexture;
	[Export]
	private Texture2D expandTexture;
	[Export]
	private LineEdit newPresetNameEdit;
	[Export]
	private Button newPresetSaveButton;
	[Export]
	private ButtonGroup presetsButtonGroup;
	[Export]
	private PackedScene presetButtonScene;

	[Export]
	private FileDialog fileDialog;

	private TimerCard? currentEditing = null;

	private readonly List<TerminalCommand> defaultPresets =
	[
		new TerminalCommand(){ExeFile= "cmd.exe", Name= "shut120", Args = "/c shutdown /s /t 120"}
	];


	public override void _Ready()
	{
		this.Visible = false;
		fileDialog.Visible = false;
		expandableCon.Visible = false;
		foreach (var child in presetCon.GetChildren())
		{
			child.QueueFree();
		}

		SaveController.SettingsLoaded += OnSettingsLoaded;
		
		expandButton.Toggled += toggleOn =>
		{
			expandButton.Icon = toggleOn ? collapseTexture : expandTexture;
			expandableCon.Visible = toggleOn;
		};

		newPresetNameEdit.TextChanged += text => newPresetSaveButton.Disabled = string.IsNullOrEmpty(text);
		newPresetNameEdit.TextSubmitted += text =>
		{
			if (string.IsNullOrEmpty(text))
				return;

			OnSavePreset();
		};
		newPresetSaveButton.Pressed += OnSavePreset;

		// Отвязка стандартного функционала от Enter.
		// Нужно чтобы была возможность привязать свой функционал. А именно Submit()
		commandEdit.GuiInput += (InputEvent @event) =>
		{
			if (@event is InputEventKey keyEvent
				&& keyEvent.Pressed
				&& (keyEvent.Keycode == Key.Enter || keyEvent.Keycode == Key.KpEnter)
				&& !keyEvent.ShiftPressed
				)
			{
				commandEdit.AcceptEvent();
			}
		};

		getPathButton.Pressed += OnGetPathPressed;
		setCwdButton.Pressed += OnSetCwdPressed;
		setExeFilePathButton.Pressed += OnSetExeFilePathPressed;
		copyToClipBoardButton.Pressed += () => DisplayServer.ClipboardSet(getPathView.Text);
		copyToClipBoardButton.Visible = false;
		
		closeButton.Pressed += Cancel;

		submitButton.Pressed += Submit;
		link.Requested += Setup;
	}

	public void Cancel()
	{
		this.Hide();
		currentEditing = null;
		link.Cancel();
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
		currentEditing = card;
		exeFileEdit.Text = card.data.TerminalCommand.ExeFile;
		commandEdit.Text = card.data.TerminalCommand.Args;
		setCwdEdit.Text = card.data.TerminalCommand.Cwd;
		this.Show();
	}
	

	private void Submit()
	{
		var data = currentEditing.data;
        TerminalCommand cmd = new()
        {
        	ExeFile = exeFileEdit.Text,
            Args = commandEdit.Text,
            Cwd = setCwdEdit.Text
        };
        data.TerminalCommand = cmd;

		link.CompleteRequest(data);
		link.Cancel();
		currentEditing = null;
		this.Hide();
	}

	private void OnSavePreset()
	{
		TerminalCommand cmd = new()
        {
        	ExeFile = exeFileEdit.Text,
        	Name = newPresetNameEdit.Text,
            Args = commandEdit.Text,
            Cwd = setCwdEdit.Text
        };
		SaveController.Settings.SavedCommandPresets.Add(cmd);
		SaveController.WriteSettingsSave();
		InitPresets([cmd]);
	}

	private void OnSettingsLoaded()
	{
		foreach (var child in presetCon.GetChildren())
		{
			child.QueueFree();
		}
		InitPresets(defaultPresets, false);
		InitPresets(SaveController.Settings.SavedCommandPresets);
	}

	private void InitPresets(List<TerminalCommand> cmdArr, bool isDeleteAllowed = true)
	{
		foreach (var cmd in cmdArr)
		{
			var button = presetButtonScene.Instantiate<PresetButton>();
			button.Setup(cmd, presetsButtonGroup, isDeleteAllowed);
			button.Subscribe(() => OnPresetPressed(button));
			presetCon.AddChild(button);
		}
	}

	private void OnPresetPressed(PresetButton button)
	{
		commandEdit.Text = button.cmd.Args;
		setCwdEdit.Text = button.cmd.Cwd;
		exeFileEdit.Text = button.cmd.ExeFile;
	}

	private void OnGetPathPressed()
	{
		fileDialog.FileMode = FileDialog.FileModeEnum.OpenAny;
		fileDialog.FileSelected += OnPathSelected;
		fileDialog.DirSelected += OnPathSelected;
		fileDialog.Show();
	}

	private void OnSetCwdPressed()
	{
		fileDialog.FileMode = FileDialog.FileModeEnum.OpenDir;
		fileDialog.DirSelected += OnCwdSelected;
		fileDialog.Show();
	}

	private void OnCwdSelected(string text)
	{
		setCwdEdit.Text = text;
		fileDialog.DirSelected -= OnCwdSelected;
	}

	private void OnPathSelected(string text)
	{
		getPathView.Text = text;
		copyToClipBoardButton.Visible = !string.IsNullOrEmpty(text);
		fileDialog.FileSelected -= OnPathSelected;
		fileDialog.DirSelected -= OnPathSelected;
	}

	private void OnSetExeFilePathPressed()
	{
		fileDialog.FileMode = FileDialog.FileModeEnum.OpenFile;
		fileDialog.FileSelected += OnExeFileSelected;
		fileDialog.Show();
	}

	private void OnExeFileSelected(string text)
	{
		exeFileEdit.Text = text;
		fileDialog.FileSelected -= OnExeFileSelected;
	}
}
