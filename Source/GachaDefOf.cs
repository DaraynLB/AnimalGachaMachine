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
        public static RecipeDef AGM_TokenDraw_Bronze;
        public static RecipeDef AGM_TokenDraw_Silver;
        public static RecipeDef AGM_TokenDraw_Gold;
        public static RecipeDef AGM_TokenDraw_Platinum;
        public static ThingDef AGM_GoldenToken;
        public static FleckDef AGM_Sparkle;
        public static ThoughtDef AGM_NotGambling;

        /// <summary>The base game's sound for a lucky draw.</summary>
        public static SoundDef Quest_Succeded;

        static GachaDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(GachaDefOf));
        }
    }
}
