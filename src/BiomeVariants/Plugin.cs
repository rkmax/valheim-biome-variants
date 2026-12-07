using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace BiomeVariants;

[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public const string Guid = "rkmax.BiomeVariants";
    public const string Name = "BiomeVariants";
    public const string Version = "1.0.0";

    internal static ManualLogSource Log;

    internal static ConfigEntry<bool> ShowLabel;
    internal static ConfigEntry<int> FontSizeOffset;
    internal static ConfigEntry<float> VerticalOffset;
    internal static ConfigEntry<bool> AnnounceFirstVisit;
    internal static ConfigEntry<bool> AnnouncePerSector;

    private void Awake()
    {
        Log = Logger;
        ShowLabel = Config.Bind("Label", "ShowLabel", true,
            "Show the biome variant under the biome name, in the minimap and in the large map.");
        FontSizeOffset = Config.Bind("Label", "FontSizeOffset", 0,
            new ConfigDescription("Added to the variant line's font size (14/18 of the biome name's), in points.",
                new AcceptableValueRange<int>(-8, 8)));
        VerticalOffset = Config.Bind("Label", "VerticalOffset", 0f,
            new ConfigDescription("Moves the variant line up (positive) or down (negative), in UI pixels.",
                new AcceptableValueRange<float>(-200f, 50f)));
        AnnounceFirstVisit = Config.Bind("Notice", "AnnounceFirstVisit", true,
            "Show the biome found banner the first time this character enters a biome variant in this world.");
        AnnouncePerSector = Config.Bind("Notice", "AnnouncePerSector", false,
            "Announce every sector of a variant the first time you enter it, not only the first sector of each variant.");

        ShowLabel.SettingChanged += (_, _) => VariantLabel.Layout();
        FontSizeOffset.SettingChanged += (_, _) => VariantLabel.Layout();
        VerticalOffset.SettingChanged += (_, _) => VariantLabel.Layout();

        new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
    }
}
