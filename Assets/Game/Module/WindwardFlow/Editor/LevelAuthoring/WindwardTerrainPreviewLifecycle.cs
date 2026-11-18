using System;
using Ember.LevelAuthoring;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow.Editor
{
    /// <summary>预览关闭重建共享规则 Sprite 后，恢复仍加载的地形显示引用。</summary>
    [InitializeOnLoad]
    internal static class WindwardTerrainPreviewLifecycle
    {
        private static TileBase[] _tiles = Array.Empty<TileBase>();

        static WindwardTerrainPreviewLifecycle()
        {
            // ClosePreviewScene 不发 sceneClosed；层级通知会合并同一操作内的打开/关闭。
            EditorApplication.hierarchyChanged += QueueRestore;
            QueueRestore();
        }

        private static void QueueRestore()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            EditorApplication.update -= RestoreLoadedTerrain;
            EditorApplication.update += RestoreLoadedTerrain;
        }

        private static void RestoreLoadedTerrain()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            EditorApplication.update -= RestoreLoadedTerrain;
            // Preview repair belongs to the editing scene. Room streaming emits hierarchyChanged
            // too; refreshing every resident rule map here adds a second full terrain evaluation.
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            foreach (var map in Resources.FindObjectsOfTypeAll<Tilemap>())
            {
                var scene = map.gameObject.scene;
                if (EditorUtility.IsPersistent(map) || !scene.IsValid() || !scene.isLoaded ||
                    EditorSceneManager.IsPreviewScene(scene)) continue;
                int count = map.GetUsedTilesCount();
                if (_tiles.Length < count) _tiles = new TileBase[count];
                int used = map.GetUsedTilesNonAlloc(_tiles);
                bool terrain = false;
                for (int i = 0; i < used; i++)
                    if (_tiles[i] is EmberTerrainTile) { terrain = true; break; }
                Array.Clear(_tiles, 0, _tiles.Length);
                // 不能只检查当前 Sprite 是否空：Play 中旧 Sprite 可能正等待延迟销毁。
                if (terrain) map.RefreshAllTiles();
            }
        }
    }
}
