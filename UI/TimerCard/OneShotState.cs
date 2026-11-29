using System;
using Timmier.Models;

public partial class OneShotState : ILaunchState
{

	public TimerCard card;

	public TimerData Data {get; set;}

	private DateTime targetTime = DateTime.UtcNow;


	public OneShotState(TimerCard card)
	{
		this.card = card;
	}

	
	public (DateTime target, DateTime start) GetTimes()
	{
		targetTime = Data.AnchorTime;
		return (Data.AnchorTime, Data.StartTime);
	}

	public void Update()
	{
		if (
			(Data.AnchorTime <= DateTime.UtcNow) && !card.data.IsTriggered
		)
		{
			OnTimerOverdue();

			if (card.data.IsMuted)
			{
				return;
			}
			NotificationController.Notify(OnDonePressed, card.Delete, Data.Name, Data.Description);
		}
	}

	public void Setup()
	{
		if (targetTime > DateTime.UtcNow)
		{
			card.SetupActive();
		}
		else
		{
			card.SetupOverdue();
		}
	}


	public void OnTimerOverdue()
	{
		card.data.IsTriggered = true;
		SaveController.InitiateSave(card);
		_ = card.Exec();
		card.SetupOverdue();
	}

	public void OnDonePressed()
	{
		card.Delete();
		SaveController.InitiateSave(card);
	}
}
