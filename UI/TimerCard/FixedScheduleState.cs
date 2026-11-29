using Godot;
using System;
using Timmier.Models;

public partial class FixedScheduleState : ILaunchState
{

	public TimerCard card;

	public TimerData Data {get; set;}

	private DateTime targetTime;

	private int overdueTimes = 0;

	public FixedScheduleState(TimerCard card)
	{
		this.card = card;
	}

	
	public (DateTime target, DateTime start) GetTimes()
	{
		// Обработка первого срабатывания. 
		// Иначе оно бы выдавало в pgBar промежуток чисел соответсвующий периоду повторения.
		if (Data.AnchorTime > DateTime.UtcNow)
		{
			this.targetTime = Data.AnchorTime;
			return (Data.AnchorTime, Data.StartTime);
		}


		DateTime targetTime = Data.GetTargetTime();
		DateTime startTime = Data.CalculateRepeatedTime(Data.AnchorTime, Data.TypeOfTime.Value, Data.TimeTypeValue, Data.RepeatedTimes - 1);
		while (targetTime < DateTime.UtcNow)
		{
			startTime = targetTime;
			Data.IncreaseRepeats();
			targetTime = Data.GetTargetTime();
		}

		this.targetTime = targetTime;
		overdueTimes = Data.RepeatedTimes - Data.LastCheckedRepeatedTimes;
		return (targetTime, startTime);
	}

	public void Update()
	{
		if (
			(targetTime <= DateTime.UtcNow)
		)
		{
			overdueTimes++;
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
		if (
			targetTime > DateTime.UtcNow
			&& overdueTimes == 0
			)
		{
			card.SetupActive();
		}
		else
		{
			card.SetupOverdue(overdueTimes);
		}
	}


	public void OnTimerOverdue()
	{
		Data.IncreaseRepeats();
		(DateTime t,DateTime s) = GetTimes();
		_ = card.Exec();
		card.SetupTimes(t, s);
		card.SetupOverdue(overdueTimes);
	}

	public void OnDonePressed()
	{
		Data.LastCheckedRepeatedTimes = Data.RepeatedTimes;
		overdueTimes = 0;
		card.SetupActive();
		SaveController.InitiateSave(card);
	}
}
