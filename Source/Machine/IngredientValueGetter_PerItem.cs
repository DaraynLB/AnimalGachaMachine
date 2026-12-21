using RimWorld;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>
    /// Counts every ingredient per item, whatever it is. The vanilla getter (volume) works in tenths
    /// for silver and can round a price up; this one asks for exactly the listed count.
    /// </summary>
    public class IngredientValueGetter_PerItem : IngredientValueGetter
    {
        public override float ValuePerUnitOf(ThingDef t)
        {
            return 1f;
        }

        public override string BillRequirementsDescription(RecipeDef r, IngredientCount ing)
        {
            return ing.GetBaseCount() + "x " + ing.filter.Summary;
        }

        public override string ExtraDescriptionLine(RecipeDef r)
        {
            return null;
        }
    }
}
