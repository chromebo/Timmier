using Godot;
using System;
using Timmier.Links;
using Timmier.Models;

public partial class TimerEditorLink : Resource, IEditorLink
{
	public event Action<TimerCard> Requested;
	public event Action<TimerData> Completed;

	public event Action Cancelled;

	public void Request(TimerCard card)
	{
		Requested?.Invoke(card);
	}

	public void CompleteRequest(TimerData data)
	{
		Completed?.Invoke(data);
	}
	
	public void Cancel()
	{
		Cancelled?.Invoke();
	}
}
