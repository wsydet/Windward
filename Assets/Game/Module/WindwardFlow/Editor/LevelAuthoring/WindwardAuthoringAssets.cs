using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.Core.Editor;
using Ember.LevelAuthoring;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.Player;
using Game.WindwardPlayer;
using Game.WindwardStickers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow.Editor
{
    public static class WindwardAuthoringAssets
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring";

        // Historical authoring catalogs retain source paths; assets are moved with their GUIDs.
        public static string ResolveResourcePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;
            path = global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path);
            string[,] moves = {
                { "Assets/GameResource/Levels/Mountain/", "Assets/GameResource/Windward/Art/SourcePreserved/Mountain/" },
                { "Assets/GameResource/Mechanisms/Windward/", "Assets/GameResource/Windward/Art/Mechanisms/" },
                { "Assets/Game/Levels/Windward/Tiles/", "Assets/GameResource/Windward/Tiles/SharedSource/" }
            };
            for (int i = 0; i < moves.GetLength(0); i++)
                if (path.StartsWith(moves[i, 0], StringComparison.Ordinal))
                    return moves[i, 1] + path.Substring(moves[i, 0].Length);
            return path;
        }

        // Translate resource lookup/output paths in memory; frozen JSON stays byte-identical.
        public static Newtonsoft.Json.Linq.JObject ResolveCatalogPaths(Newtonsoft.Json.Linq.JObject catalog)
        {
            var keys = new HashSet<string>(StringComparer.Ordinal) {
                "unityRoot", "unityTile", "unityMaterial", "unitySprite", "missingUnitySprite", "asset"
            };
            foreach (var property in catalog.Descendants().OfType<Newtonsoft.Json.Linq.JProperty>()
                .Where(p => keys.Contains(p.Name) && p.Value.Type == Newtonsoft.Json.Linq.JTokenType.String).ToArray())
                property.Value = ResolveResourcePath((string)property.Value);
            return catalog;
        }

        public static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            EnsureFolder(Path.GetDirectoryName(folder).Replace('\\','/'));
            AssetDatabase.CreateFolder(Path.GetDirectoryName(folder).Replace('\\','/'), Path.GetFileName(folder));
        }
        public static EmberLevelDescriptor CreateLevel(string folder, string name, EmberLevelDescriptor source)
        {
            if (!AssetDatabase.IsValidFolder(folder) || !folder.StartsWith("Assets/Game/Development/Windward/", StringComparison.Ordinal) || string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.Contains('/') || name.Contains('\\'))
                throw new ArgumentException("新关先创建于Windward候选目录；需要有效名称。采用为正式关需独立发行登记。");
            var original = source?.configuration as WindwardLevel
                ?? throw new InvalidOperationException("请明确选择复制来源；新增小关使用 WindwardRoomProduction，旧整章不再作为默认模板。");
            var paths = new[]{folder + "/" + name + ".unity", folder + "/" + name + "Config.asset", folder + "/" + name + "Level.asset", folder + "/" + name + "Pickups.asset"};
            if (paths.Any(File.Exists)) throw new InvalidOperationException("目标路径已存在，拒绝覆盖。");
            var created = new List<string>(); Scene scene = default;
            try
            {
                if (!AssetDatabase.CopyAsset(original.ScenePath, paths[0])) throw new IOException("场景复制失败。"); created.Add(paths[0]);
                var config = UnityEngine.Object.Instantiate(original.PlayerConfig);
                using (var so = new SerializedObject(config)) { so.FindProperty("_scene").stringValue = name; so.ApplyModifiedPropertiesWithoutUndo(); }
                AssetDatabase.CreateAsset(config, paths[1]); created.Add(paths[1]);
                var level = UnityEngine.Object.Instantiate(original);
                string id = "windward-candidate-" + Guid.NewGuid().ToString("N");
                using (var so = new SerializedObject(level))
                {
                    so.FindProperty("_levelId").stringValue = id; so.FindProperty("_scenePath").stringValue = paths[0];
                    so.FindProperty("_entrySpawnId").stringValue = id + ".entry"; so.FindProperty("_playerConfig").objectReferenceValue = config;
                    so.FindProperty("_next").objectReferenceValue = null; so.ApplyModifiedPropertiesWithoutUndo();
                }
                AssetDatabase.CreateAsset(level, paths[2]); created.Add(paths[2]);
                scene = EditorSceneManager.OpenScene(paths[0], OpenSceneMode.Additive);
                foreach (var component in WindwardLevelAuthoringAdapter.Components<MonoBehaviour>(scene))
                {
                    if (component == null) continue;
                    using var so = new SerializedObject(component);
                    foreach (string field in new[]{"_checkpointId", "_stableId", "_regionId", "_sourceId", "_cameraKey"})
                    { var property = so.FindProperty(field); if (property?.propertyType == SerializedPropertyType.String) property.stringValue = "wa-" + Guid.NewGuid().ToString("N"); }
                    if (component is WindwardExit) { so.FindProperty("_sourceLevelId").stringValue = id; so.FindProperty("_destinationId").stringValue = ""; }
                    if (component is PlayerCheckpointRecovery) so.FindProperty("_entryCheckpointId").stringValue = id + ".entry";
                    so.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                }
                var pickups = WindwardLevelAuthoringAdapter.Components<WindwardStickerPickup>(scene).ToArray();
                if (pickups.Length > 0)
                {
                    using var sourcePickup = new SerializedObject(pickups[0]);
                    var catalog = UnityEngine.Object.Instantiate((WindwardStickerCatalog)sourcePickup.FindProperty("_catalog").objectReferenceValue);
                    using var catalogSo = new SerializedObject(catalog); catalogSo.FindProperty("_authoringCatalog").boolValue = true;
                    var array = catalogSo.FindProperty("_pickups"); var old = new Dictionary<string, int>();
                    for (int i = 0; i < array.arraySize; i++) old[array.GetArrayElementAtIndex(i).FindPropertyRelative("pickupId").stringValue] = array.GetArrayElementAtIndex(i).FindPropertyRelative("typeId").intValue;
                    array.arraySize = pickups.Length;
                    for (int i = 0; i < pickups.Length; i++)
                    {
                        using var so = new SerializedObject(pickups[i]); string oldId = so.FindProperty("_pickupId").stringValue;
                        string pickupId = id + ".pickup." + i; var p = array.GetArrayElementAtIndex(i);
                        p.FindPropertyRelative("pickupId").stringValue = pickupId; p.FindPropertyRelative("levelId").stringValue = id;
                        p.FindPropertyRelative("typeId").intValue = old[oldId]; p.FindPropertyRelative("position").vector3Value = pickups[i].transform.position;
                        p.FindPropertyRelative("sourceScene").stringValue = original.ScenePath; p.FindPropertyRelative("sourcePrefabInstance").stringValue = oldId;
                        so.FindProperty("_pickupId").stringValue = pickupId; so.FindProperty("_catalog").objectReferenceValue = catalog; so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    catalogSo.ApplyModifiedPropertiesWithoutUndo(); catalog.Validate(); AssetDatabase.CreateAsset(catalog, paths[3]); created.Add(paths[3]);
                }
                EditorSceneManager.SaveScene(scene); EditorSceneManager.CloseScene(scene, true); scene = default;
                AssetDatabase.SaveAssetIfDirty(config); AssetDatabase.SaveAssetIfDirty(level);
                var result = WindwardLevelAuthoringAdapter.Instance.Discover().Single(d => d.configuration == level);
                var errors = WindwardLevelAuthoringAdapter.Instance.Validate(result, null).Where(d => d.Severity == EmberLevelSeverity.Error).ToArray();
                if (errors.Length > 0) throw new InvalidOperationException(string.Join("\n", errors.Select(e => e.Message)));
                return result;
            }
            catch
            {
                if (scene.IsValid() && scene.isLoaded) EditorSceneManager.CloseScene(scene, true);
                foreach (var path in created.AsEnumerable().Reverse()) AssetDatabase.DeleteAsset(path);
                throw;
            }
        }

        [MenuItem("Windward/Level Authoring/Register Formal Scenes")]
        public static void RegisterFormalScenes()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAuthoringAssets.RegisterFormalScenes");

            foreach (var id in new[]{"prologue", "forest", "summit"})
            {
                var level = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/" + id + "Level.asset"));
                EmberBuildSceneRegistry.Register("windward.formal", AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(level.ScenePath)));
            }
        }

        [MenuItem("Windward/Level Authoring/Install Project Materials")]
        public static void InstallProjectMaterials() => InstallMaterials();

        private static EmberLevelMaterial SaveProjectMaterial(string path, string id, Action<EmberLevelMaterial> create)
            => EmberLevelAssetService.SaveMaterial(path, id, m =>
            {
                if (string.IsNullOrEmpty(m.Id)) create(m);
                else m.Configure(m.Id, m.DisplayName, m.Kind, m.Prefab, m.Sprite, m.Terrain, m.AdapterId,
                    m.AllowRotation, m.AllowScale, m.AllowMirror, m.HasPhysics, m.Description);
            });

        public static string[] InstallMaterials()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAuthoringAssets.InstallMaterials");

            foreach (var id in new[]{"ember-level-add-terrain", "ember-level-add-mechanism", "ember-level-add-background", "ember-level-add-decoration"})
            { var block = EmberProjectSetup.GetTemplateSkillExecutionBlockReason(id); if (!string.IsNullOrEmpty(block)) throw new InvalidOperationException(block); }
            EnsureFolder(Root); EnsureFolder(Root + "/Materials"); EnsureFolder(Root + "/Candidates");
            var output = new List<string>();
            var terrain = AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/LevelAuthoring/Solid.asset"));
            var priorSize = AssetDatabase.LoadAssetAtPath<EmberTerrainPreset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root + "/PlatformSize.asset"));
            var size = EmberLevelAssetService.SaveSize(Root + "/PlatformSize.asset", "windward.platform.3_5x0_5", priorSize != null ? priorSize.Size : new Vector2(3.5f,.5f), priorSize != null ? priorSize.Anchor : Vector2Int.zero, priorSize != null ? priorSize.Terrain : terrain);
            SaveProjectMaterial(Root + "/Materials/Platform.asset", size.Id, m => m.Configure(size.Id,"Windward 短平台 3.5×0.5",EmberLevelMaterialKind.Terrain,null,null,size)); output.Add(AssetDatabase.GetAssetPath(size));
            // 复用已验证的项目Prefab，目录更新不改源Prefab及已放置实例。
            var paths = new[]{"WindwardDandelionCandidate.prefab", "MushroomTailCandidate/WindwardMushroomUp.prefab", "MushroomTailCandidate/WindwardMushroomLeft.prefab", "MushroomTailCandidate/WindwardMushroomRight.prefab", "Carriers/WindwardCloudOriginalPresentation.prefab", "Carriers/WindwardMantisOriginalPresentation.prefab", "WindwardCollapseTwoTileCandidate.prefab", "SecretWalls/prologue_1194812985_secret-wall-6758363641896236044.prefab"};
            for (int i = 0; i < paths.Length; i++)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/" + paths[i]));
                if (prefab == null) throw new InvalidOperationException("缺少现有机关：" + paths[i]);
                string id = "windward.mechanism." + i;
                var material = SaveProjectMaterial(Root + "/Materials/Mechanism" + i + ".asset", id, m => m.Configure(id,prefab.name,EmberLevelMaterialKind.Mechanism,prefab,null,null,WindwardObjectAdapter.AdapterId,hasPhysics:true,description:"现有机制；Inspector编辑真实参数与碰撞范围。"));
                output.Add(AssetDatabase.GetAssetPath(material));
            }
            var sprite = terrain.Fallback;
            foreach (var kind in new[]{EmberLevelMaterialKind.Background,EmberLevelMaterialKind.Decoration})
            {
                string id = "windward." + kind.ToString().ToLowerInvariant();
                var material = SaveProjectMaterial(Root + "/Materials/" + kind + ".asset", id, m => m.Configure(id,"Windward " + kind + "候选",kind,null,sprite,null,rotation:kind==EmberLevelMaterialKind.Decoration,scale:true,mirror:true,description:"候选白盒；无物理。现有正式背景仍由WindwardRoomPresentation拥有。"));
                output.Add(AssetDatabase.GetAssetPath(material));
            }
            return output.ToArray();
        }

        /// <summary>从指定存量Tilemap读取作者已用连接，缺失邻域保留回退诊断，不写原地图。</summary>
        public static string InstallObservedTerrain()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAuthoringAssets.InstallObservedTerrain");

            string block = EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-terrain");
            if (!string.IsNullOrEmpty(block)) throw new InvalidOperationException(block);
            var scene=SceneManager.GetSceneByPath("Assets/Game/Levels/Windward/prologue.unity"); bool opened=!scene.IsValid()||!scene.isLoaded;
            if(opened)scene=EditorSceneManager.OpenScene("Assets/Game/Levels/Windward/prologue.unity",OpenSceneMode.Additive);
            try
            {
                var votes=new Dictionary<int,Dictionary<Sprite,int>>(); Tilemap selected=null;
                var offsets=new[]{Vector3Int.right,Vector3Int.up,Vector3Int.left,Vector3Int.down,new Vector3Int(1,1,0),new Vector3Int(-1,1,0),new Vector3Int(-1,-1,0),new Vector3Int(1,-1,0)};
                const string texture="Assets/GameResource/Windward/Art/SourcePreserved/Mountain/Tile/walls21.png";
                foreach(var map in WindwardLevelAuthoringAdapter.Components<Tilemap>(scene))
                {
                    foreach(var p in map.cellBounds.allPositionsWithin)
                    {
                        var tile=map.GetTile<Tile>(p); if(tile?.sprite==null||AssetDatabase.GetAssetPath(tile.sprite.texture)!=texture)continue;
                        selected??=map; if(map.layoutGrid.cellSize!=selected.layoutGrid.cellSize||map.tileAnchor!=selected.tileAnchor)continue;
                        int mask=0;for(int i=0;i<8;i++){var n=map.GetTile<Tile>(p+offsets[i]);if(n?.sprite!=null&&AssetDatabase.GetAssetPath(n.sprite.texture)==texture)mask|=1<<i;}
                        if(!votes.TryGetValue(mask,out var values))votes[mask]=values=new Dictionary<Sprite,int>();
                        values[tile.sprite]=values.TryGetValue(tile.sprite,out int count)?count+1:1;
                    }
                }
                if(selected==null)throw new InvalidOperationException("未找到所选地形的图层；存量碰撞仍由原独立物理对象拥有。");
                var rules=votes.OrderBy(p=>p.Key).Select(p=>new EmberTerrainTile.Rule{required=p.Key,forbidden=255^p.Key,priority=1,sprite=p.Value.OrderByDescending(v=>v.Value).ThenBy(v=>v.Key.name,StringComparer.Ordinal).First().Key}).ToArray();
                var fallback=rules.First(r=>r.required==255).sprite;
                var terrain=EmberLevelAssetService.Upsert<EmberTerrainTile>(Root+"/Walls21.asset",t=>t.Configure("windward.walls21.observed.v1","windward.walls21",selected.layoutGrid.cellSize,selected.tileAnchor,EmberTerrainPhysics.Solid,fallback,Color.white,rules));
                var preset=EmberLevelAssetService.SaveSize(Root+"/Walls21Size.asset","windward.walls21.unit",EmberTerrainEditing.GetWorldCellSize(selected),Vector2Int.zero,terrain);
                EmberLevelAssetService.SaveMaterial(Root+"/Materials/Walls21.asset",preset.Id,m=>m.Configure(preset.Id,"原地形 walls21（已观察连接）",EmberLevelMaterialKind.Terrain,null,null,preset,description:"只转换候选/选区；未观察邻域使用中心回退，无旋转镜像。"));
                var report=Newtonsoft.Json.JsonConvert.SerializeObject(new{source=selected.name,cell=selected.layoutGrid.cellSize.ToString(),anchor=selected.tileAnchor.ToString(),rules=rules.Select(r=>new{r.required,sprite=r.sprite.name}).ToArray(),missing=Enumerable.Range(0,256).Where(m=>!votes.ContainsKey(m)).ToArray(),diagnostics=EmberTerrainEditing.ValidateRules(terrain)},Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(".utmp/level-authoring-20261027/terrain-mapping.json",report);return report;
            }
            finally {if(opened)EditorSceneManager.CloseScene(scene,true);}
        }
    }
}
