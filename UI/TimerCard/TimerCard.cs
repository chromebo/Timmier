using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Timmier.Globals;
using Timmier.Links;
using Timmier.Models;
using Timmier.Models.Enums;

public partial class TimerCard : PanelContainer, ISaveable
{
	public event Action<TimerCard> Deleting;

	[ExportCategory("External Links")]
	[Export]
	private TextEditorLink textEditorLink;

	[Export]
	private TimerEditorLink timeEditorLink;

	[Export]
	private TimerEditorLink contextMenu;

	[Export]
	private TimerEditorLink addTimeEditorLink;

	[Export]
	private TimerEditorLink commandEditorLink;

	[ExportCategory("Internal Links")]

	[Export]
	private Label indexLabel;

	[Export]
	private RichTextLabel nameLabel;

	[Export]
	private Label timeLeftLabel;

	[Export]
	private RichTextLabel descriptionLabel;

	[Export]
	private ProgressBar pgBar;

	[Export]
	private Container expandCon;

	[Export]
	private Button expandButton;

	[Export]
	private Texture2D expandButtonTexture;

	[Export]
	private Texture2D collapseButtonTexture;

	[Export]
	private Container overdueButtonCon;

	[Export]
	private Button doneButton;

	[Export]
	private Label overdueTimesLabel;

	[Export]
	private Container overdueTimesCon;

	[Export]
	private TextureRect muteIcon;

	[Export]
	private Button contextMenuButton;

	[Export]
	private TextureRect readonlyIcon;

	[Export]
	private TextureRect repeatIcon;

	[Export]
	private Texture2D oneshotTexture;

	[Export]
	private Texture2D fixedScheduleTexture;

	[Export]
	private Texture2D actionBasedTexture;

	[Export]
	private TextureRect cmdIcon;
	[Export]
	private TextEdit cmdView;

	[Export]
	private Label cmdLabel;

	[Export]
	private TextureRect readonlyReminder;
	private Tween readonlyReminderTween;

	private Dictionary<TimerData.LaunchState, Texture2D> launchStateToTexture;

	private Dictionary<TimerData.LaunchState, string> launchStateToTooltipLocale;

	private ILaunchState state;

	public enum EditableLabelType
	{
		Name,
		Description,
	};


	private Control[] changeableControls = [];

	private bool isUntilDateTimeMode = false;

	private DateTime startTime = DateTime.MaxValue;
	private DateTime targetTime = DateTime.MaxValue;

	public TimerData data;

	private IEditorLink[] links;

	private double secondPeriod = 0.98;
	private double updateLabelTime = 0f;

	private Color overdueColor = new("#C97A7E");
	private Color defaultColor = new("#6A9EA9");

	private Color expandButtonDefaultColor = new("b9d0e7");
	private Color expandButtonHighlightedColor = new(1, 1, 1, 1);
	

	private Color white = new(1, 1, 1, 1);
	private Tween tween;
	private TimerCon holder;
	public float secondsLeft = 0;


	public override void _Ready()
	{
		launchStateToTexture = new()
		{
			{TimerData.LaunchState.OneShot,oneshotTexture},
			{TimerData.LaunchState.FixedSchedule,fixedScheduleTexture},
			{TimerData.LaunchState.ActionBased,actionBasedTexture}
		};

		links = [timeEditorLink, textEditorLink, addTimeEditorLink, commandEditorLink];
		overdueButtonCon.Visible = false;

		this.SetPhysicsProcess(false);

		nameLabel.MouseEntered += () => nameLabel.Text = $"[u]{data.Name}[/u]";
		nameLabel.MouseExited += () => nameLabel.Text = data.Name;


		timeLeftLabel.MouseEntered += () =>
		{
			isUntilDateTimeMode = true;
			timeLeftLabel.Text = targetTime.ToLocalTime().ToString();
		};
		timeLeftLabel.MouseExited += () =>
		{
			isUntilDateTimeMode = false;
			var span = (targetTime - DateTime.UtcNow);
			timeLeftLabel.Text = FormatTime(span);
		};

		expandCon.Visible = false;
		readonlyReminder.Visible = false;
		changeableControls = [nameLabel, timeLeftLabel, descriptionLabel];
		expandButton.MouseEntered += () => expandButton.Modulate = expandButtonHighlightedColor;
		expandButton.MouseExited += () => expandButton.Modulate = expandButtonDefaultColor;
		contextMenuButton.MouseEntered += () => contextMenuButton.Modulate = expandButtonHighlightedColor;
		contextMenuButton.MouseExited += () => contextMenuButton.Modulate = expandButtonDefaultColor;

		expandButton.Toggled += (bool toggledOn) =>
		{
			expandButton.Icon = toggledOn ? collapseButtonTexture : expandButtonTexture;
			expandCon.Visible = toggledOn;
		};

		doneButton.Pressed += OnDonePressed;
		contextMenuButton.Pressed += () => contextMenu.Request(this);
	}

	public override void _PhysicsProcess(double delta)
	{
		updateLabelTime += delta;
		if (updateLabelTime < secondPeriod)
		{
			return;
		}
		updateLabelTime = 0;

		var span = (targetTime - DateTime.UtcNow);

		secondsLeft = (float)span.TotalSeconds;

		pgBar.Value = ((targetTime - startTime).TotalSeconds) - span.TotalSeconds;

		//  
		// Нужды в плавном отображении таймеров нет,
		// т.к. подразумевается, что таймеры ставятся на довольно длительный срок,
		// и от того плавности никакой не видно, зато нагрузка на процессор вырастает
		// с 0.5% до 3.0% на моей системе. 
		// 
		// if (DisplayServer.WindowIsFocused() && GetWindow().Mode != Window.ModeEnum.Minimized)
		// {
		// 	tween?.Kill();
		// 	tween = CreateTween();
		// 	tween.TweenProperty(pgBar, "value", (targetTime - startTime).TotalSeconds - span.TotalSeconds, 0.5f);
		// }
		// else
		// {
		// 	pgBar.Value = ((targetTime - startTime).TotalSeconds) - span.TotalSeconds;
		// }

		if (!isUntilDateTimeMode)
		{
			timeLeftLabel.Text = FormatTime(span);
		}

		state.Update();
	}

	public void Setup(TimerData timerData, TimerCon holder = null)
	{
		this.SetPhysicsProcess(false);
		data = timerData;

		if (holder != null)
		{
			this.holder = holder;
		}

		switch (data.CurrentLaunchState)
		{
			case TimerData.LaunchState.OneShot:
				state = new OneShotState(this);
				break;
			case TimerData.LaunchState.FixedSchedule:
				state = new FixedScheduleState(this);
				break;
			case TimerData.LaunchState.ActionBased:
				state = new ActionBasedState(this);
				break;
		}

		state.Data = timerData;

		(targetTime, startTime) = state.GetTimes();
		this.SetPhysicsProcess(true);
		state.Setup();

		var span = (targetTime - DateTime.UtcNow);
		pgBar.MinValue = 0;
		pgBar.MaxValue = (targetTime - startTime).TotalSeconds;
		pgBar.Value = ((targetTime - startTime).TotalSeconds) - span.TotalSeconds;
		timeLeftLabel.Text = FormatTime(span);

		nameLabel.Text = string.IsNullOrEmpty(data.Name) ? Tr("timer_card_base_timer_name") : data.Name;
		descriptionLabel.Text = string.IsNullOrEmpty(data.Description) ? Tr("timer_card_base_timer_desc") : data.Description;

		readonlyIcon.Visible = data.IsReadonly;
		muteIcon.Visible = data.IsMuted;
		repeatIcon.Texture = launchStateToTexture[data.CurrentLaunchState];
		repeatIcon.TooltipText = Tr(launchStateToTooltipLocale[data.CurrentLaunchState]);
		cmdIcon.Visible = !string.IsNullOrEmpty(data.TerminalCommand.Args);
		cmdLabel.Visible = cmdIcon.Visible;
		cmdView.Visible = cmdIcon.Visible;
		cmdView.Text = $"{data.TerminalCommand.Cwd} > {data.TerminalCommand.ExeFile} {data.TerminalCommand.Args}";


		try
		{
			if (OS.GetName() == "Android")
			{
				AndroidNotificationsPlugin.CancelNotification(data.Tag);

				if (data.CurrentLaunchState == TimerData.LaunchState.OneShot)
				{
					AndroidNotificationsPlugin.ScheduleNotification(data.Name, data.Description, (long)span.TotalSeconds, 0, data.Tag);
				}
				else
				{
					var repeatSpan = data.AnchorTime - data.CalculateRepeatedTime(data.AnchorTime, data.TypeOfTime.Value, data.TimeTypeValue, 1);

					AndroidNotificationsPlugin.ScheduleNotification(data.Name, data.Description, (long)span.TotalSeconds, (long)repeatSpan.TotalSeconds, data.Tag);
				}
			}
		}
		catch (Exception ex)
		{
			GD.Print(ex);
		}

	}



	public void SetupActive()
	{
		pgBar.Modulate = defaultColor;
		timeLeftLabel.Modulate = white;

		overdueTimesCon.Visible = false;
		overdueButtonCon.Visible = false;
	}


	public void SetupOverdue(int overdueTimes = 0)
	{
		pgBar.Modulate = overdueColor;
		overdueTimesCon.Visible = true;
		overdueTimesLabel.Visible = false;

		if (overdueTimes > 0)
		{
			overdueTimesLabel.Text = $"{overdueTimes}x";
			overdueTimesLabel.Visible = true;
		}
		else
		{
			overdueTimesLabel.Text = "";
			overdueTimesLabel.Visible = false;
		}
		overdueButtonCon.Visible = true;
	}


	public void SetupTimes(DateTime target, DateTime start)
	{
		targetTime = target;
		startTime = start;
		pgBar.MaxValue = ((targetTime - startTime).TotalSeconds);
	}


	public void Save()
	{
		SaveController.Data.TimerDatas.Add(data);
	}


	public void SetIndex(int index)
	{
		indexLabel.Text = index.ToString() + ".";
	}

	public void Delete()
	{
		SaveController.Data.TimerDatas.Remove(data);
		SaveController.WriteSave();
		Deleting?.Invoke(this);
		UnsubscribeAllEditors();
		this.QueueFree();
		if (OS.GetName() == "Android")
		{
			AndroidNotificationsPlugin.CancelNotification(data.Tag);
		}
	}

	public void ParseOperation(Operation oper, bool value)
	{
		switch (oper)
		{
			case Operation.Delete:
				Delete();
				break;
			case Operation.BlockEditing:
				data.IsReadonly = value;
				readonlyIcon.Visible = value;
				break;
			case Operation.Duplicate:
				holder.MakeCopy(this);
				break;
			case Operation.Mute:
				data.IsMuted = value;
				muteIcon.Visible = value;
				break;
			case Operation.Reset:

				if (data.CurrentLaunchState != TimerData.LaunchState.ActionBased)
				{
					return;
				}
				state.OnDonePressed();
				break;

			case Operation.Add:
				EmitEdit(addTimeEditorLink);
				break;

			case Operation.SetCommand:
				EmitEdit(commandEditorLink);
				break;

			default:
				GD.PrintErr($"Unimplemented operation has occured, add implementation or delete this Operation: {oper}");
				GD.PrintErr(System.Environment.StackTrace);
				break;
		}
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton eventMouseButton)
		{
			if (
				!data.IsReadonly
				&& eventMouseButton.IsPressed()
				&& eventMouseButton.ButtonIndex == MouseButton.Left
				)
			{
				var clickedControl = GetViewport().GuiGetHoveredControl();

				if (!changeableControls.Contains(clickedControl))
					return;

				if (clickedControl == nameLabel || clickedControl == descriptionLabel)
				{
					EditableLabelType type = clickedControl == nameLabel ? EditableLabelType.Name : EditableLabelType.Description;
					EmitEdit(textEditorLink, type, (RichTextLabel)clickedControl);
				}
				else if (clickedControl == timeLeftLabel)
				{
					EmitEdit(timeEditorLink);
				}
			}
			else if (eventMouseButton.IsPressed() && eventMouseButton.ButtonIndex == MouseButton.Right)
			{
				contextMenu.Request(this);
			}
			else if (data.IsReadonly)
			{
				ReadOnlyRemind();
			}

		}
	}


	public void EmitEdit(IEditorLink editorLink, EditableLabelType labelType = EditableLabelType.Name, RichTextLabel editLabel = default)
	{
		editorLink.Cancel();
		editorLink.Completed += OnEditorComplete;
		editorLink.Cancelled += OnEditorCancelled;

		if (editorLink == textEditorLink)
		{
			editLabel ??= nameLabel;
			textEditorLink.Request(this, labelType, editLabel);
		}
		else if (editorLink == timeEditorLink)
		{
			timeEditorLink.Request(this);
		}
		else if (editorLink == addTimeEditorLink)
		{
			addTimeEditorLink.Request(this);
		}
		else if (editorLink == commandEditorLink)
		{
			commandEditorLink.Request(this);
		}

	}

	public async Task Exec()
	{
		if (string.IsNullOrEmpty(data.TerminalCommand.Args) || OS.GetName() != "Windows")
			return;

		try
		{
			var startInfo = new ProcessStartInfo()
			{
				FileName = data.TerminalCommand.ExeFile,
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				WorkingDirectory = data.TerminalCommand.Cwd,
				StandardErrorEncoding = System.Text.Encoding.Latin1,
				StandardOutputEncoding = System.Text.Encoding.Latin1,
				Arguments = $"{data.TerminalCommand.Args.Trim().Replace("\"", "\\\"")}",
			};

			DebugLog.Print($"[{DateTime.Now}]");
			DebugLog.Print($"{data.TerminalCommand.Cwd} > {data.TerminalCommand.ExeFile} {data.TerminalCommand.Args}");

			using var process = new Process { StartInfo = startInfo };
			process.Start();

			var outTask = process.StandardOutput.ReadToEndAsync();
			var errTask = process.StandardError.ReadToEndAsync();

			await Task.WhenAll(process.WaitForExitAsync(), outTask, errTask);

			DebugLog.Print($"exit code: {process.ExitCode}");
			var outRes = $"stdout: {outTask.Result}";
			var errRes = $"stderr: {errTask.Result}";
			DebugLog.Print(Misc.DecodeCp866(outRes));
			DebugLog.Print(Misc.DecodeCp866(errRes));


		}
		catch (Exception ex)
		{
			DebugLog.Print($"ex.message: {ex.Message}");
			DebugLog.Print($"ex.source: {ex.Source}");
		}
		return;
	}


	public override void _ExitTree()
	{
		UnsubscribeAllEditors();
	}


	private string FormatTime(TimeSpan span)
	{
		var res = string.Empty;

		// Я не знаю почему, но при таймере фиксированного расписания переменные приведенные к типу
		// выдают абсолютно рандомные значения. Приведение к типу вроде решает это.
		// Абс здесь позволяет отображать отрицательные TimeSpan полностью.
		if (Mathf.Abs((int)span.TotalDays) > 0)
		{
			res = span.ToString("d':'hh':'mm':'ss");
		}
		else if (Mathf.Abs((int)span.TotalHours) > 0)
		{
			res = span.ToString("hh':'mm':'ss");
		}
		else
		{
			res = span.ToString("mm':'ss");
		}

		if (span <= TimeSpan.Zero)
		{
			res = "+" + res;
		}

		return res;
	}


	private void OnEditorComplete(TimerData timerData)
	{
		Setup(timerData);
		UnsubscribeAllEditors();
	}

	private void OnEditorCancelled()
	{
		UnsubscribeAllEditors();
	}

	private void UnsubscribeAllEditors()
	{
		foreach (var link in links)
		{
			link.Completed -= OnEditorComplete;
			link.Cancelled -= OnEditorCancelled;
		}
	}

	private void OnDonePressed()
	{
		state.OnDonePressed();
	}

	private void ReadOnlyRemind()
	{
		readonlyReminder.Visible = true;
		readonlyReminder.Modulate = new Color(1, 1, 1, 0);
		readonlyReminderTween?.Kill();
		readonlyReminderTween = CreateTween();
		readonlyReminderTween.TweenProperty(readonlyReminder, "modulate:a", 1, 0.05f);
		for (int i = 0; i < 10; i++)
		{
			readonlyReminderTween.TweenProperty(readonlyReminder, "offset_transform_position_ratio:x", Random.Shared.NextSingle() % 0.1f, 0.02f);
			readonlyReminderTween.TweenProperty(readonlyReminder, "offset_transform_position_ratio:y", Random.Shared.NextSingle() % 0.1f, 0.02f);
		}
		readonlyReminderTween.TweenProperty(readonlyReminder, "offset_transform_position_ratio:y", 0, 0);
		readonlyReminderTween.TweenProperty(readonlyReminder, "offset_transform_position_ratio:x", 0, 0);
		readonlyReminderTween.TweenInterval(0.5);
		readonlyReminderTween.TweenProperty(readonlyReminder, "modulate:a", 0, 0.5f);
		readonlyReminderTween.TweenProperty(readonlyReminder, "visible", false, 0);
	}


	public override void _Notification(int what)
	{
		if (what == NotificationTranslationChanged)
		{
			UpdateText();
		}
	}



	private void UpdateText()
	{
		launchStateToTooltipLocale = new()
		{
			{TimerData.LaunchState.OneShot,Tr("timer_card_oneshot")},
			{TimerData.LaunchState.FixedSchedule,Tr("timer_card_fixed_schedule")},
			{TimerData.LaunchState.ActionBased,Tr("timer_card_action_based")},
		};

		// 
		// Убирает ошибку, когда перевод применялся слишком рано, до назначения data сущности
		// 
		if (data == null)
			return;
		
		repeatIcon.TooltipText = launchStateToTooltipLocale[data.CurrentLaunchState];
		nameLabel.Text = string.IsNullOrEmpty(data.Name) ? Tr("timer_card_base_timer_name") : data.Name;
		descriptionLabel.Text = string.IsNullOrEmpty(data.Description) ? Tr("timer_card_base_timer_desc") : data.Description;
		
	} 
}
