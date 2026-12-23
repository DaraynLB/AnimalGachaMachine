using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// How animals arrive, and prizes that vanish (task T067; see
    /// specs/001-gacha-machine/qa-report.md). "The new animal" is the last one to have come out that
    /// is still on the map. All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class ArrivalSteps
    {
        private const string Vanished = "vanished as soon as it came out";
        private const string NotReplaced = ", and the gacha machine had nothing to replace it.";
        private const string Returned = "The payment was returned.";

        // ====================================================================================
        // The option
        // ====================================================================================

        [Given("the arrival option is set to {string}")]
        public Task SetOption(PickleContext ctx, string mode)
        {
            return OnMain(() =>
            {
                AnimalGachaMachineMod.Settings.ArrivalMode = Mode(ctx, mode);
                AnimalGachaMachineMod.ApplySettings();
            });
        }

        [Then("the arrival option is {string}")]
        public Task OptionIs(PickleContext ctx, string mode)
        {
            return OnMain(() =>
            {
                ArrivalMode actual = AnimalGachaMachineMod.Settings.ArrivalMode;
                ctx.Assert(actual == Mode(ctx, mode), $"the arrival option is {actual}");
            });
        }

        // ====================================================================================
        // Stunned and enraged
        // ====================================================================================

        [Then("every new animal is stunned")]
        public Task AllStunned(PickleContext ctx)
        {
            return ForEveryAnimal(ctx, p => ctx.Assert(p.stances.stunner.Stunned, $"{p.def.defName} is not stunned"));
        }

        [Then("no new animal is stunned")]
        public Task NoneStunned(PickleContext ctx)
        {
            return ForEveryAnimal(ctx, p => ctx.Assert(!p.stances.stunner.Stunned, $"{p.def.defName} is stunned"));
        }

        [Then("the new animal is stunned")]
        public Task NewStunned(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Pawn pawn = NewAnimal(ctx);
                ctx.Assert(pawn.stances.stunner.Stunned, $"{pawn.def.defName} is not stunned");
            });
        }

        [Then("every new animal has {int} ticks of stun left")]
        public Task StunLeft(PickleContext ctx, int ticks)
        {
            return ForEveryAnimal(ctx, p => ctx.Assert(p.stances.stunner.StunTicksLeft == ticks,
                $"{p.def.defName} has {p.stances.stunner.StunTicksLeft} ticks of stun left"));
        }

        [Then("no new animal has moved")]
        public Task NoneMoved(PickleContext ctx)
        {
            return OnMain(() =>
            {
                foreach (ArrivedAnimal arrived in Arrived(ctx))
                {
                    ctx.Assert(arrived.pawn.Spawned && arrived.pawn.Position == arrived.cell,
                        $"{arrived.pawn.def.defName} appeared at {arrived.cell} and is at {arrived.pawn.Position}");
                }
            });
        }

        [Then("every new animal is in the manhunter state")]
        public Task AllManhunters(PickleContext ctx)
        {
            // Manhunter, or a mod's own aggressive state in its place.
            return ForEveryAnimal(ctx, p => ctx.Assert(p.InAggroMentalState,
                $"{p.def.defName} is in the state {p.MentalStateDef?.defName ?? "none"}"));
        }

        [Then("a message says the new animal came from the {string} tier stunned")]
        public Task StunnedMessage(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                RequireMessage(ctx, $"{NewAnimal(ctx).kindDef.label} came out of the gacha machine ({Tier(ctx, tier)} tier), stunned for a moment.");
            });
        }

        [Then("a warning message says the new animal came from the {string} tier enraged")]
        public Task EnragedMessage(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                Message message = RequireMessage(ctx,
                    $"{NewAnimal(ctx).kindDef.label} came out of the gacha machine ({Tier(ctx, tier)} tier), and it's enraged!");
                ctx.Assert(message.def == MessageTypeDefOf.ThreatSmall, $"the message is a {message.def?.defName}");
            });
        }

        [Then("the lucky letter says of every new animal that it is stunned")]
        public Task LetterStunned(PickleContext ctx)
        {
            return CheckLetterLines(ctx, label => $"{label} is stunned for a moment.");
        }

        [Then("the lucky letter says of every new animal that it is enraged")]
        public Task LetterEnraged(PickleContext ctx)
        {
            return CheckLetterLines(ctx, label => $"Careful: {label} is enraged!");
        }

        [Then("over {int} arrival rolls in the {string} tier with the option {string} an animal is enraged {int} to {int} times and stunned {int} to {int} times")]
        public Task Rolls(PickleContext ctx, int rolls, string tier, string mode, int enragedMin, int enragedMax, int stunnedMin, int stunnedMax)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                ArrivalMode option = Mode(ctx, mode);
                int enraged = 0, stunned = 0;
                for (int i = 0; i < rolls; i++)
                {
                    Arrival arrival = ArrivalRoll.Roll(option, t);
                    if (arrival == Arrival.Enraged)
                    {
                        enraged++;
                    }
                    else if (arrival == Arrival.Stunned)
                    {
                        stunned++;
                    }
                }

                string counts = $"{enraged} enraged and {stunned} stunned in {rolls} rolls";
                ctx.Attach($"arrival-rolls-{t}-{option}", counts);
                ctx.Assert(enraged >= enragedMin && enraged <= enragedMax && stunned >= stunnedMin && stunned <= stunnedMax, counts);
            });
        }

        [Then("over {int} arrival rolls in the {string} tier with the option {string} no animal is neutral")]
        public Task NoNeutral(PickleContext ctx, int rolls, string tier, string mode)
        {
            return OnMain(() =>
            {
                GachaTier t = Tier(ctx, tier);
                ArrivalMode option = Mode(ctx, mode);
                for (int i = 0; i < rolls; i++)
                {
                    ctx.Assert(ArrivalRoll.Roll(option, t) != Arrival.Neutral, $"roll {i + 1} was neutral");
                }
            });
        }

        [When("I move the camera to the new animal")]
        public async Task CameraToAnimal(PickleContext ctx)
        {
            await OnMain(() => Find.CameraDriver.JumpToCurrentMapLoc(NewAnimal(ctx).Position));
            await ctx.WaitFrames(5);
        }

        [Then("{int} free lucky draws from the {string} tier report each animal's own arrival, and in some the two differ", TimeoutSeconds = 300)]
        public async Task LuckyArrivals(PickleContext ctx, int count, string tier)
        {
            int differing = 0;
            for (int done = 0; done < count; done++)
            {
                await OnMain(() =>
                {
                    Building_GachaMachine machine = DrawSteps.Machine(ctx);
                    ctx.Require(GachaDraw.TryDraw(machine, Tier(ctx, tier), false, out DrawResult result), $"a free {tier} draw failed");
                    try
                    {
                        ctx.Assert(result.animals.Count == 2 && result.arrivals.Count == 2,
                            $"a lucky draw gave {result.animals.Count} animals and {result.arrivals.Count} arrivals");
                        for (int i = 0; i < result.animals.Count; i++)
                        {
                            Pawn pawn = result.animals[i];
                            Arrival real = pawn.InAggroMentalState ? Arrival.Enraged
                                : pawn.stances.stunner.Stunned ? Arrival.Stunned
                                : Arrival.Neutral;
                            ctx.Assert(result.arrivals[i] == real, $"{pawn.def.defName} is {real}, reported {result.arrivals[i]}");
                        }

                        if (result.arrivals[0] != result.arrivals[1])
                        {
                            differing++;
                        }
                    }
                    finally
                    {
                        RemoveDrawn(ctx, result.animals);
                    }
                });
                await ctx.WaitFrames(1);
            }

            await OnMain(() =>
            {
                ctx.Attach("differing-arrivals", $"{differing} of {count} draws");
                ctx.Assert(differing > 0, $"the two animals arrived alike in all {count} draws");
            });
        }

        // ====================================================================================
        // What happens to the new animal
        // ====================================================================================

        [When("the new animal removes itself without dying")]
        public Task RemovesItself(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Pawn pawn = NewAnimal(ctx);
                TestState.For(ctx).vanishedLabel = pawn.kindDef.label;
                pawn.Destroy(DestroyMode.Vanish);
            });
        }

        [When("the new animal dies")]
        public Task Dies(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Pawn pawn = NewAnimal(ctx);
                pawn.Kill(null);
                ctx.Require(pawn.Dead, $"{pawn.def.defName} didn't die");
            });
        }

        [When("the new animal is moved {int} cells away from the machine")]
        public Task Moved(PickleContext ctx, int cells)
        {
            return OnMain(() =>
            {
                Pawn pawn = NewAnimal(ctx);
                IntVec3 from = DrawSteps.Machine(ctx).Position;
                IntVec3[] ways = { from + IntVec3.North * cells, from + IntVec3.East * cells, from + IntVec3.West * cells, from + IntVec3.South * cells };
                IntVec3 to = ways.FirstOrDefault(c => c.InBounds(pawn.Map) && c.Standable(pawn.Map));
                ctx.Require(to != default, $"there is no free cell {cells} cells from the machine");
                pawn.Position = to;
                pawn.Notify_Teleported();
            });
        }

        [When("the new animal is taken off the map without being destroyed")]
        public Task TakenOff(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Pawn pawn = NewAnimal(ctx);
                pawn.DeSpawn();
                ctx.Require(!pawn.Spawned && !pawn.Destroyed, $"{pawn.def.defName} is not merely off the map");
            });
        }

        [Then("the new animal is within {int} cells of the machine")]
        public Task Within(PickleContext ctx, int cells)
        {
            return OnMain(() =>
            {
                Pawn pawn = NewAnimal(ctx);
                float distance = (pawn.Position - DrawSteps.Machine(ctx).Position).LengthHorizontal;
                ctx.Assert(distance <= cells, $"{pawn.def.defName} is {distance:0.##} cells from the machine");
            });
        }

        [Then("the replacement is a different kind of animal from the {string} tier")]
        public Task DifferentKind(PickleContext ctx, string tier)
        {
            return OnMain(() =>
            {
                List<Pawn> animals = Arrived(ctx).Select(a => a.pawn).ToList();
                ctx.Require(animals.Count >= 2, "no replacement has come out");
                Pawn replacement = animals[animals.Count - 1];
                Pawn before = animals[animals.Count - 2];
                ctx.Assert(replacement.def != before.def, $"both are {replacement.def.defName}");
                ctx.Assert(AnimalPool.Included(Tier(ctx, tier)).Any(e => e.race == replacement.def),
                    $"{replacement.def.defName} is not in the {tier} tier");
            });
        }

        [Then("every new animal is a different kind")]
        public Task AllDifferent(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<string> kinds = Arrived(ctx).Select(a => a.pawn.def.defName).ToList();
                ctx.Assert(kinds.Distinct().Count() == kinds.Count, "the animals were: " + string.Join(", ", kinds));
            });
        }

        // ====================================================================================
        // Messages about vanished animals
        // ====================================================================================

        [Then("a message says the vanished animal was replaced by the new one from the {string} tier")]
        public Task ReplacedMessage(PickleContext ctx, string tier)
        {
            return OnMain(() => { RequireMessage(ctx, Replaced(ctx, NewAnimal(ctx), Tier(ctx, tier))); });
        }

        [Then("the message about the replacement says that it is stunned")]
        public Task ReplacedStunned(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Pawn pawn = NewAnimal(ctx);
                PoolEntry entry = AnimalPool.EntryFor(pawn.def);
                ctx.Require(entry != null, $"{pawn.def.defName} is not in the pool");
                RequireMessage(ctx, $"{Replaced(ctx, pawn, entry.tier)} {pawn.kindDef.label} is stunned for a moment.");
            });
        }

        [Then("a message says the last vanished animal could not be replaced and the payment was returned")]
        public Task ReturnedMessage(PickleContext ctx)
        {
            return OnMain(() => { RequireMessage(ctx, $"{VanishedLabel(ctx)} {Vanished}{NotReplaced} {Returned}"); });
        }

        [Then("a message says the free vanished animal could not be replaced")]
        public Task LostMessage(PickleContext ctx)
        {
            return OnMain(() =>
            {
                RequireMessage(ctx, $"{VanishedLabel(ctx)} {Vanished}{NotReplaced}");
                ctx.Assert(!Messages().Any(m => m.text.Contains(Vanished) && m.text.Contains(Returned)), "a message says a payment was returned");
            });
        }

        [Then("no message says a gacha animal vanished")]
        public Task NoVanishedMessage(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<string> found = Messages().Select(m => m.text).Where(t => t.Contains(Vanished)).ToList();
                ctx.Assert(found.Count == 0, string.Join(" | ", found));
            });
        }

        // ====================================================================================
        // Helpers (main thread)
        // ====================================================================================

        /// <summary>Everything that has come out, in the order it was made.</summary>
        private static List<ArrivedAnimal> Arrived(PickleContext ctx)
        {
            TestState state = TestState.For(ctx);
            state.Observe(RequireMap(ctx));
            ctx.Require(state.arrivals.Count > 0, "no new animal has come out of the machine");
            return state.arrivals.OrderBy(a => a.Key).Select(a => a.Value).ToList();
        }

        private static Pawn NewAnimal(PickleContext ctx)
        {
            ArrivedAnimal last = Arrived(ctx).LastOrDefault(a => a.pawn.Spawned);
            ctx.Require(last != null, "none of the new animals is on the map");
            return last.pawn;
        }

        private static Task ForEveryAnimal(PickleContext ctx, Action<Pawn> check)
        {
            return OnMain(() =>
            {
                foreach (ArrivedAnimal arrived in Arrived(ctx))
                {
                    check(arrived.pawn);
                }
            });
        }

        /// <summary>One line of the letter for each animal; two animals may be the same kind.</summary>
        private static Task CheckLetterLines(PickleContext ctx, Func<string, string> line)
        {
            return OnMain(() =>
            {
                List<string> expected = Arrived(ctx).Select(a => line(a.pawn.kindDef.label).ToLowerInvariant()).ToList();
                string[] titles = { "Lucky draw!", "Jackpot!" };
                List<ChoiceLetter> letters = Find.Archive.ArchivablesListForReading.OfType<ChoiceLetter>()
                    .Where(l => titles.Contains(l.Label.ToString())).ToList();
                ctx.Require(letters.Count == 1, $"there are {letters.Count} lucky letters");

                string body = letters[0].Text.ToString();
                List<string> lines = body.Split('\n').Select(l => l.Trim().ToLowerInvariant()).ToList();
                foreach (string wanted in expected)
                {
                    ctx.Assert(lines.Count(l => l == wanted) == expected.Count(e => e == wanted), $"the letter reads \"{body}\"");
                }
            });
        }

        private static IEnumerable<Message> Messages() => Find.Archive.ArchivablesListForReading.OfType<Message>();

        private static Message RequireMessage(PickleContext ctx, string text)
        {
            Message found = Messages().LastOrDefault(m => string.Equals(m.text, text, StringComparison.OrdinalIgnoreCase));
            ctx.Assert(found != null, $"no message \"{text}\"; the messages are: {string.Join(" | ", Messages().Select(m => m.text))}");
            return found;
        }

        private static string Replaced(PickleContext ctx, Pawn replacement, GachaTier tier)
        {
            return $"{VanishedLabel(ctx)} {Vanished}. The gacha machine gave you {replacement.kindDef.label} instead ({tier} tier).";
        }

        private static string VanishedLabel(PickleContext ctx)
        {
            string label = TestState.For(ctx).vanishedLabel;
            ctx.Require(label != null, "no animal was made to vanish in this scenario");
            return label;
        }

        private static ArrivalMode Mode(PickleContext ctx, string name)
        {
            bool ok = Enum.TryParse(name, out ArrivalMode mode);
            ctx.Require(ok, $"there is no arrival option \"{name}\"");
            return mode;
        }

        private static GachaTier Tier(PickleContext ctx, string name)
        {
            bool ok = Enum.TryParse(name, out GachaTier tier);
            ctx.Require(ok, $"there is no tier \"{name}\"");
            return tier;
        }
    }
}
