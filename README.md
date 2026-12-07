# BiomeVariants

Valheim mod that tells you when you are in a biome variant. Valheim puts variants such as Wolf Mountain or Ruin Black Forest on some biome sectors, but names those sectors like their base biome, so the game never says you are in one.

Only your game needs it, nothing to install on the server. It works in single player and on a dedicated server, because the client builds the same sector map from the world seed.

## What it does

- **Variant line under the biome name.** In the minimap, right under the biome name, a smaller line names the variants of the sector you stand in, without repeating the biome: `(Wolf)` under `Mountain`, `(Rock, Ruin)` under `Black Forest`. The large map does the same for the explored sector under the cursor, like its biome name. Sectors without a variant show nothing.
- **First visit banner.** The first time your character enters a variant in a world, the game's biome found banner shows the variant's full name, with its sound; the variants that fit several biomes have one-word names in the game (Bones, Lantern), so the banner adds the sector's biome: `Bones Swamp`. Entering another sector of the same variant does not show it again, unless `AnnouncePerSector` is on.

What your character has seen is saved with the character, per world, in the character's custom data (key `rkmax.BiomeVariants.seen.<world name>`), so it survives logging out.

## Configuration

File: `BepInEx/config/rkmax.BiomeVariants.cfg`. Default value in parentheses.

- `ShowLabel` (true): show the variant line in the minimap and the large map.
- `FontSizeOffset` (0): points added to the variant line's font size (14/18 of the biome name's).
- `VerticalOffset` (0): moves the variant line up (positive) or down (negative), in UI pixels.
- `AnnounceFirstVisit` (true): show the banner on the first visit to a variant.
- `AnnouncePerSector` (false): show the banner for every sector of a variant on its first visit, not only the first sector.

## Development

Build and copy the DLL to your game (close the game first):

```sh
dotnet build src/BiomeVariants -c Release -p:Deploy=true
```

It copies `BiomeVariants.dll` to `BepInEx/plugins` of the default Steam install, pass `-p:ValheimDir=...` for other path.

Unit tests for the label text and the seen list: `dotnet test tests/BiomeVariants.Tests`.

## Credits

Original mod. Written from scratch against Valheim's own code; not based on or inspired by another mod.

## License

[MIT](LICENSE)
