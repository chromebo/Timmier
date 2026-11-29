using System.Runtime.InteropServices;
using Godot;

namespace Timmier.UI.Notification;

public static class NotificationHelper
{
    public enum UserNotificationState
    {
        NotPresent = 1,           // Экран заблокирован или ПК уходит в сон
        Busy = 2,                 // Пользователь в полноэкранном режиме (игра, видео)
        RunningD3dFullScreen = 3, // Запущено приложение в эксклюзивном D3D-полноэкране
        PresentationMode = 4,     // Режим презентации
        AcceptsNotifications = 5, // Обычный режим, можно показывать уведомления
        QuietTime = 6,            // Включен режим "Не беспокоить"
        App = 7                   // Активно приложение из Windows Store (UWP)
    }


    [DllImport("shell32.dll")]
    private static extern int SHQueryUserNotificationState(out UserNotificationState state);

    public static bool IsSystemBusy()
    {
        if (OS.GetName() != "Windows")
        {
            return false;
        }
        try
        {
            SHQueryUserNotificationState(out UserNotificationState state);
            return state != UserNotificationState.AcceptsNotifications;
        }
        catch
        {
            return false;
        }
    }
}
