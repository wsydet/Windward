using System;
using System.Collections.Generic;
using System.Linq;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.WindwardPlayer;
using Game.WindwardStickers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    /// <summary>将已有场景组件接入框架对象事务；解析不修改对象或身份。</summary>
    [InitializeOnLoad]
    internal static class WindwardObjectResolution
    {
        private const string ResolverId = "windward.scene-objects";
        private static readonly WindwardObjectAdapter Adapter = new();
        private static HashSet<string> _scenePaths;
        private static HashSet<GameObject> _prefabs;

        static WindwardObjectResolution()
        {
            EmberLevelAdapters.Register(Adapter);
            EmberLevelAdapters.RegisterObjectResolver(ResolverId, Resolve);
            EditorApplication.projectChanged += Invalidate;
            AssemblyReloadEvents.beforeAssemblyReload += Unregister;
        }

        private static void Invalidate() { _scenePaths = null; _prefabs = null; }

        private static IEmberLevelObjectAdapter Resolve(GameObject instance)
        {
            if (instance == null || !instance.scene.IsValid() || !instance.scene.isLoaded ||
                EditorSceneManager.IsPreviewScene(instance.scene)) return null;

            // SceneGUI 会反复查询；只在资产目录变化后重新读取关卡目录。
            _scenePaths ??= new HashSet<string>(WindwardLevelAuthoringAdapter.Instance.Discover()
                .Select(level => level.ScenePath), StringComparer.Ordinal);
            if (!_scenePaths.Contains(instance.scene.path)) return null;

            // 项目登记的完整根也可拥有子节点机关；当前源保留项目 Prefab Variant 身份。
            _prefabs ??= new HashSet<GameObject>(EmberLevelAssetService.Find<EmberLevelMaterial>()
                .Where(material => material.AdapterId == WindwardObjectAdapter.AdapterId && material.Prefab != null)
                .Select(material => material.Prefab));
            var source = PrefabUtility.GetCorrespondingObjectFromSource(instance);
            if (source != null && _prefabs.Contains(source)) return Adapter;

            // 仅识别所选节点自己的业务组件，不把玩家、场景容器或任意子节点提升为机关根。
            bool supported = instance.GetComponent<WindwardCheckpoint>() != null ||
                instance.GetComponent<WindwardRegion>() != null ||
                instance.GetComponent<WindwardExit>() != null ||
                instance.GetComponent<WindwardRoomCameraTrigger>() != null ||
                instance.GetComponent<WindwardStickerPickup>() != null ||
                instance.GetComponent<WindwardDandelion>() != null ||
                instance.GetComponent<WindwardMushroom>() != null ||
                instance.GetComponent<WindwardCarrierMotion>() != null ||
                instance.GetComponent<WindwardSecretWall>() != null ||
                instance.GetComponent<EntityRegion2D>() != null ||
                instance.GetComponent<EntityContactTrap>() != null ||
                instance.GetComponent<WorldResetParticipant2D>() != null;
            return supported ? Adapter : null;
        }

        private static void Unregister()
        {
            EditorApplication.projectChanged -= Invalidate;
            EmberLevelAdapters.UnregisterObjectResolver(ResolverId);
            EmberLevelAdapters.Unregister(Adapter);
        }
    }
}
