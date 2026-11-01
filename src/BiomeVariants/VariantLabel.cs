using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BiomeVariants;

/// <summary>
///     A copy of the minimap's biome name, under the minimap. It is a child of the small map root, so it hides
///     with the minimap and in the large map like the biome name does.
/// </summary>
internal static class VariantLabel
{
    // Gap between the bottom of the minimap frame and the top of the label, in UI pixels.
    private const float Gap = 4f;

    private static TMP_Text _text;
    private static float _baseFontSize;
    private static float _rightInset;
    private static string _current = "";

    internal static void Create(Minimap map)
    {
        _current = "";
        var source = map.m_biomeNameSmall;
        if (source == null || map.m_smallRoot == null)
        {
            Plugin.Log.LogWarning("Minimap has no small biome name; the variant label is not shown.");
            return;
        }

        var go = Object.Instantiate(source.gameObject, map.m_smallRoot.transform);
        go.name = "BiomeVariantLabel";
        // The biome name pulses on biome change through its Animator; the copy stays still.
        var animator = go.GetComponent<Animator>();
        if (animator != null) Object.DestroyImmediate(animator);

        _text = go.GetComponent<TMP_Text>();
        _text.richText = false;
        _text.raycastTarget = false;
        _text.alpha = 1f;
        // Long names wrap downwards, inside the minimap's width.
        _text.verticalAlignment = VerticalAlignmentOptions.Top;
        _baseFontSize = source.fontSize;
        _rightInset = source.rectTransform.anchoredPosition.x;

        var rt = _text.rectTransform;
        rt.localScale = Vector3.one;
        rt.anchorMin = new Vector2(1f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(1f, 1f);
        Layout();
    }

    internal static void Set(string text)
    {
        _current = text ?? "";
        Layout();
    }

    internal static void Layout()
    {
        if (_text == null) return;
        _text.fontSize = _baseFontSize + Plugin.FontSizeOffset.Value;
        _text.rectTransform.anchoredPosition = new Vector2(_rightInset, Plugin.VerticalOffset.Value - Gap);
        _text.text = _current;
        _text.gameObject.SetActive(Plugin.ShowLabel.Value && _current.Length > 0);
    }

    [HarmonyPatch(typeof(Minimap), "Start")]
    private static class MinimapStart
    {
        private static void Postfix(Minimap __instance) => Create(__instance);
    }
}
