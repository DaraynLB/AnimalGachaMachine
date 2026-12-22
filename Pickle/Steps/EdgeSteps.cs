using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// A removed stone mod and a draw that fails (task T043; see
    /// specs/001-gacha-machine/qa-report.md). All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class EdgeSteps
    {
        [Then("a save's unknown building {string} is loaded as {string}")]
        public Task LoadedAs(PickleContext ctx, string unknown, string expected)
        {
            return OnMain(() =>
            {
                string actual = Converter(ctx).BackCompatibleDefName(typeof(ThingDef), unknown);
                ctx.Assert(actual == expected, $"\"{unknown}\" is loaded as {actual ?? "nothing"}, not \"{expected}\"");

                // The way the game asks while it loads, so every converter has had its say.
                string asked = BackCompatibility.BackCompatibleDefName(typeof(ThingDef), unknown);
                ctx.Assert(asked == expected, $"asked as the game does, \"{unknown}\" is loaded as \"{asked}\"");
                RequireThingDef(ctx, expected);
            });
        }

        [Then("the converter leaves the unknown building {string} alone")]
        public Task LeftAlone(PickleContext ctx, string unknown)
        {
            return OnMain(() =>
            {
                string actual = Converter(ctx).BackCompatibleDefName(typeof(ThingDef), unknown);
                ctx.Assert(actual == null, $"\"{unknown}\" is turned into \"{actual}\"");
            });
        }

        /// <summary>
        /// Takes the kind off the animal's pool entry, so making the animal throws. It throws in
        /// the mod's own code on the way to the game's generator on purpose: the generator logs an
        /// error for anything thrown inside it, and Pickle fails a scenario that logs one. The next
        /// rebuild of the pool (every scenario starts with one) puts the kind back.
        /// </summary>
        [Given("making a {string} is broken for this scenario")]
        public Task BreakMaking(PickleContext ctx, string animal)
        {
            return OnMain(() =>
            {
                PoolEntry entry = AnimalPool.EntryFor(RequireThingDef(ctx, animal));
                ctx.Require(entry != null, $"{animal} is not in the pool");
                entry.kind = null;
            });
        }

        [When("I let the game run until a gacha message says {string}, at most {int} ticks", TimeoutSeconds = 600)]
        public Task RunUntilMessage(PickleContext ctx, string text, int ticks)
        {
            return DrawSteps.RunUntil(ctx, ticks, $"the message \"{text}\"",
                map => Find.Archive.ArchivablesListForReading.OfType<Message>().Any(m => m.text == text));
        }

        /// <summary>The converter the mod put into the game's list. Main thread only.</summary>
        private static MissingStoneConverter Converter(PickleContext ctx)
        {
            var chain = AccessTools.Field(typeof(BackCompatibility), "conversionChain")?.GetValue(null) as List<BackCompatibilityConverter>;
            ctx.Require(chain != null, "the game's list of save converters was not found");
            List<MissingStoneConverter> ours = chain.OfType<MissingStoneConverter>().ToList();
            ctx.Assert(ours.Count == 1, $"the game's list holds the mod's converter {ours.Count} times");
            return ours[0];
        }
    }
}
