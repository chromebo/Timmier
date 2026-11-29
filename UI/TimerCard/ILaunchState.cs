using System;
using Timmier.Models;

public interface ILaunchState
{
    public TimerData Data {get; set;}

    public (DateTime target, DateTime start) GetTimes();

    public void Update();

    public void Setup();
    
    public void OnDonePressed();

    public void OnTimerOverdue();
}