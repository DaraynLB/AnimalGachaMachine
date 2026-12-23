using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorld;
using Verse;

namespace AnimalGachaMachine.Steps
{
    /// <summary>An animal that wasn't on the map after the load, as it was first seen.</summary>
    internal sealed class ArrivedAnimal
    {
        public Pawn pawn;
        public IntVec3 cell;
        public bool freeStandable;
    }

    /// <summary>
    /// What one scenario remembers between steps, shared by the step classes. Main thread only.
    /// The master map has no animals, so every animal that shows up came out of the machine: the
    /// game's own wild animal spawner is switched off for the test session.
    /// </summary>
    internal sealed class TestState
    {
        private static readonly ConditionalWeakTable<PickleContext, TestState> States = new ConditionalWeakTable<PickleContext, TestState>();
        private static bool spawnerOff;

        public int? notedSilver;

        /// <summary>Whether the gacha warning was open after the last load, before dialogs were closed.</summary>
        public bool? warningOpenAfterLoad;

        /// <summary>By thing ID, so dead or wandered animals still count.</summary>
        public readonly Dictionary<int, ArrivedAnimal> arrivals = new Dictionary<int, ArrivedAnimal>();

        /// <summary>The kind label of the last animal a step made vanish.</summary>
        public string vanishedLabel;

        public static TestState For(PickleContext ctx)
        {
            TurnOffWildSpawner(ctx);
            return States.GetOrCreateValue(ctx);
        }

        /// <summary>Records the animals that are new since the last look.</summary>
        public void Observe(Map map)
        {
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn pawn = pawns[i];
                if (!pawn.RaceProps.Animal || arrivals.ContainsKey(pawn.thingIDNumber))
                {
                    continue;
                }

                arrivals[pawn.thingIDNumber] = new ArrivedAnimal
                {
                    pawn = pawn,
                    cell = pawn.Position,
                    freeStandable = pawn.Position.Standable(map) && !pawn.Position.GetThingList(map).Any(t => t is Building),
                };
            }
        }

        private static void TurnOffWildSpawner(PickleContext ctx)
        {
            if (spawnerOff)
            {
                return;
            }

            var spawn = AccessTools.Method(typeof(WildAnimalSpawner), nameof(WildAnimalSpawner.SpawnRandomWildAnimalAt));
            ctx.Require(spawn != null, "the game's wild animal spawn method was not found");
            new Harmony("animalgachamachine.pickle-steps.wild").Patch(spawn, prefix: new HarmonyMethod(typeof(TestState), nameof(NoWildAnimal)));
            spawnerOff = true;
        }

        private static bool NoWildAnimal(ref bool __result)
        {
            __result = false;
            return false;
        }
    }
}
