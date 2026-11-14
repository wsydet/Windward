using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Game.WindwardFlow
{
    public enum WindwardRoomProtectionKind { Container, Wall, BottomLanding, SideLanding, RetainedOriginalTerrain }
    /// <summary>生成边归属与共享墙覆盖切换，不承载输入、能力或进度。</summary>
    public sealed class WindwardRoomProtectionPiece : MonoBehaviour
    {
        public string roomId, portKey, coveredByRoomId;
        public WindwardRoomProtectionKind kind;
        public UnityEngine.Tilemaps.Tilemap[] originalTerrain = Array.Empty<UnityEngine.Tilemaps.Tilemap>();
        [Tooltip("显式保留的原底口支撑占用。仅登记原固定/塌落平台，不登记移动载具；生成边不能在其下补永久落脚面。")]
        public Collider2D[] originalLandingSupports = Array.Empty<Collider2D>();
        public WindwardRoomGraph sharedGraph;
        public string[] nativeCoverRooms = Array.Empty<string>(), sharedWallRooms = Array.Empty<string>();
        [NonSerialized] private WindwardRoomGraph _runtimeGraph;
        [NonSerialized] private WindwardRoomPlacement _placement;
        internal void BindPlacement(WindwardRoomGraph graph, WindwardRoomPlacement placement)
        { _runtimeGraph = graph; _placement = placement; }
        private static bool _eventsRegistered, _refreshing;
        private void OnEnable()
        {
            if(kind!=WindwardRoomProtectionKind.Container)return;
            if(!_eventsRegistered){SceneManager.sceneLoaded+=Loaded;SceneManager.sceneUnloaded+=Unloaded;_eventsRegistered=true;}
            RefreshSharedCoverage();
        }
        private void OnDisable(){if(kind==WindwardRoomProtectionKind.Container)RefreshSharedCoverage();}
        private static void Loaded(Scene scene,LoadSceneMode mode)=>RefreshSharedCoverage();
        private static void Unloaded(Scene scene)=>RefreshSharedCoverage();
        public static void RefreshSharedCoverage()=>RefreshSharedCoverage(Enumerable.Range(0,SceneManager.sceneCount).Select(SceneManager.GetSceneAt));
        public static void RefreshSharedCoverage(IEnumerable<Scene> source)
        {
            if(_refreshing)return;_refreshing=true;
            try
            {
                var roots=source.Where(s=>s.IsValid()&&s.isLoaded).SelectMany(s=>s.GetRootGameObjects()).ToArray();
                var active=roots.SelectMany(g=>g.GetComponentsInChildren<WindwardRoomContent>(true)).Where(c=>c.gameObject.activeInHierarchy).Select(c=>c.roomId).ToHashSet();
                var pieces=roots.SelectMany(g=>g.GetComponentsInChildren<WindwardRoomProtectionPiece>(true)).ToArray();
                var placements=pieces.Where(p=>p.kind==WindwardRoomProtectionKind.Container).ToLookup(p=>p.roomId);
                foreach(var piece in pieces)
                {
                    if(piece.kind!=WindwardRoomProtectionKind.Wall)continue;
                    var native=piece.nativeCoverRooms??Array.Empty<string>();var shared=piece.sharedWallRooms??Array.Empty<string>();
                    if(native.Length==0&&shared.Length==0&&string.IsNullOrEmpty(piece.coveredByRoomId))continue;
                    // Shared source coverage is valid only when both source rooms retain their relative placement.
                    bool Covers(string id) => active.Contains(id) && (piece._runtimeGraph == null ||
                        placements[id].Any(p => p._runtimeGraph == piece._runtimeGraph &&
                            Vector2.Distance(p._placement.Delta, piece._placement.Delta) <= WindwardRoomPuzzleStandard.Tolerance));
                    bool visible;
                    if(native.Length==0&&shared.Length==0)visible=!Covers(piece.coveredByRoomId);
                    else
                    {
                        // 在当前实际活跃的房间中选唯一墙体；对角房未加载/已休眠时也不能同时留下多份回退墙。
                        string winner=shared.Append(piece.roomId).Where(Covers).OrderBy(id=>id,StringComparer.Ordinal).FirstOrDefault();
                        visible=!native.Any(Covers)&&(winner==null||winner==piece.roomId);
                    }
                    if(piece.GetComponent<BoxCollider2D>() is { } shape)shape.enabled=visible;
                    if(piece.GetComponent<SpriteRenderer>() is { } renderer)renderer.enabled=visible;
                }
            }
            finally{_refreshing=false;}
        }
    }
}
