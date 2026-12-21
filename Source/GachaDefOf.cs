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
        public static RecipeDef AGM_Draw_Bronze;
        public static RecipeDef AGM_Draw_Silver;
        public static RecipeDef AGM_Draw_Gold;
        public static RecipeDef AGM_Draw_Platinum;
        public static FleckDef AGM_Sparkle;

        static GachaDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(GachaDefOf));
        }
    }
}
