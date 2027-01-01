# WarpedTushonka patches

WarpedTushonka patches **nine runtime targets** on SPT 5.0. The [client](../Client/Plugin.cs) enables six prefixes through SPT PatchManager. The [server](../Server/Mod.cs) enables up to three hooks according to [settings.json](../Server/settings.json). Direct edits to game data are excluded from this count.

## Client

| Target | Hook and source | Purpose |
| --- | --- | --- |
| `BossSpawnScenario.ActivateWave(BossLocationSpawn)` | [Prefix](../Client/PartizanSpawnPatch.cs) | Pick a living PMC to place Partizan near when his wave activates. |
| `GeneratorBehaviour.SetSwitchedStatus(bool)` | [Prefix](../Client/InfiniteSupplyPatches.cs) | Remember the switch position and refresh the display when an empty generator is switched on. |
| `AirFilteringUnitBehaviour.EnergyGenerationChanged(bool)` | [Prefix](../Client/InfiniteSupplyPatches.cs) | Remember that power is available without starting an empty filter unit. |
| `GeneratorBehaviour.Work(float)` | [Prefix](../Client/InfiniteSupplyPatches.cs) | Stop an empty generator and report that it did no work. |
| `AirFilteringUnitBehaviour.Update(float)` | [Prefix](../Client/InfiniteSupplyPatches.cs) | Stop the filter unit while it has no filter resources. |
| `FuelSelectionCell.UpdateDetails()` | [Prefix](../Client/InfiniteSupplyPatches.cs) | Show ∞ for a usable fuel can or filter and avoid dividing by zero. |

The five hideout hooks apply only when the relevant consumption rate is zero. The [server tweaks](../Server/Tweaks.cs) set those rates independently through `infiniteFuel` and `infiniteAirFilters`. Both units still need a supply installed.

### Partizan

**Raids → Partizan near bot PMCs** defaults to on in the raid host's BepInEx settings. On EFT 48982, `AIPlaceLogicPartisan.OnPlayerEnter` can use the entrant directly or call `PlayerWithWorstKarma`. Both paths set `PerfectPos` before wave activation. Patching activation preserves EFT's trigger, spawn roll and record of visitors.

For a pending `bossPartisan` wave with `PARTISAN_TRIGGER` and an existing position, the [selector](../Client/PartizanTargets.cs) gives each living human and bot PMC one equal chance. The original position gets no extra draw. Without a bot PMC, EFT keeps its position. The patch offsets the chosen PMC's position by 35–50 metres in either direction on each horizontal axis. EFT chooses the final spawn point and handles pursuit.

## Server

| Target | Hook and source | Purpose |
| --- | --- | --- |
| `HideoutHelper.InitProduction` | [Postfix](../Server/InstantProductionPatch.cs) | Start an instant recipe with one second of progress on a one-second job so collection works after a reload. |
| `DataCallbacks.GetHideoutProduction` | [Postfix](../Server/InstantProductionPatch.cs) | Send a one-millisecond duration to the client while preserving server durations for Crafting experience. |
| `LocationLifecycleService.CheckForAndFixPickupQuestsAfterDeath` | [Prefix](../Server/KeepQuestItemPickupProgressPatch.cs) | Skip the pickup condition reset when the player keeps quest items after death. |

`instantProduction` enables both production hooks for non-continuous recipes and Scav Case jobs. `keepQuestItemsOnDeath` enables the pickup hook and turns off quest item loss.

## Verification

Run [`./build.ps1 -Test`](../build.ps1) for [client patch binding](../Tests/ClientPatchTests.cs), [Partizan selection](../Tests/PartizanTargetTests.cs), [hideout behavior](../Tests/HideoutTests.cs) and [quest pickup progress](../Tests/QuestTests.cs).

After an EFT update, check that the Partizan trigger still calls `ActivateWave` after writing `PerfectPos` and that `BotBossSpawn.TrySpawn` still uses it for zone selection. In a raid, check the setting on and off, and verify that a raid without bot PMCs keeps EFT's placement.
