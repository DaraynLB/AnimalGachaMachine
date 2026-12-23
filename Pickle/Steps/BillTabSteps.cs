using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// Mods that replace the game's Bills tab (task T071; see specs/001-gacha-machine/qa-report.md).
    /// A stand-in patch plays the other mod. All game access is inside OnMain.
    /// </summary>
    [PickleSteps]
    public class BillTabSteps
    {
        private const string HarmonyId = "animalgachamachine.pickle-steps.billtab";

        private static Harmony otherMod;
        private static Thing drawnFor;

        [Given("another mod has replaced the game's Bills tab")]
        public Task ReplaceTab(PickleContext ctx)
        {
            return OnMain(() =>
            {
                MethodInfo fill = FillTab(ctx);
                drawnFor = null;
                otherMod = new Harmony(HarmonyId);
                otherMod.Patch(fill, prefix: new HarmonyMethod(typeof(BillTabSteps), nameof(OtherTab)));
            });
        }

        [Then("the other mod's Bills tab was drawn for the gacha machine")]
        public async Task OtherTabDrawn(PickleContext ctx)
        {
            bool drawn = await PollUntil(ctx, () => drawnFor is Building_GachaMachine, 10);
            ctx.Assert(drawn, "the other mod's Bills tab was not drawn for the gacha machine");
        }

        [Then("the gacha orders tab draws nothing of its own")]
        public Task DrawsNothing(PickleContext ctx)
        {
            return OnMain(() => ctx.Assert(UsesGameTab(ctx), "the gacha orders tab draws its own list"));
        }

        [Then("the gacha orders tab draws the mod's own list")]
        public Task DrawsOwnList(PickleContext ctx)
        {
            return OnMain(() => ctx.Assert(!UsesGameTab(ctx), "the gacha orders tab leaves the drawing to the game's tab"));
        }

        [When("another mod orders a {string} draw at the machine")]
        public Task OtherOrder(PickleContext ctx, string tier)
        {
            return OnMain(() => AddOrder(ctx, "AGM_Draw_" + tier));
        }

        [When("another mod orders a golden token {string} draw at the machine")]
        public Task OtherTokenOrder(PickleContext ctx, string tier)
        {
            return OnMain(() => AddOrder(ctx, "AGM_TokenDraw_" + tier));
        }

        [Then("the order is a gacha draw order")]
        public Task IsDrawOrder(PickleContext ctx)
        {
            return OnMain(() =>
            {
                BillStack stack = DrawSteps.Machine(ctx).billStack;
                ctx.Require(stack.Count == 1, $"the machine has {stack.Count} orders");
                ctx.Assert(stack[0] is Bill_GachaDraw, $"the order is a {stack[0].GetType().Name}");
            });
        }

        [Then("a bill the game makes for the recipe {string} is not a gacha draw order")]
        public Task IsOrdinaryBill(PickleContext ctx, string defName)
        {
            return OnMain(() =>
            {
                Bill bill = BillUtility.MakeNewBill(Recipe(ctx, defName));
                ctx.Assert(!(bill is Bill_GachaDraw), $"the bill for {defName} is a gacha draw order");
            });
        }

        [AfterScenario(null)]
        public Task RemoveOtherMod(PickleContext ctx)
        {
            if (otherMod == null)
            {
                return Task.CompletedTask;
            }

            return OnMain(() =>
            {
                otherMod.UnpatchAll(HarmonyId);
                otherMod = null;
                drawnFor = null;
                if (Current.ProgramState == ProgramState.Playing)
                {
                    ((MainTabWindow_Inspect)MainButtonDefOf.Inspect.TabWindow).OpenTabType = null;
                }
            });
        }

        // ====================================================================================
        // Helpers (main thread)
        // ====================================================================================

        private static bool OtherTab()
        {
            drawnFor = Find.Selector.SingleSelectedThing;
            return false;
        }

        private static MethodInfo FillTab(PickleContext ctx)
        {
            MethodInfo fill = AccessTools.Method(typeof(ITab_Bills), "FillTab");
            ctx.Require(fill != null, "the game's Bills tab has no FillTab");
            return fill;
        }

        /// <summary>What the orders tab decided when it was opened.</summary>
        private static bool UsesGameTab(PickleContext ctx)
        {
            FieldInfo field = AccessTools.Field(typeof(ITab_GachaDraws), "useGameTab");
            ctx.Require(field != null, "the orders tab has no field \"useGameTab\"");
            return (bool)field.GetValue(InspectTabManager.GetSharedInstance(typeof(ITab_GachaDraws)));
        }

        private static RecipeDef Recipe(PickleContext ctx, string defName)
        {
            RecipeDef recipe = DefDatabase<RecipeDef>.GetNamedSilentFail(defName);
            ctx.Require(recipe != null, $"there is no RecipeDef \"{defName}\"");
            return recipe;
        }

        private static void AddOrder(PickleContext ctx, string defName)
        {
            DrawSteps.Machine(ctx).billStack.AddBill(BillUtility.MakeNewBill(Recipe(ctx, defName)));
        }
    }
}
