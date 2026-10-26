using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Game.PlayerData;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Only history data/codec and atomic storage delta; no Play, assets, player or UI.</summary>
    public static class WindwardS6HistoryAcceptance
    {
        [Serializable] private sealed class Report
        {
            public string status = "RUNNING", root, error;
            public List<string> checks = new();
        }
        private static bool _running;
        public static string Launch() => LaunchCore(false);
        public static string LaunchRemaining() => LaunchCore(true);
        private static string LaunchCore(bool remaining)
        {
            if (_running || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new InvalidOperationException("History delta requires compiled Edit mode.");
            string id = DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);
            string path = Path.GetFullPath("docs/implementation/evidence/s6-history-" + id + ".json");
            var report = new Report { root = Path.GetFullPath("Library/WindwardS6/History/" + id) };
            _running = true; File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Run(report, path, remaining); return path;
        }
        private static void Check(Report r, bool ok, string name)
        { if (!ok) throw new InvalidOperationException(name); r.checks.Add(name); }
        private static WindwardProgress Product(string id, int deaths, double seconds)
            => new() { deaths = deaths, challengeSeconds = seconds,
                collectedPickupIds = new[] { id }, flag = new[] {
                    new WindwardFlagPlacement { instanceId = id, typeId = 13, layer = 5, x = .5f, y = .5f } } };

        private static async void Run(Report r, string path, bool remaining)
        {
            ProgressStorageService store = null;
            try
            {
                var codec = new WindwardProgressCodec();
                if (!remaining)
                {
                var legacy = codec.Decode(Encoding.UTF8.GetBytes("{\"version\":1,\"progress\":{\"schemaVersion\":1,\"challengeSeconds\":12.5,\"deaths\":2,\"collectedPickupIds\":[],\"bag\":[],\"flag\":[]}}"), 1);
                Check(r, legacy.Status == DecodeStatus.Decoded && legacy.Progress.schemaVersion == 2 && legacy.Progress.challengeSeconds == 12.5 && legacy.Progress.lastCompleted == null,
                    "v1 product migrates in memory, retains statistics, no invented history");
                }
                var firstSource = Product("first", 2, 25.5);
                var first = WindwardCompletion.Prepare("run-first", firstSource);
                if (!remaining) Check(r, first.endingPrevious == null && first.lastCompleted.runId == "run-first" && firstSource.lastCompleted == null,
                    "first completion has no previous flag and does not mutate live source");
                firstSource.flag[0].x = .1f;
                if (!remaining) Check(r, first.lastCompleted.flag[0].x == .5f, "completion owns deep copied placements");
                var next = WindwardCompletion.NewRun(first);
                if (!remaining) Check(r, next.deaths == 0 && next.challengeSeconds == 0 && next.bag.Length == 0 && next.flag.Length == 0 &&
                    next.collectedPickupIds.Length == 0 && next.completedRunId == null && next.endingPrevious == null && next.lastCompleted.runId == "run-first",
                    "new run clears current progress while preserving independent last completion");
                next.flag = Product("second", 0, 0).flag; next.deaths = 3; next.challengeSeconds = 40;
                var second = WindwardCompletion.Prepare("run-second", next);
                var retry = WindwardCompletion.Prepare("run-second", second);
                if (!remaining) Check(r, second.endingPrevious.flag[0].instanceId == "first" && second.lastCompleted.flag[0].instanceId == "second" &&
                    retry.endingPrevious.runId == "run-first", "second completion and retry keep distinct previous/current flags");
                bool rejected = false;
                try { WindwardCompletion.Prepare("wrong-run", second); } catch (InvalidOperationException) { rejected = true; }
                if (!remaining) Check(r, rejected, "completed snapshot rejects another run identity");
                var empty = codec.Encode(new WindwardProgress());
                var emptyRead = codec.Decode(empty.Payload, empty.DataVersion);
                Check(r, emptyRead.Status == DecodeStatus.Decoded && emptyRead.Progress.lastCompleted == null && emptyRead.Progress.endingPrevious == null,
                    "v2 empty history roundtrip retains absence, not JsonUtility phantom objects");
                store = new ProgressStorageService(new ProgressStoreOptions(r.root, codec.DataTypeId, new[] { 0 }));
                Check(r, (await store.PrepareAsync()).Succeeded, "isolated single slot prepared");
                Check(r, (await store.SaveAsync(0, first, new SaveSummary("first completion"), codec).Completion).Succeeded, "first completion committed");
                using (var locked = new FileStream(Path.Combine(r.root, "index.json"), FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var failed = await store.SaveAsync(0, second, new SaveSummary("blocked second completion"), codec).Completion;
                    Check(r, failed.Status == SaveStatus.WriteFailed, "real index replacement failure is reported");
                    var retained = await store.ReadAsync(0, codec).Completion;
                    Check(r, retained.Succeeded && retained.Progress.lastCompleted.runId == "run-first", "failed completion preserves previous persisted history");
                    store.AcknowledgeResults(new[] { failed.Context.RequestId });
                }
                Check(r, (await store.SaveAsync(0, retry, new SaveSummary("second completion retry"), codec).Completion).Succeeded,
                    "retry commits frozen second completion");
                await store.StopAsync();
                store = new ProgressStorageService(new ProgressStoreOptions(r.root, codec.DataTypeId, new[] { 0 }));
                if (!(await store.PrepareAsync()).Succeeded) throw new InvalidOperationException("Reopen failed.");
                var loaded = await store.ReadAsync(0, codec).Completion;
                Check(r, loaded.Succeeded && loaded.Progress.completedRunId == "run-second" && loaded.Progress.deaths == 3 &&
                    loaded.Progress.challengeSeconds == 40 && loaded.Progress.endingPrevious.runId == "run-first" &&
                    loaded.Progress.lastCompleted.flag[0].instanceId == "second", "fresh service restores frozen statistics and both distinct flags");
                var restarted = WindwardCompletion.NewRun(loaded.Progress);
                Check(r, (await store.SaveAsync(0, restarted, new SaveSummary("new run with history"), codec).Completion).Succeeded,
                    "new run and retained completion commit together");
                var restartRead = await store.ReadAsync(0, codec).Completion;
                Check(r, restartRead.Succeeded && restartRead.Progress.completedRunId == null && restartRead.Progress.lastCompleted.runId == "run-second" &&
                    restartRead.Progress.flag.Length == 0, "new run read retains history without treating it as current flag");
                r.status = "PASSED";
            }
            catch (Exception e) { r.status = "FAILED"; r.error = e.ToString(); }
            finally
            {
                try { if (store != null) await store.StopAsync(); }
                catch (Exception e) { r.status = "FAILED"; r.error += "\nCleanup: " + e; }
                _running = false; File.WriteAllText(path, JsonUtility.ToJson(r, true));
            }
        }
    }
}
