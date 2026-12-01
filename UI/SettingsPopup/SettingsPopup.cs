#pragma warning disable CA1416
using System;
using System.Linq;
using Godot;
using Timmier.Models.Enums;

public partial class SettingsPopup : MarginContainer
{
	[ExportCategory("External Links")]
	[Export]
	private SettingsLink link;

	[ExportCategory("Internal Links")]
	[Export]
	private Container generalCon;

	[Export]
	private Button closeButton;
	[Export]
	private CheckButton isDebugLogEnabledCheck;
	[Export]
	private CheckButton isKeepInTrayCheck;
	[Export]
	private OptionButton languageOption;
	[Export]
	private Button submitButton;
	[Export]
	private CheckButton startupCheck;
	private StartupHelper startupHelper;

	public override void _Ready()
	{
		foreach (var locale in Enum.GetValues<Locale>())
		{
			languageOption.AddItem(locale.ToString().ToUpper(), (int)locale);
		}
		languageOption.Select(languageOption.GetItemIndex((int)Enum.GetValues<Locale>().First(e => string.Equals(e.ToString(), TranslationServer.GetLocale()))));

		this.Visible = false;
		SaveController.SettingsLoaded += OnSettingsLoaded;

		submitButton.Pressed += Submit;
		closeButton.Pressed += Cancel;

		link.Requested += Setup;

		if (OS.GetName() == "Android")
		{
			isDebugLogEnabledCheck.Visible = false;
			isKeepInTrayCheck.Visible = false;
			startupCheck.Visible = false;
		}
		else if (OS.GetName() == "Windows")
		{
			startupCheck.Visible = true;
			startupHelper = new();
		}
	}

	public void Cancel()
	{
		this.Hide();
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
			if (!eventKey.IsPressed() && eventKey.Keycode == Key.Enter)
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



	public void Setup()
	{
		OnSettingsLoaded();
		this.Show();
	}

	private void Submit()
	{
		SaveController.Settings.IsKeepInTray = isKeepInTrayCheck.ButtonPressed;
		SaveController.Settings.IsDebugLogEnabled = isDebugLogEnabledCheck.ButtonPressed;
		SaveController.Settings.Language = (Locale)languageOption.GetSelectedId();
		if (OS.GetName() == "Windows")
		{
			startupHelper.SetStartup(startupCheck.ButtonPressed);
		}
		SaveController.WriteSettingsSave();
		SaveController.EmitSettingsLoaded();
		this.Hide();
	}

	private void OnSettingsLoaded()
	{
		isKeepInTrayCheck.ButtonPressed = SaveController.Settings.IsKeepInTray;
		isDebugLogEnabledCheck.ButtonPressed = SaveController.Settings.IsDebugLogEnabled;
		TranslationServer.SetLocale(SaveController.Settings.Language.ToString());
		languageOption.Select(languageOption.GetItemIndex((int)SaveController.Settings.Language));
	}

}
