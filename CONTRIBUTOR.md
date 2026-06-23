# Contributor Guide

This repository contains both the deployable mod folder and the C# source used
to build `LootableTileEntitySpawner.dll`.

## Project layout

```text
1A-LootableTileEntitySpawner/               deployable mod folder
  ModInfo.xml                               mod manifest
  Config/XUi_InGame/templates.xml           row template patch
  Config/XUi_InGame/windows.xml             picker window patch
  Config/XUi_InGame/xui.xml                 picker window group patch
  LootableTileEntitySpawner.dll             built mod assembly

src/LootableTileEntitySpawner/              C# project
  Commands/ConsoleCmdLootableTileEntitySpawner.cs
  LootableTileEntityCatalog.cs              TEFeatureStorage-backed catalog
  LootableTileEntitySpawnService.cs         untouched loot container spawning
  XUiC_LootableTileEntityList.cs            searchable picker list
  XUiC_LootableTileEntitySpawnerWindow.cs   picker window controller
```

The `1A-` prefix controls load order. 7 Days to Die loads mod folders
alphabetically.

## Build requirements

- .NET SDK
- Local 7 Days to Die V3.0 install
- Game reference assemblies from `7DaysToDie_Data/Managed`

Build from the repository root:

```sh
dotnet build src/LootableTileEntitySpawner/LootableTileEntitySpawner.csproj -c Release
```

The build copies `LootableTileEntitySpawner.dll` into
`1A-LootableTileEntitySpawner/`.

If the game is installed at the default Steam path, the build also refreshes the
live game install at:

```text
7 Days To Die/Mods/1A-LootableTileEntitySpawner/
```

Disable live install refresh with:

```sh
dotnet build src/LootableTileEntitySpawner/LootableTileEntitySpawner.csproj -c Release -p:InstallToGame=false
```

If your game is not at the default Steam path, override it:

```sh
dotnet build src/LootableTileEntitySpawner/LootableTileEntitySpawner.csproj -c Release -p:Game7D2D="D:\SteamLibrary\steamapps\common\7 Days To Die"
```

You can also set `GAME_7D2D` in the environment.

## Release process

Releases are created by the manual GitHub Actions workflow in
`.github/workflows/release.yml`.

The workflow:

- Accepts a manual `version_tag`, such as `0.1.0`.
- Zips `1A-LootableTileEntitySpawner`.
- Creates or updates the GitHub Release for that tag.
- Generates release notes through `Path-of-7D2D/Changelog-Generator`.
- Includes commits since the latest previous release.
- Groups changelog entries by conventional commit type.

Use conventional commit subjects for useful release notes:

```text
feat: add lootable tile entity picker
fix: spawn loot containers as untouched world containers
docs: clarify release workflow
```

## Validation checklist

Before publishing a release:

- Build in `Release` configuration.
- Confirm `1A-LootableTileEntitySpawner/LootableTileEntitySpawner.dll` is current.
- Start the game with EasyAntiCheat off.
- Run `ltes` from the console.
- Spawn a lootable tile entity from the picker.
- Confirm the spawned container shows as unopened and generates loot on first open.
- If testing multiplayer changes, test with both server and client installed.
