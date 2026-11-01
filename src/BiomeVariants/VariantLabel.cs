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

    // RouteLines keeps its "… m left" text under the minimap too, empty while no route is near; the label
    // moves below it while it shows. Found by name, so neither mod depends on the other.
    private const string RouteProgressName = "RouteProgress";

    private static TMP_Text _text;
    private static Transform _smallRoot;
    private static RectTransform _routeRoot;
    private static TMP_Text _routeText;
    private static float _nextRouteLookup;
    private static float _routeBottom;
    private static float _baseFontSize;
    private static float _rightInset;
    private static string _current = "";

    internal static void Create(Minimap map)
    {
        _current = "";
        _routeRoot = null;
        _routeText = null;
        _routeBottom = 0f;
        _smallRoot = map.m_smallRoot != null ? map.m_smallRoot.transform : null;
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
        var top = Mathf.Min(0f, _routeBottom) - Gap;
        _text.rectTransform.anchoredPosition = new Vector2(_rightInset, Plugin.VerticalOffset.Value + top);
        _text.text = _current;
        _text.gameObject.SetActive(Plugin.ShowLabel.Value && _current.Length > 0);
    }

    // Bottom of the RouteLines text relative to the minimap's bottom edge, 0 while it shows nothing.
    private static void FollowRouteText()
    {
        if (_text == null || _smallRoot == null) return;
        if (_routeText == null && Time.time >= _nextRouteLookup)
        {
            _nextRouteLookup = Time.time + 2f;
            _routeRoot = _smallRoot.Find(RouteProgressName) as RectTransform;
            if (_routeRoot != null) _routeText = _routeRoot.GetComponentInChildren<TMP_Text>(true);
        }

        var bottom = 0f;
        if (_routeText != null && _routeText.isActiveAndEnabled && !string.IsNullOrEmpty(_routeText.text))
            bottom = _routeRoot.anchoredPosition.y - _routeText.preferredHeight * _routeRoot.pivot.y;
        if (Mathf.Approximately(bottom, _routeBottom)) return;
        _routeBottom = bottom;
        Layout();
    }

    [HarmonyPatch(typeof(Minimap), "Start")]
    private static class MinimapStart
    {
        private static void Postfix(Minimap __instance) => Create(__instance);
    }

    [HarmonyPatch(typeof(Minimap), "Update")]
    private static class MinimapUpdate
    {
        private static void Postfix() => FollowRouteText();
    }
}
