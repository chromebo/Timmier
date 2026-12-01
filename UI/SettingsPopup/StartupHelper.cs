using System.Runtime.Versioning;
using Godot;
using Microsoft.Win32;


[SupportedOSPlatform("Windows")]
public class StartupHelper
{
	
	private readonly string regPath = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";
	private readonly string appName = "Timmier";


	public void SetStartup(bool isEnabled)
	{
		if (OS.HasFeature("editor"))
		{
			GD.PrintErr("System.Environment.ProcessPath return a wrong way when launched by editor. Startup setting is disabled.");
			return;
		}

		using var regKey = Registry.CurrentUser.OpenSubKey(regPath, writable: true);
		if (regKey == null)
		{
			GD.PrintErr("Startup setting failed.");
		}

		if (isEnabled)
		{
			regKey.SetValue(appName, $"\"{System.Environment.ProcessPath}\"");
		}
		else
		{
			regKey.DeleteValue(appName, throwOnMissingValue: false);
		}

	}

	public bool IsStartupEnabled()
	{
		using var regKey = Registry.CurrentUser.OpenSubKey(regPath);
		if (regKey == null)
		{
			GD.PrintErr("Startup value reading failed.");
			return false;
		}

		return regKey?.GetValue(appName) != null;

	}

}
