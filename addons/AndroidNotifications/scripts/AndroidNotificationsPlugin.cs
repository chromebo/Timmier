using Godot;

public static class AndroidNotificationsPlugin
{
	private static readonly string pluginName = "AndroidNotifications";
	private static GodotObject singleton;

	public static void Setup()
	{
		if (Engine.HasSingleton(pluginName))
		{
			singleton = Engine.GetSingleton(pluginName);
		}
		else
		{
			GD.Print("AndroidNotifications Init Error");
		}
	}

	public static void ScheduleNotification(string title, string desc, long intervalSeconds, long repeatIntervalSeconds, string tag)
	{
		if (singleton == null)
		{
			return;
		}

		singleton.Call("scheduleNotification", title, desc, intervalSeconds, repeatIntervalSeconds, tag);
		GD.Print("Complete");
	}


	public static void CancelNotification(string tag)
	{
		if (singleton == null)
		{
			return;
		}

		singleton.Call("cancelNotification", tag);
		GD.Print("Complete");
	}
}
