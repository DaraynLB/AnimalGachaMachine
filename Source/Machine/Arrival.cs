using System;
using RimWorld;
using Verse;
using Verse.AI;

namespace AnimalGachaMachine
{
    /// <summary>The option "Animals arrive". Saved by name.</summary>
    public enum ArrivalMode
    {
        Neutral = 0,
        Stunned = 1,
        Chance = 2,
        Enraged = 3
    }

    /// <summary>What one animal got.</summary>
    public enum Arrival
    {
        Neutral,
        Stunned,
        Enraged
    }

    public static class ArrivalRoll
    {
        /// <summary>One roll for one animal. Only <see cref="ArrivalMode.Chance"/> is left to luck.</summary>
        public static Arrival Roll(ArrivalMode mode, GachaTier tier)
        {
            switch (mode)
            {
                case ArrivalMode.Stunned:
                    return Arrival.Stunned;
                case ArrivalMode.Enraged:
                    return Arrival.Enraged;
                case ArrivalMode.Chance:
                    // Below the tier's enraged chance is enraged, its stunned chance above that is stunned.
                    GachaSettings settings = AnimalGachaMachineMod.Settings;
                    int enraged = settings.EnragedPercentOf(tier);
                    int roll = Rand.Range(0, 100);
                    return roll < enraged ? Arrival.Enraged
                        : roll < enraged + settings.StunnedPercentOf(tier) ? Arrival.Stunned
                        : Arrival.Neutral;
                default:
                    return Arrival.Neutral;
            }
        }

        /// <summary>
        /// Puts a spawned animal in the rolled state and says what it really got: an animal the game
        /// or its mod won't stun or enrage is neutral, so no text claims otherwise.
        /// </summary>
        internal static Arrival Apply(Pawn animal, Arrival rolled)
        {
            // The game ends both states at once for a downed animal.
            if (rolled == Arrival.Neutral || !animal.Spawned || animal.Downed)
            {
                return Arrival.Neutral;
            }

            try
            {
                if (rolled == Arrival.Stunned)
                {
                    animal.stances.stunner.StunFor(GachaDefaults.StunTicks, null, addBattleLog: false);
                }
                else
                {
                    // The game sends no letter for this on a wild animal, so only our text appears.
                    animal.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, forced: true, forceWake: true);
                }
            }
            catch (Exception ex)
            {
                Log.WarningOnce($"[Animal Gacha Machine] A {animal.def.defName} could not arrive {rolled}: {ex}", animal.def.shortHash ^ 0x6a6d5);
            }

            // Asked of the animal itself: an error after the state has started doesn't undo it.
            if (rolled == Arrival.Stunned)
            {
                return animal.stances?.stunner?.Stunned == true ? Arrival.Stunned : Arrival.Neutral;
            }

            // Some mods put their animals in an aggressive state of their own in place of Manhunter.
            return animal.InAggroMentalState ? Arrival.Enraged : Arrival.Neutral;
        }
    }
}
