using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Timmier.Models;
using Timmier.Models.Enums;

public partial class TimerContextMenu : Control
{

	[ExportCategory("External Links")]
	[Export]
	private TimerEditorLink link;

	[ExportCategory("Internal Links")]
	[Export]
	private PopupMenu popupMenu;

	[ExportSubgroup("Operation Icons")]
	[Export]
	private Texture2D duplicateTexture;

	[Export]
	private Texture2D deleteTexture;

	[Export]
	private Texture2D addTexture;

	[Export]
	private Texture2D readonlyTexture;

	[Export]
	private Texture2D muteTexture;
	
	[Export]
	private Texture2D resetTexture;

	[Export]
	private Texture2D setCommandTexture;

	private TimerCard? currentEditing = null;

	public Operation[] commonOperations = [
		Operation.Delete,
		Operation.BlockEditing,
		Operation.Duplicate,
		Operation.Mute,
	];

	public Dictionary<TimerData.LaunchState, Operation[]> CurrentLaunchStateToOperations = new()
	{
		{TimerData.LaunchState.OneShot, [Operation.Add]},
		{TimerData.LaunchState.FixedSchedule, [] },
		{TimerData.LaunchState.ActionBased, [Operation.Reset]}
	};

	public Dictionary<string, Operation[]> OSDependedOperations = new()
	{
		{"Android", []},
		{"Windows", [Operation.SetCommand]}
	};

	public Dictionary<Operation, Texture2D> OperationToIcon = [];
	public Dictionary<Operation, string> OperationToLocaleKey;


	public override void _EnterTree()
	{
		if (OperationToIcon.Count == 0 || OperationToIcon == null)
		{
			OperationToIcon = new()
			{
				{Operation.Delete, deleteTexture},
				{Operation.BlockEditing, readonlyTexture},
				{Operation.Duplicate, duplicateTexture},
				{Operation.Mute, muteTexture},
				{Operation.Reset, resetTexture},
				{Operation.Add, addTexture},
				{Operation.SetCommand, setCommandTexture}
			};
		}
	}


	public override void _Ready()
	{
		popupMenu.Hide();
		this.Hide();

		UpdateText();

		popupMenu.IdPressed += (long id) =>
		{
			var itemIndx = popupMenu.GetItemIndex((int)id);
			popupMenu.SetItemChecked(itemIndx, !popupMenu.IsItemChecked(itemIndx));
			currentEditing.ParseOperation((Operation)id, popupMenu.IsItemChecked(itemIndx));
		};
		link.Requested += OnRequestedAsync;

		if (OS.GetName() == "Android")
		{
			popupMenu.ContentScaleFactor = 1.3f;
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (!this.Visible)
		{
			return;
		}

		if (@event is InputEventKey eventKey)
		{
			if (eventKey.Keycode == Key.Escape)
			{
				Cancel();
			}
		}

		if (@event is InputEventMouseMotion)
		{
			if (!popupMenu.GetVisibleRect().HasPoint(DisplayServer.MouseGetPosition()))
			{
				Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
			}
		}
	}

	public void Cancel()
	{
		this.Hide();
		currentEditing = null;
	}


	private async void OnRequestedAsync(TimerCard card)
	{
		currentEditing = card;

		foreach (var oper in Enum.GetValues<Operation>())
		{
			if (!commonOperations.Contains(oper) && popupMenu.GetItemIndex((int)oper) != -1)
			{
				popupMenu.RemoveItem(popupMenu.GetItemIndex((int)oper));
			}
		}

		popupMenu.SetItemChecked(popupMenu.GetItemIndex((int)Operation.BlockEditing), currentEditing.data.IsReadonly);
		popupMenu.SetItemChecked(popupMenu.GetItemIndex((int)Operation.Mute), currentEditing.data.IsMuted);

		foreach (var oper in CurrentLaunchStateToOperations[card.data.CurrentLaunchState])
		{
			popupMenu.AddIconItem(OperationToIcon[oper], OperationToLocaleKey[oper], (int)oper);
		}

		if (OSDependedOperations.ContainsKey(OS.GetName()))
		{
			foreach (var oper in OSDependedOperations[OS.GetName()])
			{
				popupMenu.AddIconItem(OperationToIcon[oper], OperationToLocaleKey[oper], (int)oper);
			}
			
		}

		if (OS.GetName() == "Android")
		{

			// 
			// Это фиксит баг, когда окно контекстного меню выходило за края экрана
			// Предположу что это работает так:
			// Мы можем задать сколько угодно предметов в меню, но они никак не будут менять размер.
			// Потому что изменение размера происходит только при включении видимости меню
			//
			this.Show();
			popupMenu.Show();


			popupMenu.Position =
			(Vector2I)(
				(Vector2)(
					(DisplayServer.MouseGetPosition() - popupMenu.Size / 2)
				) / GetWindow().ContentScaleFactor
			);

			var scaledPopupPos = (Vector2I)((Vector2)popupMenu.Position * GetWindow().ContentScaleFactor);
			var scaledPopupSizePos = scaledPopupPos + (Vector2I)((Vector2)popupMenu.Size * GetWindow().ContentScaleFactor);

			var screenRect = DisplayServer.ScreenGetUsableRect();


			if (
				screenRect.HasPoint(scaledPopupPos)
				&& !screenRect.HasPoint(scaledPopupSizePos)
			)
			{
				if (scaledPopupSizePos.X > screenRect.End.X)
				{
					var offset = scaledPopupSizePos.X - screenRect.End.X;
					scaledPopupPos = new Vector2I(scaledPopupPos.X - offset, scaledPopupPos.Y);
				}
				if (scaledPopupSizePos.Y > screenRect.End.Y)
				{
					var offset = scaledPopupSizePos.Y - screenRect.End.Y;
					scaledPopupPos = new Vector2I(scaledPopupPos.X, scaledPopupPos.Y - offset);
				}

				popupMenu.Position = (Vector2I)((Vector2)scaledPopupPos / GetWindow().ContentScaleFactor);
			}

			if (
				!screenRect.HasPoint(scaledPopupPos)
				&& screenRect.HasPoint(scaledPopupSizePos)
			)
			{
				if (scaledPopupPos.X < screenRect.End.X)
				{
					var offset = scaledPopupPos.X - screenRect.Position.X;
					scaledPopupPos = new Vector2I(scaledPopupPos.X - offset, scaledPopupPos.Y);
				}
				if (scaledPopupPos.Y < screenRect.End.Y)
				{
					var offset = scaledPopupPos.Y - screenRect.Position.Y;
					scaledPopupPos = new Vector2I(scaledPopupPos.X, scaledPopupPos.Y - offset);
				}

				popupMenu.Position = (Vector2I)((Vector2)scaledPopupPos / GetWindow().ContentScaleFactor);
			}

		}
		else
		{
			popupMenu.Position = DisplayServer.MouseGetPosition();
		}

		popupMenu.Size = new Vector2I(popupMenu.Size.X, 0);


		this.Show();
		popupMenu.Show();
		popupMenu.GrabFocus();
	}

	public override void _Notification(int what)
	{
		if (what == NotificationTranslationChanged)
		{
			UpdateText();
		}
	} 


	public void UpdateText()
	{
		OperationToLocaleKey = new()
		{
			{Operation.Delete, Tr("oper_delete")},
			{Operation.BlockEditing, Tr("oper_blockediting")},
			{Operation.Duplicate, Tr("oper_duplicate")},
			{Operation.Mute, Tr("oper_mute")},
			{Operation.Reset, Tr("oper_reset")},
			{Operation.Add, Tr("oper_add")},
			{Operation.SetCommand, Tr("oper_setcommand")},
		};

		popupMenu.Clear();

		popupMenu.AddIconItem(OperationToIcon[Operation.Duplicate], OperationToLocaleKey[Operation.Duplicate], (int)Operation.Duplicate);
		popupMenu.AddIconCheckItem(OperationToIcon[Operation.BlockEditing], OperationToLocaleKey[Operation.BlockEditing], (int)Operation.BlockEditing);
		popupMenu.AddIconCheckItem(OperationToIcon[Operation.Mute], OperationToLocaleKey[Operation.Mute], (int)Operation.Mute);
		popupMenu.AddIconItem(OperationToIcon[Operation.Delete], OperationToLocaleKey[Operation.Delete], (int)Operation.Delete);

	}
}
