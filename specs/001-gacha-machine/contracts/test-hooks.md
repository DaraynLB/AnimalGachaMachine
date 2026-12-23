# Contract: Test hooks

What the Pickle steps may call. These are the same public methods the mod itself uses; there is no
test-only behaviour in the shipped DLL. Steps call them inside `OnMain(...)`.

| Member | Use |
|---|---|
| `AnimalGachaMachineMod.Settings` | read or set any option |
| `AnimalGachaMachineMod.ApplySettings()` | what closing the options window does, without writing the file |
| `GachaSettings.ResetToDefaults()` | start each scenario from defaults |
| `AnimalPool.All`, `AnimalPool.Included(tier)`, `AnimalPool.EntryFor(race)` | check sorting, moves, exclusions, reasons |
| `AnimalPool.TryPick(tier, out entry)` | many picks without spawning (SC-006) |
| `GachaDraw.RollLucky(settings, tier)` → `(bool second, bool token)` | 10,000 rolls without spawning (SC-004) |
| `GachaSettings.BogoChanceOf(tier)`, `SetBogoChance(tier, chance)`, `ArrivalMode` | the second animal chances and the arrival option |
| `ArrivalRoll.Roll(mode, tier)` → `Arrival` | 10,000 rolls without spawning (story 5, scenario 9) |
| `DrawResult.arrivals` | what each animal of a draw got |
| `GachaRecord.Current` → the running game's record: `TotalPulls`, `PullsSinceToken`, `WarningShown` (settable) | counts and the pop-up. A step that isn't about the pop-up sets `WarningShown` to true before a machine is placed, because the window pauses the game |
| `BillUtility.MakeNewBill(recipe)` (the game's) | gives a `Bill_GachaDraw` for our recipes and an ordinary bill for others |
| `GachaDraw.TryFindLandingCell(machine, out cell)` | blocked-cells scenarios |
| `GachaDraw.TryDraw(machine, tier, usedToken, out DrawResult)` | a draw without the colonist; takes no payment (an optional `takePayment` function, used by the recipe worker, runs after the first animal and before the lucky drops, and returns what it used up) |
| `StoneVariants.All` | every machine def with its stone |
| `GachaOrders.For(machine)` | the orders the tab lists, in order: `recipe`, `label`, `disabledReason` (null when it can be ordered) |
| `GachaOrders.Add(machine, recipe)` | place an order: makes the `Bill_GachaDraw` and adds it to the machine |
| `MissingStoneConverter` (public class) | ask it for an unknown variant name |

`ITab_GachaDraws` must draw its list from `GachaOrders.For` and place orders with
`GachaOrders.Add`, so tests and players go the same way. Steps may use reflection to swap in
reloaded settings, to pick the options window's tab, and to break one `PoolEntry.kind`. For the Bills
tab they may patch `ITab_Bills.FillTab` themselves with Harmony, as another mod would, and must take
that patch off again. A prize vanishes when a step calls `Destroy()` on it within the 60 ticks.

Rules:
- Payment and mood scenarios must go through a real bill and a real colonist, not `TryDraw`.
  `TryDraw` counts as a pull and its animals are watched, but it has no payment to return.
- Steps must not write the player's settings file. Restart scenarios (3.3, 4.7) check a save and
  reload of `GachaSettings` through Scribe on a temporary file.
- Chances are tested at 0% and 100%, or over 10,000 rolls with bounds of 5 standard deviations (inside SC-004's ranges).
