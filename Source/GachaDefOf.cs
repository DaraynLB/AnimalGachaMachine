using RimWorld;
using Verse;

namespace AnimalGachaMachine
{
    [DefOf]
    public static class GachaDefOf
    {
        public static ThingDef AGM_GachaMachine;
        public static DesignatorDropdownGroupDef AGM_GachaMachineStones;
        public static WorkGiverDef AGM_OperateGachaMachine;

        static GachaDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(GachaDefOf));
        }
    }
}
