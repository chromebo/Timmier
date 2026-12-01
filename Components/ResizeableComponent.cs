using Godot;

public partial class ResizeableComponent : Node
{
	[Export]
	private Container borderCon;
	private int resizeBorderThickness = 5;
    private bool isResizeEnabled = false;
	private DisplayServer.WindowResizeEdge? currentResizeEdge;
	private Vector2I cachedSize = Vector2I.Zero;

	public override void _Ready()
	{
		this.SetPhysicsProcess(false);
		borderCon.Visible = true;
	}

	public override void _PhysicsProcess(double delta)
	{
		ResizeWindow(currentResizeEdge.Value);
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton eventMouseButton)
		{
			if (eventMouseButton.ButtonIndex == MouseButton.Left
				&& eventMouseButton.IsPressed())
			{

				var estimatedResizeEdge = IsOnBorder(eventMouseButton.Position);
				if (
					!isResizeEnabled
					&& estimatedResizeEdge != null
				)
				{
					currentResizeEdge = estimatedResizeEdge;
					this.SetPhysicsProcess(true);
					isResizeEnabled = true;
					cachedSize = GetWindow().Position + GetWindow().Size;
				}

			}
			else if (eventMouseButton.ButtonIndex == MouseButton.Left
				&& !eventMouseButton.IsPressed())
			{
				this.SetPhysicsProcess(false);
				isResizeEnabled = false;
			}
		}

		// if (@event is InputEventMouseMotion eventMouseMotion)
		// {
			// var estimatedResizeEdge = IsOnBorder(eventMouseMotion.Position);
			// UpdateCursor(estimatedResizeEdge);
		// }
	}
	
	public DisplayServer.WindowResizeEdge? IsOnBorder(Vector2 clickPos)
    {
        var winSize = GetTree().Root.Size;

        bool isLeft = clickPos.X < resizeBorderThickness;
        bool isRight = clickPos.X > winSize.X - resizeBorderThickness;
        bool isTop = clickPos.Y < resizeBorderThickness;
        bool isBottom = clickPos.Y > winSize.Y - resizeBorderThickness;


        if (isTop && isLeft)
        {
            return DisplayServer.WindowResizeEdge.TopLeft;
        }
        if (isBottom && isLeft)
        {
            return DisplayServer.WindowResizeEdge.BottomLeft;
        }
        if (isBottom && isRight)
        {
            return DisplayServer.WindowResizeEdge.BottomRight;
        }
        if (isTop && isRight)
        {
            return DisplayServer.WindowResizeEdge.TopRight;
        }

        if (isLeft)
        {
            return DisplayServer.WindowResizeEdge.Left;
        }
        if (isRight)
        {
            return DisplayServer.WindowResizeEdge.Right;
        }
        if (isTop)
        {
            return DisplayServer.WindowResizeEdge.Top;
        }
        if (isBottom)
        {
            return DisplayServer.WindowResizeEdge.Bottom;
        }

        return null;
    }


	public void ResizeWindow(DisplayServer.WindowResizeEdge edge)
	{
		var mousePos = DisplayServer.MouseGetPosition();

		var rootPos = GetTree().Root.Position;
		var rootSize = GetTree().Root.Size;
		int sizeAbsPointX = 0;
		int sizeAbsPointY = 0;

		switch (edge)
		{
			case DisplayServer.WindowResizeEdge.TopLeft:

				var sizeAbsPoint = rootPos + rootSize;

				rootPos = mousePos;
				rootSize = sizeAbsPoint - rootPos;

				break;

			case DisplayServer.WindowResizeEdge.BottomLeft:


				sizeAbsPointX = rootPos.X + rootSize.X;

				rootPos.X = mousePos.X;
				rootSize.X = sizeAbsPointX - rootPos.X;

				rootSize.Y = mousePos.Y - rootPos.Y;

				break;

			case DisplayServer.WindowResizeEdge.BottomRight:

				rootSize = mousePos - rootPos;

				break;

			case DisplayServer.WindowResizeEdge.TopRight:

				sizeAbsPointY = rootPos.Y + rootSize.Y;

				rootPos.Y = mousePos.Y;
				rootSize.Y = sizeAbsPointY - rootPos.Y;

				rootSize.X = mousePos.X - rootPos.X;

				break;

			case DisplayServer.WindowResizeEdge.Left:

				sizeAbsPointX = rootPos.X + rootSize.X;

				rootPos.X = mousePos.X;
				rootSize.X = sizeAbsPointX - rootPos.X;

				break;

			case DisplayServer.WindowResizeEdge.Right:

				rootSize.X = mousePos.X - rootPos.X;

				break;

			case DisplayServer.WindowResizeEdge.Top:

				sizeAbsPointY = rootPos.Y + rootSize.Y;

				rootPos.Y = mousePos.Y;
				rootSize.Y = sizeAbsPointY - rootPos.Y;

				break;

			case DisplayServer.WindowResizeEdge.Bottom:

				rootSize.Y = mousePos.Y - rootPos.Y;

				break;

		}


		// Решение бага, когда резайс за левый и верхний край при достижении минимального размера окна
		// Начинал просто перемещать окно, вместо отсутствия действий.
		if (
			GetWindow().MinSize.Y > rootSize.Y
			|| GetWindow().MinSize.X > rootSize.X
			)
		{
			return;
		}

		GetTree().Root.Position = rootPos;
		GetTree().Root.Size = rootSize;
	}
	

	// 
	// Эта версия работает не так стабильно, чем несколько control поверх всего экрана растянутые вдоль граней
	// с предустановленным видом крусора.
	// 
	// private void UpdateCursor(DisplayServer.WindowResizeEdge? edge)
	// {
	// 	switch (edge)
    //     {
    //         case DisplayServer.WindowResizeEdge.TopLeft or DisplayServer.WindowResizeEdge.BottomRight:
                
	// 			Input.SetDefaultCursorShape(Input.CursorShape.Fdiagsize);
	// 			break;

	// 		case DisplayServer.WindowResizeEdge.TopRight or DisplayServer.WindowResizeEdge.BottomLeft:

	// 			Input.SetDefaultCursorShape(Input.CursorShape.Bdiagsize);
	// 			break;

    //         case DisplayServer.WindowResizeEdge.Left or DisplayServer.WindowResizeEdge.Right:
                
	// 			Input.SetDefaultCursorShape(Input.CursorShape.Hsize);
	// 			break;

	// 		case DisplayServer.WindowResizeEdge.Top or DisplayServer.WindowResizeEdge.Bottom:
                
	// 			Input.SetDefaultCursorShape(Input.CursorShape.Vsize);
	// 			break;

    //         default:
                
	// 			Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
	// 			break;
    //     }
    // }
}
