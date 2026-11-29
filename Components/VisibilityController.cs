using Godot;

public partial class VisibilityController : Node
{

	[Export]
	private VisibilityControllerLink link;

	[Export]
	private StatusIndicator trayIcon;

	[Export]
	private PopupMenu trayIconContextMenu;

	private TaskbarHiderHelper helper;

	private bool isKeepInTray = true;


	public override void _Ready()
	{
		if (OS.GetName() != "Windows")
		{
			trayIcon.QueueFree();
			return;
		}
		SaveController.SettingsLoaded += OnSettingsLoaded;

		helper = new TaskbarHiderHelper();
		link.Requested += OnRequested;
		link.KeepInTrayModeSetted += (value) => isKeepInTray = value;
		link.ClosePressed += OnClose;
		link.MinimizePressed += OnMinimize;


		trayIconContextMenu.AddItem("Open", 0);
		trayIconContextMenu.AddItem("Exit", 1);
		trayIconContextMenu.Transient = false;
		// DisplayServer.WindowSetFlag(DisplayServer.WindowFlags.)
		trayIconContextMenu.IdPressed += id =>
		{
			if (id == 0)
			{
				ShowApp();
			}
			else if (id == 1)
			{
				GetTree().Quit();
			}
		};
		trayIcon.Visible = false;
		trayIcon.Pressed += (mouseButton, clickPos) =>
		{
			if (mouseButton == (int)MouseButton.Left)
			{
				ShowApp();
			}
			else if (mouseButton == (int)MouseButton.Right)
			{
				clickPos.Y -= trayIconContextMenu.Size.Y;
				trayIconContextMenu.Position = clickPos;
				trayIconContextMenu.Show();
			}
		};
	}


	public void ShowApp()
	{
		// Расположено первее, т.к. helper.ShowOnTaskbar() убирал фокус окна при его вызове 
		if (isKeepInTray)
		{
			helper.ShowOnTaskbar();
			trayIcon.Visible = false;
		}

		if (GetWindow().Mode == Window.ModeEnum.Minimized)
		{
			GetWindow().Mode = Window.ModeEnum.Windowed;
		}
		DisplayServer.WindowMoveToForeground();
	}


	public void OnRequested(bool isEnabled)
	{
		if (isEnabled)
		{
			ShowApp();

		}
		else
		{
			OnClose();
		}
	}

	public void OnClose()
	{
		if (isKeepInTray)
		{
			helper.HideFromTaskbar();
			trayIcon.Visible = true;
			GetWindow().Mode = Window.ModeEnum.Minimized;
		}
		else
		{
			SaveController.WriteSave();
			GetTree().Quit();
		}
	}
	

	public void OnMinimize()
	{
		GetTree().Root.Mode = Window.ModeEnum.Minimized;
	}

	private void OnSettingsLoaded()
	{
		isKeepInTray = SaveController.Settings.IsKeepInTray;
	}

	// public override void _Input(InputEvent @event)
	// {
	// 	if (@event is InputEventKey eventKey)
	// 	{
	// 		if (eventKey.AltPressed && eventKey.Keycode == Key.F4)
	// 		{
	// 			SaveController.WriteSave();
	// 		}
	// 	}
	// }

    // public override void _Notification(int what)
	// {
    	
	// 	if (what == NotificationWMCloseRequest)
	// 	{
	// 		SaveController.WriteSave();
	// 	}
	// }


}
