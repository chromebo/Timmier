using System;
using Godot;

public partial class PresetButton : PanelContainer
{

	[Export]
	private Button selectButton;

	[Export]
	private Button deleteButton;

	public TerminalCommand cmd;

	public Action eventHandler;

	private bool isDeleteAllowed = true;

	public override void _Ready()
	{
		deleteButton.Visible = false;
	} 

	public void Setup(TerminalCommand cmd, ButtonGroup group, bool isDeleteAllowed = true)
	{
		this.cmd = cmd;
		selectButton.Text = cmd.Name;
		selectButton.ButtonGroup = group;
		this.isDeleteAllowed = isDeleteAllowed;
		if (!isDeleteAllowed)
		{
			return;
		}

		deleteButton.Pressed += () =>
		{
			SaveController.Settings.SavedCommandPresets.Remove(cmd);
			SaveController.WriteSettingsSave();
			this.QueueFree();
		};
		this.MouseEntered += () => deleteButton.Visible = isDeleteAllowed;
		this.MouseExited += () => deleteButton.Visible = false;
	}


	public void Subscribe(Action func)
	{
		eventHandler = func;
		selectButton.Pressed += eventHandler;
	}


	public override void _ExitTree()
	{
		selectButton.Pressed -= eventHandler;
	}

}
