using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorld;
using UnityEngine;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// Brings the game into each state Pickle/Features/looks.feature takes a picture of (tasks T044 and T073).
    /// All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class LookSteps
    {
        // Frames for the camera and windows to settle. The game stays paused, so nothing fades.
        private const int SettleFrames = 10;

        // Where the materials lie: inside the cleared test area, well west of the machines.
        private const int MaterialsMinX = 72;
        private const int MaterialsMaxX = 89;
        private const int MaterialsZ = 84;
        private const int MaterialsPerKind = 500;

        // A row of the options' animal list, and how many rows to keep above the moved animal.
        private const float AnimalRowHeight = 30f;
        private const int RowsAbove = 6;

        private static bool opened;

        // The race whose market value is taken off for this scenario, and its own list of stats.
        private static ThingDef swappedRace;
        private static List<StatModifier> swappedStats;

        // ====================================================================================
        // Things on the map
        // ====================================================================================

        [Given("a gacha machine blueprint and frame of {string} blocks and {string} metal stand at \\({int}, {int}) and \\({int}, {int})")]
        public Task BlueprintAndFrame(PickleContext ctx, string stoneName, string metalName, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                ThingDef stone = RequireThingDef(ctx, stoneName);
                ThingDef metal = RequireThingDef(ctx, metalName);
                StoneVariant variant = StoneVariants.All.FirstOrDefault(v => v.stone == stone);
                ctx.Require(variant != null, $"there is no gacha machine for {stoneName}");
                ThingDef def = variant.machine;

                GenConstruct.PlaceBlueprintForBuild(def, RequireCell(ctx, map, x1, z1), map, Rot4.North, Faction.OfPlayer, metal);

                var frame = (Frame)ThingMaker.MakeThing(def.frameDef, metal);
                frame.SetFactionDirect(Faction.OfPlayer);
                GenSpawn.Spawn(frame, RequireCell(ctx, map, x2, z2), map);
            });
        }

        [Given("materials for the gacha machine lie on the map")]
        public Task Materials(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                var defs = new List<ThingDef> { ThingDefOf.WoodLog, ThingDefOf.Silver };
                defs.AddRange(StoneVariants.All.Select(v => v.stone));
                defs.Add(ThingDefOf.Steel);
                defs.Add(ThingDefOf.Plasteel);

                var cell = new IntVec3(MaterialsMinX, 0, MaterialsZ);
                foreach (ThingDef def in defs)
                {
                    for (int left = MaterialsPerKind; left > 0; left -= def.stackLimit)
                    {
                        Thing thing = ThingMaker.MakeThing(def);
                        thing.stackCount = def.stackLimit;
                        ctx.Require(cell.InBounds(map), "no room for the materials");
                        GenSpawn.Spawn(thing, cell, map);
                        if (++cell.x > MaterialsMaxX)
                        {
                            cell.x = MaterialsMinX;
                            cell.z++;
                        }
                    }
                }
            });
        }

        [When("a free {string} draw happens at the machine")]
        public async Task FreeDraw(PickleContext ctx, string tier)
        {
            // Some effects are only made where the camera is looking.
            await ctx.WaitFrames(SettleFrames);
            await OnMain(() =>
            {
                bool known = Enum.TryParse(tier, out GachaTier t);
                ctx.Require(known, $"there is no tier \"{tier}\"");

                // Only the draw's own animals may be on the map.
                TestState.For(ctx);
                ctx.Require(GachaDraw.TryDraw(DrawSteps.Machine(ctx), t, false, out DrawResult _), $"a free {tier} draw failed");
            });
        }

        // ====================================================================================
        // Build menu
        // ====================================================================================

        [When("I open the build menu at the gacha machine's entry")]
        public async Task OpenBuildMenu(PickleContext ctx)
        {
            await OnMain(() =>
            {
                RequireMap(ctx);
                opened = true;
                Designator_GachaMachineDropdown entry = Entry(ctx);
                Find.MainTabsRoot.SetCurrentTab(MainButtonDefOf.Architect, false);

                FieldInfo panels = AccessTools.Field(typeof(MainTabWindow_Architect), "desPanelsCached");
                FieldInfo selected = AccessTools.Field(typeof(MainTabWindow_Architect), "selectedDesPanel");
                ctx.Require(panels != null && selected != null, "the Architect menu's categories can't be reached");
                object misc = ((IEnumerable)panels.GetValue(MainButtonDefOf.Architect.TabWindow)).Cast<ArchitectCategoryTab>()
                    .FirstOrDefault(p => p.def == GachaDefOf.AGM_GachaMachine.designationCategory);
                ctx.Require(misc != null, "the Architect menu has no category for the gacha machine");
                selected.SetValue(MainButtonDefOf.Architect.TabWindow, misc);

                ctx.Assert(entry.Visible, "the gacha machine's build menu entry is hidden");
            });
            await ctx.WaitFrames(SettleFrames);
        }

        [When("I click the gacha machine's build menu entry")]
        public async Task ClickBuildEntry(PickleContext ctx)
        {
            await OnMain(() =>
            {
                Entry(ctx).ProcessInput(new Event());
                KeepMenuOpen(ctx, 320f);
            });
            await ctx.WaitFrames(SettleFrames);
        }

        // ====================================================================================
        // Orders tab
        // ====================================================================================

        [When("I open the orders tab of the gacha machine")]
        public async Task OpenOrdersTab(PickleContext ctx)
        {
            await OnMain(() =>
            {
                Building_GachaMachine machine = DrawSteps.Machine(ctx);
                Select(machine);
                InspectTabBase tab = InspectPaneUtility.OpenTab(typeof(ITab_GachaDraws));
                ctx.Assert(tab is ITab_GachaDraws, "the orders tab did not open");
            });
            await ctx.WaitFrames(SettleFrames);
        }

        /// <summary>What the tab's Add bill button does, which only a mouse can press.</summary>
        [When("I open the machine's add bill list")]
        public async Task OpenAddBillList(PickleContext ctx)
        {
            await OnMain(() =>
            {
                ctx.Require(Find.Selector.SingleSelectedThing is Building_GachaMachine, "the gacha machine is not selected");
                MethodInfo options = AccessTools.Method(typeof(ITab_GachaDraws), "Options");
                ctx.Require(options != null, "the orders tab's list was not found");
                InspectTabBase tab = InspectTabManager.GetSharedInstance(typeof(ITab_GachaDraws));
                Find.WindowStack.Add(new FloatMenu((List<FloatMenuOption>)options.Invoke(tab, null)));

                // Beside the tab, so both are in the picture.
                KeepMenuOpen(ctx, 440f);
            });
            await ctx.WaitFrames(SettleFrames);
        }

        // ====================================================================================
        // Golden token
        // ====================================================================================

        [When("I move the camera to the golden token")]
        public async Task CameraToToken(PickleContext ctx)
        {
            await OnMain(() => Find.CameraDriver.JumpToCurrentMapLoc(Token(ctx).Position));
            await ctx.WaitFrames(SettleFrames);
        }

        [When("I select the golden token")]
        public async Task SelectToken(PickleContext ctx)
        {
            await OnMain(() => Select(Token(ctx)));
            await ctx.WaitFrames(SettleFrames);
        }

        // ====================================================================================
        // Mod options
        // ====================================================================================

        [When("I open the gacha mod options on the {string} tab")]
        public async Task OpenOptions(PickleContext ctx, string tabName)
        {
            await OnMain(() =>
            {
                ctx.Require(tabName == "Tiers and chances" || tabName == "Animals", $"the options have no \"{tabName}\" tab");
                bool animals = tabName == "Animals";
                AnimalGachaMachineMod mod = LoadedModManager.GetMod<AnimalGachaMachineMod>();
                ctx.Require(mod != null, "the mod is not loaded");

                FieldInfo tab = OptionsField(ctx, "tab");
                tab.SetValue(null, Enum.Parse(tab.FieldType, animals ? "Animals" : "Tiers"));
                OptionsField(ctx, "sourceFilter").SetValue(null, null);
                OptionsField(ctx, "search").SetValue(null, "");
                OptionsField(ctx, "sortByTier").SetValue(null, false);
                OptionsField(ctx, "tierFilter").SetValue(null, null);
                if (animals)
                {
                    ScrollToMovedAnimal(ctx);
                }

                opened = true;
                Find.WindowStack.Add(new UnsavedModSettingsDialog(mod));
            });
            await ctx.WaitFrames(SettleFrames);
        }

        [When("I scroll the options' animal list to {string}")]
        public async Task ScrollToAnimal(PickleContext ctx, string animal)
        {
            await OnMain(() =>
            {
                ctx.Require(Find.WindowStack.Windows.OfType<UnsavedModSettingsDialog>().Any(), "the mod options are not open");
                ThingDef race = RequireThingDef(ctx, animal);
                ScrollTo(ctx, e => e.race == race, $"{animal} is not in the options' list");
            });
            await ctx.WaitFrames(SettleFrames);
        }

        [When("I scroll the options' animal list to the first {string} animal")]
        public async Task ScrollToTier(PickleContext ctx, string tier)
        {
            await OnMain(() =>
            {
                ctx.Require(Find.WindowStack.Windows.OfType<UnsavedModSettingsDialog>().Any(), "the mod options are not open");
                ctx.Require(Enum.TryParse(tier, out GachaTier wanted), $"there is no tier \"{tier}\"");
                ScrollTo(ctx, e => e.tier == wanted, $"no {tier} animal is in the options' list");
            });
            await ctx.WaitFrames(SettleFrames);
        }

        /// <summary>
        /// As the swap in PoolSteps, but lasting until the scenario ends, so the options can be
        /// pictured with it.
        /// </summary>
        [Given("the race of {string} has no market value listed for this scenario")]
        public Task NoMarketValue(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                ThingDef race = RequireThingDef(ctx, animal);
                ctx.Require(swappedRace == null, "a market value is already taken off a race");
                ctx.Require(race.statBases != null && race.statBases.Any(m => m.stat == StatDefOf.MarketValue),
                    $"{animal} lists no market value to begin with");

                swappedStats = race.statBases;
                swappedRace = race;
                race.statBases = race.statBases.Where(m => m.stat != StatDefOf.MarketValue).ToList();
                StatDefOf.MarketValue.Worker.TryClearCache();
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        [AfterScenario(null)]
        public Task RestoreMarketValue(PickleContext ctx)
        {
            if (swappedRace == null)
            {
                return Task.CompletedTask;
            }

            return OnMain(() =>
            {
                swappedRace.statBases = swappedStats;
                swappedRace = null;
                swappedStats = null;
                StatDefOf.MarketValue.Worker.TryClearCache();
                AnimalGachaMachineMod.Settings.ResetToDefaults();
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        // ====================================================================================
        // The machine's panel and the colonist's needs
        // ====================================================================================

        [When("I select the gacha machine")]
        public async Task SelectMachine(PickleContext ctx)
        {
            await OnMain(() =>
            {
                Select(DrawSteps.Machine(ctx));

                // The panel itself, with no tab left open over it from before.
                InspectPane().OpenTabType = null;
            });
            await ctx.WaitFrames(SettleFrames);
        }

        [When("I open the needs tab of {string}")]
        public async Task OpenNeedsTab(PickleContext ctx, string name)
        {
            await OnMain(() =>
            {
                Pawn pawn = RequireMap(ctx).mapPawns.FreeColonistsSpawned.FirstOrDefault(p => p.LabelShort == name);
                ctx.Require(pawn != null, $"there is no gacha worker \"{name}\"");
                Select(pawn);
                InspectTabBase tab = InspectPaneUtility.OpenTab(typeof(ITab_Pawn_Needs));
                ctx.Assert(tab is ITab_Pawn_Needs, "the needs tab did not open");
            });
            await ctx.WaitFrames(SettleFrames);
        }

        // ====================================================================================
        // Cleaning up
        // ====================================================================================

        /// <summary>Closes what a look step opened, so it can't reach the next scenario.</summary>
        [AfterScenario(null)]
        public Task CloseWhatWasOpened(PickleContext ctx)
        {
            if (!opened)
            {
                return Task.CompletedTask;
            }

            opened = false;
            return OnMain(() =>
            {
                if (Find.WindowStack == null)
                {
                    return;
                }

                foreach (Window window in Find.WindowStack.Windows
                    .Where(w => w is FloatMenu || w is UnsavedModSettingsDialog).ToList())
                {
                    Find.WindowStack.TryRemove(window, false);
                }

                if (Current.ProgramState == ProgramState.Playing)
                {
                    InspectPane().OpenTabType = null;
                    Find.Selector.ClearSelection();
                    Find.MainTabsRoot.EscapeCurrentTab(false);
                }
            });
        }

        // ====================================================================================
        // Helpers (main thread)
        // ====================================================================================

        private static IInspectPane InspectPane() => (IInspectPane)MainButtonDefOf.Inspect.TabWindow;

        private static void Select(Thing thing)
        {
            opened = true;
            Find.Selector.ClearSelection();
            Find.Selector.Select(thing, false, false);
            Find.MainTabsRoot.SetCurrentTab(MainButtonDefOf.Inspect, false);
        }

        /// <summary>
        /// A menu opens at the mouse and closes itself when the mouse is far away. Nobody holds the
        /// mouse in a test run, so it is told to stay, at a fixed place above the bottom left.
        /// </summary>
        private static void KeepMenuOpen(PickleContext ctx, float x)
        {
            FloatMenu menu = Find.WindowStack.Windows.OfType<FloatMenu>().LastOrDefault();
            ctx.Assert(menu != null, "no menu opened");
            opened = true;
            menu.vanishIfMouseDistant = false;
            menu.windowRect.x = x;
            menu.windowRect.y = Mathf.Max(0f, UI.screenHeight - 200f - menu.windowRect.height);
        }

        private static Designator_GachaMachineDropdown Entry(PickleContext ctx)
        {
            Designator_GachaMachineDropdown entry = GachaDefOf.AGM_GachaMachine.designationCategory.AllResolvedDesignators
                .OfType<Designator_GachaMachineDropdown>().FirstOrDefault();
            ctx.Assert(entry != null, "the build menu entry is not the mod's drop-down");
            return entry;
        }

        private static Thing Token(PickleContext ctx)
        {
            Thing token = RequireMap(ctx).listerThings.ThingsOfDef(RequireThingDef(ctx, "AGM_GoldenToken")).FirstOrDefault();
            ctx.Require(token != null, "there is no golden token on the map");
            return token;
        }

        private static FieldInfo OptionsField(PickleContext ctx, string name)
        {
            FieldInfo field = AccessTools.Field(typeof(GachaSettingsWindow), name);
            ctx.Require(field != null, $"the options window has no field \"{name}\"");
            return field;
        }

        /// <summary>Scrolls the list so that an animal moved by hand, with its mark, is in sight.</summary>
        private static void ScrollToMovedAnimal(PickleContext ctx)
        {
            ScrollTo(ctx, e => e.movedByHand, null);
        }

        /// <summary>
        /// Scrolls the animal list to the first row that matches. No match fails with
        /// <paramref name="missing"/>, or leaves the list at the top when that is null.
        /// </summary>
        private static void ScrollTo(PickleContext ctx, Predicate<PoolEntry> match, string missing)
        {
            // Filter now: the window scrolls back to the top when it filters by itself.
            MethodInfo refresh = AccessTools.Method(typeof(GachaSettingsWindow), "RefreshRows");
            ctx.Require(refresh != null, "the options window's list can't be filled");
            refresh.Invoke(null, null);

            var rows = (List<PoolEntry>)OptionsField(ctx, "rows").GetValue(null);
            int row = rows.FindIndex(match);
            ctx.Require(row >= 0 || missing == null, missing);
            OptionsField(ctx, "scrollPosition").SetValue(null, new Vector2(0f, Mathf.Max(0, row - RowsAbove) * AnimalRowHeight));
        }

        /// <summary>
        /// The game's own mod options window, except that closing it writes nothing: a test must
        /// not overwrite the player's settings file.
        /// </summary>
        private sealed class UnsavedModSettingsDialog : Dialog_ModSettings
        {
            public UnsavedModSettingsDialog(Mod mod) : base(mod)
            {
            }

            public override void PreClose()
            {
            }
        }
    }
}
