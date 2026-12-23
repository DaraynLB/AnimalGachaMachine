using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace AnimalGachaMachine
{
    /// <summary>What one draw gave.</summary>
    public class DrawResult
    {
        public bool success;
        public GachaTier tier;
        public bool usedToken;
        public List<Pawn> animals = new List<Pawn>();

        /// <summary>The golden token that dropped, or null.</summary>
        public Thing token;
    }

    /// <summary>Picks the animal, finds it room, makes it appear. Takes no payment.</summary>
    public static class GachaDraw
    {
        // The first pick and three more if a broken animal can't be made.
        private const int MaxPicks = 4;

        private const int NormalSparkles = 10;
        private const int LuckySparkles = 30;
        private const float LuckyGlowSize = 3f;

        /// <summary>
        /// The free cell nearest the machine that an animal can stand on and walk to from the
        /// machine's front. False when there is none within the search radius.
        /// </summary>
        public static bool TryFindLandingCell(Building_GachaMachine machine, out IntVec3 cell)
        {
            cell = IntVec3.Invalid;
            Map map = machine?.Map;
            if (map == null)
            {
                return false;
            }

            IntVec3 front = machine.InteractionCell;
            TraverseParms traverse = TraverseParms.For(TraverseMode.PassDoors, Danger.Deadly);
            foreach (IntVec3 candidate in GenRadial.RadialCellsAround(machine.Position, GachaDefaults.LandingSearchRadius, false))
            {
                if (candidate.InBounds(map)
                    && candidate.Standable(map)
                    && !candidate.Fogged(map)
                    && IsFree(candidate, map)
                    && map.reachability.CanReach(front, candidate, PathEndMode.OnCell, traverse))
                {
                    cell = candidate;
                    return true;
                }
            }

            return false;
        }

        /// <summary>The two lucky drops of one draw, rolled independently.</summary>
        public static (bool second, bool token) RollLucky(GachaSettings settings, GachaTier tier)
        {
            return (Rand.Chance(settings.BogoChanceOf(tier)), Rand.Chance(settings.TokenChance));
        }

        /// <summary>
        /// One draw from a tier: an animal appears next to the machine, with sparkles and a message,
        /// or with a bigger fanfare and a letter when the draw is lucky. The result says what came
        /// out; false means nothing did.
        /// </summary>
        /// <param name="takePayment">
        /// Called once the first animal has appeared and before any lucky drop, so a token that
        /// drops can never join the stack that is about to be used up.
        /// </param>
        public static bool TryDraw(Building_GachaMachine machine, GachaTier tier, bool usedToken, out DrawResult result, Action takePayment = null)
        {
            result = new DrawResult { tier = tier, usedToken = usedToken };
            if (!TryFindLandingCell(machine, out IntVec3 cell))
            {
                return false;
            }

            Map map = machine.Map;
            if (!TrySpawnAnimal(tier, cell, map, out Pawn animal))
            {
                return false;
            }

            result.animals.Add(animal);
            result.success = true;
            takePayment?.Invoke();

            (bool second, bool token) = RollLucky(AnimalGachaMachineMod.Settings, tier);
            if (second
                && TryFindLandingCell(machine, out IntVec3 secondCell)
                && TrySpawnAnimal(tier, secondCell, map, out Pawn another))
            {
                result.animals.Add(another);
            }

            if (token)
            {
                result.token = DropToken(machine);
            }

            // One lever pull is one pull, however many animals came out.
            GachaRecord.Current?.CountPull(result.token != null);

            if (result.animals.Count > 1 || result.token != null)
            {
                ShowLucky(result);
            }
            else
            {
                ShowNormal(animal, tier);
            }

            return true;
        }

        /// <summary>Puts one golden token down by the machine's front. Null if there is no room.</summary>
        private static Thing DropToken(Building_GachaMachine machine)
        {
            Thing drop = ThingMaker.MakeThing(GachaDefOf.AGM_GoldenToken);
            if (GenPlace.TryPlaceThing(drop, machine.InteractionCell, machine.Map, ThingPlaceMode.Near, out Thing placed))
            {
                return placed;
            }

            drop.Destroy();
            return null;
        }

        private static bool IsFree(IntVec3 cell, Map map)
        {
            foreach (Thing thing in cell.GetThingList(map))
            {
                ThingCategory category = thing.def.category;
                if (category == ThingCategory.Pawn || category == ThingCategory.Item || category == ThingCategory.Building)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool TrySpawnAnimal(GachaTier tier, IntVec3 cell, Map map, out Pawn animal)
        {
            animal = null;
            var failed = new List<PoolEntry>();
            while (failed.Count < MaxPicks)
            {
                if (!AnimalPool.Included(tier).Where(e => !failed.Contains(e)).TryRandomElement(out PoolEntry entry))
                {
                    return false;
                }

                Pawn pawn = null;
                Exception error = null;
                try
                {
                    pawn = Generate(entry);
                    if (pawn != null)
                    {
                        GenSpawn.Spawn(pawn, cell, map);
                    }
                }
                catch (Exception ex)
                {
                    error = ex;
                }

                if (pawn != null && pawn.Spawned)
                {
                    // The animal is there, so the draw stands, but the error isn't swallowed.
                    if (error != null)
                    {
                        Log.WarningOnce($"[Animal Gacha Machine] A {entry.race.defName} appeared, but with an error: {error}", entry.race.shortHash ^ 0x6a6d4);
                    }

                    animal = pawn;
                    return true;
                }

                if (pawn != null && !pawn.Destroyed)
                {
                    pawn.Destroy();
                }

                failed.Add(entry);
                Log.WarningOnce($"[Animal Gacha Machine] Could not make a {entry.race.defName}: {error?.ToString() ?? "the game returned no animal"}", entry.race.shortHash ^ 0x6a6d3);
            }

            return false;
        }

        private static Pawn Generate(PoolEntry entry)
        {
            // The game's own age roll for animals starts above the baby stage for some species, so
            // the age is picked here: any age up to the life expectancy.
            float youngest = entry.kind.minGenerationAge;
            float oldest = Mathf.Max(youngest, Mathf.Min(entry.race.race.lifeExpectancy, entry.kind.maxGenerationAge));

            // No faction means wild; no mental state is started.
            return PawnGenerator.GeneratePawn(new PawnGenerationRequest(
                entry.kind,
                faction: null,
                forceGenerateNewPawn: true,
                fixedBiologicalAge: Rand.Range(youngest, oldest)));
        }

        private static void ShowNormal(Pawn animal, GachaTier tier)
        {
            Sparkle(animal, NormalSparkles, 0.6f, 0.7f);
            Messages.Message(
                "AGM_Message_Draw".Translate(animal.kindDef.label, tier.Label()),
                animal,
                MessageTypeDefOf.PositiveEvent);
        }

        /// <summary>A bigger burst and glow, a sound, and one letter covering every lucky drop.</summary>
        private static void ShowLucky(DrawResult result)
        {
            foreach (Pawn animal in result.animals)
            {
                Sparkle(animal, LuckySparkles, 1.2f, 1.1f);
                FleckMaker.ThrowLightningGlow(animal.DrawPos, animal.Map, LuckyGlowSize);
            }

            Map map = result.animals[0].Map;
            GachaDefOf.Quest_Succeded.PlayOneShotOnCamera(map);

            string first = result.animals[0].kindDef.label;
            string tier = result.tier.Label();
            string label;
            string text;
            if (result.animals.Count > 1 && result.token != null)
            {
                label = "AGM_Letter_JackpotLabel".Translate();
                text = "AGM_Letter_JackpotText".Translate(first, result.animals[1].kindDef.label, tier);
            }
            else if (result.animals.Count > 1)
            {
                label = "AGM_Letter_SecondLabel".Translate();
                text = "AGM_Letter_SecondText".Translate(first, result.animals[1].kindDef.label, tier);
            }
            else
            {
                label = "AGM_Letter_TokenLabel".Translate();
                text = "AGM_Letter_TokenText".Translate(first, tier);
            }

            Find.LetterStack.ReceiveLetter(label, text, LetterDefOf.PositiveEvent, new LookTargets(result.animals));
        }

        private static void Sparkle(Thing at, int count, float spread, float scale)
        {
            Map map = at.Map;
            Vector3 centre = at.Position.ToVector3Shifted();
            for (int i = 0; i < count; i++)
            {
                var offset = new Vector3(Rand.Range(-spread, spread), 0f, Rand.Range(-spread, spread));
                FleckCreationData data = FleckMaker.GetDataStatic(centre + offset, map, GachaDefOf.AGM_Sparkle, scale * Rand.Range(0.6f, 1.2f));
                data.velocityAngle = Rand.Range(0f, 360f);
                data.velocitySpeed = Rand.Range(0.2f, 0.6f);
                data.rotationRate = Rand.Range(-60f, 60f);
                map.flecks.CreateFleck(data);
            }
        }
    }
}
