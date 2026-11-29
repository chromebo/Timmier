using Godot;
using System;
using Timmier.Models;

public partial class ActionBasedState : ILaunchState
{

	public TimerCard card;

	public TimerData Data {get; set;}

	private DateTime targetTime = DateTime.UtcNow;

	public ActionBasedState(TimerCard card)
	{
		this.card = card;
	}

	
	public (DateTime target, DateTime start) GetTimes()
	{
		// Обработка первого срабатывания, т.к. без нее целевое время было (якорь + одно время повтора) 
		if (Data.RepeatedTimes == 0)
		{
			targetTime = Data.AnchorTime;
			return (Data.AnchorTime, Data.StartTime);
		}

		targetTime = Data.CalculateRepeatedTime(Data.AnchorTime, Data.TypeOfTime.Value, Data.TimeTypeValue, 1);
		return (targetTime, Data.AnchorTime);
	}

	public void Update()
	{
		if (
			(targetTime <= DateTime.UtcNow) && !card.data.IsTriggered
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
		card.SetupOverdue();
		_ = card.Exec();
		SaveController.InitiateSave(card);
	}

	public void OnDonePressed()
	{
		Data.RepeatedTimes = 1;
		card.data.IsTriggered = false;
		card.SetupActive();
		Data.AnchorTime = DateTime.UtcNow;
		targetTime = Data.CalculateRepeatedTime(Data.AnchorTime, Data.TypeOfTime.Value, Data.TimeTypeValue, 1);
		card.SetupTimes(targetTime, Data.AnchorTime);
		SaveController.InitiateSave(card);
	}
}
