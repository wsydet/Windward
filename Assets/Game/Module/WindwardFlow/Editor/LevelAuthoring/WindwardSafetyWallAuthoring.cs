using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Ember.Core.Editor;
using Ember.LevelAuthoring;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Explicit design adoption only. Cloud drafts cannot call into Unity.</summary>
    public static class WindwardSafetyWallAuthoring
    {
        public const string AssetRoot = "Assets/GameResource/Windward/Terrain/TransparentSafetyWall";
        private const string Baseline = "docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json";
        public static void RequireExecution()
        {
            foreach (var skill in new[] { "windward-create-room", "ember-level-add-terrain" })
            {
                var reason = EmberProjectSetup.GetTemplateSkillExecutionBlockReason(skill);
                if (!string.IsNullOrEmpty(reason)) throw new InvalidOperationException(reason);
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EmberLevelTrialSession.Active)
                throw new InvalidOperationException("Finish compilation and the current trial before adopting safety terrain.");
        }
        public static string Sha(string path)
        {
            using var hash = SHA256.Create();
            return BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
        }
        public static void Register(Sprite fallback)
        {
            RequireExecution();
            WindwardAuthoringAssets.EnsureFolder(AssetRoot);
            // Reuse an existing sprite because the public terrain service requires a fallback.
            // Alpha zero, no connection rules and no game renderer; no new image is created.
            var tile = EmberLevelAssetService.Upsert<EmberTerrainTile>(AssetRoot + "/Terrain.asset", t =>
                t.Configure("windward.transparent-safety-wall.v1", "windward.transparent-safety-wall", Vector2.one,
                    new Vector3(.5f, .5f, 0), EmberTerrainPhysics.Solid, fallback, Color.clear, Array.Empty<EmberTerrainTile.Rule>()));
            var size = EmberLevelAssetService.SaveSize(AssetRoot + "/Size.asset", "windward.transparent-safety-wall.1x1", Vector2.one, Vector2Int.zero, tile);
            EmberLevelAssetService.SaveMaterial(AssetRoot + "/Material.asset", "windward.transparent-safety-wall", m =>
                m.Configure("windward.transparent-safety-wall", "透明安全墙 1×1（通过设计采用）", EmberLevelMaterialKind.Terrain, null, null, size));
            var physics = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(AssetRoot + "/Frictionless.physicsMaterial2D");
            if (physics == null)
            {
                physics = new PhysicsMaterial2D("TransparentSafetyWall");
                physics.friction = 0; physics.bounciness = 0;
                AssetDatabase.CreateAsset(physics, AssetRoot + "/Frictionless.physicsMaterial2D");
            }
        }
        /// <summary>Design-owned side boundaries supersede legacy whole-frame whitebox generation.</summary>
        public static bool Synchronize(WindwardRoomDefinition room, Scene scene)
        {
            var owners = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<WindwardTransparentSafetyWall>(true))
                .Where(w => w.RoomId == room.RoomId).ToArray();
            if (owners.Length == 0) return false;
            RequireExecution();
            if (owners.Length != 1) throw new InvalidOperationException("Duplicate design safety owner.");
            var owner = owners[0]; var cells = owner.Cells; var shapes = owner.GetComponents<BoxCollider2D>();
            if (owner.Frame != room.ConnectionBoundary || !owner.gameObject.activeInHierarchy || cells.Distinct().Count() != cells.Length ||
                owner.GetComponentsInChildren<Renderer>(true).Length != 0 || owner.transform.position != Vector3.zero || owner.transform.localScale != Vector3.one ||
                owner.transform.rotation != Quaternion.identity || shapes.Any(c => !c.enabled || c.isTrigger || c.usedByEffector || c.sharedMaterial == null || c.sharedMaterial.friction != 0 || EntityWallSurface2D.AllowsWallActions(c)))
                throw new InvalidOperationException("Design safety terrain changed; explicitly review/adopt it before interface synchronization.");
            if (Mathf.Abs(shapes.Sum(c => c.size.x * c.size.y) - cells.Length) > .001f)
                throw new InvalidOperationException("Safety collision count/area differs from design.");
            foreach (var cell in cells)
            {
                var rect = owner.CellRect(cell);
                if ((cell.x != 0 && cell.x != room.ConnectionBoundary.width - 1) || cell.y < 0 || cell.y >= room.ConnectionBoundary.height ||
                    room.ActiveEndpoints.Any(p => WindwardRoomPuzzleStandard.Aperture(room, p).Overlaps(rect)) ||
                    shapes.Count(c => {
                        var occupied = new Rect((Vector2)c.transform.position + c.offset - c.size * .5f, c.size);
                        return occupied.Contains(rect.min + Vector2.one * .0001f) && occupied.Contains(rect.max - Vector2.one * .0001f);
                    }) != 1)
                    throw new InvalidOperationException("Safety terrain conflicts with an opening or its design grid.");
            }
            // Never restore the obsolete top/bottom/right whitebox pieces of an adopted room.
            // Changes to these explicit cells must come through the design adoption transaction.
            return true;
        }
        public static object Adopt(string exportPath, string roomId, bool save)
        {
            RequireExecution();
            var payload = JObject.Parse(File.ReadAllText(exportPath));
            if ((string)payload["schema"] != "windward-terrain-draft/v1") throw new ArgumentException("Unknown design format.");
            var row = payload["rooms"]?[roomId] ?? throw new ArgumentException("Room is absent from export.");
            var plan = row["unitySafetyWallPlan"] ?? throw new ArgumentException("Export has no explicit safety terrain plan.");
            var baseline = JObject.Parse(File.ReadAllText(Baseline))["rooms"]?[roomId] ?? throw new ArgumentException("Room is not in the adopted source catalog.");
            var rooms = AssetDatabase.FindAssets("t:WindwardRoomDefinition").Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>).Where(r => r.RoomId == roomId).ToArray();
            if (rooms.Length != 1) throw new InvalidOperationException("Room identity must be unique.");
            var room = rooms[0];
            var b = room.ConnectionBoundary;
            var declaredFrame = (plan["frame"] ?? row["frame"]) as JArray;
            var expectedFrame = new[] { b.x, b.y, b.width, b.height };
            if (declaredFrame == null || declaredFrame.Count != 4 ||
                declaredFrame.Where((v, i) => Math.Abs(v.Value<float>() - expectedFrame[i]) > .0001f).Any())
                throw new InvalidOperationException("Design frame differs from the current room; do not reinterpret source coordinates.");
            if ((int?)plan["version"] != 1 || (string)plan["terrainType"] != WindwardTransparentSafetyWall.TerrainType ||
                (string)plan["roomId"] != roomId || (string)row["sourceFingerprint"] != (string)baseline["sourceFingerprint"] ||
                (string)plan["sourceSceneSha256"] != Sha(room.ContentScenePath))
                throw new InvalidOperationException("Design source or scene fingerprint changed; review/rebase before adoption.");
            var cells = ((JArray)plan["cells"]).Select(c => new Vector2Int(StrictInt(c[0]), StrictInt(c[1]))).ToArray();
            if (cells.Distinct().Count() != cells.Length) throw new ArgumentException("Duplicate safety cells.");
            foreach (var cell in cells)
            {
                if ((cell.x != 0 && cell.x != (int)b.width - 1) || cell.y < 0 || cell.y >= (int)b.height)
                    throw new ArgumentException("Safety terrain must stay inside the side protection band.");
                var rect = new Rect(b.xMin + cell.x, b.yMax - cell.y - 1, 1, 1);
                if (room.ActiveEndpoints.Any(p => WindwardRoomPuzzleStandard.Aperture(room, p).Overlaps(rect)))
                    throw new InvalidOperationException("Safety cell overlaps a legal opening.");
            }
            if (SceneManager.GetSceneByPath(room.ContentScenePath).isLoaded)
                throw new InvalidOperationException("Target is open; preserve its editing session before adoption.");
            var active = SceneManager.GetActiveScene();
            var scene = save ? EditorSceneManager.OpenScene(room.ContentScenePath, OpenSceneMode.Additive) : EditorSceneManager.OpenPreviewScene(room.ContentScenePath);
            try
            {
                var owners = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<WindwardTransparentSafetyWall>(true)).Where(w => w.RoomId == roomId).ToArray();
                if (owners.Length > 1) throw new InvalidOperationException("Duplicate safety terrain owner.");
                var owner = owners.SingleOrDefault();
                // Reject newly requested cells that penetrate any existing active solid.
                // Distance uses actual shapes, not a Tilemap/Composite bounding rectangle.
                var probe = new GameObject("SafetyAdoptionOverlapProbe"); SceneManager.MoveGameObjectToScene(probe, scene);
                try
                {
                    var box = probe.AddComponent<BoxCollider2D>(); box.size = Vector2.one * .999f;
                    var solids = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Collider2D>(true))
                        .Where(c => c != box && c.enabled && c.gameObject.activeInHierarchy && !c.isTrigger && !c.usedByEffector &&
                            c.GetComponent<WindwardTransparentSafetyWall>() == null &&
                            !(c is UnityEngine.Tilemaps.TilemapCollider2D tc && tc.compositeOperation != Collider2D.CompositeOperation.None)).ToArray();
                    foreach (var cell in cells)
                    {
                        probe.transform.position = new Vector3(b.xMin + cell.x + .5f, b.yMax - cell.y - .5f);
                        Physics2D.SyncTransforms();
                        if (solids.Any(c => {
                            var d = box.Distance(c);
                            // Distance includes both shapes' contact skins (observed 0.02 at the native floor seam).
                            // Reject occupied-outline penetration, allowing only the configured contact skins.
                            float radius = c is CompositeCollider2D composite ? composite.edgeRadius : c is BoxCollider2D nativeBox ? nativeBox.edgeRadius : 0;
                            return d.isValid && d.isOverlapped && d.distance < -radius - 2 * Physics2D.defaultContactOffset - .001f;
                        }))
                            throw new InvalidOperationException("Safety cell overlaps existing solid: " + cell);
                    }
                }
                finally { UnityEngine.Object.DestroyImmediate(probe); }
                if (owner == null)
                {
                    var go = new GameObject("__TransparentSafetyWall"); SceneManager.MoveGameObjectToScene(go, scene);
                    owner = go.AddComponent<WindwardTransparentSafetyWall>(); go.AddComponent<EntityWallSurface2D>();
                }
                var legacy = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<WindwardRoomProtectionPiece>(true))
                    .Where(p => p.roomId == roomId && p.kind == WindwardRoomProtectionKind.Wall && !p.gameObject.activeSelf && p.name.StartsWith("Left_", StringComparison.Ordinal))
                    .Select(p => p.gameObject).ToArray();
                owner.Configure(roomId, (string)row["sourceFingerprint"], b, cells, legacy);
                owner.GetComponent<EntityWallSurface2D>().Configure(false);
                owner.gameObject.layer = 0; owner.gameObject.SetActive(true);
                owner.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); owner.transform.localScale = Vector3.one;
                // Merge adjacent unit cells into vertical strips to avoid internal collision seams.
                var strips = new List<Rect>();
                foreach (var column in cells.GroupBy(c => c.x))
                {
                    var sorted = column.OrderBy(c => c.y).ToArray();
                    for (int i = 0; i < sorted.Length;)
                    {
                        int end = i; while (end + 1 < sorted.Length && sorted[end + 1].y == sorted[end].y + 1) end++;
                        strips.Add(new Rect(b.xMin + column.Key, b.yMax - sorted[end].y - 1, 1, end - i + 1)); i = end + 1;
                    }
                }
                var shapes = owner.GetComponents<BoxCollider2D>().ToList();
                while (shapes.Count < strips.Count) shapes.Add(owner.gameObject.AddComponent<BoxCollider2D>());
                while (shapes.Count > strips.Count) { var extra = shapes[^1]; shapes.RemoveAt(shapes.Count - 1); UnityEngine.Object.DestroyImmediate(extra); }
                for (int i = 0; i < strips.Count; i++)
                {
                    shapes[i].offset = strips[i].center; shapes[i].size = strips[i].size; shapes[i].enabled = true;
                    shapes[i].isTrigger = false; shapes[i].usedByEffector = false;
                    shapes[i].sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(AssetRoot + "/Frictionless.physicsMaterial2D")
                        ?? throw new InvalidOperationException("Register safety terrain before adoption.");
                }
                Physics2D.SyncTransforms();
                if (owner.GetComponentsInChildren<Renderer>(true).Length != 0) throw new InvalidOperationException("Safety terrain must have no game renderer.");
                if (save) { EditorSceneManager.MarkSceneDirty(scene); if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Scene save failed."); }
                return new { roomId, saved = save, cells = cells.Length, colliders = strips.Count, path = room.ContentScenePath, superseded = legacy.Select(g => g.name).ToArray() };
            }
            finally
            {
                if (save) EditorSceneManager.CloseScene(scene, true); else EditorSceneManager.ClosePreviewScene(scene);
                if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active);
            }
        }
        private static int StrictInt(JToken token)
        {
            if (token?.Type != JTokenType.Integer) throw new ArgumentException("Safety cells must be integer grid positions.");
            return token.Value<int>();
        }
    }
}
