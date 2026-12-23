using System.Collections.Generic;
using RimWorld;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>One drawn animal, watched for a moment in case it removes itself. Not saved.</summary>
    internal sealed class WatchedPrize
    {
        public Pawn animal;

        // Where it was last seen: a destroyed pawn no longer knows.
        public IntVec3 cell;
        public Map map;

        public Building_GachaMachine machine;
        public GachaTier tier;

        /// <summary>What was used up for it, or null for a free second animal or a free draw.</summary>
        public List<ThingDefCountClass> payment;

        /// <summary>
        /// The order that paid for it, or null. It waits if the payment comes back. The order may
        /// have been deleted since; delaying it then does nothing.
        /// </summary>
        public Bill bill;

        /// <summary>The kinds that vanished in this draw, shared by all its animals.</summary>
        public HashSet<ThingDef> vanishedKinds;

        /// <summary>How many animals have already stood in for this prize.</summary>
        public int replacements;

        public int watchUntilTick;
    }
}
