using Godot;
using System;

public partial class VisibilityControllerLink : Resource
{
	public event Action<bool> Requested;
	public event Action<bool> KeepInTrayModeSetted;
	public event Action ClosePressed;
	public event Action MinimizePressed;

	public void SetVisible(bool isEnabled)
	{
		Requested?.Invoke(isEnabled);
	}

	public void Hide()
	{
		Requested?.Invoke(false);
	}


	public void Show()
	{
		Requested?.Invoke(true);
	}

	public void SetKeepInTrayMode(bool isEnabled)
	{
		KeepInTrayModeSetted?.Invoke(isEnabled);
	}

	public void Close()
	{
		ClosePressed?.Invoke();
	}
	
	public void Minimize()
	{
		MinimizePressed?.Invoke();
	}
}
