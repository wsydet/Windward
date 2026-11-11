using System;
using System.Collections.Generic;
using System.Linq;
using Ember.LevelAuthoring.Editor;
using Ember.LevelAuthoring;
using Game.Entity;
using Game.Player;
using Game.SceneFlow;
using Game.WindwardPlayer;
using Game.WindwardStickers;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    public sealed class WindwardObjectAdapter : IEmberLevelObjectAdapter
    {
        public const string AdapterId = "windward.mechanism";
        public string Id => AdapterId;
        private static readonly string[] IdentityFields = { "_checkpointId", "_stableId", "_regionId", "_sourceId" };
        public void ValidatePlacement(EmberLevelMaterial material, Scene scene)
        {
            if (WindwardLevelAuthoringAdapter.Components<WindwardLife>(scene).Count() != 1) throw new InvalidOperationException("机关需要本关唯一WindwardLife。");
            if (material.Prefab != null && material.Prefab.GetComponentInChildren<WindwardStickerPickup>(true) != null)
                RequireCandidateCatalog(scene);
        }
        private static WindwardStickerCatalog RequireCandidateCatalog(Scene scene)
        {
            var path=System.IO.Path.ChangeExtension(scene.path,null)+"Pickups.asset";
            var catalog=AssetDatabase.LoadAssetAtPath<WindwardStickerCatalog>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
            if(catalog==null||catalog.RequiresFixedPlacement)throw new InvalidOperationException("新增/复制拾取需要本候选关独立投放目录；正式11点目录保持原身份。");
            return catalog;
        }
        private static void AddPickup(WindwardStickerPickup pickup)
        {
            var catalog=RequireCandidateCatalog(pickup.gameObject.scene);
            using var so=new SerializedObject(pickup);
            var source=(WindwardStickerCatalog)so.FindProperty("_catalog").objectReferenceValue;
            if(source==null||!source.TryResolve(pickup.PickupId,out _,out int type,out _))throw new InvalidOperationException("拾取来源类型未登记。");
            var level=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.ScenePath==pickup.gameObject.scene.path);
            string id=level.id+".pickup."+Guid.NewGuid().ToString("N");
            Undo.RecordObject(catalog,"新增候选拾取登记"); using var cs=new SerializedObject(catalog);
            var array=cs.FindProperty("_pickups"); int n=array.arraySize; array.arraySize=n+1; var p=array.GetArrayElementAtIndex(n);
            p.FindPropertyRelative("pickupId").stringValue=id;p.FindPropertyRelative("levelId").stringValue=level.id;
            p.FindPropertyRelative("typeId").intValue=type;p.FindPropertyRelative("position").vector3Value=pickup.transform.position;
            p.FindPropertyRelative("sourceScene").stringValue=pickup.gameObject.scene.path;p.FindPropertyRelative("sourcePrefabInstance").stringValue=pickup.PickupId;
            cs.ApplyModifiedProperties();Undo.RecordObject(pickup,"候选拾取身份");
            so.FindProperty("_pickupId").stringValue=id;so.FindProperty("_catalog").objectReferenceValue=catalog;so.ApplyModifiedProperties();
            PrefabUtility.RecordPrefabInstancePropertyModifications(pickup);
        }
        private static void Identity(Component component)
        {
            Undo.RecordObject(component, "分配机关实例身份");
            using var so = new SerializedObject(component);
            foreach (var name in IdentityFields)
            {
                var p = so.FindProperty(name);
                if (p != null && p.propertyType == SerializedPropertyType.String) p.stringValue = "wa-" + Guid.NewGuid().ToString("N");
            }
            so.ApplyModifiedProperties(); PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
        private static void ChangeReferences(Component owner, string field, IEnumerable<Component> add, HashSet<Component> remove)
        {
            using var so = new SerializedObject(owner); var array = so.FindProperty(field);
            if (array == null || !array.isArray) throw new InvalidOperationException("缺少关联字段：" + owner.GetType().Name + "." + field);
            var refs = Enumerable.Range(0, array.arraySize).Select(i => array.GetArrayElementAtIndex(i).objectReferenceValue as Component)
                .Where(v => v != null && !remove.Contains(v)).Concat(add).Distinct().ToArray();
            Undo.RecordObject(owner, "维护机关关联"); array.arraySize = refs.Length;
            for (int i = 0; i < refs.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = refs[i];
            so.ApplyModifiedProperties(); PrefabUtility.RecordPrefabInstancePropertyModifications(owner);
        }
        private static void Associate(GameObject instance, bool deleting)
        {
            var components = instance.GetComponentsInChildren<Component>(true);
            var remove = deleting ? new HashSet<Component>(components) : new HashSet<Component>();
            var carriers = components.OfType<WindwardCarrierPresentation>().Cast<Component>();
            var regions = components.OfType<EntityRegion2D>().Cast<Component>();
            var world = components.OfType<WorldResetParticipant2D>().Cast<Component>();
            foreach (var life in WindwardLevelAuthoringAdapter.Components<WindwardLife>(instance.scene)) ChangeReferences(life, "_carriers", deleting ? Array.Empty<Component>() : carriers, remove);
            foreach (var tracker in WindwardLevelAuthoringAdapter.Components<PlayerRegionTracker2D>(instance.scene)) ChangeReferences(tracker, "_regions", deleting ? Array.Empty<Component>() : regions, remove);
            foreach (var scope in WindwardLevelAuthoringAdapter.Components<WorldResetScope2D>(instance.scene)) ChangeReferences(scope, "_participants", deleting ? Array.Empty<Component>() : world, remove);
            foreach(var owner in WindwardLevelAuthoringAdapter.Components<WindwardRoomPresentation>(instance.scene))
                ChangeReferences(owner,"_rooms",deleting?Array.Empty<Component>():components.OfType<WindwardRoomCameraTrigger>().Cast<Component>(),remove);
            var layers = components.OfType<EmberParallaxLayer>().Cast<Component>().ToArray();
            var presentation = WindwardLevelAuthoringAdapter.Components<WindwardAuthoringPresentation>(instance.scene).SingleOrDefault();
            if (!deleting && layers.Length > 0 && presentation == null)
            {
                var scopes = WindwardLevelAuthoringAdapter.Components<GameSceneScope>(instance.scene).ToArray();
                if (scopes.Length != 1) throw new InvalidOperationException("背景需唯一正式SceneScope。");
                var host = new GameObject("Windward Authoring Presentation"); SceneManager.MoveGameObjectToScene(host, instance.scene);
                Undo.RegisterCreatedObjectUndo(host, "登记背景参与者"); presentation = Undo.AddComponent<WindwardAuthoringPresentation>(host);
                ChangeReferences(scopes[0], "_participants", new Component[]{presentation}, new HashSet<Component>());
            }
            if (presentation != null) ChangeReferences(presentation, "_layers", deleting ? Array.Empty<Component>() : layers, remove);
        }
        [MenuItem("Windward/Level Authoring/Register Selected Parallax")]
        public static void RegisterSelectedParallax()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("请停止试玩后登记背景。");
            var selected = Selection.activeGameObject;
            if (selected == null || !selected.scene.IsValid()) throw new InvalidOperationException("请选择新增背景对象。");
            foreach (var owner in WindwardLevelAuthoringAdapter.Components<WindwardRoomPresentation>(selected.scene))
                if (owner.Background != null && owner.Background.transform.IsChildOf(selected.transform)) throw new InvalidOperationException("既有背景由WindwardRoomPresentation拥有，禁止追加竞争视差。");
            Undo.IncrementCurrentGroup(); int group=Undo.GetCurrentGroup();
            try { Associate(selected, false); Undo.CollapseUndoOperations(group); }
            catch { Undo.RevertAllDownToGroup(group); throw; }
        }
        public void OnCreated(GameObject instance, bool duplicate)
        {
            foreach(var room in instance.GetComponentsInChildren<WindwardRoomCameraTrigger>(true))
            {
                if(room.Registration==null||!room.Registration.transform.IsChildOf(instance.transform))throw new InvalidOperationException("镜头素材必须包含自己的相机注册器，禁止复用旧房间相机。");
                var owner=WindwardLevelAuthoringAdapter.Components<WindwardRoomPresentation>(instance.scene).Single();
                Undo.RecordObject(room,"绑定既有房间表现所有者");using var rs=new SerializedObject(room);rs.FindProperty("_owner").objectReferenceValue=owner;rs.ApplyModifiedProperties();
                Undo.RecordObject(room.Registration,"新相机身份");using var cs=new SerializedObject(room.Registration);cs.FindProperty("_cameraKey").stringValue="windward-room-"+Guid.NewGuid().ToString("N");cs.ApplyModifiedProperties();
                PrefabUtility.RecordPrefabInstancePropertyModifications(room);PrefabUtility.RecordPrefabInstancePropertyModifications(room.Registration);
            }
            foreach(var pickup in instance.GetComponentsInChildren<WindwardStickerPickup>(true))AddPickup(pickup);
            foreach (var c in instance.GetComponentsInChildren<MonoBehaviour>(true)) Identity(c);
            foreach(var exit in instance.GetComponentsInChildren<WindwardExit>(true))
            {
                var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.ScenePath==instance.scene.path);
                var level=(WindwardLevel)descriptor.configuration;
                using var so=new SerializedObject(exit);so.FindProperty("_sourceLevelId").stringValue=level.LevelId;
                so.FindProperty("_destinationId").stringValue=level.Next!=null?level.Next.LevelId:level.LevelId=="summit"?"ending":"";
                so.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(exit);
            }
            foreach (var checkpoint in instance.GetComponentsInChildren<WindwardCheckpoint>(true))
            {
                using var so = new SerializedObject(checkpoint);
                so.FindProperty("_recoveryPosition").vector2Value = checkpoint.transform.position;
                so.ApplyModifiedProperties(); PrefabUtility.RecordPrefabInstancePropertyModifications(checkpoint);
            }
            Associate(instance, false);
        }
        public void BeforeDelete(GameObject instance)
        {
            foreach(var pickup in instance.GetComponentsInChildren<WindwardStickerPickup>(true))
            {
                using var so=new SerializedObject(pickup);var catalog=(WindwardStickerCatalog)so.FindProperty("_catalog").objectReferenceValue;
                if(catalog==null||catalog.RequiresFixedPlacement)throw new InvalidOperationException("正式投放点需保持既有目录关系；先复制为候选关再编辑。");
                Undo.RecordObject(catalog,"删除候选拾取登记");using var cs=new SerializedObject(catalog);var array=cs.FindProperty("_pickups");
                for(int i=array.arraySize-1;i>=0;i--)if(array.GetArrayElementAtIndex(i).FindPropertyRelative("pickupId").stringValue==pickup.PickupId)array.DeleteArrayElementAtIndex(i);
                cs.ApplyModifiedProperties();
            }
            Associate(instance, true);
        }
        public IEnumerable<EmberLevelDiagnostic> Validate(GameObject instance)
        {
            foreach (var d in instance.GetComponentsInChildren<WindwardDandelion>(true))
            {
                using var so = new SerializedObject(d);
                if (so.FindProperty("_launchShape").objectReferenceValue == null || so.FindProperty("_windProbe").objectReferenceValue == null || so.FindProperty("_launchShape").objectReferenceValue == so.FindProperty("_windProbe").objectReferenceValue)
                    yield return new EmberLevelDiagnostic("windward.dandelion", "蒲公英需要独立弹射盒与风探头。", EmberLevelSeverity.Error, d);
            }
            foreach (var group in instance.GetComponentsInChildren<WorldResetParticipant2D>(true).GroupBy(c => c.StableId).Where(g => string.IsNullOrWhiteSpace(g.Key) || g.Count() > 1))
                yield return new EmberLevelDiagnostic("windward.world-id", "世界复位身份为空或重复：" + group.Key, EmberLevelSeverity.Error, group.First());
            foreach (var c in instance.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (c == null) continue;
                using var so = new SerializedObject(c); var p = so.GetIterator();
                while (p.NextVisible(true))
                    if (p.propertyType == SerializedPropertyType.ObjectReference && p.objectReferenceValue is Component reference && reference.gameObject.scene.IsValid() && reference.gameObject.scene != instance.scene)
                        yield return new EmberLevelDiagnostic("windward.cross-scene", "机关引用跨场景：" + p.propertyPath, EmberLevelSeverity.Error, c);
            }
        }
        public void DrawScene(GameObject instance)
        {
            foreach (var box in instance.GetComponentsInChildren<BoxCollider2D>(true))
            {
                using var scope = new Handles.DrawingScope(box.isTrigger ? Color.yellow : Color.green, box.transform.localToWorldMatrix);
                Handles.DrawWireCube(box.offset, box.size);
            }
            foreach (var composite in instance.GetComponentsInChildren<CompositeCollider2D>(true))
            {
                using var scope = new Handles.DrawingScope(composite.isTrigger ? Color.yellow : Color.green, composite.transform.localToWorldMatrix);
                for (int path = 0; path < composite.pathCount; path++)
                {
                    var points = new Vector2[composite.GetPathPointCount(path)]; composite.GetPath(path, points);
                    if (points.Length < 2) continue;
                    var outline = new Vector3[points.Length + 1];
                    // Composite.GetPath 已包含 offset；再次相加会使预览偏离真实轮廓。
                    for (int i = 0; i < points.Length; i++) outline[i] = points[i];
                    outline[points.Length] = outline[0]; Handles.DrawAAPolyLine(outline);
                }
            }
            foreach (var checkpoint in instance.GetComponentsInChildren<WindwardCheckpoint>(true))
                Handles.Label(checkpoint.RecoveryPosition, "恢复点 " + checkpoint.CheckpointId);
        }
    }
}
