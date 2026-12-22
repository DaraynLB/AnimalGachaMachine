using System.Collections.Generic;
using System.Linq;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>One entry of the machine's "add bill" list.</summary>
    public class GachaOrder
    {
        public RecipeDef recipe;
        public string label;

        /// <summary>Why it can't be ordered, or null.</summary>
        public string disabledReason;
    }

    /// <summary>The orders a machine offers and how one is placed.</summary>
    public static class GachaOrders
    {
        public static List<GachaOrder> For(Building_GachaMachine machine)
        {
            return machine.def.AllRecipes
                .Where(r => r.HasModExtension<GachaDrawExtension>() && r.AvailableNow && r.AvailableOnNow(machine))
                .OrderBy(r => r.displayPriority)
                .Select(r => new GachaOrder { recipe = r, label = r.LabelCap, disabledReason = EmptyTierReason(r) })
                .ToList();
        }

        /// <summary>Why this draw can't be made while its tier has no included animal, or null.</summary>
        public static string EmptyTierReason(RecipeDef recipe)
        {
            GachaDrawExtension draw = recipe.GetModExtension<GachaDrawExtension>();
            return draw != null && AnimalPool.Included(draw.tier).Count == 0
                ? "AGM_EmptyTier".Translate().ToString()
                : null;
        }

        public static Bill_GachaDraw Add(Building_GachaMachine machine, RecipeDef recipe)
        {
            var bill = new Bill_GachaDraw(recipe);
            machine.billStack.AddBill(bill);
            return bill;
        }
    }
}
