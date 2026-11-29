using Godot;

public partial class ProgramHeader : MarginContainer
{
    [ExportCategory("External Links")]
	[Export]
	private VisibilityControllerLink visibilityControllerLink;
	
	[Export]
	private SettingsLink settingsLink;

	[ExportCategory("Internal Links")]
    [Export]
    private Button minimizeButton;

    [Export]
    private Button resizeButton;

    [Export]
    private Button quitButton;

    [Export]
    private Container winButtonHolder;

    [Export]
    private Container dragHandlerControl;

    [Export]
    private Button settingsButton;

    private bool isMaximized = false;
    private bool isWindowMove = false;
    private Vector2I offsetByMouse = Vector2I.Zero;

    private Vector2I lastWindowedPos = Vector2I.Zero;
    private Vector2I lastWindowedSize = Vector2I.Zero;

    private Color defaultColor = new("#6d7b88");
    private Color highlightedColor = new("#b5c5d4");

    public override void _Ready()
    {
        this.SetProcess(false);

        minimizeButton.MouseEntered += () => minimizeButton.Modulate = highlightedColor;
        resizeButton.MouseEntered += () => resizeButton.Modulate = highlightedColor;
        quitButton.MouseEntered += () => quitButton.Modulate = highlightedColor;
        settingsButton.MouseEntered += () => settingsButton.Modulate = highlightedColor;

        minimizeButton.MouseExited += () => minimizeButton.Modulate = defaultColor;
        resizeButton.MouseExited += () => resizeButton.Modulate = defaultColor;
        quitButton.MouseExited += () => quitButton.Modulate = defaultColor;
        settingsButton.MouseExited += () => settingsButton.Modulate = defaultColor;

        settingsButton.Pressed += settingsLink.Request;
        minimizeButton.Pressed += () => visibilityControllerLink.Minimize();
        resizeButton.Pressed += () =>
        {
            isMaximized = !isMaximized;
            if (isMaximized)
            {
                lastWindowedPos = GetTree().Root.Position;
                lastWindowedSize = GetTree().Root.Size;
            }
            else
            {
                GetTree().Root.Position = lastWindowedPos;
                GetTree().Root.Size = lastWindowedSize;
            }
            GetTree().Root.Mode = isMaximized
                ? Window.ModeEnum.Maximized
                : Window.ModeEnum.Windowed;
        };
        quitButton.Pressed += () => visibilityControllerLink.Close();
        dragHandlerControl.GuiInput += DragWindow;

        if (OS.GetName() == "Android")
        {
            winButtonHolder.Visible = false;
            this.AddThemeConstantOverride("margin_top", 32);
        }
    }

    public override void _Process(double delta)
    {
        if (isWindowMove)
        {
            // Резервный вариант
            // GetTree().Root.Position = DisplayServer.MouseGetPosition() - offsetByMouse;
            DisplayServer.WindowStartDrag();
        }
    }

    public void DragWindow(InputEvent @event)
    {
        if (@event is InputEventMouseButton eventMouseButton)
        {
            if (eventMouseButton.Pressed)
            {
                isWindowMove = true;
                this.SetProcess(true);
                offsetByMouse = (Vector2I)GetGlobalMousePosition();
            }
            else
            {
                isWindowMove = false;
                this.SetProcess(false);
            }
        }
    }
}
