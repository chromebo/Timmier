using Godot;

public partial class DebugLog : VBoxContainer
{

	[Export] private TextEdit _editNode;
	private static TextEdit textEdit;

	[Export] private Button expandButton;
	[Export] private Button clearButton;

	[Export] private SpinBox fontSizeSpin;
	[Export] private Button resizeButton;
	private bool isResizeStarted = false;

	private static DebugLog instance;


    public override void _Ready()
	{
		textEdit = _editNode;
		expandButton.Pressed += () =>
		{
			textEdit.Visible = !textEdit.Visible;
			clearButton.Visible = !clearButton.Visible;
			resizeButton.Visible = !resizeButton.Visible;
			fontSizeSpin.Visible = !fontSizeSpin.Visible;
		};
		clearButton.Pressed += () => textEdit.Clear();

		resizeButton.ButtonUp += () =>
		{
			isResizeStarted = false;
			this.SetProcess(false);
		};
		resizeButton.ButtonDown += () =>
		{
			isResizeStarted = true;
			this.SetProcess(true);
		};

		fontSizeSpin.Value = textEdit.GetThemeFontSize("font_size");
		fontSizeSpin.ValueChanged += (value) => textEdit.AddThemeFontSizeOverride("font_size", (int)value);
		
		textEdit.Text = "";
		clearButton.Visible = false;
		textEdit.Visible = false;
		resizeButton.Visible = false;
		fontSizeSpin.Visible = false;
		instance = this;

		SaveController.SettingsLoaded += OnSettingsLoaded;

		if (OS.GetName() == "Android")
		{
			this.Visible = false;
		}
	}


    public override void _Process(double delta)
    {
        if (isResizeStarted)
		{
			var fromBottomOffset = GetViewportRect().Size.Y - GetViewport().GetMousePosition().Y;
			textEdit.CustomMinimumSize = new(textEdit.CustomMinimumSize.X, fromBottomOffset);
		}
    }



	public static void SetEnabled(bool IsEnabled)
	{
		instance.Visible = IsEnabled;
	}


	public static void Print(string text)
	{
		textEdit.Text = textEdit.Text + "\n" + text;
		textEdit.ScrollVertical = textEdit.GetLineCount();
	}

	private void OnSettingsLoaded()
	{
		this.Visible = SaveController.Settings.IsDebugLogEnabled;
	}

}
