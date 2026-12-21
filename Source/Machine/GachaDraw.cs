using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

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

        /// <summary>
        /// One draw from a tier: an animal appears next to the machine, with sparkles and a message.
        /// The result says what came out; false means nothing did.
        /// </summary>
        public static bool TryDraw(Building_GachaMachine machine, GachaTier tier, bool usedToken, out DrawResult result)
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
            ShowNormal(animal, tier);
            return true;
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
                string problem = "the game returned no animal";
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
                    problem = ex.Message;
                }

                if (pawn != null && pawn.Spawned)
                {
                    animal = pawn;
                    return true;
                }

                if (pawn != null && !pawn.Destroyed)
                {
                    pawn.Destroy();
                }

                failed.Add(entry);
                Log.WarningOnce($"[Animal Gacha Machine] Could not make a {entry.race.defName}: {problem}", entry.race.shortHash ^ 0x6a6d3);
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
