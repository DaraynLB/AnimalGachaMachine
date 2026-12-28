---

description: "Task list for Animal Gacha Machine v1 (spec 001)"
---

# Tasks: Animal Gacha Machine v1

**Input**: Design documents from `specs/001-gacha-machine/`, built from `docs/PRD.md` (approved by the customer on 2026-12-20; scenarios approved 2026-12-21).

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/defs-contract.md, contracts/ui-and-text.md, contracts/test-hooks.md, quickstart.md

**Tests**: Constitution VI requires in-game tests. The **QA Analyst** writes the `.feature` files in `Pickle/Features/` before any code, from the scenario map in quickstart.md, and lists the custom steps they need in `specs/001-gacha-machine/qa-report.md`. The tasks below cover the **step code** the developer writes so those scenarios can run. Don't edit a `.feature` file: if a test looks wrong, report it to the Lead Developer.

**Organization**: grouped by user story. The developer is called one phase at a time.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: can run in parallel (different files, no dependency on unfinished tasks)
- **[Story]**: US1 to US4, from spec.md
- Paths are relative to the repo root `E:/RimWorldDev/AnimalGachaMachine/`
- "R" numbers are entries in research.md

## Rules that apply to every task

- RimWorld 1.7 only, `net10.0`, output to `Assemblies/`. No `LoadFolders.xml`.
- No Harmony patches in the mod (R14). If a task seems to need one, stop and report it.
- Def names come from contracts/defs-contract.md exactly; they are saved in players' games.
- Player-facing text comes from contracts/ui-and-text.md, as Keyed strings or Def text. No hard-coded English in C#.
- Default numbers live only in `GachaDefaults` (data-model.md). Def XML may repeat them only where the game needs a value; settings replace those at startup.
- Nothing is charged unless an animal has spawned (R5).
- Research points marked **Verify** haven't been tried in game. The task that covers one must check it in game, and record the result here.
- Pickle steps do all game access inside `OnMain(...)` (`E:/RimWorldDev/_studio/templates/pickle-steps/README.md`).
- Commit after each phase with the task IDs in the message. Never use `--no-verify`.

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: projects that build, and an empty mod that loads.

- [x] T001 Create `Source/AnimalGachaMachine.csproj` from `E:/RimWorldDev/RescueStatue/Source/RescueStatue.csproj` (namespace and assembly `AnimalGachaMachine`), including the post-build copy to the game's Mods folder. Delete `Source/.gitkeep`.
- [x] T002 [P] Create `Source/GachaTier.cs` (the enum in data-model.md "GachaTier") and `Source/GachaDefaults.cs` (every value in data-model.md "GachaDefaults", one constant or static array each, nothing else in the class).
- [x] T003 Create `Pickle/Steps/AnimalGachaMachineSteps.csproj` from `E:/RimWorldDev/RescueStatue/Pickle/Steps/RescueStatueSteps.csproj` (assembly `AnimalGachaMachine.Steps`, reference to `..\..\Assemblies\AnimalGachaMachine.dll`, output `..\Assemblies\`) and `Pickle/Steps/CommonSteps.cs` with the `OnMain` helper pattern.
- [x] T004 `dotnet build` both projects: 0 errors.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: the machine can be built in any stone and any metal, and the pool and settings exist. The riskiest parts of the design (R1, R2, R12) come first on purpose.

**⚠️ CRITICAL**: no user story work can begin until this phase is complete.

### Settings and pool

- [x] T005 [P] Create `Source/Settings/GachaSettings.cs` (`ModSettings`): the fields `prices`, `silverStart`, `goldStart`, `platinumStart`, `bogoChance`, `tokenChance`, `tierMoves` and `includeOverrides`, each following data-model.md `GachaSettings.prices`, `GachaSettings.silverStart`, `GachaSettings.goldStart`, `GachaSettings.platinumStart`, `GachaSettings.bogoChance`, `GachaSettings.tokenChance`, `GachaSettings.tierMoves` and `GachaSettings.includeOverrides`. `ExposeData` saves with `GachaDefaults` as the default values and repairs out-of-range numbers and null dictionaries after loading. Add `ResetToDefaults()`. Setters, not the window, enforce the rules, so steps and window share them.
- [x] T006 Create `Source/Pool/AnimalPool.cs`: `PoolEntry` with the fields in data-model.md "PoolEntry and AnimalPool", and static `AnimalPool` with `Rebuild(settings)`, `All`, `Included(tier)`, `EntryFor(race)` and `TryPick(tier, out entry)` (contracts/test-hooks.md). Which races and kinds qualify, value and source: R7. Sorting, `tierMoves` and `includeOverrides`: data-model.md. Special cases with their reason keys: the three rules in R8. Unknown defNames in the settings are ignored without a log line (FR-029).
- [x] T007 Create `Source/AnimalGachaMachineMod.cs` (`Mod`): loads `Settings`, and `ApplySettings()` rebuilds the pool (recipe prices are added in T021). It must do nothing before defs are loaded. `SettingsCategory` stays empty until T032.
- [x] T008 Create `Source/Startup.cs` (`[StaticConstructorOnStartup]`): one Harmony instance `daraynlb.animalgachamachine` with `PatchAll()` (R14), then the first `ApplySettings()`. T013, T014 and T042 add to it.

### The machine and its stone variants

- [x] T009 [P] Create `Source/Machine/Building_GachaMachine.cs` (`Building_WorkTable`, no state of its own) and `Source/GachaDefOf.cs` for the defs that exist so far (add later defs in the phase that creates them).
- [x] T010 [P] Create simple original placeholder textures `Textures/AnimalGachaMachine/GachaMachine.png`, `GoldenToken.png` and `Sparkle.png` (transparent background, nothing copied). Delete `Textures/.gitkeep`. The artist replaces them at the same paths.
- [x] T011 Create `Defs/ThingDefs_Buildings/GachaMachine.xml` with `AGM_GachaMachine` and the drop-down group `AGM_GachaMachineStones`, and `Defs/WorkGiverDefs/GachaMachine.xml` with `AGM_OperateGachaMachine`, as in contracts/defs-contract.md. Leave out the `recipes` and `inspectorTabs` entries until T017 and T020 create what they point to. Description text from the PRD. Delete `Defs/.gitkeep`.
- [x] T012 Create `Source/Stone/PatchOperation_StoneVariants.cs` and `Patches/StoneVariants.xml` exactly as R1 and contracts/defs-contract.md "Patches/StoneVariants.xml": one generated ThingDef per other stone block type and an entry in `fixedBillGiverDefs` for each. It resolves inherited `thingCategories`, copies `MayRequire`, skips repeated defNames, and returns true when there are no other stones. Delete `Patches/.gitkeep`.
- [x] T013 Create `Source/Stone/StoneVariants.cs`: `All` lists every machine def with its stone block (contracts/test-hooks.md). From `Source/Startup.cs`, set the translated labels (R1) and remove the metal tint (R12: `colorPerStuff` white for every metal, icon colour white).
- [x] T014 Create `Source/Stone/Designator_GachaMachineDropdown.cs` and swap it in from `Source/Startup.cs` as R2 describes: stones on the map first, then the variant's own `ProcessInput` for the metal menu. If the vanilla drop-down isn't found, one warning, and the vanilla one stays.
- [x] T015 Create `Languages/English/Keyed/AnimalGachaMachine.xml` with every string in contracts/ui-and-text.md, the special-case reasons (R8), the variant label and the tier names. Delete `Languages/English/Keyed/.gitkeep`.
- [x] T016 Create `Pickle/Steps/DefSteps.cs`, `Pickle/Steps/MasterBuild.cs`, `Pickle/Steps/MasterSaveSteps.cs` and `Pickle/Steps/LogCapture.cs` with the def, master-save and log steps in qa-report.md. Take the working master-save setup from `E:/RimWorldDev/RescueStatue/Pickle/Steps/` (R15). The "no golden token on the map" check must pass while `AGM_GoldenToken` doesn't exist yet (it arrives in T024). Each scenario starts from `ResetToDefaults()` and `ApplySettings()`, and never writes the player's settings file. Build, then run `loads-cleanly` and the def scenarios. **Verify**: a placed blueprint, frame and finished machine in marble and a metal other than steel cost the right materials and aren't tinted (R12), and the drop-down opens the metal menu (R2; if Pickle can't click it, check the designator's behaviour from a step and leave the clicking to manual check M1).
  - **Status (2026-12-21)**: `loads-cleanly` and `gacha-foundation` pass 10 of 10 (report `2026-12-21_171509`), with a master save left over from an earlier run. **Still open**: one run without it. On a first run the load step failed with "Fixture 'gacha-base' not found" (report `2026-12-21_171005`) because Pickle lists fixtures before the master is built; `MasterSaveSteps` now rescans that list. To check, delete `Pickle/Fixtures/gacha-base.rws` and `gacha-base.fingerprint.txt` from the deployed mod and run the two features (deleting them was not permitted in the unattended session).
  - **Verify R12 (checked)**: for marble with plasteel and granite with gold, the placed blueprint and frame need exactly 500 wood, 500 silver, 500 blocks and the metal (5,000 for gold). The finished machine's and frame's draw colour is white, and the blueprint keeps the vanilla blueprint colour. Not checked: how it looks on screen (these features take no screenshot of it), the menu icon, and a colonist building one (manual M1).
  - **Verify R2 (checked from a step)**: the drop-down opens one option per loaded stone block, and choosing marble opens a menu offering plasteel. Not checked: clicking with the mouse, the look and order of the menus, and placing from them (manual M1).

**Checkpoint**: the machine can be built with any stone and any metal, and the log is clean. Push the branch and open the draft PR.

---

## Phase 3: User Story 1 - Build the machine and draw an animal (Priority: P1) 🎯 MVP

**Goal**: a colonist pays a tier's price in silver, pulls the lever, and one random wild animal from that tier appears with sparkles and a message.

**Independent Test**: order one Bronze draw with silver on the map. Exactly the Bronze price is gone, and one wild, calm Bronze animal stands by the machine.

- [x] T017 [P] [US1] Create `Source/GachaDrawExtension.cs` (`tier`, `usesToken`), `Source/Machine/IngredientValueGetter_PerItem.cs` (as in `E:/RimWorldDev/RescueStatue/Source/IngredientValueGetter_PerItem.cs`) and `Defs/RecipeDefs/GachaDraws.xml` with the four silver recipes `AGM_Draw_*` from contracts/defs-contract.md. Add them to `recipes` in `Defs/ThingDefs_Buildings/GachaMachine.xml` and check the generated variants inherit them.
- [x] T018 [P] [US1] Create `Defs/Effects/Sparkle.xml` with the `AGM_Sparkle` fleck (R10; base game shader, no DLC defs).
- [x] T019 [US1] Create `Source/Machine/GachaDraw.cs`: `DrawResult` (data-model.md "One draw"), `TryFindLandingCell` (R9; radius from `GachaDefaults`), and `TryDraw(machine, tier, usedToken, out result)`, which picks, generates and spawns the animal (R9), retries up to 3 other picks when generation throws and logs once (R5), then shows the normal sparkle and message (contracts/ui-and-text.md "Results"). `TryDraw` takes no payment.
- [x] T020 [US1] Create `Source/Machine/Bill_GachaDraw.cs` (`Bill_Production`; `CanFinishNow` and the retry delay from R4) and `Source/Machine/ITab_GachaDraws.cs` (`ITab_Bills`; lists the recipes in `displayPriority` order, creates `Bill_GachaDraw`, draws bills with `BillStack.DoListing`, keeps copy and paste), with the order list and order creation in `Source/Machine/GachaOrders.cs` (contracts/test-hooks.md). Add the tab to `inspectorTabs` in `Defs/ThingDefs_Buildings/GachaMachine.xml`. Check that pasted and loaded bills are also `Bill_GachaDraw`.
- [x] T021 [US1] Create `Source/Machine/RecipeWorker_GachaDraw.cs` as in R5: `ConsumeIngredient` does nothing; `Notify_IterationCompleted` calls `TryDraw` and destroys the ingredients only on success. On failure the payment goes back beside the machine, the "jammed" message shows, the bill waits the retry delay before the next try, and the bill's repeat count is put back if the game has already lowered it. In `Source/AnimalGachaMachineMod.cs`, `ApplySettings()` now also sets each silver recipe's ingredient count and label from `prices` and clears cached labels (R6).
- [x] T022 [US1] Create `Pickle/Steps/DrawSteps.cs` with the US1 steps in qa-report.md: real bill and real colonist for payment, interruption, missing silver, repeat, blocked cells, walled-in machine, machine destroyed mid-draw, messages, and many draws for age and gender.
- [x] T023 [US1] Build, run the US1 scenarios plus `loads-cleanly`, and record the results here. **Verify**: a Platinum draw gathers three stacks of silver on the floor and charges exactly the price (R6); babies and both genders come out (R9, which also says what to do if no babies come out).
  - **Results (2026-12-21)**: `gacha-us1-draw` and `loads-cleanly` pass 20 of 20 (report `2026-12-21_172831`). The first run had 19 of 20: the destroyed-machine step counted the 125 silver the game leaves behind from the building itself (test step fixed in f601616; the mod was not at fault).
  - **Verify R6 (checked in part)**: a Platinum draw uses up exactly the price from several stacks. Not checked: how the stacks look gathered on the floor.
  - **Verify R9 (checked)**: the game's own age roll can't give some babies (squirrel), so the mod picks an even age from 0 to life expectancy. Babies and both genders came out in 300 draws. Only about 1.4% of squirrels are babies, so the 300-draw scenario can fail by chance about 1.6% of the time. Fixed 2026-12-23 by drawing until all have been seen, at most 1,000 draws.

**Checkpoint**: the mod is playable: build, pay, pull, animal.

---

## Phase 4: User Story 2 - Lucky drops and the golden token (Priority: P2)

**Goal**: a 10% chance of a free second animal and a 1% chance of a golden token, which buys a free draw from any tier.

**Independent Test**: at 100% second-animal chance, one draw gives two animals for one price. At 100% token chance a token appears, and spending it on a Platinum draw uses no silver.

- [x] T024 [US2] Create `Defs/ThingDefs_Items/GoldenToken.xml` with `AGM_GoldenToken` (contracts/defs-contract.md, R11; not in quest rewards or trader stock).
- [x] T025 [US2] Add the four `AGM_TokenDraw_*` recipes to `Defs/RecipeDefs/GachaDraws.xml` and to `recipes` in `Defs/ThingDefs_Buildings/GachaMachine.xml`; add new entries to `Source/GachaDefOf.cs`.
- [x] T026 [US2] In `Source/Machine/GachaDraw.cs`, add `RollLucky(settings)` (two independent rolls, using data-model.md `GachaSettings.bogoChance` and `GachaSettings.tokenChance`) and apply it in `TryDraw` after the first animal has spawned: second pick from the same tier, token placed near the machine (R10). If the second animal can't be made, the draw still succeeds with one and no letter claims otherwise.
- [x] T027 [US2] In `Source/Machine/GachaDraw.cs`, add the lucky result: bigger burst and glow, the sound from R10, and one positive letter instead of the message, in the three forms in contracts/ui-and-text.md. Check the sound def exists with no DLC.
- [x] T028 [US2] Check `Source/Machine/RecipeWorker_GachaDraw.cs` handles token payment the same way as silver: one token destroyed on success, returned on failure, lucky rolls included (FR-017).
- [x] T029 [US2] Create `Pickle/Steps/LuckySteps.cs` with the US2 steps in qa-report.md: chances at 0% and 100%, 1,000 calls to `RollLucky`, both drops at once, token draws, missing token, letters, and token save and load.
- [x] T030 [US2] Build, run the US2 scenarios plus `loads-cleanly`, and record the results here.
  - **Results (2026-12-21)**: `gacha-us2-lucky` (9) and `loads-cleanly` (4) pass, 14 of 14 (report `2026-12-21_173433`); the 14th is an unrelated scenario that the `loads-cleanly` filter also matches. Rerun with the US1 scenarios, whose draw and payment code changed: 29 of 29 pass (report `2026-12-21_173558`). Still by hand: the size of the lucky burst, the glow and the sound (M2).

**Checkpoint**: lucky drops and tokens work at the default settings.

---

## Phase 5: User Story 3 - Tune tiers, prices and chances (Priority: P3)

**Goal**: prices, ranges, chances and single animals' tiers can be changed in the mod options and take effect at once.

**Independent Test**: change the Gold price, move one animal to Platinum and raise where Gold starts. The next draws use the new price, the moved animal comes only from Platinum, and the others are sorted again.

- [x] T031 [US3] Create `Source/Settings/GachaSettingsWindow.cs` with the tab frame and the "Tiers and chances" tab from contracts/ui-and-text.md: price and start value per tier, both chances as percentages, included animals per tier, and Reset to defaults with a confirmation. Number fields go through the `GachaSettings` setters, and typing a number isn't interrupted by clamping halfway. Include the small Platinum note (FR-031, change request C2) and its text in `Languages/English/Keyed/AnimalGachaMachine.xml`.
- [x] T032 [US3] In `Source/AnimalGachaMachineMod.cs`, show the window from `DoSettingsWindowContents`, set `SettingsCategory`, and call `ApplySettings()` when settings are written on closing (FR-025).
- [x] T033 [US3] In `Source/AnimalGachaMachineMod.cs`, handle price 0 in `ApplySettings()` by emptying the recipe's ingredient list, and restore it when the price goes up again (R6). A job already under way charges what was carried (R5).
- [x] T034 [US3] In `Source/Settings/GachaSettings.cs`, add the methods for moving an animal to a tier and back to Auto, following data-model.md `GachaSettings.tierMoves`; the tier buttons in T038 use them. Also add the method that includes or excludes one animal (`GachaSettings.includeOverrides`), which the US3 reset scenario needs.
- [x] T035 [US3] Create `Pickle/Steps/SettingsSteps.cs` with the US3 steps in qa-report.md: change prices, ranges, chances and moves through `Settings` and `ApplySettings()`, a price of 0, a value on a boundary, ranges kept in order, reset, and a Scribe round trip on a temporary file.
- [x] T036 [US3] Build, run the US3 scenarios plus `loads-cleanly`, and record the results here.
  - **Results (2026-12-21)**: `gacha-us3-options` (9) and `loads-cleanly` (4) pass, 14 of 14 (report `2026-12-21_180316`); the 14th is an unrelated scenario that the filter also matches. Not checked: how the options window looks and how typing in it behaves (no scenario opens it, manual M4).
  - **On hold after phase 5** (owner, 2026-12-21). Until phase 6: a player can't move or see single animals (T038); a tier emptied by changed ranges can still be ordered, with nothing spent and no explanation (T039); the Platinum note points to the Platinum start value, not the "Animals tab" of contracts/ui-and-text.md, so switch it to the contract text with T038.

**Checkpoint**: every number can be tuned without a restart.

---

## Phase 6: User Story 4 - Choose which animals are in the pool (Priority: P4)

**Goal**: include or exclude animals by source or one by one. An empty tier can't be ordered and says why.

**Independent Test**: exclude a whole source and tick one animal back on. In 500 picks from its tier nothing else from that source comes out, and the ticked animal does.

- [x] T037 [US4] In `Source/Settings/GachaSettings.cs`, add including and excluding a whole source (one animal is in T034), following data-model.md `GachaSettings.includeOverrides`. Include All also ticks that source's special cases (contracts/ui-and-text.md).
- [x] T038 [US4] In `Source/Settings/GachaSettingsWindow.cs`, add the "Animals" tab from contracts/ui-and-text.md: source drop-down, Include All, Exclude All, name search, and a list that draws only the visible rows (R13, SC-008), each with tick box, icon, name, value, tier button, moved mark and special-case reason.
- [x] T039 [US4] In `Source/Machine/Bill_GachaDraw.cs`, make `ShouldDoNow` false and `StatusString` give the reason while the tier is empty. In `Source/Machine/ITab_GachaDraws.cs`, grey out both orders of an empty tier with the reason (FR-024, R4).
- [x] T040 [US4] Create `Pickle/Steps/PoolSteps.cs` with the US4 steps in qa-report.md: sources, include and exclude, 500 picks with `TryPick`, empty tier with a waiting order, special cases left out, an unknown animal name in the options, and the choices kept after a Scribe round trip.
- [x] T041 [US4] Build, run the US4 scenarios plus `loads-cleanly`, and record the results here.
  - **Results (2026-12-21)**: `gacha-us4-pool` (8) and `loads-cleanly` (4) pass, 13 of 13 (report `2026-12-21_184149`); the 13th is an unrelated scenario that the filter also matches. Not checked: how the Animals tab and the greyed orders look and behave, and scrolling with many animals (manual, and the look check before the playtest).

**Checkpoint**: all four stories work.

---

## Phase 7: Polish & Cross-Cutting Concerns

- [x] T042 Create `Source/Stone/MissingStoneConverter.cs` as in R3 (variant, blueprint, frame and install-blueprint names; null for everything else) and register it from `Source/Startup.cs` by reflection, null-checked, with one warning if the field is gone.
- [x] T043 Create `Pickle/Steps/EdgeSteps.cs` with the remaining edge-case steps in qa-report.md, including asking the converter for an unknown variant name. Build, run `gacha-edge.feature` plus `loads-cleanly`, and record the results here.
  - **Results (2026-12-21)**: `gacha-edge` and `loads-cleanly` pass, 8 of 8 (report `2026-12-21_190033`). The first run failed on one test line that asked for a reinstall blueprint the game never makes (the machine can't be minified); the QA Analyst confirmed and removed it.
- [x] T044 Create `Pickle/Steps/LookSteps.cs` with the steps `Pickle/Features/looks.feature` needs for the look states in quickstart.md, with the camera zoomed in on the machine. Effects must still be visible when the screenshot is taken.
- [x] T045 Commit the artist's textures over the placeholders in `Textures/AnimalGachaMachine/` once the customer has approved them. Adjust `drawSize` in `Defs/ThingDefs_Buildings/GachaMachine.xml` if the art needs it (the artist suggests `drawSize` (1.4, 1.4) with `drawOffset` (0, 0, 0.17) for round 1), and run `loads-cleanly`. **Ready to do:** she approved round 2 on 2026-12-21 (turned machine, token with glints, sparkle).
  - **Results (2026-12-21)**: round 2 art is in. The machine uses `drawSize` (1.4, 1.4) and `drawOffset` (0, 0, 0.17), as in the artist's round 2 sheet; the token and sparkle keep their sizes. Build clean; `loads-cleanly` passes 5 of 5 (report `2026-12-21_191412`).
- [x] T046 If the customer's answer to question 15 changes the Platinum numbers: update `Source/GachaDefaults.cs`, the ingredient counts in `Defs/RecipeDefs/GachaDraws.xml`, and the tables in data-model.md and spec.md. If she keeps them, tick this off with a note.
  - **Note (2026-12-21)**: she kept the approved numbers, so nothing changed. The note she asked for in the options is part of T031.
- [x] T047 Check loading with the base game only (no DLC) and with all DLCs: no errors or warnings from our mod (SC-001). Record both runs here.
  - **Results (2026-12-21)**: `loads-cleanly` passes 4 of 4 with the base game only (report `2026-12-21_190124`) and with all DLCs (report `2026-12-21_190213`). The first all-DLC run had 3 base-game XML errors because `setup-repro.ps1` lists the DLCs alphabetically; with them in the game's order it is clean.
- [x] T048 [P] Update `README.md` and the technical sections of `docs/PRD.md` (platform, dependencies, the vending machine look needing no DLC) with a dated note. Update `CLAUDE.md`, whose look question is settled (R12).
- [x] T049 Run every scenario (quickstart.md "Run", step 3) and the `@looks` capture, and record the results here.
  - **Results (2026-12-21)**: 66 of 68 pass, all `@looks` captures included (screenshots not yet reviewed). **Open:** US1-3 (Bronze) and US1-10 fail, also on rerun: a creature mod's monsters can be in the Bronze pool, and they turn hostile when a colonist comes near. Needs a decision: leave such creatures out by default, or keep them and run these scenarios against a controlled pool (question 16); findings and what each answer means for the build are at the end of research.md R8.
  - **After the review fixes (2026-12-21)**: 65 of 68. US2-1 failed too, for the same reason: it passes or fails depending on whether the random draw gives one of those monsters. Code and security reviews approve.
  - **Look check before the first playtest (2026-12-21, main)**: 13 states, all match the approved art (report `2026-12-21_201658`).
  - **Look check (2026-12-21)**: 13 states, the machine, token and sparkle match the approved round 2 art, with correct size and position and no metal tint. One flaw found and fixed: the build button icon stuck out above its button (`uiIconScale` 0.72); `@looks` 13 of 13 and `loads-cleanly` pass after it (reports `2026-12-21_193937`, `2026-12-21_194051`). Not captured: the note on the Animals tab saying why a special case is left out, and a colonist using the lever (manual).
  - **Full run after T051 (2026-12-21)**: 73 of 73 pass (report `2026-12-21_200820`). This settles the two failing runs above: question 16 is answered and built. The options screenshots (both tabs) were looked at again, and the machine idle; all as expected.
- [x] T050 [US4] Change request C1: in `Source/Pool/AnimalPool.cs`, also leave out as boss creatures the animals another mod marks as bosses and the named ones (R8), and write the C1 steps in `Pickle/Steps/PoolSteps.cs` (qa-report.md). Run with `gacha-us4-pool` and against creature mods with their own bosses. Results 2026-12-21: `gacha-us4-pool` 10 of 10 and `loads-cleanly` passed. With the creature mods loaded, 6 of 6 checks passed: their bosses are left out, a boss's minion and ordinary animals stay in, and a boss can still be ticked on.
- [x] T051 [US4] Question 16: in `Source/Pool/AnimalPool.cs`, also leave out the creatures their mod makes attack on sight, short-range attackers included, found by the comp properties' field names (R8), with no creature named in the code. A boss keeps the boss reason. Add the reason text to `Languages/English/Keyed/AnimalGachaMachine.xml` and contracts/ui-and-text.md, and write the Q16 steps in `Pickle/Steps/PoolSteps.cs` (qa-report.md "Question 16"). Run `gacha-us4-pool`, `gacha-us1-draw` and `loads-cleanly` with the normal mod list, then the real ISEKAI checks (`agm-isekai-bosses` harness), and record the results here. US1-3 and US1-10 must pass unchanged; this unblocks T049. Results 2026-12-21: `gacha-us4-pool` 15 of 15, `gacha-us1-draw` 15 of 15 (US1-3 and US1-10 unchanged), `loads-cleanly` passed, and the ISEKAI harness 10 of 10. With those mods loaded the rule leaves out 315 creatures (241 from the Monster Addon, 74 from Isekai Creatures); 3 of them are metal slimes, which their mod makes flee rather than attack.

---

# Second playtest build (added 2026-12-23, branch `playtest-2`)

Input: spec.md, Clarifications "after the first playtest" and User Story 5; research.md R16 to R23.
The rules at the top still apply, except that R22's one Harmony patch is allowed. The QA Analyst
updates the tests **before** phase 8 starts: new scenarios for User Story 5 and C3, and the existing
ones whose numbers or steps change (default prices and chances, the token's value, `RollLucky` and
`BogoChance` by tier). Each phase runs only its own scenarios, the existing files it touches, and
`loads-cleanly`.

## Phase 8: Prices, chances and the pool (C3, C10, C11)

**Goal**: the new default numbers, a second animal chance per tier, and creatures with no market value
off by default.

- [x] T052 [US3] In `Source/GachaDefaults.cs`, the new prices and `BogoChances` by tier. The same prices in `Defs/RecipeDefs/GachaDraws.xml` (labels and counts), and market value 2250 in `Defs/ThingDefs_Items/GoldenToken.xml` (R23).
- [x] T053 [US3] In `Source/Settings/GachaSettings.cs`, replace `BogoChance` with `BogoChanceOf(tier)` and `SetBogoChance(tier, chance)`, saved per tier as in R23, reset and repaired like the other options. `GachaDraw.RollLucky(settings, tier)` uses the draw's tier.
- [x] T054 [US3] In `Source/Settings/GachaSettingsWindow.cs`, the "Second animal (%)" column in place of the old slider, and the note about usual values (FR-038, contracts/ui-and-text.md). Leave room for the arrival choice (T066).
- [x] T055 [US4] In `Source/Pool/AnimalPool.cs`, the "no market value" special case, read from the race's own data, and the three named attackers, in the order of reasons in R16. New reason text in the Keyed file.
- [x] T056 Update and add the step code for this phase in `Pickle/Steps/` as qa-report.md says. Build, run this phase's scenarios plus `gacha-foundation`, `gacha-us2-lucky`, `gacha-us3-options`, `gacha-us4-pool` and `loads-cleanly`, and record the results here. **Verify** (R16): with all DLCs only the dryads have no market value. **Done** 2026-12-23: foundation 5/5, p08-pool 6/6, us1-draw 15/15, us2-lucky 9/9, us3-options 10/10 (after correcting one scenario whose set-up zeroed the chances it then checked), us4-pool 15/15, loads-cleanly 5/5. All DLCs active; no base-game or DLC animal is left out for having no market value (R16).
- [x] T057 **Verify** (R23): run the Platinum payment scenario (US1-3) at 4,500: nine stacks are gathered and exactly the price is used up. Passed (the scenario checks several stacks and the exact amount).

**Checkpoint**: open the draft PR.

## Phase 9: The colony record: warning, mood and counter (C5, C7, C9)

**Goal**: the pop-up on the first machine, +1 mood for the puller, and the pull counts.

- [x] T058 [US5] Create `Source/GachaRecord.cs` (R18; data-model.md "GachaRecord", the watch list comes in T063) with `Current`, null-safe when no game is running.
- [x] T059 [US5] In `Source/Machine/GachaDraw.cs`, count a successful draw once in the record. In `Source/Machine/Building_GachaMachine.cs`, add the two lines to the inspect text (no blank lines, or the game complains).
- [x] T060 [US5] In `Source/Machine/Building_GachaMachine.cs`, the first-machine pop-up (R19), with the customer's text word for word in the Keyed file.
- [x] T061 [US5] Create `Defs/ThoughtDefs/NotGambling.xml` (R21, contracts/defs-contract.md), add it to `Source/GachaDefOf.cs`, and give it to the colonist in `RecipeWorker_GachaDraw.Deliver` after a successful draw.
- [x] T062 [US5] Step code as qa-report.md says. First make the shared set-up and the master save build mark the warning as shown, or the pop-up pauses every existing scenario. Build, run this phase's scenarios plus `gacha-us1-draw` and `loads-cleanly`, and record the results here. **Done** 2026-12-23: p09-record 12/12, us1-draw 15/15, loads-cleanly 5/5.

## Phase 10: What comes out: vanished prizes and arrivals (playtest bug, C6)

**Goal**: the player always has the prize the text named, and can choose how animals arrive.

- [x] T063 [US5] In `Source/GachaRecord.cs` and `Source/Machine/GachaDraw.cs`, watch, replace and pay back as R17 says. Reuse the draw's own picking and spawning, leaving out the kinds that vanished. `RecipeWorker_GachaDraw.Deliver` passes on what was paid (def and count) before it is used up. If the machine is gone, return the payment at the animal's last cell instead of drawing again.
- [x] T064 [US5] Create `Source/Machine/Arrival.cs` (data-model.md "ArrivalMode and Arrival", R20): `ArrivalRoll.Roll(mode, tier)` and applying the result to a spawned animal. A refused enraged state counts as neutral. Used for first, second and replacement animals; fill `DrawResult.arrivals`.
- [x] T065 [US5] In `Source/Machine/GachaDraw.cs`, the stunned and enraged texts and the vanished-prize messages (contracts/ui-and-text.md "Results").
- [x] T066 [US5] `ArrivalMode` in `Source/Settings/GachaSettings.cs` (saved, reset, repaired) and the choice with its line of chances in `Source/Settings/GachaSettingsWindow.cs`.
- [x] T067 [US5] Step code as qa-report.md says. Build, run this phase's scenarios plus `gacha-us1-draw`, `gacha-us2-lucky`, `gacha-edge` and `loads-cleanly`, and record the results here. **Done** 2026-12-23: p10-arrivals 22/22, us1-draw 15/15, us2-lucky 9/9, edge 3/3, loads-cleanly 5/5.
- [x] T068 [US5] Lead Developer: run the real creature check in the `agm-playtest-bugs` setup (outside this repo): a creature that removes itself, ticked on, is replaced; the reported attackers are off by default. Record the results here without naming the mods. **Done** 2026-12-23: 4/4 passed. No animal without a market value is included by default; the reported vanishing summon and attackers are all left out, each with a reason; two different self-removing creatures, ticked on and drawn, were each replaced, with the message; a paid draw with nothing else to give returned the silver.

## Phase 11: Bills tab mods (C8)

**Goal**: a mod that replaces the game's Bills tab works on the machine, and its orders follow our rules.

- [x] T069 [US5] Create `Source/Machine/DrawBillPatch.cs` and apply it from `Source/Startup.cs` (R22): the postfix on `BillUtility.MakeNewBill`, null-checked, one warning if it can't be applied.
- [x] T070 [US5] In `Source/Machine/ITab_GachaDraws.cs`, hand `FillTab` and `TabUpdate` to the base when `ITab_Bills.FillTab` is patched, asked in `OnOpen` (R22).
- [x] T071 [US5] Step code as qa-report.md says. Build, run this phase's scenarios plus `gacha-us4-pool` (empty tier), the orders `@looks` states and `loads-cleanly`, and record the results here. **Done** 2026-12-23: p11-billtab 8/8, us4-pool 15/15, looks orders states (`looks.feature:54`, `:63`, `:74`) 3/3 with screenshots as expected, loads-cleanly 5/5.
- [x] T072 [US5] Lead Developer: run the real-mod check in the `agm-bill-menu` setup (outside this repo), with that mod's switch on and off: the compact window and the switch show, an order placed there is a `Bill_GachaDraw`, and an empty tier's order waits with its reason. Look at the screenshots. Record the results here. **Done** 2026-12-23: 3/3. Switch on: the compact window and switch show, an order added by the mod's own add path is a gacha order, is paid once and draws from its tier; an empty tier's order waits with its reason and spends nothing. Switch off: the plain tab shows and its order is a gacha order. As R22 says, the mod's add list does not grey out an empty tier.

## Phase 12: Finish

- [x] T073 Step code for the new look states in `Pickle/Steps/LookSteps.cs` (quickstart.md). **Done** 2026-12-23: `@looks` 20/20 pass (report `2026-12-23_112436`).
- [x] T074 [P] Update `README.md` for the arrival option and the new special case.
- [x] T075 Code and security review, fixes, then every scenario and `loads-cleanly` with the base game only and with all DLCs. Record the results here and merge. **Review done** 2026-12-23: code review approve, security review no issues; minor fixes in 9d855b4 (p10-arrivals 22/22, us2-lucky 9/9, loads-cleanly 5/5). **Full runs** 2026-12-23: 129/129 with all DLCs (report `2026-12-23_152027`) and with the base game only (report `2026-12-23_152744`). Merged in PR #3. C13 and C14 (approved 2026-12-23) follow on their own branch before T076.

## Phase 13: Options window additions (C13, C14)

**Goal**: sort and filter the animal list by tier; change the stunned and enraged chances.

- [x] T077 [US5] `Source/Settings/GachaSettingsWindow.cs`: a "Sort" button (by mod and name, or by tier) and a "Tier" filter on the Animals tab (FR-039). Include All and Exclude All are unchanged.
- [x] T078 [US5] `Source/Settings/GachaSettings.cs`: per-tier enraged and stunned chances (defaults `GachaDefaults.ArrivalChances`), saved, reset and repaired; together at most 100% per tier. `Source/Machine/Arrival.cs` uses them.
- [x] T079 [US5] `Source/Settings/GachaSettingsWindow.cs`: the eight number boxes, shown only in the chance mode (FR-040), replacing the fixed line of percentages.
- [x] T080 [US5] Step code, build, run the options, arrivals and pool scenarios, the options `@looks` states and `loads-cleanly`; record the results here. **Run** 2026-12-23: us4-pool 20/20 (report `2026-12-23_154246`), p10-arrivals 29/29 (`2026-12-23_154416`), loads-cleanly 5/5 (`2026-12-23_154625`), all of `looks.feature` 24/24 (`2026-12-23_154643`), us3-options 15/16 (`2026-12-23_154117`). The one us3-options failure was a test fault (it expected 90% where FR-040 cuts to 85%), since fixed by the QA Analyst: us3-options 16/16 (`2026-12-23_154938`). `looks.feature` then 23/24 (`2026-12-23_155055`): a modded animal ended up in its addon's own state (`HitoMonsterHunterPermanent`) instead of Manhunter, so the message had no enraged warning; `Arrival.Apply` and the manhunter step now accept any aggressive state. After that: p10-arrivals 29/29 (`2026-12-23_155551`), loads-cleanly 5/5 (`2026-12-23_155753`), `looks.feature:217` 1/1 (`2026-12-23_155810`; the animal is drawn at random, so this does not show that the same creature was drawn again).

**Full runs on the branch** (2026-12-23): base game only 151/151 (report `2026-12-23_161504`). All DLCs
(report `2026-12-23_160406`): every committed scenario passed except US5-9 "a chance of stunned or
enraged follows the tier" (Platinum 152 enraged, 217 stunned in 1,000 rolls; allowed 160 to 242). The
run's two other failures were a temporary scenario left in the deployed mod folder, since deleted.
Rerun of `gacha-p10-arrivals.feature` with all DLCs: 28/29, US5-9 again (Platinum 223 enraged, 156
stunned, report `2026-12-23_161302`). The other Platinum samples of these runs are 185 to 216, and the
roll is `Rand.Range(0, 100)` against the tier's number. Not merged until this was settled.

**Settled** (2026-12-23): the roll is right and the test's bounds were too narrow. A temporary probe
in the game with all DLCs, once inside US5-9 itself, rolled Platinum 3 x 2,000 batches of 1,000: means 199
to 200, standard deviation 12.3 to 12.9 (independent rolls give 200 and 12.65), 2 to 6 batches of 2,000
outside 160 to 242, and nothing patches the game's random numbers. A correct build failed the scenario in
about 0.5% of runs. Two failures in a row is still very unlikely, and no other cause was found. The QA
Analyst confirmed the test was wrong: US5-9, US5-16 and US2-4 now use 10,000 rolls with bounds of 5
standard deviations, a stricter check of the percentages. If one of them fails again, treat it as real.

**Full runs after that**: all DLCs 151/151 (report `2026-12-23_165007`); base game only 150/151 (report
`2026-12-23_170426`), where US1-4 drew no baby in 300 squirrels (the known 1.5% chance, R9 above). That step now
draws until it has seen all four, at most 1,000; `gacha-us1-draw.feature` then 15/15 with all DLCs (report
`2026-12-23_172142`) and with the base game only (`2026-12-23_172421`). Both full runs also list one failure
from the leftover temporary probe scenario in the deployed mod folder; it isn't in the repo.

## Phase 14: Look check and second playtest build

- [x] T076 Look check on `main`: every state in quickstart.md. Record the results here. Then the second playtest build. **Look check** (2026-12-23): 24 states, all match the approved art and the spec; `@looks` 24/24 (report `2026-12-23_172840`). The second playtest build was then uploaded to the unlisted playtest item.

## Phase 15: Mods that start switched off (C15)

**Goal**: every creature from a listed mod starts unticked and says why (FR-041, User Story 5
scenario 17). Tests: `gacha-p15-offmods.feature` and one `@looks` state (qa-report.md).

- [x] T081 [US5] `Source/Pool/AnimalPool.cs`: the list of four package ids (matched ignoring case and a trailing "_steam"), and the reason after boss, quest only and attacks on sight, before no market value. New reason text in the Keyed file. Saved choices are untouched.
- [x] T082 [US5] Step code as qa-report.md says. Build, run this phase's scenarios plus `gacha-us4-pool`, `gacha-p08-pool`, the new `@looks` state and `loads-cleanly`, and record the results here. **Run** 2026-12-23: p15-offmods 5/5 (report `2026-12-23_192729`), us4-pool all passed (`2026-12-23_192813`), p08-pool 6/6 (`2026-12-23_192944`), loads-cleanly 5/5 (`2026-12-23_193027`). The new `@looks` state is run with the look check (T083).
- [x] T083 [US5] Review, full runs (base game only and all DLCs), look check, then the third playtest build. Record M21's result here if the real mods are run. The playtest notes say that listed mods' creatures switch off even if they were on before. **Review** 2026-12-23: code review approve (minor fixes made), security review no issues. **Full runs** 2026-12-23: 157/157 with the base game only (report `2026-12-23_193425`) and with all DLCs (report `2026-12-23_194229`). **Look check** 2026-12-23 on `main`: 25 states, all match the approved art and the spec (report `2026-12-23_195244`; the enraged animal had left the frame there, recaptured in `2026-12-23_195503`). M21 (the real mods) was not run; it is in the playtest notes. Third playtest build uploaded.
- [x] T084 [US5] At release: the Steam page text (`docs/steam-workshop-description.txt`, and `About/About.xml` where it lists special cases) names the listed mods as off by default and asks players to report others. Done 2026-12-27 on `release-1.0.0`, with the version set to 1.0.0.

---

## Dependencies & Execution Order

- **Second playtest build**: phase 8, 9, 10, 11, 12 in that order. T063 needs T058; T064 and T066 can be built side by side.
- **Setup → Foundational → US1**, strictly in that order.
- **US2** needs US1's `TryDraw`, bill and recipe worker.
- **US3** needs US1. T031 shows both chances, which only have an effect after US2.
- **US4** needs US1 and US3's window frame (T031, T032) and tier-move methods (T034).
- **Polish**: T042 needs only Phase 2. T045 waits for art approval and T046 for the customer's answer; neither holds up other tasks. T047 and T049 come last.
- **Art** can start now, alongside the build: the three texture paths in T010.

### Parallel opportunities

- Phase 2: T005, T009 and T010 together.
- US1: T017 and T018 together.
- US2: none worth splitting; T025 to T028 build on each other.
- US3: T034 alongside T033 (different files).
- US4: T039 alongside T038 (different files).
- Polish: T048 alongside anything.

### Parallel example: Phase 2

```text
T005 Source/Settings/GachaSettings.cs
T009 Source/Machine/Building_GachaMachine.cs, Source/GachaDefOf.cs
T010 Textures/AnimalGachaMachine/*.png
```

---

## Implementation Strategy

**MVP**: Phases 1 to 3. That is a working machine with silver draws at the default prices.

**Then** one story per developer call, each ending with its own scenarios and `loads-cleanly` passing. Nothing goes to the customer before all phases, both reviews, the full test run and the look check are done.

**If a Verify point fails**, stop that task and report it to the Lead Developer with what the game did. Don't work around it with a Harmony patch.
