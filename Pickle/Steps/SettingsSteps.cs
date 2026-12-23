using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// Changing tiers, prices and chances (task T035; see specs/001-gacha-machine/qa-report.md).
    /// The options are changed and applied as closing the window does, and the player's settings
    /// file is never written. All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class SettingsSteps
    {
        private const float Tolerance = 0.0001f;

        private static readonly GachaTier[] Tiers = (GachaTier[])Enum.GetValues(typeof(GachaTier));

        private static GachaSettings Settings => AnimalGachaMachineMod.Settings;

        // ====================================================================================
        // Prices and chances
        // ====================================================================================

        [When("the {string} price is set to {int}")]
        public Task SetPrice(PickleContext ctx, string tier, int price)
        {
            return Change(() => Settings.SetPrice(Tier(ctx, tier), price));
        }

        [Then("the {string} price is {int}")]
        public Task PriceIs(PickleContext ctx, string tier, int price)
        {
            return OnMain(() =>
            {
                int actual = Settings.PriceOf(Tier(ctx, tier));
                ctx.Assert(actual == price, $"the {tier} price is {actual}");
            });
        }

        [Then("{int} silver has been used up")]
        public Task SilverUsedUp(PickleContext ctx, int count)
        {
            return OnMain(() => DrawSteps.CheckUsedUp(ctx, count));
        }

        [When("the {string} second animal chance is set to {int}%")]
        public Task SetSecondChance(PickleContext ctx, string tier, int percent)
        {
            return Change(() => Settings.SetBogoChance(Tier(ctx, tier), percent / 100f));
        }

        [Then("the {string} second animal chance is {int}%")]
        public Task SecondChanceIs(PickleContext ctx, string tier, int percent)
        {
            return OnMain(() =>
            {
                float actual = Settings.BogoChanceOf(Tier(ctx, tier));
                ctx.Assert(Near(actual, percent / 100f), $"the {tier} second animal chance is {actual}");
            });
        }

        [Then("the golden token chance is {int}%")]
        public Task TokenChanceIs(PickleContext ctx, int percent)
        {
            return OnMain(() => ctx.Assert(Near(Settings.TokenChance, percent / 100f), $"the golden token chance is {Settings.TokenChance}"));
        }

        [Then("{int} free draws from the {string} tier give {int} animals each", TimeoutSeconds = 300)]
        public async Task FreeDrawsGive(PickleContext ctx, int count, string tier, int animals)
        {
            for (int done = 0; done < count; done++)
            {
                await OnMain(() =>
                {
                    Building_GachaMachine machine = DrawSteps.Machine(ctx);
                    ctx.Require(GachaDraw.TryDraw(machine, Tier(ctx, tier), false, out DrawResult result), $"a free {tier} draw failed");
                    int got = result.animals.Count;
                    CommonSteps.RemoveDrawn(ctx, result.animals);

                    ctx.Assert(got == animals, $"draw {done + 1} gave {got} animals");
                });
                await ctx.WaitFrames(1);
            }
        }

        // ====================================================================================
        // Tier ranges
        // ====================================================================================

        [When("the {string} tier is set to start at {int}")]
        public Task SetStart(PickleContext ctx, string tier, int value)
        {
            return Change(() => Start(ctx, Tier(ctx, tier), value));
        }

        [When("the {string} tier is set to start at the market value of {string}")]
        public Task SetStartAtValue(PickleContext ctx, string tier, string animal)
        {
            return Change(() => Start(ctx, Tier(ctx, tier), WholeValue(ctx, animal)));
        }

        [When("the {string} tier is set to start at {int} above the market value of {string}")]
        public Task SetStartAboveValue(PickleContext ctx, string tier, int above, string animal)
        {
            return Change(() => Start(ctx, Tier(ctx, tier), WholeValue(ctx, animal) + above));
        }

        [Then("the {string} tier starts at {int}")]
        public Task StartsAt(PickleContext ctx, string tier, int value)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                ctx.Require(t != GachaTier.Bronze, "Bronze always starts at 0");
                int actual = t == GachaTier.Silver ? Settings.SilverStart : t == GachaTier.Gold ? Settings.GoldStart : Settings.PlatinumStart;
                ctx.Assert(actual == value, $"the {tier} tier starts at {actual}");
            });
        }

        [Then("the tier starts are in order, each at least 1 above the one before")]
        public Task StartsInOrder(PickleContext ctx)
        {
            return OnMain(() => ctx.Assert(
                Settings.SilverStart >= 1 && Settings.GoldStart > Settings.SilverStart && Settings.PlatinumStart > Settings.GoldStart,
                $"the tiers start at {Settings.SilverStart}, {Settings.GoldStart} and {Settings.PlatinumStart}"));
        }

        // ====================================================================================
        // Single animals
        // ====================================================================================

        [Given("{string} is moved to the {string} tier by hand")]
        public Task Move(PickleContext ctx, string animal, string tier)
        {
            return Change(() => Settings.MoveToTier(Entry(ctx, animal), Tier(ctx, tier)));
        }

        [When("{string} is moved back to Auto")]
        public Task MoveBack(PickleContext ctx, string animal)
        {
            return Change(() => Settings.MoveToAuto(Entry(ctx, animal)));
        }

        [When("I exclude {string} from the pool")]
        public Task Exclude(PickleContext ctx, string animal)
        {
            return Change(() => Settings.SetIncluded(Entry(ctx, animal), false));
        }

        [Then("{string} is included")]
        public Task IsIncluded(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                PoolEntry entry = Entry(ctx, animal);
                ctx.Assert(entry.included && AnimalPool.Included(entry.tier).Contains(entry), $"{animal} is left out");
            });
        }

        [Given("{string} is in the {string} tier")]
        public Task IsInTier(PickleContext ctx, string animal, string tier)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                PoolEntry entry = Entry(ctx, animal);
                ctx.Assert(entry.tier == t, $"{animal} ({entry.marketValue}) is in the {entry.tier} tier");
                ctx.Assert(!entry.included || AnimalPool.Included(t).Contains(entry), $"the {tier} list lacks {animal}");
            });
        }

        [Then("{string} is marked as moved by hand")]
        public Task IsMoved(PickleContext ctx, string animal)
        {
            return OnMain(() => ctx.Assert(Entry(ctx, animal).movedByHand, $"{animal} is not marked as moved"));
        }

        [Then("{string} is not marked as moved by hand")]
        public Task IsNotMoved(PickleContext ctx, string animal)
        {
            return OnMain(() => ctx.Assert(!Entry(ctx, animal).movedByHand, $"{animal} is marked as moved"));
        }

        [Then("{int} picks from the {string} tier include {string}")]
        public Task PicksInclude(PickleContext ctx, int picks, string tier, string animal)
        {
            return OnMain(() =>
            {
                int found = CountPicks(ctx, picks, tier, animal);
                ctx.Assert(found > 0, $"{animal} never came up in {picks} picks from the {tier} tier");
            });
        }

        [Then("{int} picks from the {string} tier never give {string}")]
        public Task PicksExclude(PickleContext ctx, int picks, string tier, string animal)
        {
            return OnMain(() =>
            {
                int found = CountPicks(ctx, picks, tier, animal);
                ctx.Assert(found == 0, $"{animal} came up {found} times in {picks} picks from the {tier} tier");
            });
        }

        // ====================================================================================
        // Reset and restart
        // ====================================================================================

        [When("I reset the gacha options to defaults")]
        public Task Reset(PickleContext ctx)
        {
            return Change(() => Settings.ResetToDefaults());
        }

        [Then("every gacha option is at its default")]
        public Task AllDefaults(PickleContext ctx)
        {
            return OnMain(() =>
            {
                foreach (GachaTier tier in Tiers)
                {
                    ctx.Assert(Settings.PriceOf(tier) == GachaDefaults.Prices[(int)tier], $"the {tier} price is {Settings.PriceOf(tier)}");
                }

                ctx.Assert(Settings.SilverStart == GachaDefaults.SilverStart
                    && Settings.GoldStart == GachaDefaults.GoldStart
                    && Settings.PlatinumStart == GachaDefaults.PlatinumStart,
                    $"the tiers start at {Settings.SilverStart}, {Settings.GoldStart} and {Settings.PlatinumStart}");
                foreach (GachaTier tier in Tiers)
                {
                    ctx.Assert(Near(Settings.BogoChanceOf(tier), GachaDefaults.BogoChances[(int)tier]),
                        $"the {tier} second animal chance is {Settings.BogoChanceOf(tier)}");
                }

                ctx.Assert(Near(Settings.TokenChance, GachaDefaults.TokenChance), $"the golden token chance is {Settings.TokenChance}");
                ctx.Assert(Settings.ArrivalMode == ArrivalMode.Neutral, $"the arrival option is {Settings.ArrivalMode}");
                foreach (GachaTier tier in Tiers)
                {
                    int percent = (int)Math.Round(GachaDefaults.ArrivalChances[(int)tier] * 100f);
                    ctx.Assert(Settings.EnragedPercentOf(tier) == percent && Settings.StunnedPercentOf(tier) == percent,
                        $"the {tier} arrival chances are {Settings.EnragedPercentOf(tier)}% enraged and {Settings.StunnedPercentOf(tier)}% stunned");
                }

                ctx.Assert(Settings.TierMoves.Count == 0, "still moved: " + string.Join(", ", Settings.TierMoves.Keys));
                ctx.Assert(Settings.IncludeOverrides.Count == 0, "still chosen: " + string.Join(", ", Settings.IncludeOverrides.Keys));
            });
        }

        /// <summary>What a restart does: the options are written as the game writes them, then read
        /// into a new object that takes the old one's place.</summary>
        [When("I write the gacha options to a temporary file and read them back")]
        public Task WriteAndReadBack(PickleContext ctx)
        {
            return OnMain(() =>
            {
                AnimalGachaMachineMod mod = LoadedModManager.GetMod<AnimalGachaMachineMod>();
                ctx.Require(mod != null, "the mod is not loaded");
                var modSettings = AccessTools.Field(typeof(Mod), "modSettings");
                var owner = AccessTools.PropertySetter(typeof(ModSettings), "Mod");
                var current = AccessTools.PropertySetter(typeof(AnimalGachaMachineMod), nameof(AnimalGachaMachineMod.Settings));
                ctx.Require(modSettings != null && owner != null && current != null, "the settings can't be swapped by reflection");

                string path = Path.Combine(Path.GetTempPath(), "agm-options-" + Guid.NewGuid().ToString("N") + ".xml");
                try
                {
                    GachaSettings saved = Settings;
                    Scribe.saver.InitSaving(path, "SettingsBlock");
                    try
                    {
                        Scribe_Deep.Look(ref saved, "ModSettings");
                    }
                    finally
                    {
                        Scribe.saver.FinalizeSaving();
                    }

                    // Nothing that was only in memory may survive.
                    Settings.ResetToDefaults();

                    GachaSettings loaded = null;
                    Scribe.loader.InitLoading(path);
                    try
                    {
                        Scribe_Deep.Look(ref loaded, "ModSettings");
                    }
                    finally
                    {
                        Scribe.loader.FinalizeLoading();
                    }

                    ctx.Require(loaded != null, "the options could not be read back");
                    owner.Invoke(loaded, new object[] { mod });
                    modSettings.SetValue(mod, loaded);
                    current.Invoke(null, new object[] { loaded });
                    AnimalGachaMachineMod.ApplySettings();
                }
                finally
                {
                    File.Delete(path);
                }
            });
        }

        // ====================================================================================
        // Helpers
        // ====================================================================================

        private static Task Change(Action change)
        {
            return OnMain(() =>
            {
                change();
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        private static bool Near(float a, float b) => Math.Abs(a - b) < Tolerance;

        private static GachaTier Tier(PickleContext ctx, string name)
        {
            bool ok = Enum.TryParse(name, out GachaTier tier);
            ctx.Require(ok, $"there is no tier \"{name}\"");
            return tier;
        }

        private static PoolEntry Entry(PickleContext ctx, string animal)
        {
            PoolEntry entry = AnimalPool.EntryFor(RequireThingDef(ctx, animal));
            ctx.Require(entry != null, $"{animal} is not in the pool");
            return entry;
        }

        private static int WholeValue(PickleContext ctx, string animal)
        {
            float value = Entry(ctx, animal).marketValue;
            int whole = (int)Math.Round(value);
            ctx.Require(Math.Abs(value - whole) < Tolerance, $"{animal} is worth {value}, not a whole number");
            return whole;
        }

        private static void Start(PickleContext ctx, GachaTier tier, int value)
        {
            switch (tier)
            {
                case GachaTier.Silver:
                    Settings.SilverStart = value;
                    break;
                case GachaTier.Gold:
                    Settings.GoldStart = value;
                    break;
                case GachaTier.Platinum:
                    Settings.PlatinumStart = value;
                    break;
                default:
                    ctx.Require(false, "Bronze always starts at 0");
                    break;
            }
        }

        private static int CountPicks(PickleContext ctx, int picks, string tier, string animal)
        {
            GachaTier t = Tier(ctx, tier);
            ThingDef race = RequireThingDef(ctx, animal);
            int found = 0;
            for (int i = 0; i < picks; i++)
            {
                ctx.Require(AnimalPool.TryPick(t, out PoolEntry entry), $"the {tier} tier is empty");
                if (entry.race == race)
                {
                    found++;
                }
            }

            return found;
        }
    }
}
