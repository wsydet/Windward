using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    public sealed class WindwardRecordingBuild : IProcessSceneWithReport
    {
        private const string Output = "Builds/Recording/Windward.exe";
        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (report == null || scene.path != "Assets/Game/Scenes/FrameworkScene.unity" ||
                Path.GetFullPath(report.summary.outputPath) != Path.GetFullPath(Output)) return;
            var names = File.ReadAllLines("Tools/Recording/rooms.txt");
            if (names.Length != 32 || names.Distinct().Count() != 32) throw new BuildFailedException("Room list");
            var go = new GameObject("Recording entry");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.AddComponent<WindwardRecordingEntry>().levels = names.Select((room, i) =>
            {
                string chapter = i < 4 ? "Prologue" : i < 22 ? "Forest" : "Summit";
                var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(
                    $"Assets/Game/Levels/Windward/{chapter}/Trials/{room}/Adjacent_Ready_Level.asset");
                if (!level || !level.RoomTrial || level.RoomTrial.authoringReview) throw new BuildFailedException(room);
                return level;
            }).ToArray();
        }

        public static void Run()
        {
            var options = new BuildPlayerOptions {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                target = BuildTarget.StandaloneWindows64, locationPathName = Output,
                extraScriptingDefines = new[] { "WINDWARD_RECORDING" }
            };
            var report = BuildPipeline.BuildPlayer(options);
            Ember.Basic.EmberDebug.Log("Windward.Recording", "WW_BUILD " + report.summary.result);
            if (report.summary.result != BuildResult.Succeeded) return;
            foreach (var file in new[] { "Play.cmd", "rooms.txt" })
                File.Copy("Tools/Recording/" + file, "Builds/Recording/" + file, true);
        }
    }
}
