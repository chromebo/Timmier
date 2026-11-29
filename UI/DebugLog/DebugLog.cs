using Godot;

public partial class DebugLog : VBoxContainer
{

	[Export] private TextEdit _editNode;
	private static TextEdit textEdit;

	[Export] private Button expandButton;
	[Export] private Button clearButton;

	private static DebugLog instance;


    public override void _Ready()
	{
		textEdit = _editNode;
		expandButton.Pressed += () =>
		{
			textEdit.Visible = !textEdit.Visible;
			clearButton.Visible = !clearButton.Visible;
		};
		clearButton.Pressed += () => textEdit.Clear();
		textEdit.Text = "";
		clearButton.Visible = false;
		textEdit.Visible = false;
		instance = this;

		SaveController.SettingsLoaded += OnSettingsLoaded;

		if (OS.GetName() == "Android")
		{
			this.Visible = false;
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
