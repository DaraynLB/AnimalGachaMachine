using System;
using System.Collections.Generic;
using System.Linq;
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
    /// The load checks, machine defs, build menu, default options and animal pool (tasks T016; see
    /// specs/001-gacha-machine/qa-report.md). All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class DefSteps
    {
        // ====================================================================================
        // Load checks
        // ====================================================================================

        [Then("the texture {string} exists")]
        public Task TextureExists(PickleContext ctx, string path)
        {
            return OnMain(() => ctx.Assert(ContentFinder<Texture2D>.Get(path, false) != null, $"no texture at \"{path}\""));
        }

        [Then("no warnings involving Animal Gacha Machine were logged while the game started")]
        public Task NoOwnStartupWarnings(PickleContext ctx)
        {
            return OnMain(() =>
            {
                if (StartupLogSnapshot.StartupLines == null)
                {
                    StartupLogSnapshot.Take();
                }

                List<string> failing = LogRule.Check(ctx, "startup", StartupLogSnapshot.StartupLines);
                ctx.Assert(failing.Count == 0, "logged while the game started:\n" + string.Join("\n", failing));
            });
        }

        // ====================================================================================
        // Options
        // ====================================================================================

        [Given("the gacha options are at their defaults")]
        public Task OptionsAtDefaults(PickleContext ctx)
        {
            return OnMain(() =>
            {
                AnimalGachaMachineMod.Settings.ResetToDefaults();
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        [Then("the default price per draw is {int} for Bronze, {int} for Silver, {int} for Gold and {int} for Platinum")]
        public Task DefaultPrices(PickleContext ctx, int bronze, int silver, int gold, int platinum)
        {
            return OnMain(() =>
            {
                var expected = new[] { bronze, silver, gold, platinum };
                IReadOnlyList<int> actual = AnimalGachaMachineMod.Settings.Prices;
                ctx.Assert(actual.SequenceEqual(expected), $"the prices are {string.Join(", ", actual)}");
            });
        }

        [Then("by default Silver starts at {int}, Gold at {int} and Platinum at {int}")]
        public Task DefaultStarts(PickleContext ctx, int silver, int gold, int platinum)
        {
            return OnMain(() =>
            {
                GachaSettings s = AnimalGachaMachineMod.Settings;
                ctx.Assert(s.SilverStart == silver && s.GoldStart == gold && s.PlatinumStart == platinum,
                    $"the tiers start at {s.SilverStart}, {s.GoldStart} and {s.PlatinumStart}");
            });
        }

        [Then("by default the second animal chance is {int}% for Bronze, {int}% for Silver, {int}% for Gold and {int}% for Platinum")]
        public Task DefaultSecondChances(PickleContext ctx, int bronze, int silver, int gold, int platinum)
        {
            return OnMain(() =>
            {
                GachaSettings s = AnimalGachaMachineMod.Settings;
                var expected = new[] { bronze, silver, gold, platinum };
                var tiers = new[] { GachaTier.Bronze, GachaTier.Silver, GachaTier.Gold, GachaTier.Platinum };
                ctx.Assert(tiers.Select((t, i) => Mathf.Approximately(s.BogoChanceOf(t), expected[i] / 100f)).All(ok => ok),
                    "the second animal chances are " + string.Join(", ", tiers.Select(t => s.BogoChanceOf(t).ToString())));
            });
        }

        [Then("by default the golden token chance is {int}%")]
        public Task DefaultTokenChance(PickleContext ctx, int token)
        {
            return OnMain(() =>
            {
                float actual = AnimalGachaMachineMod.Settings.TokenChance;
                ctx.Assert(Mathf.Approximately(actual, token / 100f), $"the golden token chance is {actual}");
            });
        }

        // ====================================================================================
        // Animal pool
        // ====================================================================================

        [Then("every animal race loaded is in the pool exactly once, with its source")]
        public Task EveryAnimalOnce(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<ThingDef> races = DefDatabase<PawnKindDef>.AllDefsListForReading
                    .Select(k => k.race)
                    .Where(r => r?.race != null && r.race.Animal)
                    .Distinct()
                    .ToList();
                ctx.Require(races.Count > 0, "no animal race is loaded");

                List<string> missing = races.Where(r => AnimalPool.All.Count(e => e.race == r) != 1).Select(r => r.defName).ToList();
                ctx.Assert(missing.Count == 0, "not in the pool exactly once: " + string.Join(", ", missing));
                ctx.Assert(AnimalPool.All.Count == races.Count, $"the pool has {AnimalPool.All.Count} entries for {races.Count} animal races");

                List<string> wrong = AnimalPool.All
                    .Where(e => e.race.modContentPack != null && e.sourceId != e.race.modContentPack.PackageId)
                    .Select(e => $"{e.race.defName} ({e.sourceId})").ToList();
                ctx.Assert(wrong.Count == 0, "wrong source: " + string.Join(", ", wrong));
                ctx.Attach("pool", string.Join("\n", AnimalPool.All.Select(e => $"{e.race.defName}: {e.marketValue}, {e.tier}, {e.sourceId}, included {e.included}")));
            });
        }

        [Then("every animal in the pool is in the tier its market value gives")]
        public Task TiersByValue(PickleContext ctx)
        {
            return OnMain(() =>
            {
                GachaSettings s = AnimalGachaMachineMod.Settings;
                var wrong = new List<string>();
                foreach (PoolEntry e in AnimalPool.All)
                {
                    float value = e.race.BaseMarketValue;
                    GachaTier byValue = value >= s.PlatinumStart ? GachaTier.Platinum
                        : value >= s.GoldStart ? GachaTier.Gold
                        : value >= s.SilverStart ? GachaTier.Silver
                        : GachaTier.Bronze;
                    if (!e.movedByHand && e.tier != byValue)
                    {
                        wrong.Add($"{e.race.defName} ({value}) is {e.tier}");
                    }

                    foreach (GachaTier tier in (GachaTier[])Enum.GetValues(typeof(GachaTier)))
                    {
                        bool listed = AnimalPool.Included(tier).Contains(e);
                        if (listed != (e.included && e.tier == tier))
                        {
                            wrong.Add($"{e.race.defName}: the {tier} list {(listed ? "has" : "lacks")} it");
                        }
                    }
                }

                ctx.Assert(wrong.Count == 0, string.Join("\n", wrong));
            });
        }

        [Then("{string} is in the pool and included")]
        public Task InPoolAndIncluded(PickleContext ctx, string name)
        {
            return OnMain(() =>
            {
                PoolEntry entry = AnimalPool.EntryFor(RequireThingDef(ctx, name));
                ctx.Assert(entry != null, $"{name} is not in the pool");
                ctx.Assert(entry.included, $"{name} is in the pool but left out ({entry.specialReasonKey})");
            });
        }

        [Then("no human or mechanoid is in the pool")]
        public Task NoHumanOrMechanoid(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<string> wrong = AnimalPool.All
                    .Where(e => e.race.race.Humanlike || e.race.race.IsMechanoid)
                    .Select(e => e.race.defName).ToList();
                ctx.Assert(wrong.Count == 0, "in the pool: " + string.Join(", ", wrong));
            });
        }

        // ====================================================================================
        // Machine defs
        // ====================================================================================

        [Then("there is one gacha machine for every stone block type loaded, and no other")]
        public Task OneMachinePerStone(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<ThingDef> stones = StoneBlocks();
                List<ThingDef> machines = Machines(ctx);
                IReadOnlyList<StoneVariant> variants = StoneVariants.All;
                ctx.Attach("stones-and-machines", string.Join("\n", variants.Select(v => $"{v.stone.defName}: {v.machine.defName} \"{v.machine.label}\"")));

                ctx.Assert(variants.Count == stones.Count && machines.Count == stones.Count,
                    $"{stones.Count} stone block types, {machines.Count} machine defs, {variants.Count} variants");
                List<string> missing = stones.Where(s => variants.Count(v => v.stone == s) != 1).Select(s => s.defName).ToList();
                ctx.Assert(missing.Count == 0, "no single machine for: " + string.Join(", ", missing));
                ctx.Assert(machines.All(m => variants.Count(v => v.machine == m) == 1), "a machine def is missing from StoneVariants.All");
            });
        }

        [Then("every gacha machine costs {int} wood, {int} silver, {int} of its own stone block and {int} of a metal")]
        public Task Costs(PickleContext ctx, int wood, int silver, int stone, int metal)
        {
            return OnMain(() =>
            {
                Machines(ctx);
                foreach (StoneVariant v in StoneVariants.All)
                {
                    List<ThingDefCountClass> cost = v.machine.costList;
                    bool ok = cost != null && cost.Count == 3
                        && cost.Count(c => c.thingDef == ThingDefOf.WoodLog && c.count == wood) == 1
                        && cost.Count(c => c.thingDef == ThingDefOf.Silver && c.count == silver) == 1
                        && cost.Count(c => c.thingDef == v.stone && c.count == stone) == 1;
                    ctx.Assert(ok, $"{v.machine.defName} costs {string.Join(", ", cost?.Select(c => $"{c.count} {c.thingDef?.defName}") ?? new string[0])}");
                    ctx.Assert(v.machine.costStuffCount == metal, $"{v.machine.defName} needs {v.machine.costStuffCount} of its material");
                    ctx.Assert(v.machine.stuffCategories?.Count == 1 && v.machine.stuffCategories[0] == StuffCategoryDefOf.Metallic,
                        $"{v.machine.defName}'s material isn't Metallic only");
                }
            });
        }

        [Then("the gacha machine can be made from {string}")]
        public Task CanBeMadeFrom(PickleContext ctx, string stuff) => CheckStuff(ctx, stuff, true);

        [Then("the gacha machine can't be made from {string}")]
        public Task CantBeMadeFrom(PickleContext ctx, string stuff) => CheckStuff(ctx, stuff, false);

        private static Task CheckStuff(PickleContext ctx, string stuffName, bool allowed)
        {
            return OnMain(() =>
            {
                ThingDef stuff = RequireThingDef(ctx, stuffName);
                bool actual = GenStuff.AllowedStuffsFor(RequireThingDef(ctx, "AGM_GachaMachine")).Contains(stuff);
                ctx.Assert(actual == allowed, $"the gacha machine {(actual ? "can" : "can't")} be made from {stuffName}");
            });
        }

        [Then("the gacha machine needs no research")]
        public Task NoResearch(PickleContext ctx)
        {
            return OnMain(() =>
            {
                foreach (ThingDef machine in Machines(ctx))
                {
                    foreach (ThingDef def in new[] { machine, machine.frameDef, machine.blueprintDef })
                    {
                        ctx.Assert(def != null, $"{machine.defName} has no frame or blueprint");
                        ctx.Assert(def.researchPrerequisites == null || def.researchPrerequisites.Count == 0, $"{def.defName} needs research");
                    }
                }
            });
        }

        [Then("every gacha machine is a 1 by 1 Misc building that needs no power")]
        public Task SizeCategoryPower(PickleContext ctx)
        {
            return OnMain(() =>
            {
                foreach (ThingDef m in Machines(ctx))
                {
                    ctx.Assert(m.size.x == 1 && m.size.z == 1 && !m.rotatable, $"{m.defName} is {m.size}, rotatable {m.rotatable}");
                    ctx.Assert(m.category == ThingCategory.Building && m.designationCategory?.defName == "Misc", $"{m.defName} isn't a Misc building");
                    ctx.Assert(m.GetCompProperties<CompProperties_Power>() == null, $"{m.defName} uses power");
                }
            });
        }

        [Then("the gacha machines share one build menu entry")]
        public Task OneMenuEntry(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<ThingDef> machines = Machines(ctx);
                ctx.Assert(machines.All(m => m.designatorDropdown?.defName == "AGM_GachaMachineStones"), "a machine def isn't in the drop-down group");

                List<Designator> all = machines[0].designationCategory.AllResolvedDesignators;
                List<Designator_Dropdown> dropdowns = all.OfType<Designator_Dropdown>()
                    .Where(d => d.Elements.OfType<Designator_Build>().Any(b => machines.Contains(b.PlacingDef as ThingDef))).ToList();
                ctx.Assert(dropdowns.Count == 1, $"{dropdowns.Count} drop-downs hold gacha machines");
                ctx.Assert(!all.OfType<Designator_Build>().Any(b => machines.Contains(b.PlacingDef as ThingDef)), "a gacha machine has its own menu entry");
                List<BuildableDef> listed = dropdowns[0].Elements.OfType<Designator_Build>().Select(b => b.PlacingDef).ToList();
                ctx.Assert(listed.Count == machines.Count && machines.All(m => listed.Contains(m)), "the drop-down doesn't hold every gacha machine once");
            });
        }

        [Then("the gacha machine work giver serves every gacha machine")]
        public Task WorkGiverServesAll(PickleContext ctx)
        {
            return OnMain(() =>
            {
                WorkGiverDef giver = DefDatabase<WorkGiverDef>.GetNamedSilentFail("AGM_OperateGachaMachine");
                ctx.Require(giver != null, "there is no WorkGiverDef AGM_OperateGachaMachine");
                List<string> missing = Machines(ctx)
                    .Where(m => giver.fixedBillGiverDefs == null || !giver.fixedBillGiverDefs.Contains(m))
                    .Select(m => m.defName).ToList();
                ctx.Assert(missing.Count == 0, "not served: " + string.Join(", ", missing));
            });
        }

        // ====================================================================================
        // Build menu (needs a game)
        // ====================================================================================

        [Then("the gacha machine's build menu entry offers every stone block type")]
        public Task EntryOffersStones(PickleContext ctx)
        {
            return OnMain(() =>
            {
                RequireMap(ctx);
                CloseFloatMenus();
                Entry(ctx).ProcessInput(new Event());
                List<string> labels = OpenFloatMenuOptions(ctx).Select(o => o.Label).ToList();
                CloseFloatMenus();

                List<string> expected = StoneBlocks().Select(s => s.LabelCap.ToString()).ToList();
                ctx.Assert(labels.Count == expected.Count && expected.All(labels.Contains),
                    $"expected one option for each of: {string.Join(", ", expected)}; the menu has: {string.Join(", ", labels)}");
            });
        }

        [Then("choosing {string} in the gacha machine's build menu entry opens a metal menu offering {string}")]
        public Task ChoosingStoneOpensMetalMenu(PickleContext ctx, string stoneName, string metalName)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                ThingDef stone = RequireThingDef(ctx, stoneName);
                ThingDef metal = RequireThingDef(ctx, metalName);
                var materials = new List<Thing>();
                try
                {
                    int x = 75;
                    foreach (ThingDef def in new[] { stone, metal })
                    {
                        Thing thing = ThingMaker.MakeThing(def);
                        thing.stackCount = def.stackLimit;
                        materials.Add(GenSpawn.Spawn(thing, new IntVec3(x++, 0, 85), map));
                    }

                    CloseFloatMenus();
                    Entry(ctx).ProcessInput(new Event());
                    FloatMenuOption option = OpenFloatMenuOptions(ctx).FirstOrDefault(o => o.Label == stone.LabelCap.ToString());
                    ctx.Assert(option != null, $"the stone list has no {stoneName}");
                    CloseFloatMenus();
                    option.action();

                    List<string> labels = OpenFloatMenuOptions(ctx).Select(o => o.Label).ToList();
                    ctx.Assert(labels.Any(l => l.IndexOf(metal.label, StringComparison.OrdinalIgnoreCase) >= 0),
                        $"the menu after choosing {stoneName} doesn't offer {metalName}: {string.Join(", ", labels)}");
                }
                finally
                {
                    CloseFloatMenus();
                    Find.DesignatorManager.Deselect();
                    foreach (Thing thing in materials)
                    {
                        thing.Destroy(DestroyMode.Vanish);
                    }
                }
            });
        }

        // ====================================================================================
        // Placed machines (need a game)
        // ====================================================================================

        [Given("a gacha machine stands at \\({int}, {int})")]
        public Task MachineStands(PickleContext ctx, int x, int z) => Place(ctx, "BlocksGranite", "Steel", x, z);

        [Given("a gacha machine of {string} blocks and {string} metal stands at \\({int}, {int})")]
        public Task MachineOfStands(PickleContext ctx, string stone, string metal, int x, int z) => Place(ctx, stone, metal, x, z);

        [Then("the gacha machine at \\({int}, {int}) is made of {string} blocks and {string} metal")]
        public Task MachineIsMadeOf(PickleContext ctx, int x, int z, string stoneName, string metalName)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                IntVec3 cell = RequireCell(ctx, map, x, z);
                var machine = cell.GetThingList(map).OfType<Building_GachaMachine>().FirstOrDefault();
                ctx.Assert(machine != null, $"there is no gacha machine at ({x}, {z})");
                ctx.Assert(StoneVariants.StoneFor(machine.def) == RequireThingDef(ctx, stoneName) && machine.Stuff == RequireThingDef(ctx, metalName),
                    $"the machine is a {machine.def.defName} made of {machine.Stuff?.defName}");
            });
        }

        [Then("the blueprint, frame and finished gacha machine of {string} blocks and {string} metal need the right materials and are not tinted")]
        public Task MaterialsAndTint(PickleContext ctx, string stoneName, string metalName)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                ThingDef stone = RequireThingDef(ctx, stoneName);
                ThingDef metal = RequireThingDef(ctx, metalName);
                ThingDef def = Variant(ctx, stone);

                // Small-volume materials cost ten times the count.
                var expected = new Dictionary<ThingDef, int>
                {
                    { ThingDefOf.WoodLog, 500 },
                    { ThingDefOf.Silver, 500 },
                    { stone, 500 },
                    { metal, Mathf.RoundToInt(def.costStuffCount / metal.VolumePerUnit) },
                };

                var made = new List<Thing>();
                try
                {
                    Blueprint_Build blueprint = GenConstruct.PlaceBlueprintForBuild(def, new IntVec3(100, 0, 100), map, Rot4.North, Faction.OfPlayer, metal);
                    made.Add(blueprint);
                    CheckCost(ctx, "blueprint", blueprint.TotalMaterialCost(), expected);

                    var frame = (Frame)ThingMaker.MakeThing(def.frameDef, metal);
                    frame.SetFactionDirect(Faction.OfPlayer);
                    made.Add(GenSpawn.Spawn(frame, new IntVec3(103, 0, 100), map));
                    CheckCost(ctx, "frame", frame.TotalMaterialCost(), expected);

                    Thing building = ThingMaker.MakeThing(def, metal);
                    building.SetFactionDirect(Faction.OfPlayer);
                    made.Add(GenSpawn.Spawn(building, new IntVec3(106, 0, 100), map));

                    ctx.Assert(building.DrawColor == Color.white, $"the finished machine is tinted {building.DrawColor}");
                    ctx.Assert(frame.DrawColor == Color.white, $"the frame is tinted {frame.DrawColor}");
                    ctx.Assert(blueprint.DrawColor == def.blueprintDef.graphicData.color, $"the blueprint is tinted {blueprint.DrawColor}");
                }
                finally
                {
                    foreach (Thing thing in made)
                    {
                        thing.Destroy(DestroyMode.Vanish);
                    }
                }
            });
        }

        // ====================================================================================
        // Helpers (main thread)
        // ====================================================================================

        private static void CheckCost(PickleContext ctx, string what, List<ThingDefCountClass> actual, Dictionary<ThingDef, int> expected)
        {
            bool ok = actual.Count == expected.Count
                && actual.All(c => expected.TryGetValue(c.thingDef, out int count) && count == c.count);
            ctx.Assert(ok, $"the {what} needs {string.Join(", ", actual.Select(c => $"{c.count} {c.thingDef.defName}"))}; "
                + $"expected {string.Join(", ", expected.Select(e => $"{e.Value} {e.Key.defName}"))}");
        }

        /// <summary>Worked out here from the loaded defs, not taken from the mod.</summary>
        private static List<ThingDef> StoneBlocks()
        {
            bool IsStoneCategory(ThingCategoryDef category)
            {
                for (; category != null; category = category.parent)
                {
                    if (category.defName == "StoneBlocks")
                    {
                        return true;
                    }
                }

                return false;
            }

            return DefDatabase<ThingDef>.AllDefsListForReading
                .Where(d => d.thingCategories != null && d.thingCategories.Any(IsStoneCategory))
                .ToList();
        }

        private static List<ThingDef> Machines(PickleContext ctx)
        {
            List<ThingDef> machines = DefDatabase<ThingDef>.AllDefsListForReading
                .Where(d => d.thingClass == typeof(Building_GachaMachine)).ToList();
            ctx.Require(machines.Count > 0, "there is no gacha machine def");
            return machines;
        }

        private static ThingDef Variant(PickleContext ctx, ThingDef stone)
        {
            StoneVariant variant = StoneVariants.All.FirstOrDefault(v => v.stone == stone);
            ctx.Require(variant != null, $"there is no gacha machine for {stone.defName}");
            return variant.machine;
        }

        private static Task Place(PickleContext ctx, string stoneName, string metalName, int x, int z)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                Thing machine = ThingMaker.MakeThing(Variant(ctx, RequireThingDef(ctx, stoneName)), RequireThingDef(ctx, metalName));
                machine.SetFactionDirect(Faction.OfPlayer);
                GenSpawn.Spawn(machine, RequireCell(ctx, map, x, z), map);
            });
        }

        private static Designator_GachaMachineDropdown Entry(PickleContext ctx)
        {
            Designator_GachaMachineDropdown entry = Machines(ctx)[0].designationCategory.AllResolvedDesignators
                .OfType<Designator_GachaMachineDropdown>().FirstOrDefault();
            ctx.Assert(entry != null, "the build menu entry is not the mod's drop-down");
            return entry;
        }

        private static List<FloatMenuOption> OpenFloatMenuOptions(PickleContext ctx)
        {
            FloatMenu menu = Find.WindowStack.Windows.OfType<FloatMenu>().LastOrDefault();
            ctx.Assert(menu != null, "no menu opened");
            return (List<FloatMenuOption>)AccessTools.Field(typeof(FloatMenu), "options").GetValue(menu);
        }

        private static void CloseFloatMenus()
        {
            foreach (FloatMenu menu in Find.WindowStack.Windows.OfType<FloatMenu>().ToList())
            {
                Find.WindowStack.TryRemove(menu, false);
            }
        }
    }
}
