# Soft Coin Cap

Removes the hard 100 coin limit in Slots & Daggers and replaces it with a soft cap.

## Features

- No hard cap, the chance to get more coins only shrinks toward zero at high coin counts
- The chance is applied to each coin separately, even when one slot roll or ability pays out several coins at once
- The chance of keeping a coin is a Hill function to keep the game almost ballanced to vanilla while making it feel more rewarding to upgrade income
- Coins that lose their roll still drop in, then spin, shrink and float upward until they disappear, without being added to your total
- Applies to every coin source that the base game capped at 100, in both the campaign and arena mode
- Coins dropped from above by the dice and coins restored from a saved run are unchanged
- The threshold, curve, and vanish speed can all be changed in the config file

## Installation

Install with a mod manager such as r2modman or the Thunderstore Mod Manager, then launch the game.

Manual install: install BepInEx 5 into the game folder, then copy `SoftCoinCap.dll` into `BepInEx/plugins/SoftCoinCap/`.

## Configuration

Launch the game once to generate the config file at `BepInEx/config/com.king_tajin.softcoincap.cfg`.

| Setting | Section | Default | Description |
| --- | --- | --- | --- |
| Threshold | Coins | 90 | Coins you can hold before each new coin has a chance to not be kept |
| Acceleration | Coins | 0.00044181 | Scales how quickly the chance drops. Use 0 for no drop at all |
| Exponent | Coins | 3.6236 | How sharply the chance falls. Low values decline gradually, high values stay near 100% and then drop off quickly |
| VanishSpeed | Visuals | 0.16 | How fast a lost coin spins, shrinks and rises away. Lower is slower and floatier, higher is faster |

## Source

https://github.com/King-Tajin/Slots-And-Daggers-Soft-Coin-Cap-Mod

Licensed under the MIT License.
