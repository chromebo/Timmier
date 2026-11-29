using Godot;
using System;

public partial class SettingsLink : Resource
{
	public event Action Requested;
	
	public void Request()
	{
		Requested?.Invoke();
	}
}
