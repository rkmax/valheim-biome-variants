using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace BiomeVariants;

/// <summary>
///     Player.UpdateBiome checks the sector once per second and calls AddKnownBiome only when the local
///     player entered another sector, so this runs once per sector change.
/// </summary>
[HarmonyPatch(typeof(Player), "AddKnownBiome")]
internal static class SectorWatch
{
    private const string SeenKeyPrefix = Plugin.Guid + ".seen.";

    private static void Postfix(Player __instance, BiomeSector biome)
    {
        if (__instance != Player.m_localPlayer || biome == null) return;

        var names = biome.AltBiomes.Select(a => a.m_name).ToList();
        var biomeName = Localization.instance.Localize(BiomeSector.GetBiomeName(biome.Biome));
        string Display(string name) => Variants.DisplayName(Localization.instance.Localize(name), biomeName);
        VariantLabel.Set(Variants.Label(names.Select(Display)));

        if (names.Count == 0 || !Plugin.AnnounceFirstVisit.Value || MessageHud.instance == null) return;
        var world = ZNet.World?.m_name;
        if (string.IsNullOrEmpty(world)) return;

        var key = SeenKeyPrefix + world;
        __instance.m_customData.TryGetValue(key, out var stored);
        var seen = Variants.ParseSeen(stored);
        var before = seen.Count;
        var sectorId = Mathf.RoundToInt(biome.Center.x) + "," + Mathf.RoundToInt(biome.Center.y);
        var fresh = Variants.MarkSeen(seen, names, sectorId, Plugin.AnnouncePerSector.Value);
        if (seen.Count != before) __instance.m_customData[key] = Variants.SerializeSeen(seen);
        foreach (var name in fresh)
            MessageHud.instance.ShowBiomeFoundMsg(Display(name), playStinger: true);
    }
}
