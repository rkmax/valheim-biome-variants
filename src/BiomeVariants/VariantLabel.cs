using System.Linq;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BiomeVariants;

/// <summary>
///     The variants of a sector in a smaller line right under the map's biome name: in the minimap for the
///     sector you stand in, in the large map for the explored sector under the cursor, as the biome name does.
///     Each line is a copy of that biome name, next to it, so it shows and hides with its map.
/// </summary>
internal static class VariantLabel
{
    // The variant line's font size, relative to the biome name's.
    private const float SizeRatio = 14f / 18f;

    // Extra space between the biome name and the variant line, in biome name lines.
    private const float GapLines = 0.25f;

    private static readonly AccessTools.FieldRef<Minimap, BiomeSector> MinimapBiome =
        AccessTools.FieldRefAccess<Minimap, BiomeSector>("m_biome");

    private delegate Vector3 ScreenToWorld(Minimap map, Vector3 screenPos);

    private delegate bool Explored(Minimap map, Vector3 worldPos);

    private static readonly ScreenToWorld ScreenToWorldPoint =
        AccessTools.MethodDelegate<ScreenToWorld>(AccessTools.Method(typeof(Minimap), "ScreenToWorldPoint"));

    private static readonly Explored IsExplored =
        AccessTools.MethodDelegate<Explored>(AccessTools.Method(typeof(Minimap), "IsExplored"));

    private static Line _small;
    private static Line _large;

    internal static void Layout()
    {
        _small?.Layout();
        _large?.Layout();
    }

    internal static void Refresh()
    {
        _small?.Refresh();
        _large?.Refresh();
    }

    /// <summary>"Variant: Rock · Ruin": the variant names without the biome the line sits under.</summary>
    private static string Text(BiomeSector sector)
    {
        if (sector == null || sector.AltBiomes.Count == 0) return "";
        var biomeName = Localization.instance.Localize(BiomeSector.GetBiomeName(sector.Biome));
        var label = Variants.Label(sector.AltBiomes.Select(a =>
            Variants.ShortName(Localization.instance.Localize(a.m_name), biomeName)));
        return label.Length == 0 ? "" : Plugin.Prefix.Value + label;
    }

    private sealed class Line
    {
        private readonly TMP_Text _source;
        private readonly TMP_Text _text;
        private BiomeSector _sector;
        private string _current = "";

        internal Line(TMP_Text source, string name)
        {
            _source = source;
            var go = Object.Instantiate(source.gameObject, source.transform.parent);
            go.name = name;
            // The biome name pulses on biome change through its Animator; the copy stays still.
            var animator = go.GetComponent<Animator>();
            if (animator != null) Object.DestroyImmediate(animator);
            _text = go.GetComponent<TMP_Text>();
            _text.richText = false;
            _text.raycastTarget = false;
            _text.alpha = 1f;
            // Long lines wrap downwards, keeping the biome name's alignment.
            _text.verticalAlignment = VerticalAlignmentOptions.Top;
            Layout();
        }

        internal void Show(BiomeSector sector)
        {
            if (sector == _sector) return;
            _sector = sector;
            Refresh();
        }

        internal void Refresh()
        {
            _current = Text(_sector);
            Layout();
        }

        internal void Layout()
        {
            var fontSize = _source.fontSize * SizeRatio + Plugin.FontSizeOffset.Value;
            _text.fontSize = fontSize;
            // One line of the biome name below it, whatever text it holds now.
            var below = _source.GetPreferredValues("Mg").y * (1f + GapLines);
            var rt = _text.rectTransform;
            var src = _source.rectTransform;
            rt.anchorMin = src.anchorMin;
            rt.anchorMax = src.anchorMax;
            rt.pivot = src.pivot;
            rt.sizeDelta = src.sizeDelta;
            rt.anchoredPosition = src.anchoredPosition + new Vector2(0f, Plugin.VerticalOffset.Value - below);
            _text.text = _current;
            _text.gameObject.SetActive(Plugin.ShowLabel.Value && _current.Length > 0);
        }
    }

    [HarmonyPatch(typeof(Minimap), "Start")]
    private static class MinimapStart
    {
        private static void Postfix(Minimap __instance)
        {
            _small = __instance.m_biomeNameSmall != null ? new Line(__instance.m_biomeNameSmall, "BiomeVariantSmall") : null;
            _large = __instance.m_biomeNameLarge != null ? new Line(__instance.m_biomeNameLarge, "BiomeVariantLarge") : null;
            if (_small == null || _large == null)
                Plugin.Log.LogWarning("Minimap has no biome name text; a variant line is not shown.");
        }
    }

    // Mirrors Minimap.UpdateBiome: the large map names the explored sector under the cursor (or the screen
    // centre), the minimap the player's sector.
    [HarmonyPatch(typeof(Minimap), "UpdateBiome")]
    private static class MinimapUpdateBiome
    {
        private static void Postfix(Minimap __instance)
        {
            if (__instance.m_mode == Minimap.MapMode.Large)
            {
                if (_large == null) return;
                var pointer = ZInput.IsMouseActive() || ZInput.IsTouchPressedDown()
                    ? ZInput.pointerPosition
                    : new Vector3(Screen.width / 2, Screen.height / 2);
                var worldPos = ScreenToWorldPoint(__instance, pointer);
                var shown = (!ZInput.IsTouchActive() || ZInput.IsTouchPressedDown()) && IsExplored(__instance, worldPos);
                _large.Show(shown ? WorldGenerator.instance.GetBiomeSector(worldPos) : null);
            }
            else
            {
                _small?.Show(MinimapBiome(__instance));
            }
        }
    }
}
