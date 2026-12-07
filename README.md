# BiomeVariants

Valheim has biome variants like Wolf Mountain or Ruin Black Forest, but the game never tells you when you are in one. This mod does.

Only you need it, nothing on the server. It works in single player and on dedicated servers.

## What it does

- **Variant line under the biome name.** In the minimap, right under the biome name, a smaller line names the variants of the sector you stand in, without repeating the biome: `(Wolf)` under `Mountain`, `(Rock, Ruin)` under `Black Forest`. The large map does the same for the explored sector under the cursor, like its biome name. Sectors without a variant show nothing.
- **First visit banner.** The first time your character enters a variant in a world, you get the same banner and sound as when you find a new biome, with the variant's name (`Wolf Mountain`, `Bones Swamp`). Other sectors of the same variant don't show it again, unless `AnnouncePerSector` is on.

Your character remembers which variants it has seen in each world.

## Configuration

File: `BepInEx/config/rkmax.BiomeVariants.cfg`. Default value in parentheses.

- `ShowLabel` (true): show the variant line in the minimap and the large map.
- `FontSizeOffset` (0): points added to the variant line's font size (14/18 of the biome name's).
- `VerticalOffset` (0): moves the variant line up (positive) or down (negative), in UI pixels.
- `AnnounceFirstVisit` (true): show the banner on the first visit to a variant.
- `AnnouncePerSector` (false): show the banner for every sector of a variant on its first visit, not only the first sector.

## Install

Needs [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/).

Download `BiomeVariants-<version>.zip` from [Releases](../../releases), then:

- **r2modman / Thunderstore Mod Manager:** Settings > Import local mod, pick the zip.
- **Manual:** copy `plugins/BiomeVariants.dll` from the zip into `BepInEx/plugins` of your Valheim folder.

## Build

```sh
dotnet build src/BiomeVariants -c Release -p:Deploy=true   # close the game first
dotnet test tests/BiomeVariants.Tests
```

Valheim installed somewhere else: add `-p:ValheimDir=<path to Valheim>`. `scripts/package.sh` needs bash (Linux, macOS or WSL).

## More mods

Part of [NO fun mods](https://rkmax.github.io/valheim-no-fun-mods/), the index of my Valheim mods: each one removes something the game makes you suffer.

## Credits

Original mod: made from scratch, not based on or inspired by any other mod.

## License

[MIT](LICENSE)
