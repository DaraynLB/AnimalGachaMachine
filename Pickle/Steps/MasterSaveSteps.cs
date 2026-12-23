using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorks.Pickle.Run;
using RimWorks.Pickle.Web;
using RimWorld;
using Verse;
using static AnimalGachaMachine.Steps.CommonSteps;

namespace AnimalGachaMachine.Steps
{
    /// <summary>
    /// The master test save: built by the test code into this mod's Pickle/Fixtures folder when
    /// missing or out of date, never saved over. Scenarios load it with Pickle's stock
    /// 'the save ... is loaded' and check it with 'the loaded map matches the master test map
    /// definition'. All game access is inside OnMain; file work runs on the step thread.
    /// </summary>
    [PickleSteps]
    public class MasterSaveSteps
    {
        private const double LoadTimeoutSeconds = 240;
        private const double SaveTimeoutSeconds = 60;

        /// <summary>The trial load runs once per game session.</summary>
        private static bool trialLoadPassed;

        /// <summary>Per scenario: the master's path and write time, for "was not changed".</summary>
        private sealed class Noted
        {
            public string RwsPath;
            public DateTime? WriteTimeUtc;
        }

        private static readonly ConditionalWeakTable<PickleContext, Noted> States = new ConditionalWeakTable<PickleContext, Noted>();

        private sealed class MasterEnv
        {
            public string FixturesDir;
            public string RwsPath;
            public string TmpPath;
            public string StampPath;
            public string GameVersion;
            public List<string> Mods;
        }

        [Given("the master test save {string} is up to date", TimeoutSeconds = 600)]
        public async Task MasterIsUpToDate(PickleContext ctx, string name)
        {
            ctx.Require(name == MasterMap.Name, $"this mod has one master test save, \"{MasterMap.Name}\"; \"{name}\" is not it");
            MasterEnv env = await OnMain(() => Locate(ctx));

            string reason = RebuildReason(env);
            bool built = false;
            if (reason != null)
            {
                await Build(ctx, env, reason);
                built = true;
            }

            if (built || !trialLoadPassed)
            {
                List<string> problems = await TrialLoad(ctx, env, "master-trial-load-1");
                if (problems.Count > 0 && !built)
                {
                    ctx.Attach("master-trial-load-1", string.Join("\n", problems));
                    await Build(ctx, env, "the trial load was not clean");
                    problems = await TrialLoad(ctx, env, "master-trial-load-2");
                }

                ctx.Require(problems.Count == 0, $"the master test save {env.RwsPath} does not load cleanly:\n" + string.Join("\n", problems.Take(20)));
                trialLoadPassed = true;
            }

            Noted noted = States.GetOrCreateValue(ctx);
            noted.RwsPath = env.RwsPath;
            noted.WriteTimeUtc = File.GetLastWriteTimeUtc(env.RwsPath);

            string listProblem = await OnMain(RefreshFixtureList);
            ctx.Require(listProblem == null, listProblem);

            // Capture the log of the stock load step that runs next; closed by the map check.
            await OnMain(LogCapture.Start);
        }

        /// <summary>
        /// Pickle lists every suite's fixtures when the run starts, so a master built during the
        /// run is unknown to the stock load step. Rescan the running session's list, as Pickle's
        /// own save-recording step does. Null on success, otherwise what went wrong.
        /// </summary>
        private static string RefreshFixtureList()
        {
            RunSession session = PickleHttpServer.ActiveSession;
            FieldInfo suites = AccessTools.Field(typeof(RunSession), "suites");
            MethodInfo discover = AccessTools.Method("RimWorks.Pickle.SuiteScanner:DiscoverSuites");
            if (session == null || suites == null || discover == null)
            {
                return "cannot refresh Pickle's fixture list, so it may not find a master built during this run; "
                    + $"Pickle's internals changed (session: {session != null}, suites field: {suites != null}, DiscoverSuites: {discover != null})";
            }

            suites.SetValue(session, discover.Invoke(null, null));
            return null;
        }

        [Given("the loaded map matches the master test map definition", TimeoutSeconds = 60)]
        public Task LoadedMapMatches(PickleContext ctx)
        {
            return OnMain(() =>
            {
                bool wasCapturing = LogCapture.IsCapturing;
                List<LogLine> logged = LogCapture.Stop();
                ctx.Require(wasCapturing, "the master load's log was not being captured; run 'the master test save ... is up to date' just before loading it");
                List<string> failing = LogRule.Check(ctx, "master-load", logged);
                ctx.Require(failing.Count == 0, "loading the master test save logged errors or warnings:\n" + string.Join("\n", failing.Take(20)));

                Map map = RequireMap(ctx);
                // The storyteller's comps come back on every load.
                MasterBuild.QuietTheGame();
                // The warning pop-up pauses the game; only its own scenarios ask for it again.
                MasterBuild.MarkWarned(ctx);
                List<string> problems = MasterBuild.CheckMap(map);
                ctx.Require(problems.Count == 0, "the loaded map does not match the master test map definition:\n" + string.Join("\n", problems));
            });
        }

        [Then("the master test save {string} was not changed")]
        public async Task MasterNotChanged(PickleContext ctx, string name)
        {
            ctx.Require(name == MasterMap.Name, $"this mod has one master test save, \"{MasterMap.Name}\"; \"{name}\" is not it");
            MasterEnv env = await OnMain(() => Locate(ctx));
            ctx.Require(File.Exists(env.StampPath), $"the master's stamp {env.StampPath} is missing");
            ctx.Assert(File.Exists(env.RwsPath), $"the master test save {env.RwsPath} is gone");
            ctx.Assert(MasterMap.FileSha256(env.RwsPath) == MasterStamp.Read(env.StampPath).RwsSha256, $"the master test save {env.RwsPath} was changed");

            Noted noted = States.GetOrCreateValue(ctx);
            if (noted.WriteTimeUtc.HasValue)
            {
                ctx.Assert(File.GetLastWriteTimeUtc(env.RwsPath) == noted.WriteTimeUtc.Value,
                    $"the master test save {env.RwsPath} was written to during the scenario");
            }
        }

        [When("I save and reload the game", TimeoutSeconds = 300)]
        public async Task SaveAndReload(PickleContext ctx)
        {
            MasterEnv env = await OnMain(() => Locate(ctx));
            string saveName = MasterMap.ScenarioSavePrefix + "reload-" + Guid.NewGuid().ToString("N");
            string path = await OnMain(() =>
            {
                RequireMap(ctx);
                return GenFilePaths.FilePathForSavedGame(saveName);
            });
            ctx.Require(!MasterMap.IsUnder(path, env.FixturesDir), $"refusing to save a scenario into the fixtures folder: {path}");

            try
            {
                await OnMain(() => GameDataSaveLoader.SaveGame(saveName));
                bool saved = await PollUntil(ctx, () => File.Exists(path) && !LongEventHandler.AnyEventNowOrWaiting, SaveTimeoutSeconds);
                ctx.Require(saved, $"the game did not write the scenario's save {path}");

                await OnMain(LogCapture.Start);
                string problem;
                List<LogLine> logged;
                try
                {
                    problem = await LoadSave(ctx, saveName);
                }
                finally
                {
                    logged = await OnMain(LogCapture.Stop);
                }

                ctx.Require(problem == null, $"loading the scenario's save back failed: {problem}");
                List<string> failing = await OnMain(() => LogRule.Check(ctx, "save-and-reload", logged));
                ctx.Assert(failing.Count == 0, "saving and reloading logged errors or warnings:\n" + string.Join("\n", failing.Take(20)));
            }
            finally
            {
                DeleteIfExists(path);
            }

            await OnMain(MasterBuild.QuietTheGame);
        }

        /// <summary>Null when the master can be used as it is.</summary>
        private static string RebuildReason(MasterEnv env)
        {
            if (!File.Exists(env.RwsPath) || !File.Exists(env.StampPath))
            {
                return "the master save or its stamp is missing";
            }

            MasterStamp stamp = MasterStamp.Read(env.StampPath);
            if (stamp.Fingerprint != MasterMap.Fingerprint)
            {
                return "the definition changed";
            }

            if (stamp.RwsSha256 != MasterMap.FileSha256(env.RwsPath))
            {
                return "the master was changed after it was built";
            }

            if (stamp.GameVersion != env.GameVersion)
            {
                return "the game version changed";
            }

            return stamp.Mods.SequenceEqual(env.Mods, StringComparer.OrdinalIgnoreCase) ? null : "the active mod list changed";
        }

        private static async Task Build(PickleContext ctx, MasterEnv env, string reason)
        {
            await OnMain(() => Log.Message($"{LogPrefix}building the master test save: {reason}"));
            Directory.CreateDirectory(env.FixturesDir);
            DeleteIfExists(env.StampPath);
            DeleteIfExists(env.TmpPath);

            await MasterBuild.BuildMap(ctx);

            string buildSaveName = MasterMap.BuildSaveName + "-" + Guid.NewGuid().ToString("N");
            string savePath = await OnMain(() =>
            {
                string path = GenFilePaths.FilePathForSavedGame(buildSaveName);
                ctx.Require(!MasterMap.IsUnder(path, env.FixturesDir), $"the game's save list {path} is inside the fixtures folder");
                GameDataSaveLoader.SaveGame(buildSaveName);
                return path;
            });

            bool saved = await PollUntil(ctx, () => File.Exists(savePath) && !LongEventHandler.AnyEventNowOrWaiting, SaveTimeoutSeconds);
            ctx.Require(saved, $"building the master: the game did not write {savePath}");

            File.Copy(savePath, env.TmpPath, true);
            File.Move(env.TmpPath, env.RwsPath, true);
            File.Delete(savePath);

            new MasterStamp
            {
                Fingerprint = MasterMap.Fingerprint,
                RwsSha256 = MasterMap.FileSha256(env.RwsPath),
                GameVersion = env.GameVersion,
                Mods = env.Mods,
            }.Write(env.StampPath);
            ctx.Attach("master-build", $"reason: {reason}\nsaved to {env.RwsPath}");
        }

        /// <summary>Loads a copy of the master and returns the problems; empty means clean.</summary>
        private static async Task<List<string>> TrialLoad(PickleContext ctx, MasterEnv env, string where)
        {
            var problems = new List<string>();
            string trialPath = await OnMain(() => GenFilePaths.FilePathForSavedGame(MasterMap.TrialSaveName));
            ctx.Require(!MasterMap.IsUnder(trialPath, env.FixturesDir), $"the trial copy {trialPath} would be inside the fixtures folder");
            File.Copy(env.RwsPath, trialPath, true);
            try
            {
                await OnMain(LogCapture.Start);
                string loadProblem;
                List<LogLine> logged;
                try
                {
                    loadProblem = await LoadSave(ctx, MasterMap.TrialSaveName);
                }
                finally
                {
                    logged = await OnMain(LogCapture.Stop);
                }

                problems.AddRange(await OnMain(() => LogRule.Check(ctx, where, logged)));
                if (loadProblem != null)
                {
                    problems.Add(loadProblem);
                }
                else
                {
                    problems.AddRange(await OnMain(() =>
                    {
                        MasterBuild.QuietTheGame();
                        return MasterBuild.CheckMap(Find.CurrentMap);
                    }));
                }
            }
            finally
            {
                DeleteIfExists(trialPath);
            }

            return problems;
        }

        private static MasterEnv Locate(PickleContext ctx)
        {
            ModContentPack mod = LoadedModManager.RunningModsListForReading
                .FirstOrDefault(m => string.Equals(m.PackageId, MasterMap.PackageId, StringComparison.OrdinalIgnoreCase));
            ctx.Require(mod != null, $"the mod {MasterMap.PackageId} is not among the running mods");

            string dir = Path.Combine(mod.RootDir, "Pickle", "Fixtures");
            return new MasterEnv
            {
                FixturesDir = dir,
                RwsPath = MasterMap.RwsPath(dir),
                TmpPath = MasterMap.TmpPath(dir),
                StampPath = MasterMap.StampPath(dir),
                GameVersion = VersionControl.CurrentVersionStringWithRev,
                Mods = LoadedModManager.RunningModsListForReading.Select(m => m.PackageId).ToList(),
            };
        }

        /// <summary>Loads a save from the save list. Null on success, otherwise what went wrong.</summary>
        private static async Task<string> LoadSave(PickleContext ctx, string saveName)
        {
            Game before = await OnMain(() =>
            {
                Game g = Current.Game;
                GameDataSaveLoader.LoadGame(saveName);
                return g;
            });

            bool settled = await PollUntil(ctx, () =>
                !LongEventHandler.AnyEventNowOrWaiting
                && ((Current.ProgramState == ProgramState.Entry && Current.Game == null)
                    || (Current.ProgramState == ProgramState.Playing && Current.Game != null && !ReferenceEquals(Current.Game, before) && Find.CurrentMap != null)),
                LoadTimeoutSeconds, framesBetween: 10);

            if (!settled || !await OnMain(() => Current.ProgramState == ProgramState.Playing && Find.CurrentMap != null))
            {
                return $"the save \"{saveName}\" did not load: " + await OnMain(MasterBuild.DescribeGameState);
            }

            await ctx.WaitFrames(10);
            await OnMain(() =>
            {
                // Looked at before the dialogs are closed, or a wrong pop-up would go unseen.
                TestState.For(ctx).warningOpenAfterLoad = RecordSteps.Warnings().Count > 0;
                MasterBuild.CloseDialogs();
            });
            return null;
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
