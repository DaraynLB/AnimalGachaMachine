using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>
    /// The mod's one Harmony patch. A mod that replaces the Bills tab makes its orders the game's
    /// own way, which gives a plain bill; this makes such an order for a draw a draw order. The
    /// method picks the bill's class from fixed recipe flags and offers no other way in.
    /// </summary>
    public static class DrawBillPatch
    {
        public static void Apply(Harmony harmony)
        {
            try
            {
                var make = AccessTools.Method(typeof(BillUtility), nameof(BillUtility.MakeNewBill), new[] { typeof(RecipeDef), typeof(Precept_ThingStyle) });
                if (make != null)
                {
                    harmony.Patch(make, postfix: new HarmonyMethod(typeof(DrawBillPatch), nameof(MakeDrawBill)));
                    return;
                }

                Warn("the game's method for making orders has changed");
            }
            catch (Exception ex)
            {
                Warn(ex.ToString());
            }
        }

        private static void Warn(string why)
        {
            Log.Warning("[Animal Gacha Machine] Orders added by another mod's Bills tab won't work on the gacha machine: " + why);
        }

        // By position, so that a renamed parameter doesn't break the patch.
        private static void MakeDrawBill(RecipeDef __0, Precept_ThingStyle __1, ref Bill __result)
        {
            if (__0 != null && __0.HasModExtension<GachaDrawExtension>() && !(__result is Bill_GachaDraw))
            {
                __result = new Bill_GachaDraw(__0, __1);
            }
        }
    }
}
