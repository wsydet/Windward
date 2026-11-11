using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        public const string MUSHROOM_ROUTE = "Assets/Game/Development/Windward/WindwardMushroomRoute.unity";
        public const string MUSHROOM_ROUTE_CONFIG = "Assets/Game/Development/Windward/WindwardMushroomRouteConfig.asset";
        private const string MUSHROOM_ART = "Assets/GameResource/Windward/Art/Mechanisms/Mushroom/";
        [Serializable] private sealed class MushroomRouteInput { public Vector2 spawn, mushroom; public RouteBox[] boxes; }
        [Serializable] private sealed class RouteBox { public float x, y, w, h; }

        public static string PrepareMushroomPresentationAndRoute()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardMushroomPreparation.PrepareMushroomPresentationAndRoute");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved Edit scene required.");
            var sprites = AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(MUSHROOM_ART + "mashroom.png")).OfType<Sprite>().ToArray();
            if (sprites.Length != 19) throw new InvalidOperationException("Original 19 sprite identities missing.");
            var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(MUSHROOM_ART + "mashroom_0.controller"));
            var audio = AssetDatabase.LoadAssetAtPath<AudioClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(MUSHROOM_ART + "Mushroom1.wav"));
            if (controller == null || audio == null) throw new InvalidOperationException("Mushroom media missing.");
            var audit = new List<string>();
            foreach (var clip in controller.animationClips)
            {
                var bindings = AnimationUtility.GetObjectReferenceCurveBindings(clip);
                foreach (var binding in bindings)
                {
                    var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                    if (keys.Any(k => k.value == null)) throw new InvalidOperationException("Missing sprite: " + clip.name);
                    audit.Add(clip.name + " keys=" + keys.Length + " length=" + clip.length +
                        " events=" + string.Join(",", AnimationUtility.GetAnimationEvents(clip).Select(e => e.functionName + "@" + e.time)));
                }
            }
            foreach (string variant in new[] { "Up", "Right", "Left" })
            {
                string path = "Assets/Game/Development/Windward/Mushrooms/WindwardMushroom" + variant + ".prefab";
                var go = PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
                try
                {
                    var renderer = go.GetComponent<SpriteRenderer>();
                    if (renderer == null) renderer = go.AddComponent<SpriteRenderer>();
                    renderer.sprite = sprites.Single(s => s.name == "mashroom_0");
                    var animator = go.GetComponent<Animator>();
                    if (animator == null) animator = go.AddComponent<Animator>();
                    animator.runtimeAnimatorController = controller;
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    var view = go.GetComponent<WindwardMushroomPresentation>();
                    if (view == null) view = go.AddComponent<WindwardMushroomPresentation>();
                    view.Configure(audio);
                    PrefabUtility.SaveAsPrefabAsset(go, path);
                }
                finally { PrefabUtility.UnloadPrefabContents(go); }
            }
            // Only new route assets are created; re-running never overwrites the scene.
            if (!File.Exists(MUSHROOM_ROUTE))
            {
                string previous = EditorSceneManager.GetActiveScene().path;
                if (!AssetDatabase.CopyAsset(S3_PROBE_SCENE, MUSHROOM_ROUTE)) throw new IOException("Route scene copy failed.");
                try
                {
                    var scene = EditorSceneManager.OpenScene(MUSHROOM_ROUTE);
                    var old = scene.GetRootGameObjects().Where(g => g.name.StartsWith("WhiteboxSurface")).ToArray();
                    int layer = old.First().layer;
                    foreach (var go in old) UnityEngine.Object.DestroyImmediate(go);
                    var input = JsonUtility.FromJson<MushroomRouteInput>(File.ReadAllText("Migration/Mountain/s3-mushroom-original-route.json"));
                    var white = AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));
                    for (int i = 0; i < input.boxes.Length; i++)
                    {
                        var b = input.boxes[i];
                        var go = new GameObject("SourceGridRow" + i) { layer = layer };
                        go.transform.position = new Vector3(b.x, b.y);
                        go.AddComponent<BoxCollider2D>().size = new Vector2(b.w, b.h);
                        var view = go.AddComponent<SpriteRenderer>(); view.sprite = white;
                        view.drawMode = SpriteDrawMode.Sliced; view.size = new Vector2(b.w, b.h);
                        view.color = new Color(.3f, .45f, .35f);
                    }
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/Mushrooms/WindwardMushroomUp.prefab"));
                    var mushroom = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                    mushroom.name = "SourceMushroom-forest-1215955169";
                    mushroom.transform.position = input.mushroom;
                    mushroom.GetComponent<WindwardMushroom>().Configure(
                        "forest/1215955169/directional-mushroom-7376168520802427316", true, 0, 20, 0, 0, 12);
                    if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Route save failed.");
                    if (File.Exists(MUSHROOM_ROUTE_CONFIG) || !AssetDatabase.CopyAsset(S3_PROBE_CONFIG, MUSHROOM_ROUTE_CONFIG))
                        throw new IOException("Preserve existing config or copy failed.");
                    var config = AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(MUSHROOM_ROUTE_CONFIG));
                    PlayerSchemeConversion.SelectScheme(config, AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME)), false);
                    config.Configure(config.Graph, input.spawn);
                    using var so = new SerializedObject(config);
                    so.FindProperty("_scene").stringValue = "WindwardMushroomRoute";
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(config); AssetDatabase.SaveAssetIfDirty(config);
                    audit.Add("Original 333 cell room whitebox created, source transforms baked exactly once.");
                }
                finally { EditorSceneManager.OpenScene(previous); }
            }
            File.WriteAllLines("docs/implementation/evidence/s3-mushroom-presentation-assets.txt", audit);
            return string.Join("\n", audit);
        }
    }
}
