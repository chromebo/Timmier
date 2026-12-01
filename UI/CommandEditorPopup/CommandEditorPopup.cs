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

	private enum FileDialogMode
	{
		AnyPath,
		Cwd,
		ExeFile,
	}
	private FileDialogMode currentFileDialogMode;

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
		fileDialog.FileSelected += OnFileSelected;
		fileDialog.DirSelected += OnDirSelected;
		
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
		currentFileDialogMode = FileDialogMode.AnyPath;
		fileDialog.Show();
	}

	private void OnSetCwdPressed()
	{
		fileDialog.FileMode = FileDialog.FileModeEnum.OpenDir;
		currentFileDialogMode = FileDialogMode.Cwd;
		fileDialog.Show();
	}


	private void OnSetExeFilePathPressed()
	{
		fileDialog.FileMode = FileDialog.FileModeEnum.OpenFile;
		currentFileDialogMode = FileDialogMode.ExeFile;
		fileDialog.Show();
	}


	private void OnFileSelected(string text)
	{
		switch (currentFileDialogMode)
		{
			case FileDialogMode.AnyPath:

				getPathView.Text = text;
				copyToClipBoardButton.Visible = !string.IsNullOrEmpty(text);

				break;
			case FileDialogMode.Cwd:
				
				// None

				break;
			case FileDialogMode.ExeFile:
				
				exeFileEdit.Text = text;

				break;
		}
	}

	private void OnDirSelected(string text)
	{
		switch (currentFileDialogMode)
		{
			case FileDialogMode.AnyPath:
				
				getPathView.Text = text;
				copyToClipBoardButton.Visible = !string.IsNullOrEmpty(text);

				break;
			case FileDialogMode.Cwd:
				
				setCwdEdit.Text = text;

				break;
			case FileDialogMode.ExeFile:

				exeFileEdit.Text = text;

				break;
		}
	}
}
