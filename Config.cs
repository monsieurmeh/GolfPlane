using RedLoader;
using SUI;

namespace GolfPlane;

public static class Config
{
    public static ConfigCategory Category { get; private set; }

    private static SettingsRegistry.SettingsEntry _settingsEntry;

    public static void Init()
    {
        Category = ConfigSystem.CreateFileCategory("GolfPlane", "GolfPlane", "GolfPlane.cfg");
    }

    public static void OnSettingsUiClosed()
    {
    }
}