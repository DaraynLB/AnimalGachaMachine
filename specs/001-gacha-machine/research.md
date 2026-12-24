# Research: Animal Gacha Machine v1

Phase 0 of the plan. Each entry is a decision, the reason for it, and the alternatives we turned
down. The game's behaviour was checked on 2026-12-21 against the RimWorld 1.7 assembly (read only,
nothing copied) and the game's own `Data/*/Defs` with all DLCs. Nothing here has been run in game
yet; points marked **Verify** need a check in the first build phase that touches them.

## R1. Stone variants: how they are generated

- **Finding**: a building has one stuff slot and it is the metal, so each stone type needs its own
  ThingDef.
- **Decision**: one concrete XML def, `AGM_GachaMachine` (the granite one, also `Name=` so it can
  be a parent), plus a custom `PatchOperation` class, `PatchOperation_StoneVariants`, listed in
  `Patches/StoneVariants.xml`. It runs while the game's XML is still one document, finds every
  other stone block ThingDef, and appends for each one a small def:
  `<ThingDef ParentName="AGM_GachaMachine">` with its own `defName`
  (`AGM_GachaMachine_<stone defName>`), `label` and
  `<costList Inherit="False">` (500 of that block, 500 WoodLog, 500 Silver). It also appends each
  variant to `fixedBillGiverDefs` of our WorkGiverDef.
- **What counts as a stone block**: a non-abstract ThingDef whose `thingCategories`, its own or
  inherited, include `StoneBlocks` or a category under it. The stuff category `Stony` is too wide:
  it also covers jade. `MayRequire` attributes are copied to the variant. Repeated defNames are used
  once. All mods' XML is in the document before any patch runs, so load order doesn't matter,
  except for a stone that a later mod adds through its own patch (rare; that stone is missing from
  the list, nothing breaks).
- **Rationale**: the variants are then ordinary defs. The game makes their blueprints, frames,
  icons and hashes itself, and inheritance copies everything else. **No Harmony patch.**
- **Alternatives**: a Harmony prefix on `DefGenerator.GenerateImpliedDefs_PreResolve` that clones
  the ThingDef. That needs a patch applied from the Mod constructor and a hand-made deep copy;
  rejected under constitution II. Listing the stones in XML misses modded stones; rejected.
- **Labels**: the operation writes "gacha machine (<stone label>)". At startup the label is set
  again from Keyed text so translations work.

## R2. Build menu: stone first, then metal

- **Finding (changes how the clarified design is built)**: the vanilla build-menu drop-down
  (`Designator_Dropdown`) selects the chosen entry directly. It never calls that entry's
  `ProcessInput`, which is where the pick-your-material menu opens. With only the vanilla drop-down
  the player could pick the stone but **not the metal**: the game would silently use steel, or
  another metal it has 500 of. The customer asked to pick any metal (Q13).
- **Decision**: the variants still use a `DesignatorDropdownGroupDef`. At startup we find that
  drop-down in our category's public `AllResolvedDesignators` list and replace it with
  `Designator_GachaMachineDropdown : Designator_Dropdown`, holding the same elements. Its
  `ProcessInput` shows the stones (those on the map first) and then calls the chosen variant's own
  `ProcessInput`, which opens the normal metal menu.
- **Rationale**: subclassing keeps the build-copy button working, because it looks for
  `Designator_Dropdown`. No patch. If the drop-down isn't found, we log one warning and the vanilla
  one stays (stone choice, automatic metal).
- **Alternatives**: `specialDesignatorClasses` on the category (marks the entry as an order);
  metal in the drop-down and stone as stuff (same problem the other way round); both rejected.

## R3. A removed stone mod (the open point in the spec)

- **Decision**: solved cheaply. `BackCompatibility` holds a private list of
  `BackCompatibilityConverter`s that the game asks about any def name it can't find while loading a
  save. We add our own converter to it by reflection at startup. It turns a missing
  `AGM_GachaMachine_*` into `AGM_GachaMachine`, and does the same for the `Blueprint_`, `Frame_` and
  `Blueprint_Install_` forms. Everything else returns null.
- **Result**: the machine, its orders and its place on the map survive. It becomes the granite
  variant, so taking it apart gives granite. The game only asks when the mod list or build has
  changed, which is always the case here.
- **If the field is missing** after a game update: one warning, and the old behaviour (the machine
  is lost).
- **Not covered**: a machine whose *metal* came from a removed mod. The game itself gives it a
  default metal, as for any building.

## R4. Orders and the job

- **Decision**: use the vanilla bill system. `Building_GachaMachine : Building_WorkTable`, 8
  RecipeDefs (4 tiers × silver or token) with no products, one WorkGiverDef using
  `WorkGiver_DoBill`, and the vanilla `DoBill` job. Our parts:
  - `Bill_GachaDraw : Bill_Production`. `ShouldDoNow` is false while the tier is empty and
    `StatusString` says why. `CanFinishNow` is false if the tier is empty or there is no landing
    cell; it then also sets `nextTickToSearchForIngredients` about 600 ticks ahead, so nobody
    retries in a loop.
  - `RecipeWorker_GachaDraw`: does the draw (R5).
  - `ITab_GachaDraws : ITab_Bills`: overrides `FillTab`. Needed for two reasons:
    `BillUtility.MakeNewBill` can't be told to create our bill class, and the vanilla list hides an
    unavailable recipe, while FR-024 wants it shown greyed out with a reason. It still uses
    `BillStack.DoListing`, so bills look and behave as usual, copy and paste included.
- **If a plain `Bill_Production` gets in** (another mod's bill tool), the recipe worker still does
  the draw correctly, because the logic is in the worker.
- **"Do until you have X"** isn't offered: the recipes have no product. Forever and a count work.
- **Work type**: `BasicWorker` ("basic tasks": flicking switches and so on), on by default for
  everyone. No skill. Work amount 120 (about 2 seconds) of lever pulling.
- **Alternatives**: our own job and work giver (rebuilds hauling, reservations and bills for
  nothing); Handling as the work type (often one busy colonist); both rejected.

## R5. Paying only when an animal appears

- **Finding**: `JobDriver_DoBill` runs `CheckIfRecipeCanFinishNow` (our `CanFinishNow`) and then
  the finishing step, which calls `RecipeWorker.ConsumeIngredient` for each ingredient and then
  `RecipeWorker.Notify_IterationCompleted`.
- **Decision**: our worker's `ConsumeIngredient` does nothing. `Notify_IterationCompleted` picks an
  animal and a cell, generates and spawns the pawn, and **only then** destroys the ingredients. If
  generation throws (a broken modded animal), it logs once, tries up to 3 other picks, and if all
  fail puts the payment back next to the machine; the bill keeps its count.
- **Interrupted earlier**: the silver was only carried or put down, so it stays on the map.
- **Price changed during a job**: that draw charges what was carried (the price when it started).
  The next one uses the new price.

## R6. Prices as ingredients

- **Finding**: silver is a "small volume" material, so the default ingredient maths works in tenths
  and can round a price up by one.
- **Decision**: `IngredientValueGetter_PerItem` (value 1 per item), as in our Rescue Statue. When
  settings are applied, each silver recipe's ingredient count is set to its price and its label to
  "Bronze tier draw (75 silver)", and cached labels are cleared.
- **Price 0**: the vanilla search fails with a zero-count ingredient when there is no silver on the
  map, so for price 0 the recipe's ingredient list is emptied. The vanilla code accepts that.
- **Large payments**: silver stacks to 500, so a 1,500 draw is three stacks. The machine is
  impassable with no table surface, so the vanilla code puts the stacks on the floor at the
  interaction spot. **Verify** with a Platinum draw.

## R7. The animal pool

- **Decision**: built once at startup and again when settings are applied. One entry per race
  ThingDef where `race.Animal` is true and at least one PawnKindDef uses it. The kind is the one
  with the same defName as the race, otherwise the first. `race.Animal` already leaves out humans,
  mechanoids and Anomaly's entities.
- **Market value**: `race.BaseMarketValue`. **Source**: `race.modContentPack` (base game, DLC or
  mod), keyed by package id; null goes under "Unknown source".
- **Picking**: equal chance among the tier's included entries, with `Rand`.
- **Checked against the game's data (all DLCs, 107 animals with a price, 8 dryads without)**:

  | Tier (approved range) | Base game only | All DLCs |
  |---|---|---|
  | Bronze, under 150 | 15 | 34 |
  | Silver, 150 to under 300 | 23 | 35 |
  | Gold, 300 to under 1,000 | 22 | 35 |
  | Platinum, 1,000 and up | **1** (thrumbo) | **3** (hive queen, thrumbo, alpha thrumbo), **1** after the special cases below |

  Average value in the base game: Bronze about 78 (price 75), Silver 205 (price 200), Gold 436
  (price 450).
- **Problem found**: without animal mods, every Platinum draw is a thrumbo (value 4,000 for 1,500
  silver). That's a sure thing, not a gamble, and it can be farmed. This is a balance choice, so it
  goes to the customer (question 15). Our suggestion there: start Platinum at 600, which gives it 6
  animals in the base game (average value about 1,230) and 9 with all DLCs (about 1,040). The rest
  of Gold then averages about 365 to 375, so the prices would become Gold 350 and Platinum 1,000 to
  stay a little under the average. It's only default numbers in one constants class, so it
  doesn't hold up the build. Until she answers, the approved numbers stand.
- **Spec example corrected**: a cougar is worth 400 in 1.7, so it's Gold, not Silver.

## R8. Special-case animals

- **Decision**: left out by default, with the reason shown in the options:

  | Rule | Catches | Reason |
  |---|---|---|
  | `race.Dryad` | Ideology's 8 dryads, modded dryads | bound to a gauranlen tree |
  | `PawnKindDef.isBoss` | Odyssey's hive queen, modded bosses | a boss creature |
  | A mod extension on the race or its kind with a true `boss`, `isBoss` or `worldBoss` setting, read by field name | ISEKAI Monster Addon's 15 bosses (`Hito.IsekaiMonsterAddon.MonsterRules`), other mods that mark bosses this way | a boss creature |
  | defName in the named boss list: `IsekaiGrandBeast_Midhir`, `IsekaiGrandBeast_WhaleOfTheMist`, `IsekaiGrandBeast_Corcera`, `IsekaiArchangel_Common`, `IsekaiValkyrie_Common`, `IsekaiGoblin_King`, `IsekaiKobold_Queen` | Isekai Creatures' bosses, which carry no marker. `IsekaiGrandBeast_Midhir_Minion` stays in | a boss creature |
  | defName `AlphaThrumbo` | Odyssey's alpha thrumbo | appears only in its own quest |

- `AlphaThrumbo` and the named boss list are the only names in the code, as constitution IV allows
  for documented cases. A boss that another mod marks in none of these ways is included; the player
  can untick it.
- **Not special**: larva and locust (ordinary insects), and alphabeavers. Alphabeavers do arrive
  through an event, but are otherwise an ordinary tameable animal.
- A dryad that's ticked on has no market value, so it lands in Bronze.

**Creatures that attack on sight (question 16, answered 2026-12-21: off by default).**
The "On by default" option below was not taken. Short-range attackers count as attacking on sight
too, and a creature that is also a boss keeps the boss reason.

- Some creature mods give their creatures a comp that starts a manhunter state as soon as a person or
  colony animal is in sight. A drawn creature is wild, so the colonist at the lever can set it off,
  which breaks FR-010. Tamed ones may be exempt.
- Such a comp can have an `alwaysHostile` setting, but a creature with it off can still attack at
  short range (`aggroRangeCells`).
- We can't make them calm without patching another mod's behaviour, so they are a special case with
  their own reason text, found by reading the comp properties' fields by name, like the boss setting.
  Include All for the mod ticks them on.
- **Known limit**: Isekai Creatures' three metal slimes only flee, but are left out with the reason
  "attacks colonists on sight". Their comp has the same settings as the other slimes
  (`aggroRangeCells` 2); which creatures flee is a list of names inside that mod's code, not a
  setting the rule can read. The player can tick them on.

## R9. Making the animal

- **Decision**: `PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, faction: null, forceGenerateNewPawn: true))`,
  then `GenSpawn.Spawn`. No faction means wild. No mental state is started. Gender and age are the
  game's own random choice.
- **Babies**: animal life stages don't set a developmental stage, so they count as adult for the
  request and the default request includes babies and old animals. **Verify** with the many-draws
  test (SC-005). Not certain: the game's own age roll for animals may start above the baby stage
  for some species. **If the test shows no babies**, set `fixedBiologicalAge` in the request to an
  even random value from 0 to the race's life expectancy; FR-010 asks for any life stage.
- **Landing cell**: nearest cell in a widening circle around the machine (radius up to 30) that is
  in bounds, standable, not fogged, without a pawn, item or building, and reachable from the
  interaction cell.

## R10. Lucky drops and feedback

- **Decision**: two independent `Rand.Chance` rolls after the animal has spawned. The second animal
  is a fresh pick from the same tier. The token is placed with `GenPlace` near the machine.
- **Normal draw**: small burst of our own sparkle fleck, plus a message (`PositiveEvent`) naming
  the animal and tier. **Lucky**: a larger burst and glow, a one-shot sound (`Quest_Succeded`, base
  game), and a positive letter instead of the message. One letter covers both lucky drops.
- The sparkle fleck uses our own texture (artist) with base game shaders. No DLC defs.

## R11. Golden token

- **Decision**: `AGM_GoldenToken`, stack limit 25, no decay, market value **750**, `tradeability`
  Sellable, so traders buy it but never stock it. Not in quest rewards.
- **Rationale**: a token stands for a Platinum draw, so using it should beat selling it. At 1% it
  adds under 8 silver to a draw, so tokens can't be farmed for profit.

## R12. Machine look and size

- **Finding**: `AncientVendingMachine` is a base game def, 1×1, smashed. No DLC is involved.
- **Decision**: 1×1, not rotatable, new art, interaction cell to the south, no power.
- **No material tint**: stuffed buildings take their metal's colour. All variants must look alike,
  so at startup we fill `colorPerStuff` with white for every metal and set the icon colour to
  white. **Verify** on the map, in the build menu and on the frame.
- **Small-volume metals**: as with every building in the game, gold or silver as the metal costs
  ten times the count (5,000). Vanilla rule, left alone.

## R13. Options

- **Decision**: `ModSettings` stores only what differs from the defaults, keyed by race defName
  text. Unknown names are kept and ignored (FR-029), so they return with the mod. Saving the window
  applies the settings: rebuild the pool, update prices and labels.
- **Window**: two tabs, "Tiers and chances" and "Animals". The animal list draws only visible rows
  (SC-008) and has a source filter and a name search.
- **Ranges**: three start values. Each is kept at least 1 above the one before.

## R14. Harmony

- **Decision**: no patches in v1. The entry point creates one Harmony instance and calls
  `PatchAll()`, as in our other mods, so later features have one place for them. Harmony stays a
  dependency, as the PRD says.

## R15. Testing

- **Decision**: Pickle with one master test save built by the steps themselves, copied from the
  Rescue Statue's working setup. All game access goes through `OnMain(...)`. Chances are tested with
  the options at 0% and 100%, and with 1,000 rolls through the test hooks, without spawning 1,000
  animals.

---

# After the first playtest (2026-12-23)

Vanilla behaviour below was read from the game's code; "measured" was seen in the running game with
the mods involved. The design has since been built and its scenarios run (tasks.md, phases 8 to 12).
A returned payment also delays the order by 600 ticks.

## R16. No market value, and three more attackers (C3)

- **Finding (measured)**: the game shows a stand-in (1 silver) for a creature with no value listed,
  and other mods can raise it, so the shown value can't tell "worth little" from "nobody set one".
- **Decision**: the rule reads the race's own data. A race is a special case when
  `StatBaseDefined(StatDefOf.MarketValue)` is false, or the listed number is 0 or less. Inherited
  values count as listed, because XML inheritance is resolved before the defs are read.
- **Order of reasons**: dryad, boss, own quest, attacks on sight, listed mod (FR-041, added later), then no market value, so the more
  useful reason wins. The base game and DLCs have no other animal without a value than the dryads.
  **Verify** with all DLCs.
- **Named attackers**: three more third-party creatures start a frenzy on their first tick, and
  nothing in their data says so. They join the documented names in the code, with the attack-on-sight
  reason.
- **Not done**: treating a kind whose default faction is a permanent enemy as an attacker. Today it
  would only add creatures this rule already catches, and the game's insects belong to such a faction
  while the customer wants them in the pool.

## R17. A prize that vanishes (bug)

- **Finding (measured)**: some modded summoned creatures destroy themselves 8 to 10 ticks after they
  appear, without dying and without an error. Our check right after spawning passes, so the draw
  counted and the letter named an animal that was gone.
- **Decision**: watch each drawn animal for **60 ticks**. If it is `Destroyed` and not `Dead`, pick
  another from the same tier, leaving out the kinds that already vanished in this draw, spawn it the
  normal way (arrival option included), and post a message naming both. The replacement is watched
  too, up to 3 replacements. No new lucky rolls, no new pull counted, no second mood boost.
- **Nothing left to give**: if it stood for the paid animal, put the same payment back beside the
  machine; if it was the free second animal, only say so.
- **Only `Destroyed` counts.** A creature that is not spawned for a while (carried, or latched on to
  someone) or has died isn't replaced.
- **Announce at once, correct later**: the message or letter still comes with the animal. Holding it
  back for a second would delay every draw for a rare case.
- **Not saved**: a save made inside that one second loses the watch. The cost is one missing
  replacement; saving references to pawns that may be gone would risk load errors.

## R18. One record per colony (C5, C9)

- **Decision**: `GachaRecord : GameComponent` saves `totalPulls`, `pullsSinceToken` and
  `warningShown`, and holds R17's watch list (not saved). The game adds missing game components when
  a save is loaded, so existing colonies get one with zeros.
- **Ticking**: `GameComponentTick` returns at once when nothing is watched.
- **Removing the mod**: the game drops the unknown component with its usual message.

## R19. The warning pop-up (C5)

- **Decision**: `Building_GachaMachine.SpawnSetup`, when not loading, the machine is the player's,
  the game is being played, and `warningShown` is false: set it and open a `Dialog_MessageBox`. This
  covers machines built by colonists and in god mode.
- **Effect on tests**: the window pauses the game. The test set-up marks the warning as shown for
  every scenario that isn't about it, the master save build included.

## R20. How animals arrive (C6)

- **Stunned**: `pawn.stances.stunner.StunFor(466, null, addBattleLog: false)`. 7.77 seconds × 60.
- **Enraged**: `MentalStateDefOf.Manhunter`, `forced` and `forceWake`. It is the game's own state for
  an animal that attacks people and wears off by itself. If the game refuses, the animal is neutral
  and the text doesn't claim otherwise. `Berserk` is meant for people; `ManhunterPermanent` never
  ends; both rejected.
- **Chance**: one roll per animal: below the tier's chance is enraged, below twice the chance is
  stunned, otherwise neutral. The default numbers live in `GachaDefaults`; the player can change
  them in the options (C14, FR-040).
- **Default neutral** keeps constitution IV ("never hostile"); the other three are the player's
  choice, agreed with the customer and the owner.

## R21. The mood boost (C7)

- **Decision**: a ThoughtDef `AGM_NotGambling`, a plain `Thought_Memory`: `durationDays` 1,
  `stackLimit` 10, `stackedEffectMultiplier` 1, `baseMoodEffect` 1. Each memory ages by itself, and at
  10 the game renews the oldest. Given to the bill doer once the draw succeeded, null-safe all the
  way (a worker from another mod may have no mood).

## R22. Bills tab mods (C8), and the first Harmony patch

- **Finding (read from such a mod)**: it hooks a prefix into `ITab_Bills.FillTab` and draws its own
  window and switch there. Our tab overrides `FillTab` without calling the base, so the hook never
  runs. The same mod widens the size every `ITab_Bills` starts with, which our list then fills: that
  is why our window was so wide. Orders made there come from `BillUtility.MakeNewBill`, which gives a
  plain `Bill_Production`.
- **Tab**: when it opens, `ITab_GachaDraws` asks Harmony whether anyone has patched
  `ITab_Bills.FillTab`. If so, `FillTab` and `TabUpdate` call the base and draw nothing of ours; no
  mod is named. Otherwise nothing changes. Asked in `OnOpen`, not every frame, because the lookup is
  slow.
- **Orders**: one postfix on `BillUtility.MakeNewBill`: for a recipe with `GachaDrawExtension` the
  result becomes a `Bill_GachaDraw`. **Why a patch** (constitution II): the method picks the class
  from fixed recipe flags and offers no extension point. Swapping the bill after it was added was
  rejected, because the other mod already holds on to the first one. Applied by hand with
  `AccessTools` and a null check, one warning if it fails, from `Startup`.
- **Limit**: that mod's list shows an empty tier like any other order. It can be placed there, waits,
  spends nothing and shows our reason.
- **Verify** with the real mod in the `agm-bill-menu` setup (not in this repo), its switch on and off.
- **Not solved**: a panel in the customer's game that shows ten times the silver price. The price
  taken is right, and the mod that draws it isn't known.

## R23. Prices, chances and the token (C10, C11)

- **Decision**: new numbers in `GachaDefaults`; the XML defaults follow. `BogoChances` is an array by
  tier, saved as `bogoChanceBronze` and so on. The old single `bogoChance` in a playtester's settings
  file is ignored: that build was never released.
- **Token value 2,250**: half a Platinum draw, as before. At 1% it adds about 22 silver to a 100
  silver draw, so it can't be farmed.
- **Large payments**: a Platinum draw is now nine stacks of silver. The game looks through 200 cells
  around the interaction spot for room, so they fit in the open. **Verify** with a real colonist.
