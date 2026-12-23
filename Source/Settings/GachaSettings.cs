using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace AnimalGachaMachine
{
    /// <summary>
    /// The mod options. Only differences from <see cref="GachaDefaults"/> are written. The rules are
    /// enforced here, by the setters and by <see cref="Repair"/>, so the options window and any other
    /// caller get the same behaviour.
    /// </summary>
    public class GachaSettings : ModSettings
    {
        private const int TierCount = 4;

        // Room to keep the three starts apart without overflowing.
        private const int HighestStart = int.MaxValue - 3;

        private int[] prices = (int[])GachaDefaults.Prices.Clone();
        private int silverStart = GachaDefaults.SilverStart;
        private int goldStart = GachaDefaults.GoldStart;
        private int platinumStart = GachaDefaults.PlatinumStart;
        private float[] bogoChances = (float[])GachaDefaults.BogoChances.Clone();
        private float tokenChance = GachaDefaults.TokenChance;
        private ArrivalMode arrivalMode = GachaDefaults.ArrivalMode;

        // Whole percents, used by ArrivalMode.Chance. A tier's two never add up to more than 100.
        private int[] enragedPercents = DefaultArrivalPercents();
        private int[] stunnedPercents = DefaultArrivalPercents();

        /// <summary>Race defName to tier; only animals moved by hand.</summary>
        private Dictionary<string, GachaTier> tierMoves = new Dictionary<string, GachaTier>();

        /// <summary>Race defName to included; only animals that differ from their default.</summary>
        private Dictionary<string, bool> includeOverrides = new Dictionary<string, bool>();

        /// <summary>Silver per draw, indexed by <see cref="GachaTier"/>.</summary>
        public IReadOnlyList<int> Prices => prices;

        public Dictionary<string, GachaTier> TierMoves => tierMoves;

        public Dictionary<string, bool> IncludeOverrides => includeOverrides;

        public int PriceOf(GachaTier tier) => prices[(int)tier];

        public void SetPrice(GachaTier tier, int price)
        {
            prices[(int)tier] = ClampPrice(price);
        }

        /// <summary>Market value where the Silver tier starts. Raising it pushes the later starts up.</summary>
        public int SilverStart
        {
            get => silverStart;
            set
            {
                silverStart = Mathf.Clamp(value, 1, HighestStart);
                KeepStartsInOrder();
            }
        }

        /// <summary>Always above the Silver start. Raising it pushes the Platinum start up.</summary>
        public int GoldStart
        {
            get => goldStart;
            set
            {
                goldStart = Mathf.Clamp(value, 1, HighestStart + 1);
                KeepStartsInOrder();
            }
        }

        /// <summary>Always above the Gold start.</summary>
        public int PlatinumStart
        {
            get => platinumStart;
            set
            {
                platinumStart = Mathf.Clamp(value, 1, HighestStart + 2);
                KeepStartsInOrder();
            }
        }

        /// <summary>The chance that a draw from this tier gives a second animal.</summary>
        public float BogoChanceOf(GachaTier tier) => bogoChances[(int)tier];

        public void SetBogoChance(GachaTier tier, float chance)
        {
            bogoChances[(int)tier] = ClampChance(chance, GachaDefaults.BogoChances[(int)tier]);
        }

        public float TokenChance
        {
            get => tokenChance;
            set => tokenChance = ClampChance(value, GachaDefaults.TokenChance);
        }

        /// <summary>How animals arrive.</summary>
        public ArrivalMode ArrivalMode
        {
            get => arrivalMode;
            set => arrivalMode = Enum.IsDefined(typeof(ArrivalMode), value) ? value : GachaDefaults.ArrivalMode;
        }

        public int EnragedPercentOf(GachaTier tier) => enragedPercents[(int)tier];

        public int StunnedPercentOf(GachaTier tier) => stunnedPercents[(int)tier];

        /// <summary>Cut down to fit beside the tier's stunned chance.</summary>
        public void SetEnragedPercent(GachaTier tier, int percent)
        {
            enragedPercents[(int)tier] = Mathf.Clamp(percent, 0, 100 - stunnedPercents[(int)tier]);
        }

        /// <summary>Cut down to fit beside the tier's enraged chance.</summary>
        public void SetStunnedPercent(GachaTier tier, int percent)
        {
            stunnedPercents[(int)tier] = Mathf.Clamp(percent, 0, 100 - enragedPercents[(int)tier]);
        }

        // The pool shows these changes once it is rebuilt (AnimalGachaMachineMod.ApplySettings).

        /// <summary>Puts an animal in a tier by hand. It stays there whatever the ranges are.</summary>
        public void MoveToTier(PoolEntry animal, GachaTier tier)
        {
            tierMoves[animal.race.defName] = tier;
        }

        /// <summary>Lets the market value decide the animal's tier again.</summary>
        public void MoveToAuto(PoolEntry animal)
        {
            tierMoves.Remove(animal.race.defName);
        }

        /// <summary>Only a choice that differs from the animal's default is kept.</summary>
        public void SetIncluded(PoolEntry animal, bool included)
        {
            bool byDefault = animal.specialReasonKey == null;
            if (included == byDefault)
            {
                includeOverrides.Remove(animal.race.defName);
            }
            else
            {
                includeOverrides[animal.race.defName] = included;
            }
        }

        /// <summary>
        /// Includes or excludes every animal loaded from one source, special cases too: the player
        /// asked for all of them.
        /// </summary>
        public void SetSourceIncluded(string sourceId, bool included)
        {
            foreach (PoolEntry animal in AnimalPool.All)
            {
                if (animal.sourceId == sourceId)
                {
                    SetIncluded(animal, included);
                }
            }
        }

        public void ResetToDefaults()
        {
            prices = (int[])GachaDefaults.Prices.Clone();
            silverStart = GachaDefaults.SilverStart;
            goldStart = GachaDefaults.GoldStart;
            platinumStart = GachaDefaults.PlatinumStart;
            bogoChances = (float[])GachaDefaults.BogoChances.Clone();
            tokenChance = GachaDefaults.TokenChance;
            arrivalMode = GachaDefaults.ArrivalMode;
            enragedPercents = DefaultArrivalPercents();
            stunnedPercents = DefaultArrivalPercents();
            tierMoves.Clear();
            includeOverrides.Clear();
        }

        public override void ExposeData()
        {
            base.ExposeData();
            for (int i = 0; i < TierCount; i++)
            {
                Scribe_Values.Look(ref prices[i], "price" + (GachaTier)i, GachaDefaults.Prices[i]);
            }

            Scribe_Values.Look(ref silverStart, "silverStart", GachaDefaults.SilverStart);
            Scribe_Values.Look(ref goldStart, "goldStart", GachaDefaults.GoldStart);
            Scribe_Values.Look(ref platinumStart, "platinumStart", GachaDefaults.PlatinumStart);
            for (int i = 0; i < TierCount; i++)
            {
                Scribe_Values.Look(ref bogoChances[i], "bogoChance" + (GachaTier)i, GachaDefaults.BogoChances[i]);
            }

            Scribe_Values.Look(ref tokenChance, "tokenChance", GachaDefaults.TokenChance);

            // Read as text, so a name this version doesn't know becomes the default without an error.
            string savedArrival = arrivalMode.ToString();
            Scribe_Values.Look(ref savedArrival, "arrivalMode", GachaDefaults.ArrivalMode.ToString());
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                ArrivalMode = Enum.TryParse(savedArrival, out ArrivalMode mode) ? mode : GachaDefaults.ArrivalMode;
            }

            for (int i = 0; i < TierCount; i++)
            {
                int byDefault = DefaultArrivalPercent(i);
                Scribe_Values.Look(ref enragedPercents[i], "enragedPercent" + (GachaTier)i, byDefault);
                Scribe_Values.Look(ref stunnedPercents[i], "stunnedPercent" + (GachaTier)i, byDefault);
            }

            Scribe_Collections.Look(ref tierMoves, "tierMoves", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref includeOverrides, "includeOverrides", LookMode.Value, LookMode.Value);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                Repair();
            }
        }

        private void Repair()
        {
            for (int i = 0; i < TierCount; i++)
            {
                prices[i] = ClampPrice(prices[i]);
                bogoChances[i] = ClampChance(bogoChances[i], GachaDefaults.BogoChances[i]);

                // A hand-edited pair over 100 keeps enraged and cuts stunned.
                enragedPercents[i] = Mathf.Clamp(enragedPercents[i], 0, 100);
                stunnedPercents[i] = Mathf.Clamp(stunnedPercents[i], 0, 100 - enragedPercents[i]);
            }

            silverStart = Mathf.Clamp(silverStart, 1, HighestStart);
            KeepStartsInOrder();
            tokenChance = ClampChance(tokenChance, GachaDefaults.TokenChance);
            tierMoves ??= new Dictionary<string, GachaTier>();
            // A number that is no tier would be read past the end of the pool's lists.
            tierMoves.RemoveAll(move => !Enum.IsDefined(typeof(GachaTier), move.Value));
            includeOverrides ??= new Dictionary<string, bool>();
        }

        private void KeepStartsInOrder()
        {
            goldStart = Mathf.Clamp(goldStart, silverStart + 1, HighestStart + 1);
            platinumStart = Mathf.Clamp(platinumStart, goldStart + 1, HighestStart + 2);
        }

        private static int DefaultArrivalPercent(int tier) => Mathf.RoundToInt(GachaDefaults.ArrivalChances[tier] * 100f);

        private static int[] DefaultArrivalPercents()
        {
            var percents = new int[TierCount];
            for (int i = 0; i < TierCount; i++)
            {
                percents[i] = DefaultArrivalPercent(i);
            }

            return percents;
        }

        private static int ClampPrice(int price) => Mathf.Clamp(price, GachaDefaults.MinPrice, GachaDefaults.MaxPrice);

        private static float ClampChance(float chance, float fallback) => float.IsNaN(chance) ? fallback : Mathf.Clamp01(chance);
    }
}
