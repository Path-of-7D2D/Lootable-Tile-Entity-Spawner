# Lootable Tile Entity Spawner

Lootable Tile Entity Spawner adds an in-game command and GUI for spawning
lootable tile entities in front of the player.

It is intended for loot-container testing in **7 Days to Die V3.0 "Dead Hot
Summer"**.

## Features

- Adds the `ltes` / `lootabletileentityspawner` console command.
- Opens a searchable modal picker of blocks backed by `TEFeatureStorage`.
- Spawns the selected lootable tile entity just in front of the local player.
- Supports double-click-to-spawn and a Spawn button.
- Includes `ltes spawn <blockName>` for direct command usage.

## Installation

1. Build the project or download a release zip.
2. Copy the `1A-LootableTileEntitySpawner` folder into your game `Mods` folder:

```text
7 Days To Die/Mods/1A-LootableTileEntitySpawner/
```

The folder is installed correctly when this file exists:

```text
7 Days To Die/Mods/1A-LootableTileEntitySpawner/ModInfo.xml
```

## Usage

Open the game console and run:

```text
ltes
```

Select a lootable tile entity from the picker, then click **Spawn** or
double-click the row. The mod places the block in front of you as an untouched
world loot container, so the game generates its loot the first time you open it.

Direct command examples:

```text
ltes list
ltes list chest
ltes spawn lootChestHero
```

## Building

The project defaults to the standard Steam install path:

```text
C:\Program Files (x86)\Steam\steamapps\common\7 Days To Die
```

Override it if needed:

```powershell
dotnet build .\src\LootableTileEntitySpawner\LootableTileEntitySpawner.csproj -p:Game7D2D="D:\SteamLibrary\steamapps\common\7 Days To Die"
```

By default, a successful build copies the DLL and config into
`1A-LootableTileEntitySpawner` and refreshes the live game install if a `Mods`
folder exists. Disable live install with:

```powershell
dotnet build .\src\LootableTileEntitySpawner\LootableTileEntitySpawner.csproj -p:InstallToGame=false
```

## Releases

Releases are created by the manual GitHub Actions workflow in
`.github/workflows/release.yml`. Source, build, release, and validation details
live in [CONTRIBUTOR.md](CONTRIBUTOR.md).

## Multiplayer

This is an admin/testing tool. Install it on the server and client for
multiplayer testing. The picker runs client-side and sends the selected spawn
command to the server.

## EasyAntiCheat

This mod includes a custom DLL, so launch with EasyAntiCheat disabled.

## License

This project is licensed under the [MIT License](LICENSE).
