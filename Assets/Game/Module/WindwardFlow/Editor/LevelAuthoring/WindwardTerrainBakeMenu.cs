using System;
using System.Collections.Generic;
using System.Linq;
using Ember.Basic;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    /// <summary>地形烘焙快照的维护入口。只重建 Generated/TerrainBake 下的快照与冻结 Tile，
    /// 不修改场景、规则地形、源美术或任何运行时设置。</summary>
    internal static class WindwardTerrainBakeMenu
    {
        #region 内部参数
        private const string SceneRoot = "Assets/Game/Levels/Windward";
        private const string Menu = "Windward/关卡/地形烘焙/";
        private const string Tag = nameof(WindwardTerrainBakeMenu);
        #endregion
        // --------------------------------------------------------
        #region 菜单入口
        [MenuItem(Menu + "重新烘焙全部快照", false, 10)]
        private static void BakeIncremental() => Bake(false);

        [MenuItem(Menu + "强制重新烘焙全部快照（忽略指纹）", false, 11)]
        private static void BakeForced() => Bake(true);

        [MenuItem(Menu + "检查快照新鲜度", false, 12)]
        private static void CheckFreshness()
        {
            var fresh = new List<string>();
            var stale = new List<string>();
            var missing = new List<string>();
            long cells = 0;
            foreach (var path in Scenes())
            {
                var snapshot = AssetDatabase.LoadAssetAtPath<WindwardTerrainBakeSnapshot>(WindwardTerrainBake.SnapshotPath(path));
                if (snapshot == null) { missing.Add(path); continue; }
                cells += snapshot.maps.Sum(map => map.positions.Length);
                if (snapshot.dependencyHash == AssetDatabase.GetAssetDependencyHash(path).ToString()) fresh.Add(path);
                else stale.Add(path);
            }
            EmberDebug.Log(Tag, $"[地形烘焙] 快照新鲜 {fresh.Count} 份、过期 {stale.Count} 份、缺失 {missing.Count} 份，冻结格合计 {cells}。");
            foreach (var path in stale) EmberDebug.LogWarning(Tag, "[地形烘焙] 过期快照：" + path);
            foreach (var path in missing) EmberDebug.LogWarning(Tag, "[地形烘焙] 缺少快照：" + path);
            if (stale.Count == 0 && missing.Count == 0)
            {
                EmberDebug.Log(Tag, "[地形烘焙] 全部快照与当前场景依赖一致；编辑器 Play 会套用冻结 Tile。");
                return;
            }
            EmberDebug.LogWarning(Tag, "[地形烘焙] 编辑器 Play 只在快照新鲜时套用冻结 Tile；过期或缺失会静默退回规则地形，" +
                             "运行时临时 Sprite 失效时整批格子会不显示。请执行「重新烘焙全部快照」（必要时用强制版本）。");
        }
        #endregion
        // --------------------------------------------------------
        #region 内部方法
        private static string[] Scenes() => AssetDatabase.FindAssets("t:Scene", new[] { SceneRoot })
            .Select(AssetDatabase.GUIDToAssetPath).OrderBy(path => path, StringComparer.Ordinal).ToArray();

        private static void Bake(bool force)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("地形烘焙", "请先退出 Play Mode 再烘焙。", "好");
                return;
            }
            var scenes = Scenes();
            if (force && !EditorUtility.DisplayDialog("地形烘焙",
                    "强制重烘焙会忽略依赖指纹，重新生成全部 " + scenes.Length + " 份快照与冻结 Tile：\n" +
                    WindwardTerrainBake.Root + "\n\n是否继续？", "继续", "取消"))
                return;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                AssetDatabase.SaveAssets();
                var cells = WindwardTerrainBake.BakeAll(force);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                watch.Stop();
                EmberDebug.Log(Tag, $"[地形烘焙] 完成：{scenes.Length} 份场景、{cells} 格，用时 {watch.Elapsed.TotalSeconds:F1} 秒。");
                EditorUtility.DisplayDialog("地形烘焙",
                    $"完成：{cells} 格\n用时 {watch.Elapsed.TotalSeconds:F1} 秒", "好");
            }
            catch (Exception exception)
            {
                watch.Stop();
                EmberDebug.LogError(Tag, "[地形烘焙] 失败：" + exception);
                EditorUtility.DisplayDialog("地形烘焙", "失败，详见 Console：\n" + exception.Message, "好");
            }
        }
        #endregion
    }
}
