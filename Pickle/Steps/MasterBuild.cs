using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RimWorks.Pickle;
using RimWorld;
using RimWorld.Planet;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// Builds the master test map from <see cref="MasterMap"/>, and the checks shared by the build, the
    /// trial load and every scenario's load. Taken from the Rescue Statue mod's working setup: the
    /// game's quick test path with a fixed seed, run directly on the main thread (not as a long event,
    /// which would never start with Pickle's fast mode).
    /// </summary>
    internal static class MasterBuild
    {
        private const double MenuTimeoutSeconds = 120;
        private const double GenerationTimeoutSeconds = 270;

        private static volatile string generationError;

        private static CellRect PenRect => CellRect.FromLimits(new IntVec3(MasterMap.PenMinX, 0, MasterMap.PenMinZ), new IntVec3(MasterMap.PenMaxX, 0, MasterMap.PenMaxZ));

        private static CellRect AreaRect => CellRect.FromLimits(new IntVec3(MasterMap.AreaMinX, 0, MasterMap.AreaMinZ), new IntVec3(MasterMap.AreaMaxX, 0, MasterMap.AreaMaxZ));

        public static async Task BuildMap(PickleContext ctx)
        {
            if (await OnMain(() => Current.ProgramState != ProgramState.Entry || Current.Game != null))
            {
                await OnMain(() => GenScene.GoToMainMenu());
            }

            bool atMenu = await PollUntil(ctx, () =>
                Current.ProgramState == ProgramState.Entry && Current.Game == null && !LongEventHandler.AnyEventNowOrWaiting,
                MenuTimeoutSeconds);
            ctx.Require(atMenu, "building the master: the game did not get back to the main menu in time: " + await OnMain(DescribeGameState));

            generationError = null;
            await OnMain(SetUpTestGame);

            bool playing = await PollUntil(ctx, () =>
                generationError != null
                || (Current.ProgramState == ProgramState.Playing && Find.CurrentMap != null && !LongEventHandler.AnyEventNowOrWaiting),
                GenerationTimeoutSeconds, framesBetween: 10);
            ctx.Require(generationError == null, "building the master: setting up the test game failed: " + generationError);
            ctx.Require(playing, "building the master: the test game did not start in time: " + await OnMain(DescribeGameState));

            await ctx.WaitFrames(10);
            await OnMain(() =>
            {
                ctx.Require(Find.World.info.seedString == MasterMap.WorldSeedString,
                    $"building the master: the world has seed \"{Find.World.info.seedString}\", not \"{MasterMap.WorldSeedString}\"");
                QuietTheGame();
            });

            await RunUntilColonistsLanded(ctx);

            await OnMain(() => ShapeTheMap(ctx));
            await ctx.WaitFrames(5);
            await OnMain(() =>
            {
                QuietTheGame();
                List<string> problems = CheckMap(Find.CurrentMap);
                ctx.Require(problems.Count == 0, "building the master: the built map does not match the definition:\n" + string.Join("\n", problems));
            });
        }

        private static void ShapeTheMap(PickleContext ctx)
        {
            Map map = Find.CurrentMap;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned.ToList())
            {
                if (p.Faction != Faction.OfPlayer || p.RaceProps.Animal)
                {
                    p.Destroy(DestroyMode.Vanish);
                }
            }

            ctx.Require(map.mapPawns.FreeColonistsSpawnedCount >= 1, "building the master: the test colony has no free colonists");

            Clear(map, PenRect, keepColonists: true);
            ParkColonists(ctx, map);
            Clear(map, AreaRect, keepColonists: false);
            RemoveValuables(map);
            MarkWarned(ctx);
        }

        /// <summary>So no gacha machine a scenario places opens the warning pop-up.</summary>
        public static void MarkWarned(PickleContext ctx)
        {
            GachaRecord record = GachaRecord.Current;
            ctx.Require(record != null, "no game is running");
            record.WarningShown = true;
        }

        /// <summary>The start scenario drops silver; the draw tests count every piece on the map.</summary>
        private static void RemoveValuables(Map map)
        {
            foreach (ThingDef def in Valuables())
            {
                foreach (Thing t in map.listerThings.ThingsOfDef(def).ToList())
                {
                    t.Destroy(DestroyMode.Vanish);
                }

                foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                {
                    foreach (Thing t in p.inventory?.innerContainer.Where(x => x.def == def).ToList() ?? new List<Thing>())
                    {
                        t.Destroy(DestroyMode.Vanish);
                    }
                }
            }
        }

        /// <summary>Silver, and the golden token once the mod has it.</summary>
        private static IEnumerable<ThingDef> Valuables()
        {
            yield return ThingDefOf.Silver;
            ThingDef token = DefDatabase<ThingDef>.GetNamedSilentFail("AGM_GoldenToken");
            if (token != null)
            {
                yield return token;
            }
        }

        private static async Task RunUntilColonistsLanded(PickleContext ctx)
        {
            const int MaxTicks = 5000;
            const int StableTicks = 250;
            int ran = 0;
            int lastCount = -1;
            int stableFor = 0;
            while (!await OnMain(() =>
            {
                Map map = Find.CurrentMap;
                for (int i = 0; i < 60 && ran < MaxTicks; i++)
                {
                    int count = map.mapPawns.FreeColonistsSpawnedCount;
                    bool arriving = map.listerThings.AllThings.Any(IsArrivalVehicle);
                    stableFor = count > 0 && !arriving && count == lastCount ? stableFor + 1 : 0;
                    if (stableFor >= StableTicks)
                    {
                        return true;
                    }

                    lastCount = count;
                    Find.TickManager.DoSingleTick();
                    ran++;
                }

                return ran >= MaxTicks;
            }))
            {
                await ctx.WaitFrames(1);
            }
        }

        private static bool IsArrivalVehicle(Thing t)
        {
            string cls = t.def.thingClass?.Name ?? string.Empty;
            return t is Skyfaller || cls.Contains("DropPod") || cls.Contains("ActiveTransporter");
        }

        private static void SetUpTestGame()
        {
            try
            {
                Rand.PushState(MasterMap.WorldSeed);
                try
                {
                    SetupForQuickTestPlayWithSeed(MasterMap.WorldSeedString);
                    Find.GameInitData.mapSize = MasterMap.MapSize;
                    Find.GameInitData.startingSeason = Season.Summer;
                    PlanetTile tile = FindTestTile();
                    if (tile.Valid)
                    {
                        Find.GameInitData.startingTile = tile;
                    }
                }
                finally
                {
                    Rand.PopState();
                }

                PageUtility.InitGameStart();
            }
            catch (Exception ex)
            {
                generationError = ex.ToString();
                Log.Error($"{LogPrefix}setting up the test game failed: {ex}");
            }
        }

        /// <summary>RimWorld 1.7's Root_Play.SetupForQuickTestPlay with a fixed world seed.</summary>
        private static void SetupForQuickTestPlayWithSeed(string seedString)
        {
            Current.ProgramState = ProgramState.Entry;
            Game.ClearCaches();
            Current.Game = new Game();
            Current.Game.InitData = new GameInitData();
            Current.Game.Scenario = ScenarioDefOf.Crashlanded.scenario;
            Find.Scenario.PreConfigure();
            Current.Game.storyteller = new Storyteller(StorytellerDefOf.Cassandra, DifficultyDefOf.Rough);
            Current.Game.World = WorldGenerator.GenerateWorld(0.3f, seedString,
                (OverallRainfall)3, (OverallTemperature)3, (OverallPopulation)3, (LandmarkDensity)3, null, 0f);
            Find.GameInitData.ChooseRandomStartingTile();
            Find.GameInitData.mapSize = 250;
            Find.Scenario.PostIdeoChosen();
        }

        private static PlanetTile FindTestTile()
        {
            WorldGrid grid = Find.WorldGrid;
            PlanetLayer surface = grid.Surface;
            for (int i = 0; i < surface.TilesCount; i++)
            {
                PlanetTile tile = new PlanetTile(i, surface);
                Tile info = grid[tile];
                if (info.PrimaryBiome == BiomeDefOf.TemperateForest
                    && (info.hilliness == global::RimWorld.Planet.Hilliness.Flat || info.hilliness == global::RimWorld.Planet.Hilliness.SmallHills)
                    && TileFinder.IsValidTileForNewSettlement(tile))
                {
                    return tile;
                }
            }

            return PlanetTile.Invalid;
        }

        /// <summary>Clears a rectangle to bare, unroofed, unfogged Concrete (nothing grows back on it).</summary>
        private static void Clear(Map map, CellRect rect, bool keepColonists)
        {
            TerrainDef terrain = DefDatabase<TerrainDef>.GetNamed(MasterMap.AreaTerrain);
            foreach (IntVec3 c in rect)
            {
                foreach (Thing t in c.GetThingList(map).ToList())
                {
                    if (t.Destroyed || !t.Spawned || (keepColonists && t is Pawn pawn && pawn.IsFreeColonist))
                    {
                        continue;
                    }

                    if (t.def.destroyable)
                    {
                        t.Destroy(DestroyMode.Vanish);
                    }
                    else
                    {
                        t.DeSpawn(DestroyMode.Vanish);
                    }
                }

                map.zoneManager.ZoneAt(c)?.RemoveCell(c);
                map.terrainGrid.SetTerrain(c, terrain);
                map.roofGrid.SetRoof(c, null);
                map.fogGrid.Unfog(c);
            }
        }

        private static void ParkColonists(PickleContext ctx, Map map)
        {
            List<Pawn> colonists = map.mapPawns.FreeColonistsSpawned.ToList();
            List<IntVec3> cells = PenRect.Cells.Where(c => c.Standable(map) && c.GetFirstPawn(map) == null).ToList();
            ctx.Require(cells.Count >= colonists.Count, "building the master: the pen is too small for the colonists");
            for (int i = 0; i < colonists.Count; i++)
            {
                Pawn p = colonists[i];
                p.jobs?.StopAll();
                p.pather?.StopDead();
                p.Position = cells[i];
                p.Notify_Teleported(true, true);
                p.drafter.Drafted = true;
            }
        }

        /// <summary>Pauses, stops incidents and closes dialogs.</summary>
        public static void QuietTheGame()
        {
            Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
            Find.Storyteller.storytellerComps.Clear();
            Find.Storyteller.incidentQueue.Clear();
            CloseDialogs();
        }

        /// <summary>Everything the definition promises about the map. Empty means it matches.</summary>
        public static List<string> CheckMap(Map map)
        {
            var problems = new List<string>();
            if (map == null)
            {
                problems.Add("there is no current map");
                return problems;
            }

            if (map.Size.x != MasterMap.MapSize || map.Size.z != MasterMap.MapSize)
            {
                problems.Add($"the map is {map.Size.x} by {map.Size.z}");
            }

            List<Pawn> colonists = map.mapPawns.FreeColonistsSpawned.ToList();
            if (colonists.Count == 0)
            {
                problems.Add("there are no free colonists on the map");
            }

            foreach (Pawn p in colonists.Where(p => !p.Drafted || !PenRect.Contains(p.Position)))
            {
                problems.Add($"colonist {p.LabelShort} is not drafted in the pen");
            }

            int others = map.mapPawns.AllPawnsSpawned.Count(p => p.Faction != Faction.OfPlayer || p.RaceProps.Animal);
            if (others > 0)
            {
                problems.Add($"{others} animal(s) or non-player pawn(s) on the map");
            }

            int badCells = AreaRect.Cells.Count(c => !c.Standable(map) || c.Roofed(map) || c.Fogged(map) || c.GetThingList(map).Count > 0);
            if (badCells > 0)
            {
                problems.Add($"{badCells} cell(s) of the test area are not clear");
            }

            foreach (ThingDef def in Valuables())
            {
                int count = map.listerThings.ThingsOfDef(def).Count
                    + map.mapPawns.AllPawnsSpawned.Sum(p => p.inventory?.innerContainer.Count(x => x.def == def) ?? 0);
                if (count > 0)
                {
                    problems.Add($"{count} stack(s) of {def.defName} on the map");
                }
            }

            if (map.listerThings.AllThings.Any(t => t is Building_GachaMachine))
            {
                problems.Add("there is a gacha machine on the map");
            }

            return problems;
        }

        /// <summary>Closes dialogs that block play, leaving the test runner's own windows alone.</summary>
        public static void CloseDialogs()
        {
            foreach (Window w in Find.WindowStack.Windows.ToList())
            {
                if (!(w.GetType().Namespace ?? string.Empty).StartsWith("RimWorks", StringComparison.Ordinal)
                    && (w.layer == WindowLayer.Dialog || w is Dialog_NodeTree || w is Dialog_MessageBox))
                {
                    Find.WindowStack.TryRemove(w, false);
                }
            }
        }

        public static string DescribeGameState()
        {
            return $"program state {Current.ProgramState}, game {(Current.Game == null ? "none" : "exists")}, "
                + $"long event running or waiting {LongEventHandler.AnyEventNowOrWaiting}";
        }
    }
}
