#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.WindwardStickers.Editor
{
    public static class WindwardStickerWorldSetup
    {
        public static string WireExisting()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardStickerWorldSetup.WireExisting");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required.");
            var plan = JObject.Parse(File.ReadAllText("Migration/Mountain/s5-world-presentation-plan.json"));
            var sound = AssetDatabase.LoadAssetAtPath<AudioClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)plan["audio"]));
            if (sound == null) throw new InvalidOperationException("Audio import missing.");
            string previous = EditorSceneManager.GetActiveScene().path;
            int count = 0;
            try
            {
                foreach (var level in new[] { "prologue", "forest" })
                {
                    var scene = EditorSceneManager.OpenScene("Assets/Game/Levels/Windward/" + level + ".unity");
                    var pickups = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<WindwardStickerPickup>(true)).ToArray();
                    if (pickups.Length != (level == "forest" ? 10 : 1)) throw new InvalidOperationException("Unexpected pickup count.");
                    foreach (var pickup in pickups)
                    {
                        var presentation = pickup.GetComponent<WindwardStickerWorldPresentation>();
                        if (presentation != null) throw new InvalidOperationException("Already wired: " + pickup.PickupId);
                        presentation = pickup.gameObject.AddComponent<WindwardStickerWorldPresentation>();
                        using (var so = new SerializedObject(presentation))
                        {
                            foreach (var key in new[] { "idle", "effect" })
                            {
                                var sprites = AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)plan[key]["image"])).OfType<Sprite>().ToDictionary(s => s.name);
                                var rows = (JArray)plan[key]["frames"];
                                var frames = so.FindProperty("_" + key + "Frames"); var times = so.FindProperty("_" + key + "Times");
                                frames.arraySize = times.arraySize = rows.Count;
                                for (int i = 0; i < rows.Count; i++)
                                {
                                    frames.GetArrayElementAtIndex(i).objectReferenceValue = sprites[(string)rows[i]["name"]];
                                    times.GetArrayElementAtIndex(i).floatValue = (float)rows[i]["time"];
                                }
                            }
                            so.FindProperty("_sound").objectReferenceValue = sound; so.ApplyModifiedPropertiesWithoutUndo();
                        }
                        if (!presentation.Configured) throw new InvalidOperationException("Incomplete world presentation.");
                        using (var so = new SerializedObject(presentation))
                            pickup.GetComponent<SpriteRenderer>().sprite = (Sprite)so.FindProperty("_idleFrames").GetArrayElementAtIndex(0).objectReferenceValue;
                        count++;
                    }
                    EditorSceneManager.SaveScene(scene);
                }
            }
            finally { EditorSceneManager.OpenScene(previous); }
            return "Wired existing pickups: " + count;
        }
    }
}
#endif
