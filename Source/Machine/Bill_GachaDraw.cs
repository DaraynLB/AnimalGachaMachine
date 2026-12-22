using System.Collections.Generic;
using RimWorld;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>A draw order: a workbench bill that only finishes when an animal has somewhere to go.</summary>
    public class Bill_GachaDraw : Bill_Production
    {
        // Loading and pasting need the empty constructor.
        public Bill_GachaDraw()
        {
        }

        public Bill_GachaDraw(RecipeDef recipe, Precept_ThingStyle precept = null)
            : base(recipe, precept)
        {
        }

        /// <summary>No one starts a draw from an empty tier, so nothing is carried to it.</summary>
        public override bool ShouldDoNow()
        {
            return GachaOrders.EmptyTierReason(recipe) == null && base.ShouldDoNow();
        }

        /// <summary>The line under the order.</summary>
        protected override string StatusString => GachaOrders.EmptyTierReason(recipe) ?? base.StatusString;

        /// <summary>Asked once the lever has been pulled. No ends the job with the payment unspent.</summary>
        public override bool CanFinishNow
        {
            get
            {
                GachaDrawExtension draw = recipe.GetModExtension<GachaDrawExtension>();
                if (draw != null
                    && billStack.billGiver is Building_GachaMachine machine
                    && AnimalPool.Included(draw.tier).Count > 0
                    && GachaDraw.TryFindLandingCell(machine, out _))
                {
                    return true;
                }

                Delay(this);
                return false;
            }
        }

        /// <summary>A failed draw neither counts nor reports the order as complete.</summary>
        public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
        {
            if (!RecipeWorker_GachaDraw.Deliver(this, billDoer, ingredients))
            {
                return;
            }

            if (repeatMode != BillRepeatModeDefOf.RepeatCount)
            {
                return;
            }

            if (repeatCount > 0)
            {
                repeatCount--;
            }

            if (repeatCount == 0)
            {
                Messages.Message("MessageBillComplete".Translate(LabelCap), (Thing)billStack.billGiver, MessageTypeDefOf.TaskCompletion);
            }
        }

        /// <summary>Keeps colonists from retrying a blocked or failed draw in a loop.</summary>
        internal static void Delay(Bill bill)
        {
            bill.nextTickToSearchForIngredients = Find.TickManager.TicksGame + GachaDefaults.RetryDelayTicks;
        }
    }
}
