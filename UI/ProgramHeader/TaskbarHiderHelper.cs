using System;
using System.Runtime.InteropServices;
using Godot;

public class TaskbarHiderHelper
{

	[DllImport("user32.dll")]
	private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

	[DllImport("user32.dll")]
	private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	private const int GWL_EXSTYLE = -20;
	private const int WS_EX_TOOLWINDOW = 0x00000080;
	private const int WS_EX_APPWINDOW = 0x00040000;
	private const int SW_HIDE = 0;
	private const int SW_SHOWNA = 8;


	public void HideFromTaskbar()
	{
		long windowId = DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle, 0);
		IntPtr hWnd = new(windowId);

		ShowWindow(hWnd, SW_HIDE);

		int exStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
		exStyle |= WS_EX_TOOLWINDOW;
		exStyle &= ~WS_EX_APPWINDOW;

		SetWindowLong(hWnd, GWL_EXSTYLE, exStyle);
	}



	public void ShowOnTaskbar()
	{
		long windowId = DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle, 0);
		IntPtr hWnd = new(windowId);

		int exStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
		exStyle |= WS_EX_APPWINDOW;
		exStyle &= ~WS_EX_TOOLWINDOW;

		SetWindowLong(hWnd, GWL_EXSTYLE, exStyle);
		ShowWindow(hWnd, SW_SHOWNA);
	}


}
