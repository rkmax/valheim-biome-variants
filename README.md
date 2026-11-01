# BiomeVariants

Valheim mod that tells you when you are in a biome variant. Valheim puts variants such as Wolf Mountain or Ruin Black Forest on some biome sectors, but names those sectors like their base biome, so the game never says you are in one.

Only your game needs it, nothing to install on the server. It works in single player and on a dedicated server, because the client builds the same sector map from the world seed.

## What it does

- **Variant lines under the biome name.** In the minimap, right under the biome name, smaller lines name the variants of the sector you stand in, one per line: `Wolf Mountain` under `Mountain`, `Rock Black Forest` and `Ruin Black Forest` under `Black Forest`. The variants that fit several biomes have one-word names in the game (Bones, Lantern), so they get the sector's biome after them: `Bones Swamp`. The large map does the same for the explored sector under the cursor, like its biome name. Sectors without a variant show nothing.
- **First visit banner.** The first time your character enters a variant in a world, the game's biome found banner shows the variant name, with its sound. Entering another sector of the same variant does not show it again, unless `AnnouncePerSector` is on.

What your character has seen is saved with the character, per world, in the character's custom data (key `rkmax.BiomeVariants.seen.<world name>`), so it survives logging out.

## Configuration

File: `BepInEx/config/rkmax.BiomeVariants.cfg`. Default value in parentheses.

- `ShowLabel` (true): show the variant lines in the minimap and the large map.
- `FontSizeOffset` (0): points added to the variant lines' font size (14/18 of the biome name's).
- `VerticalOffset` (0): moves the variant lines up (positive) or down (negative), in UI pixels.
- `AnnounceFirstVisit` (true): show the banner on the first visit to a variant.
- `AnnouncePerSector` (false): show the banner for every sector of a variant on its first visit, not only the first sector.

## Development

Build and copy the DLL to your game (close the game first):

```sh
dotnet build src/BiomeVariants -c Release -p:Deploy=true
```

It copies `BiomeVariants.dll` to `BepInEx/plugins` of the default Steam install, pass `-p:ValheimDir=...` for other path.

Unit tests for the label text and the seen list: `dotnet test tests/BiomeVariants.Tests`.

## License

[MIT](LICENSE)
