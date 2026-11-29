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
                ToMaximized();
            }
            else
            {
                ToWindowed();
            }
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
            GetTree().Root.Position = DisplayServer.MouseGetPosition() - offsetByMouse;
            // Резервный вариант
            // DisplayServer.WindowStartDrag();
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

                // Исправляет баг, что при перемещении максимизированного окна, то не становилось оконным
                // И сверху того, подгоняет смещение мыши при перемещении окна от максимизированного окна
                // на интерполированную позицию в оконном режиме. 
                if (isMaximized)
                {
                    var VPmouseRatio = (GetViewport().GetMousePosition() / GetViewport().GetVisibleRect().Size);
                    isMaximized = false;
                    ToWindowed();

                    var VPmousePos = (Vector2I)(GetViewport().GetVisibleRect().Size * VPmouseRatio);
                    offsetByMouse = (Vector2I)VPmousePos;
                }
                else
                {
                    offsetByMouse = (Vector2I)GetGlobalMousePosition();
                }

            }
            else
            {
                isWindowMove = false;
                this.SetProcess(false);
            }
        }
    }

    private void ToWindowed()
    {
        GetWindow().Mode = Window.ModeEnum.Windowed;
        GetWindow().Position = lastWindowedPos;
        GetWindow().Size = lastWindowedSize;
    }
    
    private void ToMaximized()
    {
        lastWindowedPos = GetTree().Root.Position;
        lastWindowedSize = GetTree().Root.Size;
        GetWindow().Mode = Window.ModeEnum.Maximized;
        // Фикс бага белой полосы сверху при максимайзе приложения
        GetWindow().Size = new Vector2I(GetWindow().Size.X, GetWindow().Size.Y + 2);
    }
}
