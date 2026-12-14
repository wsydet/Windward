using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Ember.LevelAuthoring;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Resolve fixed room terrain before play/build, so scene activation uses native Tiles.
    /// Only the transient processed scene is changed. No authoring tile, scene or rule is saved.</summary>
    public sealed class WindwardTerrainBake : IPreprocessBuildWithReport, IProcessSceneWithReport
    {
        public const string Root = "Assets/Game/Development/Windward/Generated/TerrainBake";
        public int callbackOrder => 100;
        public void OnPreprocessBuild(BuildReport report) => BakeAll();

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (!scene.path.StartsWith("Assets/Game/Levels/Windward/", StringComparison.Ordinal)) return;
            var snapshot = AssetDatabase.LoadAssetAtPath<WindwardTerrainBakeSnapshot>(SnapshotPath(scene.path));
            if (snapshot == null || snapshot.dependencyHash != AssetDatabase.GetAssetDependencyHash(scene.path).ToString())
            {
                if (report != null) throw new BuildFailedException("Windward terrain bake is stale: " + scene.path);
                return; // ordinary editing/play remains available before an explicit bake
            }
            Apply(scene, snapshot);
        }

        public static string SnapshotPath(string path) => Root + "/" + AssetDatabase.AssetPathToGUID(path) + ".asset";
        private static string MapPath(Transform transform)
        {
            var parts = new List<string>();
            for (var t = transform; t != null; t = t.parent) parts.Add(t.GetSiblingIndex() + ":" + t.name);
            parts.Reverse(); return string.Join("/", parts);
        }

        public static int Apply(Scene scene, WindwardTerrainBakeSnapshot snapshot)
        {
            if (snapshot.sourceScene != scene.path) throw new InvalidOperationException("Terrain snapshot identity mismatch.");
            var maps = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Tilemap>(true))
                .ToDictionary(m => MapPath(m.transform));
            int count = 0;
            foreach (var baked in snapshot.maps)
            {
                if (!maps.TryGetValue(baked.path, out var map)) throw new InvalidOperationException("Missing baked tilemap " + baked.path);
                var changes = new TileChangeData[baked.positions.Length];
                for (int i = 0; i < changes.Length; i++)
                    changes[i] = new TileChangeData(baked.positions[i], baked.tiles[i], baked.colors[i], baked.transforms[i]);
                map.SetTiles(changes, true);
                count += changes.Length;
            }
            return count;
        }

        public static int BakeAll(bool force = false)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Bake before Play.");
            System.IO.Directory.CreateDirectory(Root);
            AssetDatabase.Refresh();
            int count = 0;
            var scenes = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Game/Levels/Windward" })
                .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p).ToArray();
            foreach (var path in scenes)
            {
                string hash = AssetDatabase.GetAssetDependencyHash(path).ToString();
                string output = SnapshotPath(path);
                var snapshot = AssetDatabase.LoadAssetAtPath<WindwardTerrainBakeSnapshot>(output);
                if (!force && snapshot != null && snapshot.dependencyHash == hash) { count += snapshot.maps.Sum(m => m.positions.Length); continue; }
                var scene = EditorSceneManager.OpenPreviewScene(path);
                try
                {
                    var maps = new List<WindwardTerrainBakeSnapshot.Map>();
                    foreach (var map in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Tilemap>(true)))
                    {
                        // Read every result before replacing anything: neighbors still use authoring rules.
                        map.RefreshAllTiles();
                        var positions = new List<Vector3Int>(); var tiles = new List<TileBase>();
                        var colors = new List<Color>(); var transforms = new List<Matrix4x4>();
                        foreach (var p in map.cellBounds.allPositionsWithin)
                        {
                            if (map.GetTile(p) is not EmberTerrainTile) continue;
                            var sprite = map.GetSprite(p);
                            if (sprite == null) throw new InvalidOperationException("Missing terrain sprite: " + path + " " + p);
                            positions.Add(p); tiles.Add(FrozenTile(sprite, map.GetColliderType(p), map.GetTileFlags(p)));
                            colors.Add(map.GetColor(p)); transforms.Add(map.GetTransformMatrix(p));
                        }
                        if (positions.Count > 0) maps.Add(new WindwardTerrainBakeSnapshot.Map { path = MapPath(map.transform),
                            positions = positions.ToArray(), tiles = tiles.ToArray(), colors = colors.ToArray(), transforms = transforms.ToArray() });
                    }
                    if (snapshot == null) { snapshot = ScriptableObject.CreateInstance<WindwardTerrainBakeSnapshot>(); AssetDatabase.CreateAsset(snapshot, output); }
                    snapshot.sourceScene = path; snapshot.dependencyHash = hash; snapshot.maps = maps.ToArray();
                    EditorUtility.SetDirty(snapshot); AssetDatabase.SaveAssetIfDirty(snapshot);
                    count += maps.Sum(m => m.positions.Length);
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }
            }
            return count;
        }

        private static Tile FrozenTile(Sprite sprite, Tile.ColliderType collider, TileFlags flags)
        {
            var description = new { texture = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(sprite.texture)),
                sprite.pixelsPerUnit, pivot = new[] { sprite.pivot.x, sprite.pivot.y },
                vertices = sprite.vertices.Select(v => new[] { v.x, v.y }).ToArray(),
                uv = sprite.uv.Select(v => new[] { v.x, v.y }).ToArray(),
                triangles = sprite.triangles, collider, flags };
            string key;
            using (var sha = SHA256.Create()) key = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(
                Newtonsoft.Json.JsonConvert.SerializeObject(description)))).Replace("-", "").ToLowerInvariant();
            string path = Root + "/tile-" + key + ".asset";
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
            if (tile != null) return tile;
            tile = ScriptableObject.CreateInstance<Tile>(); tile.name = "Frozen-" + sprite.name;
            tile.color = Color.white; tile.transform = Matrix4x4.identity; tile.flags = flags; tile.colliderType = collider;
            AssetDatabase.CreateAsset(tile, path);
            var copy = Object.Instantiate(sprite); copy.name = sprite.name; copy.hideFlags = HideFlags.None;
            AssetDatabase.AddObjectToAsset(copy, tile); tile.sprite = copy;
            EditorUtility.SetDirty(tile); AssetDatabase.SaveAssetIfDirty(tile);
            return tile;
        }
    }
}
