using RedLoader;


namespace SnapSelectorMod;

public static class Config
{
    public static ConfigCategory Category
    {
        get; private set;
    }

    public static KeybindConfigEntry CycleSnapKey { get; private set; }
    
    public static void Init()
    {
        Category = ConfigSystem.CreateFileCategory("SnapPointSelectorMod", "Snap-Point Selector Mod", "SnapPointSelectorMod.cfg");

        CycleSnapKey = Category.CreateKeybindEntry(
            "cycle_snap_key",
            "left alt", 
            "Start Snap Cycle Key", 
            "The key that need to be pressed for cycling through snap positions with mouse wheel.");
    }
}