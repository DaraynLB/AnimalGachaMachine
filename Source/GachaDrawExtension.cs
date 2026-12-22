using Verse;

namespace AnimalGachaMachine
{
    /// <summary>On a draw recipe: which tier it draws from and what it is paid with.</summary>
    public class GachaDrawExtension : DefModExtension
    {
        public GachaTier tier;

        /// <summary>True when a golden token pays instead of silver.</summary>
        public bool usesToken;
    }
}
