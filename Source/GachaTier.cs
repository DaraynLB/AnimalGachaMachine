using Verse;

namespace AnimalGachaMachine
{
    /// <summary>The four draw tiers, lowest first. Saved by name in the mod options.</summary>
    public enum GachaTier
    {
        Bronze = 0,
        Silver = 1,
        Gold = 2,
        Platinum = 3
    }

    public static class GachaTierText
    {
        /// <summary>The translated tier name.</summary>
        public static string Label(this GachaTier tier) => ("AGM_Tier_" + tier).Translate();
    }
}
