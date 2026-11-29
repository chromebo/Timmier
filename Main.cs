using Godot;
using Timmier.Globals;
using Timmier.Models.Enums;

public partial class Main : Node
{
    private float savePeriod = 30f;
    private float saveTime = 0f;

    public override void _Ready()
    {
        TranslationServer.SetLocale(Locale.ru_RU.ToString());
        SaveController.LoadSave();
        SaveController.LoadSettingsSave();
        GetWindow().MinSize = new Vector2I(415, 460);

        if (OS.GetName() == "Android")
        {
            GetWindow().Borderless = false;
            GetWindow().ContentScaleFactor = 2.5f;
            AndroidNotificationsPlugin.Setup();
        }

    }

    public override void _PhysicsProcess(double delta)
    {
        saveTime += (float)delta;
        if (saveTime >= savePeriod)
        {
            InitiateSave();
            saveTime = 0f;
        }
    }


    public override void _Notification(int what)
    {
        if (
            what == NotificationWMCloseRequest
        )
            InitiateSave();

    }


    public void InitiateSave()
    {
        SaveController.Data.TimerDatas.Clear();
        foreach (ISaveable node in GetTree().GetNodesInGroup(GDGroups.Saveable.ToString()))
        {
            node.Save();
        }
        SaveController.WriteSave();

    }
}
