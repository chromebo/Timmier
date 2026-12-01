using Godot;
using System;
using System.Linq;
using Timmier.Models;

public partial class TimerCon : ScrollContainer
{

	[ExportCategory("External Links")]
	[Export]
	private TextEditorLink textEditorLink;

	[Export]
	private TimerEditorLink timeEditorLink;

	[ExportCategory("Internal Links")]
	[Export]
	private Button addNewButton;

	[Export]
	private PackedScene timerCardScene;

	[Export]
	private Container timerCardCon;
	[Export]
	private ProgressBar autoSortPgBar;

	private double autoSortPeriod = 30;

	private double autoSortTime = 0;
	private double pgBarUpdatePeriod = 0.99;
	private double pgBarUpdateTime = 0.0;

	public override void _Ready()
	{
		SaveController.SaveLoaded += OnSaveLoaded;
		addNewButton.Pressed += OnAddNewPressed;
		this.SetPhysicsProcess(false);
	}


    public override void _PhysicsProcess(double delta)
	{
    	autoSortTime += delta;
    	pgBarUpdateTime += delta;
    	
    	if (pgBarUpdateTime >= pgBarUpdatePeriod)
		{
			pgBarUpdateTime = 0;
			autoSortPgBar.Value = autoSortTime;
		}
    	
    	if (autoSortTime >= autoSortPeriod)
		{
			autoSortTime = 0;
			SortByTime();
		}
	}


	public void SortByTime()
	{
		var arr = timerCardCon.GetChildren().OfType<TimerCard>().OrderBy(by => by.secondsLeft).ToArray();
		for (int i = 0; i < arr.Length; i++)
		{
			timerCardCon.MoveChild(arr[i], i);
		}
	}



	public void MakeCopy(TimerCard card)
	{
		var copy = card.data with { Name = card.data.Name + " " + Tr("timer_card_copy") };
		AddCard(copy);
	}


	private void OnAddNewPressed()
	{
		var card = AddCard();
		card.EmitEdit(timeEditorLink);
	}


	private void OnSaveLoaded()
	{
		for (int i = 0; i < SaveController.Data.TimerDatas.Count; i++)
		{
			var data = SaveController.Data.TimerDatas[i];
			AddCard(data);
		}
	}
	
	private TimerCard AddCard(TimerData data = null)
	{
		var node = timerCardScene.Instantiate<TimerCard>();
		timerCardCon.AddChild(node);
		node.SetIndex(timerCardCon.GetChildCount());
		node.Deleting += OnCardDeleting;
		TimerData newData;
		if (data != null)
		{
			newData = data;
		}
		else
		{
			// DEBUG
			newData = new TimerData()
			{
				Name = $"{Tr("timer_card_base_timer_name")} №{timerCardCon.GetChildCount()}",
				Description = "",
				AnchorTime = DateTime.UtcNow.AddMinutes(5),
				StartTime = DateTime.UtcNow,
			};
		}
		node.Setup(newData, this);


		if (timerCardCon.GetChildCount() >= 2)
		{
			this.SetPhysicsProcess(true);
		}

		return node;
	}


	private void OnCardDeleting(TimerCard card)
	{
		card.Deleting -= OnCardDeleting;

		int indx = 1;
		foreach (var child in timerCardCon.GetChildren().OfType<TimerCard>())
		{
			if (child == card)
			{
				continue;
			}
			child.SetIndex(indx);
			indx++;
		}

		if (timerCardCon.GetChildCount() <= 2)
		{
			this.SetPhysicsProcess(false);
			pgBarUpdateTime = 0;
			autoSortTime = 0;
			autoSortPgBar.Value = 0;
		}
		
	}
}
