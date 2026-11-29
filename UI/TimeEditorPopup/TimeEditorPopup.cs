using Godot;
using System;
using System.Collections.Generic;
using Timmier.Models;
using Timmier.Models.Enums;

public partial class TimeEditorPopup : MarginContainer
{
	[ExportCategory("External Links")]
	[Export]
	private TimerEditorLink link;

	[ExportGroup("Internal Links")]

	[Export]
	private PanelContainer generalCon;

	[Export]
	private TabContainer tabContainer;

	[Export]
	private Button submitButton;


	[ExportSubgroup("Fast")]

	[Export]
	private Container fastCon;

	[Export]
	private GridContainer fastGridCon;

	[Export]
	private Button button5Min;

	[Export]
	private Button button30Min;

	[Export]
	private Button button1Hour;

	[Export]
	private Button button8Hour;
	[Export]
	private Button button12Hour;

	[Export]
	private Button button1Day;
	[Export]
	private Button button7Day;

	[Export]
	private Button button2Week;
	[Export]
	private Button button1Mon;

	[ExportSubgroup("Relative")]
	[Export]
	private Container relativeCon;

	[Export]
	private SpinBox relDaySpin;

	[Export]
	private SpinBox relHourSpin;

	[Export]
	private SpinBox relMinSpin;

	[Export]
	private SpinBox relSecSpin;

	[ExportSubgroup("Absolute")]

	[Export]
	private Container absoluteCon;

	[Export]
	private SpinBox absYearSpin;

	[Export]
	private OptionButton absMonthOption;

	[Export]
	private SpinBox absDaySpin;

	[Export]
	private SpinBox absHourSpin;

	[Export]
	private SpinBox absMinSpin;

	[Export]
	private SpinBox absSecSpin;

	[ExportSubgroup("Repeatable")]

	[Export]
	private Container repeatHideableCon;

	[Export]
	private OptionButton repeatOption;

	[Export]
	private OptionButton timeTypeOption;

	[Export]
	private SpinBox timeTypeValueSpin;


	private TimeSpan selectedFastTime;
	private TimerCard? currentEditing = null;

	private Dictionary<Months, string> MonthsToLocaleKey;
	private Dictionary<TimeType, string> TimeTypeToLocaleKey;


	public override void _Ready()
	{
		this.Hide();

		UpdateTexts();

		link.Requested += OnRequested;
		submitButton.Pressed += Submit;
		button5Min.Toggled += (bool toggledOn) => {
			if (toggledOn) {
				selectedFastTime = DateTime.UtcNow.AddMinutes(5) - DateTime.UtcNow;
			}
		};
		button30Min.Toggled += (bool toggledOn) => {
			if (toggledOn) {
				selectedFastTime = DateTime.UtcNow.AddMinutes(30) - DateTime.UtcNow;
			}
		};
		button1Hour.Toggled += (bool toggledOn) => {
			if (toggledOn) {
				selectedFastTime = DateTime.UtcNow.AddHours(1) - DateTime.UtcNow;
			}
		};
		button8Hour.Toggled += (bool toggledOn) => {
			if (toggledOn) {
				selectedFastTime = DateTime.UtcNow.AddHours(8) - DateTime.UtcNow;
			}
		};
		button12Hour.Toggled += (bool toggledOn) => {
			if (toggledOn) {
				selectedFastTime = DateTime.UtcNow.AddHours(12) - DateTime.UtcNow;
			}
		};
		button1Day.Toggled += (bool toggledOn) => {
			if (toggledOn) {
				selectedFastTime = DateTime.UtcNow.AddDays(1) - DateTime.UtcNow;
			}
		};
		button7Day.Toggled += (bool toggledOn) => {
			if (toggledOn) {
				selectedFastTime = DateTime.UtcNow.AddDays(7) - DateTime.UtcNow;
			}
		};
		button2Week.Toggled += (bool toggledOn) => {
			if (toggledOn) {
				selectedFastTime = DateTime.UtcNow.AddDays(14) - DateTime.UtcNow;
			}
		};
		button1Mon.Toggled += (bool toggledOn) => {
			if (toggledOn) {
				selectedFastTime = DateTime.UtcNow.AddMonths(1) - DateTime.UtcNow;
			}
		};

		absYearSpin.MinValue = DateTime.UtcNow.Year;
		absYearSpin.Value = DateTime.UtcNow.Year;
		foreach (Months month in Enum.GetValues<Months>())
		{
			absMonthOption.AddItem($"{(int)month + 1} . {MonthsToLocaleKey[month]}");
		}
		absYearSpin.ValueChanged += (double value) =>
		{
			if (value % 4 == 0 && absMonthOption.GetSelectedId() == (int)Months.February)
			{
				absDaySpin.MaxValue = 28;
			}
		};
		absMonthOption.ItemSelected += (long id) => absDaySpin.MaxValue = DateTime.DaysInMonth((int)absYearSpin.Value, (int)id + 1);
		repeatOption.ItemSelected += (long id) => repeatHideableCon.Visible = id != (long)TimerData.LaunchState.OneShot;
		
		foreach (var type in Enum.GetValues<TimeType>())
		{
			timeTypeOption.AddItem(TimeTypeToLocaleKey[type], (int)type);
		}
		repeatHideableCon.Hide();
	}


	private void Setup(TimerCard card)
	{
		this.Show();
		button5Min.GrabFocus();
		currentEditing = card;
		generalCon.GlobalPosition =
			new Vector2(generalCon.GlobalPosition.X, GetGlobalMousePosition().Y - generalCon.Size.Y / 2)
		/ GetWindow().ContentScaleFactor;

		TimerData data = card.data;

		DateTime? nextTargetTime = data.GetTargetTime();
		if (nextTargetTime == null)
		{
			nextTargetTime = DateTime.UtcNow;
		}

		nextTargetTime = nextTargetTime.Value.ToLocalTime();

		absYearSpin.Value = nextTargetTime.Value.Year;
		absMonthOption.Select(nextTargetTime.Value.Month - 1);
		absDaySpin.Value = nextTargetTime.Value.Day;
		absHourSpin.Value = nextTargetTime.Value.Hour;
		absMinSpin.Value = nextTargetTime.Value.Minute;
		absSecSpin.Value = nextTargetTime.Value.Second;

		repeatOption.Select((int)data.CurrentLaunchState);
		timeTypeOption.Selected = data.TypeOfTime != null ? (int)data.TypeOfTime.Value : 0;
		timeTypeValueSpin.Value = data.TimeTypeValue;
		this.Show();
	}


	private void Clear()
	{
		tabContainer.CurrentTab = 1;
		button5Min.ButtonPressed = true;
		button30Min.ButtonPressed = false;
		button1Hour.ButtonPressed = false;
		button8Hour.ButtonPressed = false;
		button12Hour.ButtonPressed = false;
		button1Day.ButtonPressed = false;
		button7Day.ButtonPressed = false;
		button2Week.ButtonPressed = false;
		button1Mon.ButtonPressed = false;

		relDaySpin.Value = 0;
		relHourSpin.Value = 0;
		relMinSpin.Value = 0;
		relSecSpin.Value = 0;
	}


	private void Submit()
	{
		TimerData timerData = currentEditing.data ?? new()
		{
			AnchorTime = DateTime.UtcNow,
			StartTime = DateTime.UtcNow,
		};

        timerData.StartTime = DateTime.UtcNow;
		
		var tab = tabContainer.GetCurrentTabControl();
		if (tab == fastCon)
		{
			timerData.AnchorTime = DateTime.UtcNow + selectedFastTime;
		}
		else if (tab == relativeCon)
		{
			DateTime relativeTime = DateTime.UtcNow;
			relativeTime = relativeTime.AddSeconds(relSecSpin.Value);
			relativeTime = relativeTime.AddMinutes(relMinSpin.Value);
			relativeTime = relativeTime.AddHours(relHourSpin.Value);
			relativeTime = relativeTime.AddDays(relDaySpin.Value);
			timerData.AnchorTime = relativeTime;
		}
		else if (tab == absoluteCon)
		{
			DateTime absoluteTime = new(
				(int)absYearSpin.Value,
				(int)absMonthOption.GetSelectedId() + 1,
				(int)absDaySpin.Value,
				(int)absHourSpin.Value,
				(int)absMinSpin.Value,
				(int)absSecSpin.Value
			);
			timerData.AnchorTime = absoluteTime.ToUniversalTime();

		}
		else
		{
			GD.PushError("Invalid tab selected!");
			return;
		}

		if (repeatOption.GetSelectedId() != (int)TimerData.LaunchState.OneShot)
		{
			timerData.TypeOfTime = (TimeType)timeTypeOption.GetSelectedId();
			timerData.TimeTypeValue = (int)timeTypeValueSpin.Value;
			timerData.RepeatedTimes = 0;
		}
		timerData.CurrentLaunchState = (TimerData.LaunchState)repeatOption.GetSelectedId();
		timerData.IsTriggered = false;

		link.CompleteRequest(timerData);
		Close();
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
				Close();
			}
		}

		else if (@event is InputEventMouseButton eventMouseButton)
		{
			var clickedControl = GetViewport().GuiGetHoveredControl();
			if (eventMouseButton.IsPressed() && !clickedControl.GetPath().ToString().Contains(generalCon.Name))
			{
				Close();
			}
		}
    }

	private void Close()
	{
		this.Hide();
		currentEditing = null;
		link.Cancel();
	}

	private void OnRequested(TimerCard card)
	{
		Clear();
		Setup(card);
	}


	public override void _Notification(int what)
	{
		if (what == NotificationTranslationChanged)
		{
			UpdateTexts();
		}
	}


	private void UpdateTexts()
	{
		MonthsToLocaleKey = new()
		{
			{Months.January,Tr("month_january")},
			{Months.February,Tr("month_february")},
			{Months.March,Tr("month_march")},
			{Months.April,Tr("month_april")},
			{Months.May,Tr("month_may")},
			{Months.June,Tr("month_june")},
			{Months.July,Tr("month_july")},
			{Months.August,Tr("month_august")},
			{Months.September,Tr("month_september")},
			{Months.October,Tr("month_october")},
			{Months.November,Tr("month_november")},
			{Months.December,Tr("month_december")},
		};

		TimeTypeToLocaleKey = new()
		{
			{TimeType.Seconds, Tr("time_type_seconds")},
			{TimeType.Minutes, Tr("time_type_minutes")},
			{TimeType.Hours, Tr("time_type_hours")},
			{TimeType.Days, Tr("time_type_days")},
			{TimeType.Weeks, Tr("time_type_weeks")},
			{TimeType.Months, Tr("time_type_months")},
		};

		// Движок видимо автоматически не переводит суффиксы, потому приходится вручную
		relDaySpin.Suffix = Tr("time_editor_days_char");
		relHourSpin.Suffix = Tr("time_editor_hours_char");
		relMinSpin.Suffix = Tr("time_editor_minutes_char");
		relSecSpin.Suffix = Tr("time_editor_seconds_char");
		absYearSpin.Suffix = Tr("time_editor_years_char");
		absDaySpin.Suffix = Tr("time_editor_days_char");
		absHourSpin.Suffix = Tr("time_editor_hours_char");
		absMinSpin.Suffix = Tr("time_editor_minutes_char");
		absSecSpin.Suffix = Tr("time_editor_seconds_char");

		repeatOption.Clear();

		repeatOption.AddItem(Tr("time_editor_repeat_oneshot"));
		repeatOption.AddItem(Tr("time_editor_repeat_fixed_schedule"));
		repeatOption.AddItem(Tr("time_editor_repeat_action_based"));

		absMonthOption.Clear();
		foreach (Months month in Enum.GetValues<Months>())
		{
			absMonthOption.AddItem($"{(int)month + 1} . {MonthsToLocaleKey[month]}");
		}

		button5Min.Text = $"+5 {TimeTypeToLocaleKey[TimeType.Minutes]}";
		button30Min.Text = $"+30 {TimeTypeToLocaleKey[TimeType.Minutes]}";
		button1Hour.Text = $"+1 {TimeTypeToLocaleKey[TimeType.Hours]}";
		button8Hour.Text = $"+8 {TimeTypeToLocaleKey[TimeType.Hours]}";
		button12Hour.Text = $"+12 {TimeTypeToLocaleKey[TimeType.Hours]}";
		button1Day.Text = $"+1 {TimeTypeToLocaleKey[TimeType.Days]}";
		button7Day.Text = $"+7 {TimeTypeToLocaleKey[TimeType.Days]}";
		button2Week.Text = $"+2 {TimeTypeToLocaleKey[TimeType.Weeks]}";
		button1Mon.Text = $"+1 {TimeTypeToLocaleKey[TimeType.Months]}";
	}

}
