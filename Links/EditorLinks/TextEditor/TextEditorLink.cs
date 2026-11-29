using Godot;
using System;
using Timmier.Links;
using Timmier.Models;

public partial class TextEditorLink : Resource, IEditorLink
{
	public event Action<TimerCard, TimerCard.EditableLabelType, RichTextLabel> Requested;
	public event Action<TimerData> Completed;

	public event Action Cancelled;

	public void Request(TimerCard card, TimerCard.EditableLabelType labelType, RichTextLabel selectedLabel)
	{
		Requested?.Invoke(card, labelType, selectedLabel);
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
