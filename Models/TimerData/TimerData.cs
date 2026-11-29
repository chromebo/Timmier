using System;
using Godot;

namespace Timmier.Models;

public record TimerData
{
    // Если таймер одноразовый - не получается выводить время старта как в случае с Repeat.
    // Время старта применяется для установки минимального значения pgBar в таймере.
    public required DateTime StartTime { get; set; }
    public required DateTime AnchorTime { get; set; }
    public string Name { get; set; } = "" ;
    public string Description { get; set; } = "";
    public TerminalCommand TerminalCommand { get; set; } = new (){ Cwd = "", Command = ""};

    public enum LaunchState
    {
        OneShot = 0,
        FixedSchedule = 1,
        ActionBased = 2,
    }

    public LaunchState CurrentLaunchState { get; set; } = LaunchState.OneShot;

    public bool IsMuted { get; set; } = false;
    public bool IsReadonly { get; set; } = false;

    // repeat section
    public int RepeatedTimes { get; set; } = 0;
    public int LastCheckedRepeatedTimes { get; set; } = 0;
    public TimeType? TypeOfTime { get; set; } = null;
    public int TimeTypeValue { get; set; } = 0;

    // Уникальный идентификтор. Нужен на Андроид для того, чтобы можно было управлять уведомлениями от таймеров
    public string Tag { get; set; } = Guid.NewGuid().ToString();

    public bool IsTriggered { get; set; } = false;

    public DateTime GetTargetTime()
    {
        if (
            CurrentLaunchState == LaunchState.OneShot
            || RepeatedTimes == 0
            || TypeOfTime == null
            || TimeTypeValue == 0
            )
        {
            return AnchorTime;
        }

        var targetTime = CalculateRepeatedTime(AnchorTime, TypeOfTime.Value, TimeTypeValue, RepeatedTimes);
        return targetTime;
    }


    public void IncreaseRepeats()
    {
        RepeatedTimes++;
    }



    public DateTime CalculateRepeatedTime(DateTime anchor, TimeType timeType, int timeTypeValue, int repeatedTimes)
    {
        DateTime targetTime = anchor;
        switch (timeType)
        {
            case TimeType.Seconds:
                targetTime = anchor.AddSeconds(timeTypeValue * repeatedTimes);
                break;
            case TimeType.Minutes:
                targetTime = anchor.AddMinutes(timeTypeValue * repeatedTimes);
                break;
            case TimeType.Hours:
                targetTime = anchor.AddHours(timeTypeValue * repeatedTimes);
                break;
            case TimeType.Days:
                targetTime = anchor.AddDays(timeTypeValue * repeatedTimes);
                break;
            case TimeType.Weeks:
                targetTime = anchor.AddDays(7 * timeTypeValue * repeatedTimes);
                break;
            case TimeType.Months:
                targetTime = anchor.AddMonths(timeTypeValue * repeatedTimes);
                break;
            default:
                GD.PushError("Wrong TimeType value!: " + timeType);
                break;
        }
        return targetTime;

    }
}
