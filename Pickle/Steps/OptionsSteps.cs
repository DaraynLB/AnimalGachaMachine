using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// The Animals tab's sort and filters, and the arrival chances (task T080; see
    /// specs/001-gacha-machine/qa-report.md). "The animal list" is the options window's filtered
    /// rows; the window need not be open. All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class OptionsSteps
    {
        // Long enough for an open window to draw the changed list.
        private const int ListFrames = 5;

        private static readonly GachaTier[] Tiers = (GachaTier[])Enum.GetValues(typeof(GachaTier));

        private static GachaSettings Settings => AnimalGachaMachineMod.Settings;

        // ====================================================================================
        // The list's sort and filters
        // ====================================================================================

        [When("I set the animal list's sort to {string}")]
        public Task SetSort(PickleContext ctx, string sort)
        {
            return SetList(ctx, () =>
            {
                ctx.Require(sort == "by tier" || sort == "by mod and name", $"there is no sort \"{sort}\"");
                Field(ctx, "sortByTier").SetValue(null, sort == "by tier");
            });
        }

        [When("I set the animal list's tier filter to {string}")]
        public Task SetTierFilter(PickleContext ctx, string tier)
        {
            return SetList(ctx, () => Field(ctx, "tierFilter").SetValue(null, tier == "All" ? (GachaTier?)null : Tier(ctx, tier)));
        }

        [When("I set the animal list's source to {string}")]
        public Task SetSource(PickleContext ctx, string source)
        {
            return SetList(ctx, () =>
            {
                PoolEntry entry = AnimalPool.All.FirstOrDefault(e => e.sourceId == source);
                ctx.Require(entry != null, $"no animal comes from the source \"{source}\"");
                Field(ctx, "sourceFilter").SetValue(null, source);
                Field(ctx, "sourceFilterLabel").SetValue(null, entry.sourceLabel);
            });
        }

        [When("I search the animal list for {string}")]
        public Task Search(PickleContext ctx, string text)
        {
            return SetList(ctx, () => Field(ctx, "search").SetValue(null, text));
        }

        /// <summary>The list's choices outlast the window, so they are put back after every scenario.</summary>
        [AfterScenario(null)]
        public Task RestoreList(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Field(ctx, "sourceFilter").SetValue(null, null);
                Field(ctx, "search").SetValue(null, "");
                Field(ctx, "sortByTier").SetValue(null, false);
                Field(ctx, "tierFilter").SetValue(null, null);
            });
        }

        // ====================================================================================
        // What the list shows
        // ====================================================================================

        [Then("the animal list shows every animal in the pool in the usual order")]
        public Task ShowsAll(PickleContext ctx)
        {
            return OnMain(() => CheckList(ctx, AnimalPool.All));
        }

        [Then("the animal list shows every animal in the pool from Bronze to Platinum, in the usual order inside each tier")]
        public Task ShowsAllByTier(PickleContext ctx)
        {
            return OnMain(() => CheckList(ctx, AnimalPool.All.OrderBy(e => e.tier)));
        }

        [Then("the animal list shows exactly the animals of the {string} tier, in the usual order")]
        public Task ShowsTier(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                List<PoolEntry> expected = AnimalPool.All.Where(e => e.tier == t).ToList();
                ctx.Require(expected.Count > 0, $"no animal is in the {tier} tier");
                CheckList(ctx, expected);
            });
        }

        [Then("the animal list shows exactly the {string} animals from the source {string} whose name contains {string}")]
        public Task ShowsFiltered(PickleContext ctx, string tier, string source, string text)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                List<PoolEntry> expected = AnimalPool.All.Where(e => e.tier == t && e.sourceId == source
                    && (e.race.label ?? e.race.defName).IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0).ToList();
                ctx.Require(expected.Count > 0, "no animal matches all three filters");
                CheckList(ctx, expected);
            });
        }

        [Then("the animal list includes {string}")]
        public Task Includes(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                ThingDef race = RequireThingDef(ctx, animal);
                ctx.Assert(Rows(ctx).Any(e => e.race == race), $"the list lacks {animal}");
            });
        }

        [Then("the animal list does not include {string}")]
        public Task Lacks(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                ThingDef race = RequireThingDef(ctx, animal);
                ctx.Assert(Rows(ctx).All(e => e.race != race), $"the list shows {animal}");
            });
        }

        // ====================================================================================
        // Include All and Exclude All
        // ====================================================================================

        [When("I press Exclude All on the Animals tab")]
        public Task PressExcludeAll(PickleContext ctx)
        {
            return Press(ctx, false);
        }

        [When("I press Include All on the Animals tab")]
        public Task PressIncludeAll(PickleContext ctx)
        {
            return Press(ctx, true);
        }

        [Then("no pool choice was changed for an animal from another source than {string}")]
        public Task OnlySourceChosen(PickleContext ctx, string source)
        {
            return OnMain(() =>
            {
                List<string> others = Settings.IncludeOverrides.Keys
                    .Where(name => !AnimalPool.All.Any(e => e.race.defName == name && e.sourceId == source)).ToList();
                ctx.Assert(others.Count == 0, "also changed: " + string.Join(", ", others));
            });
        }

        // ====================================================================================
        // Arrival chances
        // ====================================================================================

        [Given("the {string} enraged chance is set to {int}%")]
        public Task SetEnraged(PickleContext ctx, string tier, int percent)
        {
            return Change(() => Settings.SetEnragedPercent(Tier(ctx, tier), percent));
        }

        [Given("the {string} stunned chance is set to {int}%")]
        public Task SetStunned(PickleContext ctx, string tier, int percent)
        {
            return Change(() => Settings.SetStunnedPercent(Tier(ctx, tier), percent));
        }

        [Then("the {string} enraged chance is {int}%")]
        public Task EnragedIs(PickleContext ctx, string tier, int percent)
        {
            return OnMain(() =>
            {
                int actual = Settings.EnragedPercentOf(Tier(ctx, tier));
                ctx.Assert(actual == percent, $"the {tier} enraged chance is {actual}%");
            });
        }

        [Then("the {string} stunned chance is {int}%")]
        public Task StunnedIs(PickleContext ctx, string tier, int percent)
        {
            return OnMain(() =>
            {
                int actual = Settings.StunnedPercentOf(Tier(ctx, tier));
                ctx.Assert(actual == percent, $"the {tier} stunned chance is {actual}%");
            });
        }

        [Then("the enraged chances are {int}% for Bronze, {int}% for Silver, {int}% for Gold and {int}% for Platinum")]
        public Task AllEnraged(PickleContext ctx, int bronze, int silver, int gold, int platinum)
        {
            return OnMain(() => CheckAll(ctx, "enraged", Settings.EnragedPercentOf, bronze, silver, gold, platinum));
        }

        [Then("the stunned chances are {int}% for Bronze, {int}% for Silver, {int}% for Gold and {int}% for Platinum")]
        public Task AllStunned(PickleContext ctx, int bronze, int silver, int gold, int platinum)
        {
            return OnMain(() => CheckAll(ctx, "stunned", Settings.StunnedPercentOf, bronze, silver, gold, platinum));
        }

        // ====================================================================================
        // Helpers
        // ====================================================================================

        private static async Task SetList(PickleContext ctx, Action set)
        {
            await OnMain(set);
            await ctx.WaitFrames(ListFrames);
        }

        private static Task Change(Action change)
        {
            return OnMain(() =>
            {
                change();
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        /// <summary>Runs what the button runs, with the list's choices as they are.</summary>
        private static Task Press(PickleContext ctx, bool included)
        {
            return Change(() =>
            {
                MethodInfo press = AccessTools.Method(typeof(GachaSettingsWindow), "SetPickedSourceIncluded");
                ctx.Require(press != null, "the button's action was not found");
                ctx.Require(Field(ctx, "sourceFilter").GetValue(null) != null, "no source is picked, so the button is greyed out");
                press.Invoke(null, new object[] { Settings, included });
            });
        }

        private static void CheckAll(PickleContext ctx, string kind, Func<GachaTier, int> read, params int[] expected)
        {
            int[] actual = Tiers.Select(read).ToArray();
            ctx.Assert(actual.SequenceEqual(expected), $"the {kind} chances are {string.Join(", ", actual)}");
        }

        private static List<PoolEntry> Rows(PickleContext ctx)
        {
            MethodInfo refresh = AccessTools.Method(typeof(GachaSettingsWindow), "RefreshRows");
            ctx.Require(refresh != null, "the options window's list can't be filled");
            refresh.Invoke(null, null);
            return (List<PoolEntry>)Field(ctx, "rows").GetValue(null);
        }

        private static void CheckList(PickleContext ctx, IEnumerable<PoolEntry> expected)
        {
            List<string> wanted = expected.Select(e => e.race.defName).ToList();
            List<string> shown = Rows(ctx).Select(e => e.race.defName).ToList();
            int first = 0;
            while (first < wanted.Count && first < shown.Count && wanted[first] == shown[first])
            {
                first++;
            }

            ctx.Assert(first == wanted.Count && first == shown.Count,
                $"the list has {shown.Count} rows, expected {wanted.Count}; they differ from row {first + 1}: " +
                $"{(first < shown.Count ? shown[first] : "nothing")} instead of {(first < wanted.Count ? wanted[first] : "nothing")}");
        }

        private static FieldInfo Field(PickleContext ctx, string name)
        {
            FieldInfo field = AccessTools.Field(typeof(GachaSettingsWindow), name);
            ctx.Require(field != null, $"the options window has no field \"{name}\"");
            return field;
        }

        private static GachaTier Tier(PickleContext ctx, string name)
        {
            bool ok = Enum.TryParse(name, out GachaTier tier);
            ctx.Require(ok, $"there is no tier \"{name}\"");
            return tier;
        }
    }
}
