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
    /// The warning pop-up, the mood boost and the pull counter (task T062; see
    /// specs/001-gacha-machine/qa-report.md). All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class RecordSteps
    {
        private const string WarningTitle = "Gacha machine";

        // The steps' own copy of contracts/ui-and-text.md, not read from the mod.
        private const string WarningText =
            "It is highly recommended to look over the list of creatures the machine pulls from in the mod "
            + "options menu before playing. Not all mod authors include prices on their creatures, the mod cannot "
            + "account for every creature and every mod, and it is entirely possible a rather nasty surprise could "
            + "come out if you are not careful. You can also adjust the price of each tier there to suit your mod "
            + "list. Selection and pricing may vary! All purchases are final! No refunds.";

        // ====================================================================================
        // The warning
        // ====================================================================================

        [Given("this colony has not been warned about the gacha machine")]
        public Task NotWarned(PickleContext ctx)
        {
            return OnMain(() => { Record(ctx).WarningShown = false; });
        }

        [Then("this colony is still not marked as warned")]
        public Task StillNotWarned(PickleContext ctx)
        {
            return OnMain(() => ctx.Assert(!Record(ctx).WarningShown, "the colony is marked as warned"));
        }

        [Then("the gacha warning is open, titled {string}, with the customer's text and one OK button")]
        public Task WarningIsOpen(PickleContext ctx, string title)
        {
            return OnMain(() =>
            {
                RequireMap(ctx);
                List<Dialog_MessageBox> boxes = Warnings();
                ctx.Assert(boxes.Count == 1, $"{boxes.Count} gacha warnings are open");
                Dialog_MessageBox box = boxes[0];
                ctx.Assert(box.title == title, $"the title is \"{box.title}\"");
                string body = box.text.ToString();
                ctx.Assert(body == WarningText, $"the text reads \"{body}\"");
                ctx.Assert(box.buttonAText == "OK".Translate().ToString() && box.buttonBText == null && box.buttonCText == null,
                    $"the buttons are \"{box.buttonAText}\", \"{box.buttonBText}\" and \"{box.buttonCText}\"");
                ctx.Assert(Record(ctx).WarningShown, "the colony is not marked as warned");
            });
        }

        [Then("no gacha warning is open")]
        public Task NoWarning(PickleContext ctx)
        {
            return OnMain(() =>
            {
                RequireMap(ctx);
                ctx.Assert(Warnings().Count == 0, "the gacha warning is open");
            });
        }

        [When("I close the gacha warning")]
        public Task CloseWarning(PickleContext ctx)
        {
            return OnMain(() =>
            {
                ctx.Require(Warnings().Count > 0, "there is no gacha warning to close");
                CloseWarnings();
            });
        }

        [Then("no gacha warning popped up while the save loaded")]
        public Task NoWarningOnLoad(PickleContext ctx)
        {
            return OnMain(() =>
            {
                bool? open = TestState.For(ctx).warningOpenAfterLoad;
                ctx.Require(open.HasValue, "no save was loaded back in this scenario");
                ctx.Assert(!open.Value, "the gacha warning popped up while the save loaded");
            });
        }

        [AfterScenario(null)]
        public Task CloseLeftOverWarning(PickleContext ctx)
        {
            return OnMain(CloseWarnings);
        }

        [When("{string} completes the gacha machine frame at \\({int}, {int})")]
        public Task CompletesFrame(PickleContext ctx, string name, int x, int z)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                IntVec3 cell = RequireCell(ctx, map, x, z);
                Frame frame = cell.GetThingList(map).OfType<Frame>()
                    .FirstOrDefault(f => f.def.entityDefToBuild is ThingDef def && def.thingClass == typeof(Building_GachaMachine));
                ctx.Require(frame != null, $"there is no gacha machine frame at ({x}, {z})");
                frame.CompleteConstruction(Colonist(ctx, name));
                ctx.Require(cell.GetThingList(map).OfType<Building_GachaMachine>().Any(), "completing the frame left no gacha machine");
            });
        }

        // ====================================================================================
        // The mood boost
        // ====================================================================================

        [Then("the gambling memory is called {string} and described {string}")]
        public Task MemoryText(PickleContext ctx, string label, string description)
        {
            return OnMain(() =>
            {
                ThoughtStage stage = Stage(ctx);
                ctx.Assert(stage.label == label && stage.description == description,
                    $"the memory is called \"{stage.label}\" and described \"{stage.description}\"");
            });
        }

        [Then("the gambling memory gives {int} mood, stacks to {int} and lasts {int} day")]
        public Task MemoryNumbers(PickleContext ctx, int mood, int stack, int days)
        {
            return OnMain(() =>
            {
                ThoughtStage stage = Stage(ctx);
                ThoughtDef def = Thought(ctx);
                ctx.Assert(Math.Abs(stage.baseMoodEffect - mood) < 0.001f && def.stackLimit == stack
                    && Math.Abs(def.durationDays - days) < 0.001f && Math.Abs(def.stackedEffectMultiplier - 1f) < 0.001f,
                    $"mood {stage.baseMoodEffect}, stack limit {def.stackLimit}, {def.durationDays} days, "
                    + $"stacked effect multiplier {def.stackedEffectMultiplier}");
            });
        }

        [Then("{string} has {int} gambling memories giving {int} mood")]
        public Task Memories(PickleContext ctx, string name, int count, int mood)
        {
            return OnMain(() =>
            {
                Pawn pawn = Colonist(ctx, name);
                List<Thought_Memory> memories = GamblingMemories(ctx, pawn);
                float offset = memories.Count == 0 ? 0f : pawn.needs.mood.thoughts.MoodOffsetOfGroup(memories[0]);
                ctx.Assert(memories.Count == count && Math.Abs(offset - mood) < 0.001f,
                    $"{name} has {memories.Count} gambling memories giving {offset} mood");
            });
        }

        [Then("no colonist other than {string} has a gambling memory")]
        public Task NobodyElse(PickleContext ctx, string name)
        {
            return OnMain(() =>
            {
                Pawn puller = Colonist(ctx, name);
                List<string> others = RequireMap(ctx).mapPawns.FreeColonists
                    .Where(p => p != puller && GamblingMemories(ctx, p).Count > 0)
                    .Select(p => p.LabelShort).ToList();
                ctx.Assert(others.Count == 0, "also have one: " + string.Join(", ", others));
            });
        }

        [When("I make the oldest gambling memory of {string} {int} ticks older")]
        public Task Age(PickleContext ctx, string name, int ticks)
        {
            return OnMain(() =>
            {
                List<Thought_Memory> memories = GamblingMemories(ctx, Colonist(ctx, name));
                ctx.Require(memories.Count > 0, $"{name} has no gambling memory");
                memories.OrderByDescending(m => m.age).First().age += ticks;
            });
        }

        // ====================================================================================
        // The counter
        // ====================================================================================

        [Then("the colony has made {int} pulls, {int} since the last golden token")]
        public Task Pulls(PickleContext ctx, int total, int sinceToken)
        {
            return OnMain(() =>
            {
                GachaRecord record = Record(ctx);
                ctx.Assert(record.TotalPulls == total && record.PullsSinceToken == sinceToken,
                    $"the colony has {record.TotalPulls} pulls, {record.PullsSinceToken} since the last golden token");
            });
        }

        [Then("the panel of the gacha machine at \\({int}, {int}) shows {int} pulls and {int} since the last golden token")]
        public Task Panel(PickleContext ctx, int x, int z, int total, int sinceToken)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                Building_GachaMachine machine = RequireCell(ctx, map, x, z).GetThingList(map).OfType<Building_GachaMachine>().FirstOrDefault();
                ctx.Require(machine != null, $"there is no gacha machine at ({x}, {z})");
                string panel = machine.GetInspectString();
                List<string> lines = panel.Split('\n').Select(l => l.TrimEnd('\r')).ToList();
                ctx.Assert(lines.All(l => l.Trim().Length > 0), $"the panel has a blank line: \"{panel}\"");
                ctx.Assert(lines.Contains($"Pulls in this colony: {total}") && lines.Contains($"Pulls since the last golden token: {sinceToken}"),
                    $"the panel reads \"{panel}\"");
            });
        }

        // ====================================================================================
        // Helpers (main thread)
        // ====================================================================================

        /// <summary>The open pop-ups with the warning's title or text.</summary>
        internal static List<Dialog_MessageBox> Warnings()
        {
            return Find.WindowStack.Windows.OfType<Dialog_MessageBox>()
                .Where(d => d.title == WarningTitle || d.text.ToString() == WarningText)
                .ToList();
        }

        private static void CloseWarnings()
        {
            if (Current.Root == null || Find.WindowStack == null)
            {
                return;
            }

            foreach (Dialog_MessageBox box in Warnings())
            {
                Find.WindowStack.TryRemove(box, false);
            }
        }

        private static GachaRecord Record(PickleContext ctx)
        {
            GachaRecord record = GachaRecord.Current;
            ctx.Require(record != null, "no game is running");
            return record;
        }

        private static ThoughtDef Thought(PickleContext ctx)
        {
            ThoughtDef def = DefDatabase<ThoughtDef>.GetNamedSilentFail("AGM_NotGambling");
            ctx.Require(def != null, "there is no ThoughtDef \"AGM_NotGambling\"");
            return def;
        }

        private static ThoughtStage Stage(PickleContext ctx)
        {
            ThoughtDef def = Thought(ctx);
            ctx.Assert(def.stages != null && def.stages.Count == 1, "the memory doesn't have exactly one stage");
            return def.stages[0];
        }

        private static Pawn Colonist(PickleContext ctx, string name)
        {
            Pawn pawn = RequireMap(ctx).mapPawns.FreeColonistsSpawned.FirstOrDefault(p => p.LabelShort == name);
            ctx.Require(pawn != null, $"there is no gacha worker \"{name}\"");
            return pawn;
        }

        private static List<Thought_Memory> GamblingMemories(PickleContext ctx, Pawn pawn)
        {
            ThoughtDef def = Thought(ctx);
            return pawn.needs?.mood?.thoughts?.memories?.Memories.Where(m => m.def == def).ToList() ?? new List<Thought_Memory>();
        }
    }
}
