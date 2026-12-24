using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RimWorks.Pickle;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// Mods whose creatures start switched off (task T082; see specs/001-gacha-machine/qa-report.md).
    /// No listed mod is in the test mod list, so one animal is made to count as from one. The changes
    /// to the game's defs and to the list last until the scenario ends. All game access is inside
    /// OnMain.
    /// </summary>
    [PickleSteps]
    public class OffModSteps
    {
        private const string Reason = "left out: its mod is off by default";

        // What to undo when the scenario ends, newest first.
        private static readonly Stack<Action> undo = new Stack<Action>();

        [Then("the mods off by default are exactly {string}, {string}, {string} and {string}")]
        public Task ListIs(PickleContext ctx, string first, string second, string third, string fourth)
        {
            return OnMain(() =>
            {
                var expected = new HashSet<string>(new[] { first, second, third, fourth }, StringComparer.OrdinalIgnoreCase);
                HashSet<string> list = AnimalPool.OffByDefaultMods;
                ctx.Assert(list.Count == 4 && expected.SetEquals(list), "the list is " + string.Join(", ", list));
            });
        }

        [Then("the package id {string} counts as off by default")]
        public Task Counts(PickleContext ctx, string packageId)
        {
            return OnMain(() => ctx.Assert(AnimalPool.IsOffByDefault(packageId), $"{packageId} does not count"));
        }

        [Then("the package id {string} does not count as off by default")]
        public Task DoesNotCount(PickleContext ctx, string packageId)
        {
            return OnMain(() => ctx.Assert(!AnimalPool.IsOffByDefault(packageId), $"{packageId} counts"));
        }

        [Given("{string} counts as from a mod that is off by default for this scenario")]
        public Task FromListedMod(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                PoolEntry entry = Entry(ctx, animal);
                ctx.Require(entry.included && entry.specialReasonKey == null, $"{animal} is already left out or a special case");
                ThingDef race = entry.race;
                ModContentPack own = LoadedModManager.GetMod<AnimalGachaMachineMod>().Content;
                ModContentPack original = race.modContentPack;
                string id = own.PackageId;
                ctx.Require(!AnimalPool.OffByDefaultMods.Contains(id), $"{id} is already on the list");

                undo.Push(() =>
                {
                    race.modContentPack = original;
                    AnimalPool.OffByDefaultMods.Remove(id);
                });
                race.modContentPack = own;
                AnimalPool.OffByDefaultMods.Add(id);
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        [Then("{string} is left out because its mod is off by default")]
        public Task LeftOut(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                PoolEntry entry = Entry(ctx, animal);
                string shown = entry.specialReasonKey == null ? "no reason" : entry.specialReasonKey.Translate().ToString();
                ctx.Assert(!entry.included && !AnimalPool.Included(entry.tier).Contains(entry), $"{animal} is included");
                ctx.Assert(shown == Reason, $"{animal} shows \"{shown}\", not \"{Reason}\"");
            });
        }

        [When("I include all animals from the source of {string}")]
        public Task IncludeSourceOf(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                AnimalGachaMachineMod.Settings.SetSourceIncluded(Entry(ctx, animal).sourceId, true);
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        [Given("the race of {string} has a fake comp that attacks on sight for this scenario")]
        public Task FakeAttacker(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                ThingDef race = Entry(ctx, animal).race;
                var comp = new FakeAttackProperties { alwaysHostile = true };
                bool hadNoList = race.comps == null;
                if (hadNoList)
                {
                    race.comps = new List<CompProperties>();
                }

                race.comps.Add(comp);
                undo.Push(() =>
                {
                    race.comps.Remove(comp);
                    if (hadNoList)
                    {
                        race.comps = null;
                    }
                });
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        [Given("the race of {string} has a fake boss setting for this scenario")]
        public Task FakeBoss(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                ThingDef race = Entry(ctx, animal).race;
                var extension = new FakeBossExtension { boss = true };
                bool hadNoList = race.modExtensions == null;
                if (hadNoList)
                {
                    race.modExtensions = new List<DefModExtension>();
                }

                race.modExtensions.Add(extension);
                undo.Push(() =>
                {
                    race.modExtensions.Remove(extension);
                    if (hadNoList)
                    {
                        race.modExtensions = null;
                    }
                });
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        [AfterScenario(null)]
        public Task Restore(PickleContext ctx)
        {
            if (!undo.Any())
            {
                return Task.CompletedTask;
            }

            return OnMain(() =>
            {
                while (undo.Count > 0)
                {
                    undo.Pop()();
                }

                AnimalGachaMachineMod.Settings.ResetToDefaults();
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        private static PoolEntry Entry(PickleContext ctx, string animal)
        {
            PoolEntry entry = AnimalPool.EntryFor(RequireThingDef(ctx, animal));
            ctx.Require(entry != null, $"{animal} is not in the pool");
            return entry;
        }
    }
}
