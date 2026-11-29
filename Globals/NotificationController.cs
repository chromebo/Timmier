using Godot;
using System;
using System.ComponentModel.Design.Serialization;

public static class NotificationController
{
	public static event Action<Action, Action, string, string, float> Requested;

	const string notificationUID = "uid://crkty5jbmngxy";

	public static void Notify(Action OnDoneHandler, Action OnDeleteHandler, string title, string text, float visibleTime = 10.0f)
	{
		Requested?.Invoke(OnDoneHandler, OnDeleteHandler, title, text, visibleTime);
	}

}
