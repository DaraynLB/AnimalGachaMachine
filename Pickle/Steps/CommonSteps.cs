using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorks.Pickle.Runtime;
using Verse;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// Shared plumbing for the steps. Test tooling only, never shipped in the mod's DLL.
    ///
    /// Threading: once a game is running, Pickle calls steps on a thread-pool thread, and RimWorld
    /// refuses map access there. Every step does ALL of its game access inside <see cref="OnMain{T}"/>,
    /// which posts the work to Pickle's main-thread queue (PickleDriver.Post) and hands back the
    /// result. Nothing touches the game after an await, wherever that resumes. Waiting is done by
    /// polling with OnMain between awaits, never by blocking the main thread.
    /// </summary>
    [PickleSteps]
    public class CommonSteps
    {
        internal const string LogPrefix = "[AnimalGachaMachine tests] ";

        /// <summary>Runs <paramref name="work"/> on the game's main thread and returns its result. An
        /// exception it throws (including a failed ctx.Assert/Require) faults the returned task.</summary>
        internal static Task<T> OnMain<T>(Func<T> work)
        {
            var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
            PickleDriver.Post(() =>
            {
                try
                {
                    tcs.SetResult(work());
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });
            return tcs.Task;
        }

        internal static Task OnMain(Action work) => OnMain(() => { work(); return true; });

        /// <summary>The current map, or a failed setup if no game is running. Main thread only.</summary>
        internal static Map RequireMap(PickleContext ctx)
        {
            Map map = Current.ProgramState == ProgramState.Playing ? Find.CurrentMap : null;
            ctx.Require(map != null, "no current map; load the master test save first (Background)");
            return map;
        }

        /// <summary>Main thread only.</summary>
        internal static IntVec3 RequireCell(PickleContext ctx, Map map, int x, int z)
        {
            var cell = new IntVec3(x, 0, z);
            ctx.Require(cell.InBounds(map), $"cell ({x}, {z}) is outside the map, which is {map.Size.x} by {map.Size.z}");
            return cell;
        }

        /// <summary>
        /// Takes drawn animals off the map once a step has checked them. The mod watches each for a
        /// moment and replaces one that vanishes, so their watches are dropped first. Killing them
        /// instead would fill the cells around the machine with corpses. Main thread only.
        /// </summary>
        internal static void RemoveDrawn(PickleContext ctx, IEnumerable<Pawn> animals)
        {
            var list = animals.ToList();
            var watched = AccessTools.Field(typeof(GachaRecord), "watched")?.GetValue(GachaRecord.Current) as IList;
            ctx.Require(watched != null, "the mod's watch list was not found");
            for (int i = watched.Count - 1; i >= 0; i--)
            {
                object prize = watched[i];
                if (list.Contains((Pawn)AccessTools.Field(prize.GetType(), "animal").GetValue(prize)))
                {
                    watched.RemoveAt(i);
                }
            }

            foreach (Pawn animal in list)
            {
                animal.Destroy(DestroyMode.Vanish);
            }
        }

        /// <summary>A missing def is a setup error, never a pass. Main thread only.</summary>
        internal static ThingDef RequireThingDef(PickleContext ctx, string defName)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            ctx.Require(def != null, $"there is no ThingDef \"{defName}\" (typo, or a mod or DLC missing from the test mod list?)");
            return def;
        }

        /// <summary>Polls the condition on the main thread until it is true. False when the timeout
        /// (real time) passes first.</summary>
        internal static async Task<bool> PollUntil(PickleContext ctx, Func<bool> condition, double timeoutSeconds, int framesBetween = 5)
        {
            Stopwatch clock = Stopwatch.StartNew();
            while (true)
            {
                if (await OnMain(condition))
                {
                    return true;
                }

                if (clock.Elapsed.TotalSeconds > timeoutSeconds)
                {
                    return false;
                }

                await ctx.WaitFrames(framesBetween);
            }
        }

        /// <summary>Runs the game for real ticks, paused or not, letting frames draw between chunks.</summary>
        [When("the game runs for {int} ticks", TimeoutSeconds = 300)]
        public async Task GameRuns(PickleContext ctx, int ticks)
        {
            const int TicksPerChunk = 60;
            ctx.Require(ticks > 0, "the number of ticks must be above 0");
            int target = await OnMain(() =>
            {
                RequireMap(ctx);
                return Find.TickManager.TicksGame + ticks;
            });

            while (!await OnMain(() =>
            {
                for (int i = 0; i < TicksPerChunk && Find.TickManager.TicksGame < target; i++)
                {
                    Find.TickManager.DoSingleTick();
                }

                return Find.TickManager.TicksGame >= target;
            }))
            {
                await ctx.WaitFrames(1);
            }
        }
    }
}
