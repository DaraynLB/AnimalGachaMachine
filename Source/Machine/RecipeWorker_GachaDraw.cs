using System.Collections.Generic;
using RimWorld;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>Makes the draw and takes the payment only once an animal has appeared.</summary>
    public class RecipeWorker_GachaDraw : RecipeWorker
    {
        /// <summary>The game calls this before the draw; nothing is used up here.</summary>
        public override void ConsumeIngredient(Thing ingredient, RecipeDef recipe, Map map)
        {
        }

        /// <summary>
        /// Reached only by a plain bill (another mod's bill tool); <see cref="Bill_GachaDraw"/> calls
        /// <see cref="Deliver"/> itself. The game has lowered a plain bill's count already.
        /// </summary>
        public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
        {
            if (!(billDoer?.CurJob?.bill is Bill_Production bill) || bill is Bill_GachaDraw)
            {
                return;
            }

            if (!Deliver(bill, billDoer, ingredients) && bill.repeatMode == BillRepeatModeDefOf.RepeatCount)
            {
                bill.repeatCount++;
            }
        }

        /// <summary>
        /// Draws for a finished order. On success the payment is used up; otherwise it goes back
        /// beside the machine and the order waits before the next try.
        /// </summary>
        internal static bool Deliver(Bill bill, Pawn billDoer, List<Thing> ingredients)
        {
            GachaDrawExtension draw = bill.recipe.GetModExtension<GachaDrawExtension>();
            var machine = bill.billStack?.billGiver as Building_GachaMachine;
            // Silver and golden token are taken the same way: all of it, once an animal is there.
            // What was really used up is noted, in case it has to be given back.
            List<ThingDefCountClass> TakePayment()
            {
                var paid = new List<ThingDefCountClass>();
                foreach (Thing payment in ingredients)
                {
                    if (payment.Destroyed)
                    {
                        continue;
                    }

                    ThingDefCountClass part = paid.Find(p => p.thingDef == payment.def);
                    if (part == null)
                    {
                        paid.Add(new ThingDefCountClass(payment.def, payment.stackCount));
                    }
                    else
                    {
                        part.count += payment.stackCount;
                    }

                    payment.Destroy();
                }

                return paid;
            }

            if (draw != null && machine != null && GachaDraw.TryDraw(machine, draw.tier, draw.usesToken, out _, TakePayment, bill))
            {
                // Only the one who pulled the lever; a worker from another mod may have no mood.
                billDoer?.needs?.mood?.thoughts?.memories?.TryGainMemory(GachaDefOf.AGM_NotGambling);
                return true;
            }

            // Whole stacks still lie on the floor; parts split off a stack are nowhere yet.
            IntVec3 beside = machine?.Position ?? billDoer.Position;
            foreach (Thing payment in ingredients)
            {
                if (!payment.Destroyed && !payment.Spawned)
                {
                    GenPlace.TryPlaceThing(payment, beside, billDoer.Map, ThingPlaceMode.Near);
                }
            }

            Messages.Message("AGM_Message_Jammed".Translate(), machine, MessageTypeDefOf.NegativeEvent);
            Bill_GachaDraw.Delay(bill);
            return false;
        }
    }
}
