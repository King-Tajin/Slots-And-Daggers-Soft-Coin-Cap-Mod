# Soft Coin Cap

A BepInEx 5 plugin that replaces the hard 100 coin cap of slot items in Slots & Daggers with a soft cap.

## Features

- No hard cap, the chance to get more coins only shrinks toward zero at high coin counts
- The chance is applied to each coin separately, even when one slot roll or ability pays out several coins at once
- The chance of keeping a coin is a Hill function to keep the game almost ballanced to vanilla while making it feel more rewarding to upgrade income
- Coins that lose their roll still drop in, then spin, shrink and float upward until they disappear, without being added to your total
- Applies to every coin source that the base game capped at 100, in both the campaign and arena mode
- Coins dropped from above by the dice and coins restored from a saved run are unchanged
- The threshold, curve, and vanish speed can all be changed in the config file

## Install

1. Install BepInEx 5 into the game folder.
2. Copy `SoftCoinCap.dll` into `BepInEx/plugins/SoftCoinCap/`.
3. Launch the game.

## Build

1. Create a `libs/` folder next to the `.csproj` and copy in `Assembly-CSharp.dll`, `UnityEngine.dll`, `UnityEngine.CoreModule.dll`, `UnityEngine.PhysicsModule.dll`, `UnityEngine.UIModule.dll` and `UnityEngine.UI.dll` from the game's `Managed` folder.
2. Run `dotnet build -c Release`. 

Licensed under the MIT License.
