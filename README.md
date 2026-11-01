# BiomeVariants

Valheim mod that tells you when you are in a biome variant. Valheim puts variants such as Wolf Mountain or Ruin Black Forest on some biome sectors, but names those sectors like their base biome, so the game never says you are in one.

Only your game needs it, nothing to install on the server. It works in single player and on a dedicated server, because the client builds the same sector map from the world seed.

## What it does

- **Label under the minimap.** While you stand in a sector with a variant, its name shows just under the minimap, in the font of the minimap's biome name. A sector with several variants shows them joined: `Rock Black Forest + Ruin Black Forest`. The label is hidden in sectors without a variant, when the minimap is hidden, and while the large map is open. It changes when you enter another sector, which the game checks once per second. The variants that fit several biomes have one-word names in the game (Bones, Lantern, Menhir, Mushroom), so the label and banner add the sector's biome: `Bones Swamp`. With RouteLines installed, the label moves below its "m left" text while a route shows it.
- **First visit banner.** The first time your character enters a variant in a world, the game's biome found banner shows the variant name, with its sound. Entering another sector of the same variant does not show it again, unless `AnnouncePerSector` is on.

What your character has seen is saved with the character, per world, in the character's custom data (key `rkmax.BiomeVariants.seen.<world name>`), so it survives logging out.

## Configuration

File: `BepInEx/config/rkmax.BiomeVariants.cfg`. Default value in parentheses.

- `ShowLabel` (true): show the label under the minimap.
- `FontSizeOffset` (0): points added to the font size of the minimap's biome name.
- `VerticalOffset` (0): moves the label up (positive) or down (negative), in UI pixels.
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
