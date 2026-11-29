using Godot;
using System;
using Timmier.UI.Notification;

public partial class Notification : Window
{

	[ExportCategory("External Links")]
	[Export]
	private VisibilityControllerLink visibilityControllerLink;

	[ExportCategory("Internal Links")]

	[Export]
	private Container contentCon;

	[Export]
	private Button doneButton;

	[Export]
	private Button deleteButton;

	[Export]
	private Button openAppButton;

	[Export]
	private Button hiddenOpenAppButton;

	[Export]
	private Button hideButton;
	private Color hideButtonDefaultColor = new("#7888ad");
	private Color hideButtonHighlightedColor = new("#a3b5e2") ;

	[Export]
	private RichTextLabel titleLabel;
	private string titleText = string.Empty;

	[Export]
	private Label descLabel;

	[Export]
	private AudioStreamPlayer audio;
	
	private Vector2I offsetFromScreenBorders = new(25, 25);
	private float showDuration = 10.0f;
	private float showTime = 0.0f;
	private int requestedTimes = 0;
	private Tween tween;
	private Action OnDoneHandler;
	private Action OnDeleteHandler;

	private Callable hideCall;
	private bool isMainWindowFocused = false;


	private Color whiteColor = new(1, 1, 1, 1);

	private bool isSwipeStarted = false;
	private Vector2I swipeStartPos = Vector2I.Zero;
	private int swipeProgress = 0;
	private int swipeProgressTarget = 150;
	private int swipeLastSpeed = 0;
	private Vector2I cachedInitPos = Vector2I.Zero;
	private Tween swipeTween;



	public override void _Ready()
	{
		this.Hide();
		hideCall = Callable.From(this.Hide);

		doneButton.Pressed += OnDone;
		deleteButton.Pressed += OnDelete;

		NotificationController.Requested += Setup;
		openAppButton.Pressed += OnOpenApp;
		hiddenOpenAppButton.Pressed += () =>
		{
			if (swipeProgress >= swipeProgressTarget / 2)
				return;
			OnOpenApp();
		};
		hiddenOpenAppButton.MouseEntered += () => titleLabel.Text = $"[u]{titleText}[/u]";
		hiddenOpenAppButton.MouseExited += () => titleLabel.Text = $"{titleText}";
		hideButton.Pressed += () => HideSequence();
		hideButton.MouseEntered += () => hideButton.Modulate = hideButtonHighlightedColor;
		hideButton.MouseExited += () => hideButton.Modulate = hideButtonDefaultColor;
		this.Transparent = true;
		this.TransparentBg = true;
		this.ForceNative = false;
		this.Borderless = true;
		this.MaximizeDisabled = true;
		this.MinimizeDisabled = true;
		this.PopupWMHint = true;
		this.AlwaysOnTop = true;
		this.Unfocusable = true;

		// Блокирует ввод в основное окно, когда уведомление активно
		// this.PopupWindow = true;

		this.Size = (Vector2I)contentCon.Size;
	}

	public override void _PhysicsProcess(double delta)
	{
		showTime += (float)delta;
		if (showTime >= showDuration)
		{
			OnTimeout();
		}
	}

    public override void _Input(InputEvent @event)
	{
		if (!this.Visible)
		{
			return;
		}

		if (@event is InputEventMouseButton eventMouseButton)
		{
			if (eventMouseButton.IsPressed() && eventMouseButton.ButtonIndex == MouseButton.Left)
			{
				swipeStartPos = DisplayServer.MouseGetPosition();
				swipeProgress = 0;
				isSwipeStarted = true;
			}
			else if (!eventMouseButton.IsPressed() && eventMouseButton.ButtonIndex == MouseButton.Left)
			{
				isSwipeStarted = false;
				this.Position = cachedInitPos;
			}
		}


		if (@event is InputEventMouseMotion eventMouseMotion)
		{
			if (!isSwipeStarted)
			{
				return;
			}
			swipeLastSpeed = (int)eventMouseMotion.ScreenRelative.X;
			swipeProgress += swipeLastSpeed;

			if (swipeProgress < 0)
			{
				return;
			}

			this.Position = new Vector2I(cachedInitPos.X + swipeProgress, cachedInitPos.Y);

			if (swipeProgress >= swipeProgressTarget)
			{
				swipeTween = CreateTween().SetParallel(true);
				int pathX = this.Position.X + (cachedInitPos.X + 300 - this.Position.X);
				float tweenTime = 300 / pathX;
				swipeTween.TweenProperty(this, "position", new Vector2I(pathX, cachedInitPos.Y), tweenTime);
				swipeTween.TweenProperty(this.contentCon, "modulate:a", 0, tweenTime);
				swipeTween.SetParallel(false);
				swipeTween.TweenCallback(hideCall);
				requestedTimes = 0;
				showTime = 0f;
				isSwipeStarted = false;
				this.OnDoneHandler = null;
				this.OnDeleteHandler = null;
				this.SetPhysicsProcess(false);
			}


		}
	}


	public void Setup(Action OnDoneHandler, Action OnDeleteHandler, string title, string desc, float duration)
	{
		if (OS.GetName() == "Android")
		{
			return;
		}

		audio.Play();

		if (NotificationHelper.IsSystemBusy() || (DisplayServer.WindowIsFocused() && GetTree().Root.Mode != Window.ModeEnum.Minimized))
		{
			return;
		}

		var primaryScreenRect = DisplayServer.ScreenGetUsableRect(DisplayServer.GetPrimaryScreen());
		this.Position = primaryScreenRect.Position + primaryScreenRect.Size - this.Size - offsetFromScreenBorders;

		cachedInitPos = this.Position;
		this.contentCon.Modulate = whiteColor;

		requestedTimes++;
		this.SetPhysicsProcess(true);
		doneButton.Visible = false;
		deleteButton.Visible = false;
		openAppButton.Visible = false;
		var newModulate = contentCon.Modulate;
		newModulate.A = 0;
		contentCon.Modulate = newModulate;
		GetTree().Root.RequestAttention();

		if (requestedTimes > 1)
		{
			titleText = $"{Tr("notification_multi_expired_title").Replace("{0}", requestedTimes.ToString())}";
			titleLabel.Text = titleText;
			descLabel.Text = Tr("notification_multi_expired_desc");
			openAppButton.Visible = true;
		}
		else
		{
			titleText = $"\"{title}\" {Tr("notification_single_expired_title")}";
			titleLabel.Text = titleText;
			descLabel.Text = string.IsNullOrEmpty(desc) ? Tr("notification_multi_expired_desc") : desc;
			doneButton.Visible = true;
			deleteButton.Visible = true;
			this.OnDoneHandler = OnDoneHandler;
			this.OnDeleteHandler = OnDeleteHandler;
		}

		showTime = 0f;
		showDuration = duration;

		this.Show();

		tween?.Kill();

		tween = CreateTween();
		tween.TweenProperty(contentCon, "modulate:a", 1, 0.15f);
	}

	public void HideSequence()
	{
		requestedTimes = 0;
		showTime = 0f;
		this.SetPhysicsProcess(false);
		tween?.Kill();
		tween = CreateTween();
		tween.TweenProperty(contentCon, "modulate:a", 0, 0.15f);
		tween.TweenCallback(hideCall);
		this.OnDoneHandler = null;
		this.OnDeleteHandler = null;
	}

	public void OnTimeout()
	{
		HideSequence();
	}

	public void OnOpenApp()
	{
		visibilityControllerLink.Show();
		HideSequence();
	}

	public void OnDone()
	{
		OnDoneHandler?.Invoke();
		HideSequence();
	}
	public void OnDelete()
	{
		OnDeleteHandler?.Invoke();
		HideSequence();
	}

	public override void _Notification(int what)
	{
		if (
			what == NotificationApplicationFocusIn
		)
		{
			HideSequence();
		}

	}

}
