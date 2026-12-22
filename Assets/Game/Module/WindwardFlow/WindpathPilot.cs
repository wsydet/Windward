using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Module;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.SceneManagement;
#endif

namespace Game.WindwardFlow
{
    public static class WindpathPilot
    {
        public const string RouteId = "windpath.pilot.v1";
        public static bool Active { get; private set; }
        public static WindwardLevel Level { get; private set; }
        public static string Root { get; private set; }
        public static string Status { get; private set; }

        internal static void CheckRoute(WindwardLevel target, bool authoring)
        {
            bool pilot = target.LevelId == RouteId || target.RoomTrial?.graph?.IsWindpathPilot == true;
            if (Active ? Level == null || target != Level : pilot && !authoring)
                throw new InvalidOperationException("风径试点与存档目录不匹配。");
        }

        private static bool ValidUnlocks(string[] events, string[] owned)
        {
            if (events == null || owned == null) return false;
            if (events.Length == 0) return owned.Length == 0;
            if (!events.Contains("windpath.p2.flag")) return false;
            if (events.Length == 1) return owned.Length == 1 && owned[0] == WindwardAbilityPlan.FlagWave;
            bool dash = events.Length == 4 && events.Contains("windpath.s1.dash") && owned.Contains("skill/air-dash");
            bool glide = (dash || events.Length == 3) && events.Contains("windpath.f8.glide") && owned.Contains(WindwardAbilityPlan.Glide);
            return (glide || events.Length == 2) && events.Contains("windpath.f2.wall") && owned.Length == (dash ? 5 : glide ? 4 : 3) &&
                   owned.Contains(WindwardAbilityPlan.FlagWave) && owned.Contains("ability/wall-jump") &&
                   owned.Contains("ability/wall-slide");
        }

        internal static void CheckSave(WindwardProgress progress)
        {
            var trial = Level.RoomTrial;
            var stamp = WindwardAbilityRouteStamp.Capture(trial.graph, trial.CaptureRoutes(Level.PlayerConfig.Powers));
            var saved = progress.roomAbilities;
            if (progress.schemaVersion != 4 || saved == null || saved.routes.Length != 1 ||
                saved.routes[0].id != stamp.id || saved.routes[0].signature != stamp.signature ||
                !string.IsNullOrEmpty(progress.completedRunId) ||
                !ValidUnlocks(saved.events, saved.owned))
                throw new InvalidOperationException("风径样房存档与当前路线不兼容，保留原档。");
        }

#if UNITY_EDITOR
        private const string Request = "Windpath.Pilot.6D.Request";
        private const string Last = "Windpath.Pilot.6D.Last";

        [MenuItem("Windward/Windpath/P1 New")]
        public static void Fresh() => Launch(Guid.NewGuid().ToString("N"), false);

        [MenuItem("Windward/Windpath/P3 New")]
        public static void FreshP3() => LaunchP3(Guid.NewGuid().ToString("N"));

        public static void LaunchP3(string token) => QueueLaunch(token, false, "P");

        [MenuItem("Windward/Windpath/F1 New")]
        public static void FreshF1() => LaunchF1(Guid.NewGuid().ToString("N"));

        public static void LaunchF1(string token) => QueueLaunch(token, false, "F");

        [MenuItem("Windward/Windpath/F6 New")]
        public static void FreshF6() => LaunchF6(Guid.NewGuid().ToString("N"));

        public static void LaunchF6(string token) => QueueLaunch(token, false, "T");

        [MenuItem("Windward/Windpath/S1 New")]
        public static void FreshS1() => LaunchS1(Guid.NewGuid().ToString("N"));

        public static void LaunchS1(string token) => QueueLaunch(token, false, "S");

        [MenuItem("Windward/Windpath/S4 New")]
        public static void FreshS4() => LaunchS4(Guid.NewGuid().ToString("N"));

        public static void LaunchS4(string token) => QueueLaunch(token, false, "R");

        [MenuItem("Windward/Windpath/S7 New")]
        public static void FreshS7() => LaunchS7(Guid.NewGuid().ToString("N"));

        public static void LaunchS7(string token) => QueueLaunch(token, false, "W");

        [MenuItem("Windward/Windpath/Continue")]
        public static void Resume() => Launch(SessionState.GetString(Last, ""), true);

        public static string Sandbox(string token, bool legacy)
        {
            if (!Guid.TryParseExact(token, "N", out var id)) throw new ArgumentException("无有效试点存档目录。");
            var root = Path.GetFullPath(Path.Combine(Application.dataPath, "../.utmp/windpath-pilot",
                id.ToString("N"), legacy ? "Legacy" : "WindpathPilot6D"));
            var real = Path.GetFullPath(Path.Combine(Application.persistentDataPath, "EmberProgress", "Windward"))
                + Path.DirectorySeparatorChar;
            string prefix = root + Path.DirectorySeparatorChar;
            if (prefix.StartsWith(real, StringComparison.OrdinalIgnoreCase) || real.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                throw new IOException("目录与正式存档冲突。");
            for (var dir = new DirectoryInfo(Path.Combine(root, "EmberProgress", "Windward")); dir != null; dir = dir.Parent)
                if (dir.Exists && (dir.Attributes & FileAttributes.ReparsePoint) != 0)
                    throw new IOException("试点目录不接受重解析点。");
            return root;
        }

        public static void Launch(string token, bool resume, bool legacy = false)
            => QueueLaunch(token, legacy, resume ? "C" : "N");

        private static void QueueLaunch(string token, bool legacy, string mode)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating ||
                SceneManager.sceneCount != 1 || SceneManager.GetActiveScene().path != "Assets/Game/Scenes/FrameworkScene.unity" ||
                UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene != null)
                throw new InvalidOperationException("请在编辑态单独打开 FrameworkScene，并取消 Play 起始场景覆盖。");
            Sandbox(token, legacy);
            if (!legacy) SessionState.SetString(Last, token);
            SessionState.SetString(Request, (legacy ? "A" : "B") + mode + token);
            EditorApplication.EnterPlaymode();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Configure()
        {
            var request = SessionState.GetString(Request, "");
            if (request.Length == 0) return;
            SessionState.EraseString(Request);
            var data = PlayerDataModule.Instance;
            data.SetConfigurationForNextInit(null);
            Active = request[0] == 'B';
            void Cleanup(PlayModeStateChange change)
            {
                if (change != PlayModeStateChange.ExitingPlayMode) return;
                EditorApplication.playModeStateChanged -= Cleanup;
                data.StopAsync().GetAwaiter().GetResult();
                data.UseDefaultConfigurationForNextInit();
                Active = false;
                Level = null;
                Root = null;
                Status = null;
            }
            EditorApplication.playModeStateChanged += Cleanup;
            Root = Sandbox(request.Substring(2), !Active);
            data.UseDefaultConfigurationForNextInit(Root);
            Boot(request[1]).Forget();
        }

        private static async UniTask Boot(char mode)
        {
            Status = "Starting";
            try
            {
                if (Active)
                {
                    var level = Resources.Load<WindwardLevel>("Config/WindwardFlow/WindpathPilot");
                    var trial = level?.RoomTrial;
                    if (trial == null || trial.graph == null || !trial.graph.IsWindpathPilot || level.LevelId != RouteId ||
                        level.Next != null || level.ChapterRoute != null || !trial.includeNeighbors || trial.authoringReview ||
                        trial.abilityMode != WindwardAbilityTrialMode.Profile || trial.graph.abilityEntrances.Length != 1 ||
                        trial.graph.abilityEntrances[0] != trial.startRoom ||
                        trial.CaptureAbilities(level.PlayerConfig.Powers).AllowedIds.Length != 0)
                        throw new InvalidOperationException("试点入口配置无效。");
                    Level = level;
                }
                else Level = Resources.Load<WindwardMenuCatalog>("Config/WindwardFlow/MenuCatalog").First;
                var until = Time.realtimeSinceStartupAsDouble + 60;
                while (GameLauncher.CurrentLifetime == null || GameLauncher.Instance.Fsm == null ||
                       !GameLauncher.Instance.Fsm.Is<MainState>() || GameLauncher.Instance.Fsm.IsTransitioning)
                {
                    if (Time.realtimeSinceStartupAsDouble > until) throw new TimeoutException("Windpath startup");
                    await UniTask.NextFrame(Application.exitCancellationToken);
                }
                if (!(await PlayerDataModule.Instance.WhenReady).Succeeded) throw new IOException("试点目录不可用。");
                var flow = WindwardFlowModule.Instance;
                bool ok = mode == 'W' ? await flow.StartPilotRoomAsync(Level, "windpath.s7") :
                    mode == 'R' ? await flow.StartPilotRoomAsync(Level, "windpath.s4") :
                    mode == 'S' ? await flow.StartPilotRoomAsync(Level, "windpath.s1") :
                    mode == 'T' ? await flow.StartPilotRoomAsync(Level, "windpath.f6") :
                    mode is 'P' or 'F' ? await flow.StartPilotRoomAsync(Level, mode == 'P' ? "windpath.p3" : "windpath.f1") :
                    mode == 'C' ? await flow.ContinueAsync(Level) : await flow.StartNewAsync(Level);
                if (!ok || flow.Active == null || !flow.LastSaveSucceeded) throw new InvalidOperationException(flow.LastError);
                Status = "Ready";
            }
            catch (Exception error)
            {
                Status = error.Message;
                Ember.Basic.EmberDebug.LogError("Windpath", "Startup failed " + error);
            }
        }
#endif
    }
}
