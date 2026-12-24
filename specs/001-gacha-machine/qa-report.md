# QA report: Animal Gacha Machine v1 tests

Written from the spec before any code. Run results are in tasks.md.

The tests for the second playtest build (phases 8 to 12) were added on 2026-12-23, before that code.
Each phase's scenarios have since been run as it was built; the full run with and without the DLCs
(T075) and the look check on `main` (T076) are still open. See
[Second playtest build](#second-playtest-build-phases-8-to-12).
Where it differs from the first-build sections below, it replaces them.

## Feature files and phases

| File | Scenarios | Phase / task |
|---|---|---|
| `loads-cleanly.feature` | 4 | every phase, from T016 |
| `gacha-foundation.feature` | 5 | Phase 2, T016 |
| `gacha-us1-draw.feature` | 15 | Phase 3, T023 |
| `gacha-us2-lucky.feature` | 9 | Phase 4, T030 |
| `gacha-us3-options.feature` | 9 | Phase 5, T036 |
| `gacha-us4-pool.feature` | 8 | Phase 6, T041 |
| `gacha-edge.feature` | 3 | Phase 7, T043 |
| `looks.feature` | 13 | Phase 7, T044 and T049 |

`loads-cleanly` only checks defs that exist after Phase 2, so it passes in every phase. Recipes and
the sparkle fleck are checked in the US1 file, the token and token recipes in the US2 file.

## Coverage

| Spec | Scenario (file) |
|---|---|
| US1-1, FR-001, SC-002 | foundation: three "US1-1" scenarios; loads-cleanly; manual M1 |
| US1-2, FR-005 | us1 "US1-2" |
| US1-3, FR-003, FR-007, SC-003 | us1 two "US1-3" |
| US1-4, FR-008, FR-010, SC-005 | us1 "US1-3" (first) and two "US1-4" |
| US1-5, FR-011 | us1 "US1-3" (message); looks "normal draw"; manual M2 (sparkle) |
| US1-6 | us1 two "US1-6" |
| US1-7 | us1 "US1-7" |
| US1-8, FR-009 | us1 "US1-8" |
| US1-9, FR-006 | foundation "US1-9"; us1 "US1-9" (insect); manual M3 |
| US1-10, FR-012 | us1 "US1-10" |
| US2-1, FR-013, FR-015 | us2 "US2-1" |
| US2-2, FR-014 | us2 "US2-2" |
| US2-3 | us2 "US2-3" |
| US2-4, SC-004 | us2 "US2-4" |
| US2-5, FR-017 | us2 "US2-5" |
| US2-6 | us2 "US2-6" |
| US2-7 | us2 "US2-7" |
| US2-8, FR-016, FR-030 | us2 "US2-8" |
| US2-9 | us2 "US2-9" |
| US3-1 | foundation "US3-1" (defaults only); looks options; manual M4 |
| US3-2, FR-018 | us3 "US3-2" |
| US3-3, FR-020 | us3 "US3-3" |
| US3-4, FR-019 | us3 "US3-4" |
| US3-5, FR-021 | us3 "US3-5" |
| US3-6, FR-026 | us3 "US3-6" |
| FR-025, SC-007 | us3 "SC-007", "US3-3", "US3-4"; us4 "US4-7"; manual M4 |
| US4-1, FR-022 | us4 "US4-1" |
| US4-2 | us4 "US4-2" |
| US4-3, SC-006 | us4 "US4-3" |
| US4-4 | us4 "US4-4" |
| US4-5, FR-023 | us4 "US4-5" |
| US4-6, FR-024 | us4 "US4-6"; looks empty-tier states |
| US4-7 | us4 "US4-7" |
| FR-002 | looks; manual M6 |
| FR-027, SC-008 | manual M4 (no automated test) |
| FR-028, SC-001 | loads-cleanly (with the test mod list); manual M7 |
| FR-029 | us4 "Edge - options naming..." |
| FR-030 | us1 "FR-030"; edge "another stone"; us2 "US2-8"; manual M8 |
| FR-031 | manual M4 |
| SC-009 | manual M9 (no automated test) |

| Edge case | Scenario |
|---|---|
| Animal mod removed later | us4 "options naming an animal that isn't loaded" |
| New animal mod added later | foundation "US1-9" (pool built from what's loaded); manual M3 |
| No DLC | manual M7 (T047) |
| Special-case animals | us4 "US4-1" (ticking one on is US4-4 / manual M4) |
| Exactly on a range boundary | us3 "exactly a range's start" |
| Above the Platinum minimum | foundation "US1-9" (tier by value) |
| No free cell, walled in | us1 "walled in completely" and "shut in with the machine" |
| Machine destroyed mid-draw | us1 "destroyed mid-draw" (deconstruction: same path, not separate) |
| Both lucky drops | us2 "US2-9" |
| Price 0 | us3 "price of 0" |
| Ranges overlap or gap | us3 "can't be made to overlap" |
| Added to an existing save | manual M8 |
| Removed stone mod | edge "removed mod's stone"; manual M5 |
| Draw that fails (FR-007) | edge "can't make its animal" |

Removed stone mod: the reinstall-blueprint name (`Blueprint_Install_`, research.md R3) is not tested. The machine can't be minified, so the game makes no such def and no save can hold one. If the machine is ever made minifiable, add that line back to the edge scenario.

## Look states

| State | `@looks` screenshot |
|---|---|
| Machine idle | `idle` |
| Stones and metals (no tint) | `materials-no-tint` |
| Blueprint and frame | `blueprint-and-frame` |
| Build menu entry, stone list | `build-menu-entry`, `build-menu-stones` |
| Add bill list, normal and empty tier | `orders-add-list`, `orders-empty-tier-add-list` |
| Placed order, tier emptied | `orders-empty-tier-waiting` |
| Normal draw sparkle and message | `draw-normal-sparkle` |
| Lucky effect and letter | `draw-lucky-effect` |
| Golden token on the ground, inspect pane | `golden-token` |
| Options tabs | `options-tiers-and-chances`, `options-animals` |
| Sound, sparkle movement | manual M2 (a picture can't show them) |

## Built-in Pickle steps (nothing to write)

Confirmed from the studio template README and from RescueStatue using them without a custom step:

- `the save {string} is loaded`
- `no errors were logged`, `no errors were logged while the game started`
- `mod {string} is loaded`, `mod {string} loads after {string}`
- `def {string} exists`
- `I move the camera to ({int}, {int})`, `I zoom the camera to {float} cells`, `I take a screenshot {string}` (README says not yet tried with a fixture save; if they fail off the main thread, write `OnMain` versions)

Everything else below is custom. Several copy RescueStatue's wording; copy their code too.

## Master save `gacha-base`

Built by the steps (R15), copied from `E:/RimWorldDev/RescueStatue/Pickle/Steps/` (`MasterMap`,
`MasterBuild`, `MasterSaveSteps`, `LogCapture`, `LogRule`), with mod ID
`daraynlb.animalgachamachine` and fixture name `gacha-base`. Same map: fixed seed, 200 x 200,
temperate, no incidents, paused, starting colonists drafted in the pen (10..30), no colony animals,
no other pawns, test area (70..170, 80..120) cleared to bare unroofed Concrete.

In addition it must have:
- **No silver and no golden token anywhere on the map** (the start scenario drops silver; destroy
  it all, and check this in `CheckMap`).
- No gacha machine; each scenario places its own.

Add `Pickle/Fixtures/` to `.gitignore`.

## Rules for all steps

- All game access inside `OnMain`.
- Any step that changes a setting calls `ApplySettings()`. No step writes the settings file.
- "The machine" is the one placed by `a gacha machine stands at`. After a save and reload, find the
  machine, the workers and the noted values again.
- "New animals" are animal pawns that weren't on the map after the load. Keep their IDs, so dead or
  wandered ones still count.
- "Gacha messages / letters" are those posted since the load with the texts in
  contracts/ui-and-text.md.
- "Silver on the map" counts every stack on the map plus anything pawns carry or hold.
- "Near the machine" means free cells at about (96, 95) going east, in stacks no bigger than the
  stack limit, never on a cell touching the machine.
- A tier name in a step is `Bronze`, `Silver`, `Gold` or `Platinum`. An animal name is the race
  defName. Missing defs or names are setup errors (`ctx.Require`), never passes.
- "Free draws" call `GachaDraw.TryDraw(machine, tier, false, out result)` once each, require
  success, check, then destroy the animals they made. They leave tokens.

## Custom steps by task

### T016: `DefSteps.cs`, `MasterBuild.cs`, `MasterSaveSteps.cs`, `LogCapture.cs` (and load checks)

| Step | Must do or assert |
|---|---|
| `the gacha options are at their defaults` | `ResetToDefaults()`, `ApplySettings()`. Works at the main menu and before a load. |
| `the master test save {string} is up to date` | As RescueStatue. |
| `the loaded map matches the master test map definition` | As RescueStatue, plus the no-silver, no-token check. |
| `I save and reload the game` | As RescueStatue (own temporary save, never the master). |
| `the master test save {string} was not changed` | As RescueStatue. |
| `the game runs for {int} ticks` | As RescueStatue. |
| `a gacha machine stands at ({int}, {int})` | Spawn a finished, player-owned `AGM_GachaMachine` with Steel. |
| `a gacha machine of {string} blocks and {string} metal stands at ({int}, {int})` | Same, using the variant for that block and that stuff. |
| `the gacha machine at ({int}, {int}) is made of {string} blocks and {string} metal` | Def is that block's variant and stuff is that metal. |
| `the texture {string} exists` | As RescueStatue. |
| `no warnings involving Animal Gacha Machine were logged while the game started` | As RescueStatue's, for this mod's namespace, package ID, folder and `AGM_` defs. |
| `there is one gacha machine for every stone block type loaded, and no other` | Work out the stone blocks independently (ThingDefs in `StoneBlocks` or a child category). `StoneVariants.All` and the machine defs match it one to one. |
| `every gacha machine costs {int} wood, {int} silver, {int} of its own stone block and {int} of a metal` | Each variant's `costList` is exactly those three; `costStuffCount` is the fourth; `stuffCategories` is Metallic only. |
| `the gacha machine can be made from {string}` / `the gacha machine can't be made from {string}` | `GenStuff.AllowedStuffsFor` for the granite def. |
| `the gacha machine needs no research` | No variant (nor its frame or blueprint) has a research prerequisite. |
| `every gacha machine is a 1 by 1 Misc building that needs no power` | Size 1x1, not rotatable, category Misc, no power comp. |
| `the gacha machines share one build menu entry` | All variants have `AGM_GachaMachineStones`, and Misc's resolved designators hold one dropdown with all of them. |
| `the gacha machine work giver serves every gacha machine` | Every variant is in `AGM_OperateGachaMachine.fixedBillGiverDefs`. |
| `the gacha machine's build menu entry offers every stone block type` | The entry is `Designator_GachaMachineDropdown`; `ProcessInput` opens a float menu with one option per stone. Close it. |
| `choosing {string} in the gacha machine's build menu entry opens a metal menu offering {string}` | Put both materials on the map, pick the option, assert a float menu with that metal opens. Close it, then remove the materials. If it can't be driven, say so to the Lead Developer; M1 covers clicking. |
| `the blueprint, frame and finished gacha machine of {string} blocks and {string} metal need the right materials and are not tinted` | Place each on a test cell. Blueprint and frame list 500 wood, 500 silver, 500 of the block and the metal amount (`costStuffCount`, ten times for small-volume metals such as Gold). Finished building `DrawColor` is white, and frame and blueprint don't take the metal's colour. Remove all. |
| `the default price per draw is {int} for Bronze, {int} for Silver, {int} for Gold and {int} for Platinum` | `Settings.prices` after reset. |
| `by default Silver starts at {int}, Gold at {int} and Platinum at {int}` | The three start values. |
| `by default the second animal chance is {int}% and the golden token chance is {int}%` | `bogoChance`, `tokenChance`. |
| `every animal race loaded is in the pool exactly once, with its source` | Every race with `race.Animal` and a PawnKindDef has one entry; no other entries; `sourceId` is its mod's package ID. |
| `every animal in the pool is in the tier its market value gives` | For entries not moved by hand: tier follows `BaseMarketValue` and the current starts; `Included(tier)` agrees. |
| `{string} is in the pool and included` | `EntryFor` exists and is included. |
| `no human or mechanoid is in the pool` | No entry with humanlike or mechanoid race. |

### T022: `DrawSteps.cs`

| Step | Must do or assert |
|---|---|
| `both lucky drop chances are set to {int}%` | Sets both. |
| `a gacha worker {string} stands at ({int}, {int})` | New colonist, able to do BasicWorker, that work only, undrafted, fed and rested, schedule Anything. |
| `the {string} price in silver lies near the machine` | Configured price of that tier. |
| `{int} times the {string} price in silver lies near the machine` | |
| `{int} silver lies near the machine` | |
| `one silver less than the {string} price lies near the machine` | |
| `the {string} price in silver lies in a sealed room at ({int}, {int})` | Silver on that cell, all 8 neighbours walled. |
| `the {string} price in silver lies in front of the machine` | On the interaction cell. |
| `I note the silver on the map` | Stores the total. |
| `exactly {int} times the {string} price in silver has been used up` | Noted minus current total. |
| `no silver has been used up` | Total equals the noted one. |
| `I order a {string} draw at the machine` | Adds the bill for `AGM_Draw_<tier>` the same way the orders tab does (a `Bill_GachaDraw`; see hooks). |
| `the order is set to repeat {int} times` / `the order is set to repeat forever` | On the machine's one order: RepeatCount with that count left / Forever. |
| `the order is still waiting with {int} draws to go` | The order is on the machine with that `repeatCount`, and is a `Bill_GachaDraw`. |
| `I let the game run until {int} new animals have come out of the machine, at most {int} ticks` | Run real ticks until the total of new animals reaches N; fail at the limit. Long timeout. |
| `{int} new animals have come out of the machine` / `no new animal has come out of the machine` | |
| `every new animal is from the {string} tier` | Its race is in `AnimalPool.Included(tier)`. |
| `every new animal is wild, not tame and not hostile` | No faction, no training/bond, no mental state, not hostile to the player. |
| `every new animal is on a free standable cell {int} cells from the machine` | Recorded when it first appears (it may wander): standable, no building, distance from the machine in [N, N+1). |
| `a message names the new animal and says it came from the {string} tier` | "{ANIMAL} came out of the gacha machine ({TIER} tier)." with the kind label, ignoring case. |
| `no gacha letter was sent` | |
| `nobody has a gacha job` | No pawn's current job targets the machine with a bill. |
| `I let the game run until {string} is carrying silver to the machine, at most {int} ticks` | DoBill on the machine with silver in the carry tracker. |
| `I let the game run until {string} is pulling the lever, at most {int} ticks` | DoBill in its work toil, work partly done, no animal yet. |
| `I draft the gacha worker {string}` / `I release the gacha worker {string}` | Draft (ends the job, drops what's carried) / undraft. |
| `walls fill every cell touching the machine except the spot in front of it` | Walls on 7 of the 8 cells. |
| `walls fill every cell touching the machine` | All 8. |
| `walls shut in the machine together with the spot in front of it` | Walls around the two-cell pocket of machine and interaction cell (10 cells). Don't remove the pawn or silver inside. |
| `the gacha machine is destroyed` | `Destroy(KillFinalize)`. |
| `the machine has no room to deliver an animal` | `TryFindLandingCell` returns false. |
| `the machine lists the silver draws Bronze, Silver, Gold and Platinum first, in that order` | The tab's add list (see hooks). |
| `each silver order is labelled with its tier and that tier's price in silver` | "{Tier} tier draw ({price} silver)". |
| `each silver order asks for exactly its tier's price in silver` | For a bill of each recipe, the ingredient count required of Silver (`CountRequiredOfFor`) equals the price. |
| `only {string} is included in its tier` | Exclude every other entry of that animal's tier via `includeOverrides`, include this one. |
| `{int} free draws from the {string} tier all give a wild, calm animal of that tier` | |
| `at most {int} free draws from the {string} tier give both genders, babies and adults` | Over the run: a male, a female, at least one in the race's first life stage and one in its last. |

### T029: `LuckySteps.cs`

| Step | Must do or assert |
|---|---|
| `the second animal chance is set to {int}%` / `the golden token chance is set to {int}%` | |
| `{int} golden tokens lie near the machine` | Spawn that many `AGM_GoldenToken`. |
| `{int} golden tokens are on the map` / `no golden token is on the map` | Sum of stack counts, including carried. |
| `a golden token lies near the machine` | One within 3 cells. |
| `I order a golden token {string} draw at the machine` | As the silver one, `AGM_TokenDraw_<tier>`. |
| `the machine lists exactly the four silver draws and then the four golden token draws` | Silver Bronze to Platinum, then token Bronze to Platinum; token labels "{Tier} tier draw (golden token)". |
| `each golden token order asks for exactly 1 golden token and no silver` | |
| `the golden token can be stored, stacked and sold, is worth {int} silver and no trader stocks it` | Haulable item in ItemsMisc, stack limit 25, market value, tradeability Sellable. |
| `a lucky letter titled {string} names every new animal and the {string} tier and points at one of them` | Positive letter; body matches the form in ui-and-text.md for that title; look target is a new animal. |
| `exactly {int} gacha letters were sent` | |
| `{int} free draws from the {string} tier give one animal each, no token, no letter and only the normal message` | Per draw: one animal in `result`, no token, no new letter, one new normal message. |
| `over {int} lucky rolls a second animal comes up {int} to {int} times and a golden token {int} to {int} times` | Count `GachaDraw.RollLucky(settings)`; bounds inclusive; attach the counts. |

### T035: `SettingsSteps.cs`

| Step | Must do or assert |
|---|---|
| `the {string} price is set to {int}` / `the {string} price is {int}` | |
| `the {string} tier is set to start at {int}` / `the {string} tier starts at {int}` | Silver, Gold or Platinum, through the setter. |
| `the {string} tier is set to start at the market value of {string}` | Value rounded to int; require the value is a whole number. |
| `the {string} tier is set to start at {int} above the market value of {string}` | |
| `the tier starts are in order, each at least 1 above the one before` | |
| `the second animal chance is {int}%` / `the golden token chance is {int}%` | |
| `{string} is moved to the {string} tier by hand` / `{string} is moved back to Auto` | T034's methods. |
| `{string} is in the {string} tier` | `EntryFor(race).tier`, and present in `Included(tier)` if included. |
| `{string} is marked as moved by hand` / `{string} is not marked as moved by hand` | `movedByHand`. |
| `{int} picks from the {string} tier include {string}` / `{int} picks from the {string} tier never give {string}` | `AnimalPool.TryPick`. |
| `I exclude {string} from the pool` / `{string} is included` | Needed here before T037: set `includeOverrides` directly, or reorder. |
| `{int} free draws from the {string} tier give {int} animals each` | Animals are removed afterwards; tokens stay. |
| `{int} silver has been used up` | Noted minus current. |
| `I reset the gacha options to defaults` | `ResetToDefaults()`, `ApplySettings()`. |
| `every gacha option is at its default` | Compare every field with `GachaDefaults`; both dictionaries empty. |
| `I write the gacha options to a temporary file and read them back` | Scribe the settings to a temp file, reset the live ones, load the file into a fresh instance (with PostLoadInit), make it current, `ApplySettings()`, delete the file. |

### T040: `PoolSteps.cs`

| Step | Must do or assert |
|---|---|
| `I exclude all animals from the source {string}` / `I include all animals from the source {string}` | T037's methods, by package ID. |
| `I include {string} in the pool` / `{string} is not included` | |
| `no animal from the source {string} is included` / `every animal from the source {string} is included` | |
| `no tier's draws can pick an animal from the source {string}` | No entry of that source in any `Included(tier)`. |
| `{int} picks from the {string} tier give no other animal from the source {string} than {string}` | |
| `every animal that is not a special case is included` | |
| `every special case animal loaded is left out, with its reason shown` | Work out independently (C1, R8), without reading `specialReasonKey`: `race.Dryad`; `entry.kind.isBoss`; a mod extension on `entry.race` or `entry.kind` with a field named exactly `boss`, `isBoss` or `worldBoss`, of type bool and true (read by reflection); race defName `AlphaThrumbo`; or race defName in the step's own copy of R8's 7 names. Each is excluded and not in its tier's `Included`, with a `specialReasonKey` that translates; a boss that isn't a dryad has `AGM_Special_Boss`. Attach the list with each reason; if none is loaded, pass and say so. |
| `a fake mod extension with {string} true on the {word} of {string} leaves it out as a boss creature, and ticking it on includes it` | C1. `{word}` is `race` or `kind` (the pool entry's kind). Require first: the animal is included and has no reason. In one `OnMain`, with try/finally: add a test `DefModExtension` (public bool fields `boss`, `isBoss`, `worldBoss`; only the named one true) to that def's `modExtensions`, `ApplySettings()`; assert not included, not in `Included(tier)`, reason translates to "left out: a boss creature"; `SetIncluded(entry, true)`, apply, assert included and in `Included(tier)`. Finally: remove the extension (restore a null list if it was null), remove the animal's `IncludeOverrides` entry, apply. Refetch the entry after each apply. |
| `a fake mod extension with every boss setting false on the race of {string} leaves it included` | As above with all three false: included, in `Included(tier)`, no reason. Same try/finally. |
| `a fake mod extension with a {string} setting that is text, not true or false, on the race of {string} leaves it included` | A second test extension with `public string boss = "true"`. Included, no reason, no error. Same try/finally. |
| `{string} is left out as a boss creature` | C1, for checks against a real creature mod's bosses. Require a pool entry for the race defName (say so if the name is missing or is only a PawnKindDef). Assert not included, not in `Included(tier)`, reason translates to "left out: a boss creature". |
| `every animal in the {string} tier is excluded` | |
| `neither {string} draw can be ordered, saying {string}` / `both {string} draws can be ordered` | From the data the tab draws with: silver and token entries of that tier disabled with that reason / enabled. In a phase-6 run both kinds exist. |
| `every {string} order at the machine shows the reason {string}` | Each such bill has `ShouldDoNow()` false and `StatusString` containing the reason. Require at least one. |
| `every new animal is a {string}` | |
| `{int} free draws from the {string} tier give only {string}, second animals included` | Every animal in every result is that race. |
| `the options exclude and move to {string} an animal that isn't loaded` | Put `AGM_Test_NoSuchAnimal` in both dictionaries, apply. |
| `the options still name that unloaded animal` | Both entries present. |

### T043: `EdgeSteps.cs`

| Step | Must do or assert |
|---|---|
| `a save's unknown building {string} is loaded as {string}` | Call `MissingStoneConverter.BackCompatibleDefName` for ThingDef with the first name; result is the second. Also assert the converter is registered in `BackCompatibility`'s list. |
| `the converter leaves the unknown building {string} alone` | Returns null. |
| `making a {string} is broken for this scenario` | By reflection, point that pool entry's `kind` at a throwaway PawnKindDef that makes generation throw. Must not survive the scenario (a pool rebuild at the next reset restores it). |
| `I let the game run until a gacha message says {string}, at most {int} ticks` | Exact text. |

The broken draw will log an error or warning on purpose; the step must not fail on it.

### T044: `LookSteps.cs`

| Step | Must do |
|---|---|
| `a gacha machine blueprint and frame of {string} blocks and {string} metal stand at ({int}, {int}) and ({int}, {int})` | |
| `materials for the gacha machine lie on the map` | 500+ wood, silver, each base stone block, Steel and Plasteel, away from the camera. |
| `I open the build menu at the gacha machine's entry` | Open Architect, Misc; make sure the entry is visible. |
| `I click the gacha machine's build menu entry` | `ProcessInput`, leaving the stone list open. |
| `I open the orders tab of the gacha machine` | Select it and open `ITab_GachaDraws`. |
| `I open the machine's add bill list` | Open the float menu of orders. |
| `a free {string} draw happens at the machine` | `TryDraw`, keeping animals and effects. Game stays paused so flecks don't fade. |
| `I move the camera to the golden token` / `I select the golden token` | |
| `I open the gacha mod options on the {string} tab` | Open the mod settings window on that tab (reflection if the tab field is private). |

Close windows and menus a look step opened before the next scenario.

## Hooks contracts/test-hooks.md lacks

1. A way to create the bill the orders tab creates (public `Bill_GachaDraw` constructor or a static method the tab also uses).
2. The tab's order list as data: recipe, label, disabled reason, in order, from the method the tab draws with.
3. `MissingStoneConverter` public.
4. `PoolEntry.kind` reachable to break it (reflection is fine).
5. A way to replace or reload `AnimalGachaMachineMod.Settings`, and to choose the options window's tab (reflection is fine).

## Manual checks (RimWorld 1.7)

1. **M1** Architect, Misc, gacha machine: pick marble, then a metal other than steel. Both show in the cost, and the finished machine isn't coloured by the metal.
2. **M2** Watch a normal draw and a lucky one. The lucky one is clearly bigger and has a sound.
3. **M3** Turn on an animal mod: its animals are listed in the options under its name and can come out.
4. **M4** Open the options. Each tier shows price and range, chances show 10% and 1%, each animal shows its tier. The list scrolls and filters smoothly with 300+ animals. Include All and Exclude All are greyed for "All sources". Reset asks first. Tick a special-case animal on and draw it. Changes are still there after restarting the game. On "Tiers and chances", the small note about Platinum (only the thrumbo from the game itself) is shown under the Platinum row (FR-031).
5. **M5** Build a machine from a modded stone, order a draw, save, turn that mod off, load. The machine is there, now granite, with its order.
6. **M6** The machine looks like a clean, working vending machine that fits the game.
7. **M7** Start with only the base game and Harmony, then with all DLCs: no red or yellow lines from the mod.
8. **M8** Load a colony saved before the mod was added: the machine is in the build menu.
9. **M9** Without reading anything, find the machine, order a draw and get an animal.
10. **M10** Wall the machine in completely and order a draw, then right-click it with a colonist: the game says it can't be reached.

11. **M11** With a creature mod on, open the options, Animals tab: a creature that attacks on sight is unticked and its row says why, readable and not cut off. Include All for that mod ticks it on.

## Question 16: creatures that attack on sight (added 2026-12-21, T051)

Off by default, with a reason in the options; the player can tick them on or use Include All
(spec Q16, research R8). Short-range attackers count. A creature that is also a boss keeps the
boss reason. Nothing here has been run.

| Spec point | Scenario |
|---|---|
| Always hostile: left out, reason, can be ticked on | us4 "US4-1 Q16 - ... left out by default" |
| Short-range attacker: the same | us4 "US4-1 Q16 - ... short range" |
| A comp that never attacks, or settings of the wrong type: stays in | us4 "US4-1 Q16 - ... never attacks on sight" |
| Include All for the source ticks it on | us4 "US4-4 Q16" |
| Boss reason wins | us4 "US4-1 Q16 - a boss that also attacks" |
| All loaded special cases left out, everything else in | us4 "US4-1" (needs the step update below) |
| FR-010, SC-003 with the normal mod list | us1 "US1-3" (Bronze) and "US1-10", unchanged |
| Real ISEKAI mods | harness `agm-isekai-attackers.feature`, and `agm-isekai-bosses.feature` |

The real-mod checks are in
`E:/RimWorldDev/_investigations/agm-isekai-bosses/harness/Pickle/Features/` (not in this repo).
In the boss file, Midhir's minion changed from "stays in" to "left out for attacking on sight":
the old expectation is obsolete, as its mod makes it always hostile.

A creature comp "attacks on sight" when its properties have a field named `alwaysHostile` that is a
true bool, or a field named `aggroRangeCells` that is a number above 0 (int or float).

### Custom steps (`PoolSteps.cs`)

| Step | Must do or assert |
|---|---|
| `a fake creature comp with always hostile {word} and attack range {int} on the race of {string} leaves it out for attacking on sight, and ticking it on includes it` | Require first: the animal is included and has no reason. In one `OnMain`, with try/finally: add a test `CompProperties` (`public bool alwaysHostile; public int aggroRangeCells;`, default `compClass`) to the race's `comps`, `ApplySettings()`; assert not included, not in `Included(tier)`, and the reason is the attack-on-sight one (see below); `SetIncluded(entry, true)`, apply, assert included. Finally: remove the comp, `ResetToDefaults()`, apply. Refetch the entry after each apply. |
| `a fake creature comp with always hostile false and attack range 0 on the race of {string} leaves it included` | Same comp with false and 0: included, in `Included(tier)`, no reason. Cucumber reads this as its own literal text, so it must not overlap the step above. |
| `a fake creature comp with attack settings that are text, not numbers or true or false, on the race of {string} leaves it included` | A second test comp with `public string alwaysHostile = "true"; public string aggroRangeCells = "2";`. Included, no reason, no error. |
| `a fake creature comp that attacks on sight on the race of {string} is ticked on by Include All for the source {string}` | Add the always hostile comp, apply, require left out; `SetSourceIncluded(source, true)`, apply; assert included and in `Included(tier)`. Same finally. |
| `a fake boss setting and a fake creature comp that attacks on sight on the race of {string} leave it out as a boss creature` | `FakeBossExtension` with `boss` true and the always hostile comp together; `CheckLeftOutAsBoss`. Same finally. |
| `{string} is left out for attacking on sight` | As `{string} is left out as a boss creature`, but with the attack-on-sight reason. |
| `every animal that is not a special case is included`, `every special case animal loaded is left out, with its reason shown` (existing) | Add the rule above to the steps' own `IsSpecialCase`, read by reflection from `entry.race.comps`, without reading `specialReasonKey`. An attacker that is no dryad, boss or alpha thrumbo must have the attack-on-sight reason. |

"The attack-on-sight reason" means: the reason shown is "left out: attacks colonists on sight"
(`AGM_Special_Attacks`).

## Where the default numbers are stated

- `gacha-foundation.feature` "US3-1": prices, range starts, second animal chances, token chance.
- `gacha-us2-lucky.feature` "US2-4" (roll bounds per tier) and "US2-8" (token value 2250).
- `gacha-us3-options.feature` "US3-5" (the chances the other tiers keep).
- `gacha-p10-arrivals.feature` "US5-9": the arrival roll bounds (question 18 may change them).

Every other test compares with the configured price.

## Second playtest build (phases 8 to 12)

### How to run one phase

One `-Filter` run per file. Each new file has its phase tag at the top (`@p8` to `@p11`). Changed
scenarios in older files carry `@p8`.

| Phase (task) | Run |
|---|---|
| 8 (T056, T057) | `gacha-p08-pool`, `gacha-foundation`, `gacha-us1-draw`, `gacha-us2-lucky`, `gacha-us3-options`, `gacha-us4-pool`, `loads-cleanly` |
| 9 (T062) | `gacha-p09-record`, `gacha-us1-draw`, `loads-cleanly` |
| 10 (T067) | `gacha-p10-arrivals`, `gacha-us1-draw`, `gacha-us2-lucky`, `gacha-edge`, `loads-cleanly` |
| 11 (T071) | `gacha-p11-billtab`, `gacha-us4-pool`, `looks.feature:54`, `looks.feature:63`, `looks.feature:74`, `loads-cleanly` |
| 12 (T073, T076) | `@looks`, then everything |

`gacha-us1-draw` in phase 8 includes T057's Platinum payment ("US1-3", nine stacks). Phase 10
scenarios also check pulls and mood, so they need phase 9; phase 11's need phases 8 and 9. The new
`@looks` scenarios fail until their step code (T073).

`AGM_NotGambling` is checked in `gacha-p09-record`, not in `loads-cleanly`, because `loads-cleanly`
runs in phase 8 too.

### Coverage

| Spec | Scenario |
|---|---|
| C3, FR-022 | p08: not listed, 0, listed 1 stays in, Include All, boss and attacker reasons win, nothing in the game or DLCs; us4 "US4-1" (needs the step update) |
| C3, three named attackers | not in Pickle (their mod isn't in the test list): T068, manual M12 |
| C10, FR-013, FR-021 | foundation "US3-1"; us2 "US2-4"; us3 "US3-5" (two), "SC-007" |
| C11 | foundation "US3-1"; us1 "US1-3" (Platinum); us2 "US2-8" (token 2250) |
| US5-1, FR-032 | p09 "US5-1" (two) |
| US5-2 | p09 "US5-2" |
| US5-3, FR-034 | p09 "US5-3" (four, with the memory's def) |
| US5-4 | p09 "US5-4" (two) |
| US5-5, FR-036 | p09 "US5-5" (three) |
| US5-6, FR-033 | p10 "US5-6" (two); us1 "US1-3" |
| US5-7 | p10 "US5-7" (three) |
| US5-8 | p10 "US5-8" (two) |
| US5-9 | p10 "US5-9" (three) |
| US5-10, FR-037 | p10 "US5-10" (four) |
| US5-11 | p10 "US5-11" (four) |
| US5-12 | p10 "US5-12" (four) |
| US5-13, FR-035 | p11 "US5-13" (six); the real mod: T072, manual M14 |
| US5-14 | p11 "US5-14" (two) |
| FR-038 | looks "options-tiers-and-chances", manual M13 |

Not covered by any test:

- the game refusing the enraged state (R20: the animal is neutral and the text doesn't claim otherwise);
  code review;
- an old `bogoChance` in a settings file being ignored (R23); that build was never released;
- an arrival option applied to a golden token draw in particular (same path as a silver draw);
- a machine finished in god mode (the same spawn path the test uses), and one of another faction.

### Look states added

| State | `@looks` screenshot |
|---|---|
| Warning pop-up | `warning-popup` |
| Machine panel with pull counts | `panel-pull-counts` |
| Mood in the colonist's Needs tab | `mood-needs-tab` |
| Stunned animal and message | `arrival-stunned` |
| Enraged animal and message | `arrival-enraged` |
| Options: third arrival choice and its line of chances | `options-arrival-chance` |
| Options: second animal column, usual-value note | `options-tiers-and-chances` (existing) |
| Options: creature left out for no market value | `options-animals-no-market-value` |
| Orders with the new prices | `orders-add-list` (existing) |
| Another mod's Bills tab | manual: T072 with the real mod (a stand-in draws nothing to look at) |
| Lucky letter with the stunned or enraged lines | checked as text; the letter isn't opened |

### Custom steps, phase 8 (T056)

Changed (the step project won't compile against the new settings until these are done):

| Step | Change |
|---|---|
| `both lucky drop chances are set to {int}%`, `the second animal chance is set to {int}%` | Set all four tiers. |
| `by default the second animal chance is {int}% and the golden token chance is {int}%` | Replaced by the two below; delete. |
| `the second animal chance is {int}%` | No longer used; delete. |
| `over {int} lucky rolls a second animal comes up ...` | Replaced by the per-tier step below (`RollLucky(settings, tier)`). |
| `every gacha option is at its default` | Compare `BogoChanceOf(tier)` for all four. |
| `every animal that is not a special case is included`, `every special case animal loaded is left out, with its reason shown` | Add to the steps' own rule, without reading `specialReasonKey`: no `MarketValue` in `race.statBases`, or a listed value of 0 or less; and the attacker names documented in the mod's code (attack reason). Reasons in the order dryad, boss, alpha thrumbo, attacks on sight, no market value. |

New:

| Step | Must do or assert |
|---|---|
| `by default the second animal chance is {int}% for Bronze, {int}% for Silver, {int}% for Gold and {int}% for Platinum` | `BogoChanceOf` after reset. |
| `by default the golden token chance is {int}%` | |
| `the {string} second animal chance is set to {int}%` / `the {string} second animal chance is {int}%` | `SetBogoChance` (and apply) / `BogoChanceOf`. |
| `over {int} lucky rolls in the {string} tier a second animal comes up {int} to {int} times and a golden token {int} to {int} times` | Bounds inclusive; attach counts. |
| `no market value listed on the race of {string} leaves it out for having no market value, and ticking it on includes it in the Bronze tier` | In one `OnMain` with try/finally: remove the `MarketValue` entry from `race.statBases`, clear the game's cached value for that stat, apply. Assert not included, reason "left out: no market value"; tick on, apply, included and in `Included(Bronze)`. Finally: restore the entry and the cache, `ResetToDefaults()`, apply. Require first that the animal is included with no reason. |
| `a market value of {int} listed on the race of {string} leaves it out for having no market value, and ticking it on includes it in the Bronze tier` | As above, setting the listed value. |
| `a market value of {int} listed on the race of {string} leaves it included` | Same swap; included, in its tier, no reason. |
| `no market value listed on the race of {string} is ticked on by Include All for the source {string}` | Left out, then `SetSourceIncluded(source, true)`, included. Same finally. |
| `a fake boss setting and no market value on the race of {string} leave it out as a boss creature` | Both together; boss reason. |
| `a fake creature comp that attacks on sight and no market value on the race of {string} leave it out for attacking on sight` | Both together; attack reason. |
| `no animal from the game or a DLC is left out for having no market value` | No entry whose source is the base game or a DLC has the no-value reason. Attach every entry that has it, from any source. |
| `{string} is left out for having no market value` | For real-mod checks: excluded with that reason. No scenario here uses it; optional. |

### Custom steps, phase 9 (T062)

Changed, **first**, or the pop-up pauses every existing scenario:

| Step or code | Change |
|---|---|
| `the loaded map matches the master test map definition` | Set `GachaRecord.Current.WarningShown = true`. This is what keeps all existing scenarios working: it runs after every load and before any machine is placed. (`the gacha options are at their defaults` can't do it: it runs before the load, with no game.) |
| `MasterBuild` (master save build) | Set `WarningShown = true` before saving, and bump `MasterMap.DefinitionVersion` to 2 so the master is rebuilt. |
| `I save and reload the game` | Before `CloseDialogs`, remember whether the gacha warning was open after the load. Otherwise closing dialogs hides a wrong pop-up. |

New:

| Step | Must do or assert |
|---|---|
| `this colony has not been warned about the gacha machine` | `WarningShown = false`. |
| `this colony is still not marked as warned` | `WarningShown` is false. |
| `the gacha warning is open, titled {string}, with the customer's text and one OK button` | A `Dialog_MessageBox` with that title; body equals the step's own copy of the text in contracts/ui-and-text.md, word for word; only button A, the game's OK; `WarningShown` true. |
| `no gacha warning is open` / `I close the gacha warning` / `no gacha warning popped up while the save loaded` | |
| `{string} completes the gacha machine frame at \({int}, {int})` | `Frame.CompleteConstruction(colonist)`. |
| `the gambling memory is called {string} and described {string}` | `AGM_NotGambling`'s stage label and description. |
| `the gambling memory gives {int} mood, stacks to {int} and lasts {int} day` | `baseMoodEffect`, `stackLimit`, `durationDays`; `stackedEffectMultiplier` 1. |
| `{string} has {int} gambling memories giving {int} mood` | Count of `AGM_NotGambling` memories and their total mood offset on that colonist. |
| `no colonist other than {string} has a gambling memory` | |
| `I make the oldest gambling memory of {string} {int} ticks older` | Add to that memory's `age`. |
| `the colony has made {int} pulls, {int} since the last golden token` | `GachaRecord.Current`. |
| `the panel of the gacha machine at \({int}, {int}) shows {int} pulls and {int} since the last golden token` | `GetInspectString()` has "Pulls in this colony: N" and "Pulls since the last golden token: N", with no blank line. |

Close an open warning after each scenario (`AfterScenario`).

### Custom steps, phase 10 (T067)

**Rename the steps' `Arrival` class** (`TestState.cs`): inside `AnimalGachaMachine.Steps` it hides the
mod's new `Arrival` enum.

"The new animal" is the recorded arrival with the highest thing ID that is still spawned, so it is the
second of a lucky pair and the latest replacement. Record new arrivals before acting on it.

| Step | Must do or assert |
|---|---|
| `every gacha option is at its default` (changed) | Also the arrival option is Neutral. |
| `the arrival option is set to {string}` / `the arrival option is {string}` | `Neutral`, `Stunned`, `Chance`, `Enraged`; set and apply / check. |
| `every new animal is stunned` / `no new animal is stunned` / `the new animal is stunned` | `stances.stunner.Stunned`. |
| `every new animal has {int} ticks of stun left` | Exactly that many, before any tick. |
| `no new animal has moved` | Still on the cell it was first seen. |
| `every new animal is in the manhunter state` | In any aggro mental state (`InAggroMentalState`): Manhunter, or a mod's own aggressive state in its place. |
| `a message says the new animal came from the {string} tier stunned` | "... ({TIER} tier), stunned for a moment." |
| `a warning message says the new animal came from the {string} tier enraged` | "... ({TIER} tier), and it's enraged!", message type the game's small threat. |
| `the lucky letter says of every new animal that it is stunned` / `... is enraged` | One line per animal: "{ANIMAL} is stunned for a moment." / "Careful: {ANIMAL} is enraged!". Count lines, as two animals may be the same kind. |
| `over {int} arrival rolls in the {string} tier with the option {string} an animal is enraged {int} to {int} times and stunned {int} to {int} times` | `ArrivalRoll.Roll`; bounds inclusive; attach counts. |
| `{int} free lucky draws from the {string} tier report each animal's own arrival, and in some the two differ` | Per draw: `arrivals` has one entry per animal matching its real state; at least one draw has two different entries. Remove the animals. |
| `the new animal removes itself without dying` | `Destroy(DestroyMode.Vanish)`. Keep its kind label for the message checks. |
| `the new animal dies` | `Kill`. |
| `the new animal is moved {int} cells away from the machine` | Set position, stays spawned. |
| `the new animal is taken off the map without being destroyed` | `DeSpawn`. |
| `the new animal is within {int} cells of the machine` | |
| `the replacement is a different kind of animal from the {string} tier` | Latest against the one before. |
| `every new animal is a different kind` | All recorded arrivals have different races. |
| `a message says the vanished animal was replaced by the new one from the {string} tier` | "{OLD} vanished as soon as it came out. The gacha machine gave you {NEW} instead ({TIER} tier)." |
| `the message about the replacement says that it is stunned` | The same message, then "{NEW} is stunned for a moment." |
| `a message says the last vanished animal could not be replaced and the payment was returned` | "{ANIMAL} vanished as soon as it came out, and the gacha machine had nothing to replace it. The payment was returned." |
| `a message says the free vanished animal could not be replaced` | The same without the last sentence, and no "payment was returned" message. |
| `no message says a gacha animal vanished` | No message containing "vanished as soon as it came out". |

The existing "free draws" steps destroy the animals they make. From this phase the mod watches those,
so the steps drop their watches first (`CommonSteps.RemoveDrawn`), or ticks run later in the same
scenario would replace them.

### Custom steps, phase 11 (T071)

| Step | Must do or assert |
|---|---|
| `another mod has replaced the game's Bills tab` | Harmony prefix on `ITab_Bills.FillTab` (own Harmony ID) that records the selected thing and skips the original. Patch before the tab is opened. Take it off and close the tab in an `AfterScenario`, pass or fail. |
| `the other mod's Bills tab was drawn for the gacha machine` | The prefix ran with the machine selected (wait frames for the tab to draw). |
| `the gacha orders tab draws nothing of its own` / `the gacha orders tab draws the mod's own list` | Read, by reflection, what `ITab_GachaDraws` decided in `OnOpen`. |
| `another mod orders a {string} draw at the machine` / `another mod orders a golden token {string} draw at the machine` | `machine.billStack.AddBill(BillUtility.MakeNewBill(recipe))`. |
| `the order is a gacha draw order` | The machine's one order is a `Bill_GachaDraw`. |
| `a bill the game makes for the recipe {string} is not a gacha draw order` | `MakeNewBill` for that recipe is not a `Bill_GachaDraw`. |

### Custom steps, phase 12 (T073)

| Step | Must do |
|---|---|
| `the race of {string} has no market value listed for this scenario` | As the phase 8 swap, restored in an `AfterScenario`. |
| `I scroll the options' animal list to {string}` | |
| `I select the gacha machine` | Select it with the inspect pane open. |
| `I open the needs tab of {string}` | Select the colonist and open the Needs tab. |

The other steps in the new look scenarios come from phases 9 and 10. Extend the existing clean-up to
close the warning and the inspect tabs.

### Fixtures

No new saved fixture. `gacha-base` is still built by the steps, and rebuilt once in phase 9. The old
"existing colony with a machine" (US5-2) is made inside the scenario. The stand-in Bills tab patch and
the market value swaps live in the step code.

### Manual checks added (RimWorld 1.7)

12. **M12** With the creature mod that had the attackers switched on, open the options, Animals tab:
    those creatures are unticked. Creatures with no price say "left out: no market value". Tick one on
    and check it can come out.
13. **M13** Open the options. Each tier has its own second animal box, the arrival choice works with
    the mouse, the chances line shows only for the third choice, the note about usual values is there,
    and nothing needs scrolling. Change a second animal number, close, restart: it is kept.
14. **M14** With your bill menu mod on, open the machine's Bills tab, with that mod's switch on and
    then off. Add an order both ways and watch a colonist do it.
15. **M15** Build your first machine in an old colony: the warning appears and reads well. Load the
    save again: it doesn't come back.
16. **M16** Set animals to arrive stunned, then enraged, and draw with a colonist. The stunned animal
    stands still for a few seconds. The enraged one attacks, and calms down in time.
17. **M17** Do a few draws and look at the colonist's mood: "It's not gambling" is listed, with its
    description, and the number goes up with each draw.

### Ambiguities (second playtest build)

**Lead Developer, 2026-12-23:** 1 to 3 are settled in the spec's Clarifications. 1: the pull counts
and the mood stays. 2 and 3: as the tests read them.

1. **A draw whose payment is returned:** does it still count as a pull, and does the colonist keep the
   mood? The spec only says a replacement isn't a new pull. The tests assert neither.
2. **After the third replacement vanishes:** R17 and the data model say at most 3 replacements, and
   that the payment returns when nothing can replace the animal. The tests read the cap as the second
   case, so the payment is returned.
3. **Spec US5-11 speaks of the paid animal.** For a golden token draw the tests expect the token back
   (R17, "the same payment").
4. **Enraged and stunned chances** are a suggestion until question 18 is answered (p10 "US5-9").
5. contracts/test-hooks.md has no way to read which list the Bills tab draws; the step uses reflection.

## Options window additions (phase 13: C13, C14)

### Coverage

| Spec | Scenario |
|---|---|
| US5-15, FR-039: sort by tier, and back | us4 "US5-15" (first) |
| US5-15, FR-039: tier filter, with source and search | us4 "US5-15" (tier filter; with source and search; moved by hand) |
| US5-15: Include All and Exclude All unchanged | us4 "US5-15" (last) |
| US5-16, FR-040: defaults, one number at a time, 100 limit, 0 to 100, kept, reset | us3 "US5-16" (six) |
| US5-16: draws use the new numbers, other tiers unchanged | p10 "US5-16" (seven) |
| US5-16, FR-040: boxes only in the chance mode | looks "options-arrival-chance", "options-arrival-enraged-no-boxes", "options-tiers-and-chances"; manual M19 |

`loads-cleanly` is unchanged: these two add no defs or textures.

Not covered by any test: typing in the eight boxes and pressing the Sort and Tier buttons with the
mouse (M18, M19); a settings file edited by hand so that a tier's two numbers exceed 100 (T078's
repair: code review).

Run for T080: `gacha-us3-options`, `gacha-p10-arrivals`, `gacha-us4-pool`, `loads-cleanly`, and the
`@looks` states below.

### Look states added or changed

| State | `@looks` screenshot |
|---|---|
| Animals tab, default (Sort and Tier buttons) | `options-animals` (existing) |
| Animals tab sorted by tier | `options-animals-by-tier`, `options-animals-by-tier-bronze-to-silver` |
| Animals tab, one tier filtered | `options-animals-gold-only` |
| Chance mode: eight boxes, default numbers | `options-arrival-chance` (changed) |
| Another arrival option: no boxes | `options-arrival-enraged-no-boxes`, `options-tiers-and-chances` (neutral) |
| Stunned and enraged animals | `arrival-stunned`, `arrival-enraged` (changed: the sparkles covered the animal) |

The options pictures now reset to defaults first, so they no longer show 0% lucky chances.

### Custom steps (T080)

Changed:

| Step or code | Change |
|---|---|
| `every gacha option is at its default` | Also all eight arrival chances against `GachaDefaults.ArrivalChances`. |
| `I open the gacha mod options on the {string} tab` | Also put the new sort and tier filter back to their defaults. |
| `RefreshRows` (mod code, used by the list steps) | A changed sort or tier filter must count as a changed filter, and a pool change must refill the list. |
| Clean-up after each scenario | Put the list's source, search, sort and tier filter back, also when no window was opened. |

New. "The list" is `GachaSettingsWindow`'s filtered rows, read after `RefreshRows`; the window need
not be open. Expected rows are worked out in the step from `AnimalPool.All`, excluded animals included.

| Step | Must do or assert |
|---|---|
| `I set the animal list's sort to {string}` | `by tier` or `by mod and name`. Wait a few frames when the window is open. |
| `I set the animal list's tier filter to {string}` | `All`, `Bronze`, `Silver`, `Gold`, `Platinum`. Same wait. |
| `I set the animal list's source to {string}` | Set the window's source filter (and its label) to that source ID. |
| `I search the animal list for {string}` | Set the search text. |
| `the animal list shows every animal in the pool in the usual order` | Same entries, same order as `AnimalPool.All`. |
| `the animal list shows every animal in the pool from Bronze to Platinum, in the usual order inside each tier` | `AnimalPool.All` stably ordered by `tier`. |
| `the animal list shows exactly the animals of the {string} tier, in the usual order` | All sources, no search. Require at least one row. |
| `the animal list shows exactly the {string} animals from the source {string} whose name contains {string}` | All three filters, case ignored. Require at least one row. |
| `the animal list includes {string}` / `the animal list does not include {string}` | By race defName. |
| `I press Exclude All on the Animals tab` / `I press Include All on the Animals tab` | Run the same code the button runs, with the list's state as it is, then apply. Calling `SetSourceIncluded` from the step would not test the button: move the button's action into a method both can call. |
| `no pool choice was changed for an animal from another source than {string}` | Every key in `IncludeOverrides` belongs to that source. |
| `I scroll the options' animal list to the first {string} animal` | First row of that tier, as the existing scroll step does it. |
| `the {string} enraged chance is set to {int}%` / `the {string} stunned chance is set to {int}%` | The setter the box uses (it does the cutting to fit, not the window), then apply. Pass the number as given, also 150 and -5. |
| `the {string} enraged chance is {int}%` / `the {string} stunned chance is {int}%` | |
| `the enraged chances are {int}% for Bronze, {int}% for Silver, {int}% for Gold and {int}% for Platinum` / `the stunned chances are ...` | All four. |
| `over {int} arrival rolls in the {string} tier with the option {string} no animal is neutral` | `ArrivalRoll.Roll` never returns `Neutral`. |
| `I move the camera to the new animal` | Jump to the last new animal still spawned; wait a few frames. |

The existing step `over {int} arrival rolls ...` must roll with the saved chances, not the defaults.

### Manual checks added (RimWorld 1.7)

18. **M18** Options, Animals tab: press Sort and Tier with the mouse. Each button says what is
    picked, the list jumps to the top, and with all your mods on it still scrolls smoothly.
19. **M19** Options, pick "A chance of stunned or enraged": eight boxes appear. Type 70 for a tier's
    enraged and 50 for its stunned, then click elsewhere: the second becomes 30. Pick another arrival
    option: the boxes go. Pick the chance option again: your numbers are still there. Restart the game:
    still there.
20. **M20** Type a number in a box and close the window without clicking elsewhere: it is kept.

### Ambiguities (phase 13)

1. FR-039 doesn't say whether the Sort and Tier choices are kept after closing the window or
   restarting, or whether "Reset to defaults" changes them. Not tested.
2. FR-040 says the number "being set" is cut down. For a hand-edited settings file, where neither is
   being set, it doesn't say which of the two gives way. Not tested.

## Mods that start switched off (phase 15: C15)

Written before the code, from change request C15; nothing here has been run.

### Coverage

| Spec | Scenario |
|---|---|
| US5-17, FR-041: exactly four mods, any letter case, "_steam" ending | p15 "the list holds exactly the four mods" |
| US5-17: starts unticked, says why, never drawn, other mods unaffected | p15 "starts unticked and says why" |
| US5-17: the player's tick is kept; reset switches it off | p15 "the player's tick is kept" |
| US5-17: Include All | p15 "Include All for a listed mod" |
| US5-17: reason order (boss, attacks on sight, listed mod, no market value) | p15 "the listed mod's reason beats no market value" |
| Row in the options | looks "options-animals-mod-off-by-default" |
| The four real mods | manual M21 |

`loads-cleanly` is unchanged: no new defs or textures. Run for this phase: `gacha-p15-offmods`,
`gacha-us4-pool`, `gacha-p08-pool`, `loads-cleanly`, and the new `@looks` state.

### Hook needed

The list and its matching must be reachable and changeable from the steps, for example a
`public static readonly HashSet<string> OffByDefaultMods` (ignoring case) and a
`public static bool IsOffByDefault(string packageId)` in `AnimalPool`, which strips a trailing
"_steam" (ignoring case) and is what `MakeEntry`'s reason goes through. The pool must take the mod
from `race.modContentPack` at each rebuild, as it does now.

### Custom steps

| Step | Must do or assert |
|---|---|
| `the mods off by default are exactly {string}, {string}, {string} and {string}` | The list has 4 entries, and they are these, ignoring case. |
| `the package id {string} counts as off by default` / `... does not count as off by default` | `IsOffByDefault`. |
| `{string} counts as from a mod that is off by default for this scenario` | Require first: the animal is included with no reason. Note `race.modContentPack`, set it to this mod's own content pack, add that pack's `PackageId` to the list, apply. `AfterScenario`, pass or fail: put the pack back, remove the added id, `ResetToDefaults()`, apply. |
| `{string} is left out because its mod is off by default` | Not included, not in `Included(tier)`, reason reads "left out: its mod is off by default". |
| `I include all animals from the source of {string}` | `SetSourceIncluded(entry.sourceId, true)`, apply. |
| `the race of {string} has a fake comp that attacks on sight for this scenario` | Add a `FakeAttackProperties` with `alwaysHostile` true, apply. Remove it (and a list that was null) in an `AfterScenario`, then apply. |
| `the race of {string} has a fake boss setting for this scenario` | The same with a `FakeBossExtension` (`boss` true) on the race's `modExtensions`. |

`the race of {string} has no market value listed for this scenario` and the two "left out" checks for
bosses and attackers already exist. The steps' own `IsSpecialCase` (used by US4-1) should also count
a mod on the list, from the step's own copy of the four ids.

### Manual check

21. **M21** With the four mods on (ISEKAI needs its base mod) and default options, open the Animals
    tab and pick each of the four as the source: every creature is unticked and has a reason, and
    creatures with no other special case say "left out: its mod is off by default". Include All
    ticks them on. Saved choices are kept: a creature that was already a special case and was ticked on
    stays ticked. One that was ticked only by default now starts unticked, because only choices that
    differ from the default are saved.

## Ambiguities and contradictions

**Lead Developer, 2026-12-21, all settled:** 1, 5 and 6 are in the spec's Clarifications (the tests
stand as written). 2: T043 now runs `gacha-edge.feature`. 3: same 600-tick delay as a blocked draw
(data-model.md). 4: including or excluding one animal moved to T034, so the step can use it. 7:
accepted. 8: a wrong assumption shows up when the scenario runs; report it, don't work around it.
The missing hooks are now in contracts/test-hooks.md, and `Pickle/Fixtures/` is in `.gitignore`.

1. US4-1 says every animal is included by default; FR-022 and the edge cases say special cases are not. Tests follow FR-022.
2. tasks.md gives no task that runs `gacha-edge.feature`: T043 writes its steps, only T049 runs it. T043 should build and run it.
3. After a "jammed" draw the spec and data model set no retry delay (the 600 ticks is only for no room or empty tier), so a colonist would retry at once and repeat the message. Worth deciding.
4. US3 (Phase 5) reset has to restore pool choices, but the include and exclude methods are T037 (Phase 6). See the T035 table.
5. The spec calls the order "use golden token"; ui-and-text.md labels it "{Tier} tier draw (golden token)". Tests follow ui-and-text.md.
6. US2-5 reads as if the token orders appear when the colony owns a token; the UI contract lists them always. Tests expect them always.
7. No Keyed key names are given, so `loads-cleanly` doesn't check text keys. Messages and reasons are checked by their English text.
8. Assumed, not checked in game: Squirrel is Bronze, Cougar and Megaspider are Gold (spec table), Cougar's value is a whole number, and base game animals use package ID `ludeon.rimworld`.
