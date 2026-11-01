using System;
using System.Collections.Generic;
using System.Linq;

namespace BiomeVariants;

/// <summary>Label text and the seen set kept with the character. No game types, so it is unit tested.</summary>
internal static class Variants
{
    private const char ListSeparator = '|';

    /// <summary>The variant names of one sector in parentheses, under its biome name: "(Rock, Ruin)".</summary>
    internal static string Label(IEnumerable<string> names)
    {
        var list = string.Join(", ", names.Where(n => !string.IsNullOrEmpty(n)).Distinct());
        return list.Length == 0 ? "" : "(" + list + ")";
    }

    /// <summary>
    ///     A variant name without the biome it ends with ("Wolf Mountain" under "Mountain" is "Wolf"), for the
    ///     line that sits under that biome's name.
    /// </summary>
    internal static string ShortName(string name, string biomeName) =>
        !string.IsNullOrEmpty(biomeName) && name.EndsWith(" " + biomeName)
            ? name.Substring(0, name.Length - biomeName.Length - 1)
            : name;


    /// <summary>
    ///     The name shown for a variant. The variants that fit several biomes have one-word names ("Bones",
    ///     "Lantern"), so they get the sector's biome after them like the others carry it: "Bones Swamp".
    /// </summary>
    internal static string DisplayName(string name, string biomeName) =>
        string.IsNullOrEmpty(biomeName) || name.Contains(" ") ? name : name + " " + biomeName;

    internal static HashSet<string> ParseSeen(string value) =>
        new(string.IsNullOrEmpty(value)
            ? Array.Empty<string>()
            : value.Split(new[] { ListSeparator }, StringSplitOptions.RemoveEmptyEntries));

    internal static string SerializeSeen(IEnumerable<string> seen) =>
        string.Join(ListSeparator.ToString(), seen.OrderBy(s => s, StringComparer.Ordinal));

    /// <summary>
    ///     Records the variants of the sector <paramref name="sectorId" /> as seen and returns the ones to announce:
    ///     names never seen before, or with <paramref name="perSector" /> names never seen in this sector.
    ///     Both the name and the name in this sector are recorded, so switching the mode later does not repeat
    ///     what was already shown.
    /// </summary>
    internal static List<string> MarkSeen(HashSet<string> seen, IEnumerable<string> names, string sectorId,
        bool perSector)
    {
        var fresh = new List<string>();
        foreach (var name in names.Where(n => !string.IsNullOrEmpty(n)).Distinct())
        {
            var newName = seen.Add(name);
            var newInSector = seen.Add(name + "@" + sectorId);
            if (perSector ? newInSector : newName) fresh.Add(name);
        }
        return fresh;
    }
}
