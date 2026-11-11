using System;
using System.IO;
using System.Linq;
using Ember.Camera;
using Game.Entity;
using Game.Player;
using Game.Player.Editor;
using Game.SceneFlow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Approved region authoring; entry scenes are source-ground probes, not complete levels.</summary>
    public static class WindwardS4SafeSetup
    {
        public const string ROOT = WindwardS4Setup.ROOT + "/SafePlatforms";
        [Serializable] private sealed class Tiles { public Cell[] cells = Array.Empty<Cell>(); }
        [Serializable] private sealed class Cell { public Vector3[] worldGridQuad = Array.Empty<Vector3>(); }
        private static void Set(UnityEngine.Object target, string field, object value) => WindwardS4Setup.Set(target, field, value);
        public static string WireApproved()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS4SafeSetup.WireApproved");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required.");
            if (Directory.Exists(ROOT)) throw new InvalidOperationException("Safe assets exist; inspect actual state before any recovery.");
            string previous = EditorSceneManager.GetActiveScene().path;
            AssetDatabase.CreateFolder(WindwardS4Setup.ROOT, "SafePlatforms");
            try
            {
                Entry("Prologue", "prologue", "prologue-a72a00923d77cc66", new Vector2(-18.25f, -7.25f), new Vector2(-19.5f,-7.30f), new Vector2(-17,-4.75f));
                Entry("Summit", "summit", "summit-3a1bf860d9835b9a", new Vector2(-18.5f,-6.25f), new Vector2(-19.5f,-6.30f), new Vector2(-17.5f,-3.75f));
                Forest("Rest", "forest-safe-rest", new Vector2(206,95.70f), new Vector2(208,98.25f));
                Forest("Crossroad", "forest-safe-crossroad", new Vector2(225,119.70f), new Vector2(227,122.25f));
            }
            finally { EditorSceneManager.OpenScene(previous); }
            return "Approved four regions wired; two new source-ground probes and two existing forest candidates. No full-level completion claim.";
        }
        private static EntityRegion2D Region(string id, Vector2 min, Vector2 max, WindwardRegionKind kind, int priority)
        {
            var go = new GameObject(id); go.transform.position = (min + max) * .5f;
            var box = go.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = max - min;
            var region = go.AddComponent<EntityRegion2D>(); Set(region,"_regionId",id); Set(region,"_area",box); Set(region,"_priority",priority);
            Set(go.AddComponent<WindwardRegion>(),"_kind",(int)kind); return region;
        }
        private static void Forest(string name, string id, Vector2 min, Vector2 max)
        {
            var scene = EditorSceneManager.OpenScene(WindwardS4OriginalSetup.ROOT + "/" + name + ".unity");
            var regions = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<EntityRegion2D>(true)).ToArray();
            if (regions.Any(r => r.RegionId == id)) throw new InvalidOperationException("Region already wired.");
            var tracker = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<PlayerRegionTracker2D>(true)).Single();
            var safe = Region(id,min,max,WindwardRegionKind.Safe,10);
            Set(tracker,"_regions",regions.Cast<UnityEngine.Object>().Append(safe).ToArray());
            EditorSceneManager.SaveScene(scene);
        }
        private static void Entry(string name, string id, string tileFile, Vector2 origin, Vector2 min, Vector2 max)
        {
            string path = ROOT + "/" + name + ".unity";
            if (!AssetDatabase.CopyAsset(WindwardS4Setup.ROOT + "/WindwardS4B.unity",path)) throw new IOException("Entry probe copy failed.");
            var scene = EditorSceneManager.OpenScene(path);
            foreach (var root in scene.GetRootGameObjects())
                if (root.GetComponent<PlayerController>() == null && root.GetComponent<GameSceneScope>() == null &&
                    root.GetComponent<EmberCameraRegistration>() == null && root.GetComponent<Light>() == null && root.name != "WindwardPlayerOccupancyPolicy")
                    UnityEngine.Object.DestroyImmediate(root);
            var player = scene.GetRootGameObjects().Select(g=>g.GetComponent<PlayerController>()).Single(p=>p!=null);
            player.transform.position = origin;
            Set(player.GetComponent<WindwardLife>(),"_carriers",Array.Empty<UnityEngine.Object>());
            Set(player.GetComponent<PlayerCheckpointRecovery>(),"_entryCheckpointId",id+"-entry-probe");
            foreach(var camera in scene.GetRootGameObjects().Select(g=>g.GetComponent<EmberCameraRegistration>()).Where(c=>c!=null))
                Set(camera,"_cameraKey","safe-probe-"+id);
            var source = JsonUtility.FromJson<Tiles>(File.ReadAllText("Migration/Mountain/TilemapInstances/"+tileFile+".json"));
            foreach(var cell in source.cells)
            {
                var q=cell.worldGridQuad; float x0=q.Min(v=>v.x), x1=q.Max(v=>v.x), y0=q.Min(v=>v.y), y1=q.Max(v=>v.y);
                var box = new GameObject("SourceEntryGrid").AddComponent<BoxCollider2D>();
                box.transform.position=new Vector2((x0+x1)*.5f,(y0+y1)*.5f); box.size=new Vector2(x1-x0,y1-y0);
            }
            var challenge=Region(id+"-probe-challenge",new Vector2(-1000,-1000),new Vector2(1000,1000),WindwardRegionKind.Challenge,0);
            var safe=Region(id+"-safe-entry",min,max,WindwardRegionKind.Safe,10);
            Set(player.GetComponent<PlayerRegionTracker2D>(),"_regions",new UnityEngine.Object[]{challenge,safe});
            var config=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardS4Setup.ROOT+"/ConfigB.asset")));
            PlayerSchemeConversion.SelectScheme(config,AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardS4Setup.ROOT+"/WindwardS4Scheme.asset")),false);
            // Source Player prefab's sole is origin + (0.848868 - 1.67/2).
            // Preserve that sole height with the accepted centered collider; do not move source checkpoints or terrain.
            var shape=player.GetComponent<BoxCollider2D>();
            var spawn=origin+Vector2.up*(.013868f+(shape.size.y*.5f-shape.offset.y)*player.transform.lossyScale.y);
            config.Configure(config.Scheme.Graph,spawn);
            Set(config,"_scene",name); AssetDatabase.CreateAsset(config,ROOT+"/"+name+"Config.asset");
            var level=ScriptableObject.CreateInstance<WindwardLevel>(); Set(level,"_levelId",id+"-safe-probe"); Set(level,"_scenePath",path);
            Set(level,"_playerConfig",config); Set(level,"_entrySpawnId",id+"-entry-probe"); AssetDatabase.CreateAsset(level,ROOT+"/"+name+"Level.asset");
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssetIfDirty(config); AssetDatabase.SaveAssetIfDirty(level);
        }
    }
}
