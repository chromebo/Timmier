using System.Collections.Generic;
using Timmier.Models.Enums;

namespace Timmier.Models;

public class SettingsData
{
    public List<TerminalCommand> SavedCommandPresets { get; set; } = [];
    public bool IsDebugLogEnabled { get; set; } = false;
    public bool IsKeepInTray { get; set; } = false;
    public Locale Language { get; set; } = Locale.en_US;
}
