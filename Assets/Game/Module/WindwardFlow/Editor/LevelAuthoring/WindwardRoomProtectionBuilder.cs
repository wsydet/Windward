using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Game.WindwardFlow.Editor
{
    /// <summary>Project whitebox border builder, shared by new content and explicit legacy migration.</summary>
    public static class WindwardRoomProtectionBuilder
    {
        public readonly struct Region
        {
            public readonly string Name, Port, CoveredBy;
            public readonly Rect Rect;
            public readonly string[] NativeOwners, SharedOwners;
            public readonly bool OneWay;
            public Region(string name, Rect rect, string port = null, bool oneWay = false, string coveredBy = null, string[] nativeOwners = null, string[] sharedOwners = null)
            { Name = name; Rect = rect; Port = port; OneWay = oneWay; CoveredBy = coveredBy; NativeOwners=nativeOwners??Array.Empty<string>(); SharedOwners=sharedOwners??Array.Empty<string>(); }
        }
        public static IEnumerable<Region> Regions(WindwardRoomDefinition room)
        {
            if (room.PuzzleGeometryVersion < 3) yield break;
            var b = room.ConnectionBoundary; var inner = WindwardRoomPuzzleStandard.InnerBoundary(b);
            foreach (WindwardRoomSide side in Enum.GetValues(typeof(WindwardRoomSide)))
            {
                bool horizontal = side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
                float start = horizontal ? inner.xMin : b.yMin, finish = horizontal ? inner.xMax : b.yMax;
                var cuts = room.ActiveEndpoints.Where(p => p.side == side).Select(p => WindwardRoomPuzzleStandard.Aperture(room,p))
                    .Select(a => (min:horizontal?a.xMin:a.yMin,max:horizontal?a.xMax:a.yMax)).OrderBy(a=>a.min).ToArray();
                int index = 0; float cursor = start;
                foreach (var gap in cuts.Append((finish,finish)))
                {
                    float end = Mathf.Clamp(gap.Item1,start,finish);
                    if (end-cursor>.001f)
                    {
                        var rect = side switch {
                            WindwardRoomSide.Left => new Rect(b.xMin,cursor,1,end-cursor),
                            WindwardRoomSide.Right => new Rect(b.xMax-1,cursor,1,end-cursor),
                            WindwardRoomSide.Top => new Rect(cursor,b.yMax-1,end-cursor,1),
                            _ => new Rect(cursor,b.yMin,end-cursor,2) };
                        yield return new Region(side+"_"+index++,rect);
                    }
                    cursor = Mathf.Max(cursor,Mathf.Clamp(gap.Item2,start,finish));
                }
            }
            foreach(var p in room.ActiveEndpoints.Where(p=>p.side==WindwardRoomSide.Bottom&&p.entrance))
            {
                var a=WindwardRoomPuzzleStandard.Aperture(room,p);
                // Keep the same profile: a bidirectional portal can be left via this side gap without granting drop-through.
                float gap=p.exit?room.AuthoringFootprint.x+.25f:0;
                if(a.width-gap<.5f)throw new InvalidOperationException(p.Key+"：底部入口没有足够的平台与下行缝空间。");
                float offset=room.PuzzleGeometryVersion>=5&&p.exit?p.bottomExitGapOffset:0;
                if(!float.IsFinite(offset)||offset<0||offset+gap>a.width-.5f)throw new InvalidOperationException(p.Key+"：底口下行缝越界。");
                string name="Landing_"+p.Key.Replace('/','_');
                if(offset>.001f)yield return new Region(name+"_BeforeGap",new Rect(a.xMin,b.yMin+2-.18f,offset,.18f),p.Key,true);
                yield return new Region(name,new Rect(a.xMin+offset+gap,b.yMin+2-.18f,a.width-offset-gap,.18f),p.Key,true);
            }
        }
        private static Sprite Whitebox()
        {
            string path=WindwardAuthoringAssets.ResolveResourcePath(WindwardAuthoringAssets.Root+"/ProtectionResources/Whitebox.png");
            if(!File.Exists(path))
            {
                WindwardAuthoringAssets.EnsureFolder(Path.GetDirectoryName(path).Replace('\\','/'));
                var t=new Texture2D(16,16,TextureFormat.RGBA32,false);
                try { for(int y=0;y<16;y++)for(int x=0;x<16;x++)t.SetPixel(x,y,x==0||y==0||x==15||y==15?new Color(.78f,.81f,.84f,1):Color.white);t.Apply();File.WriteAllBytes(path,t.EncodeToPNG()); }
                finally { UnityEngine.Object.DestroyImmediate(t); }
                AssetDatabase.ImportAsset(path);
                var importer=(TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.spritePixelsPerUnit=16;importer.mipmapEnabled=false;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;
                var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
        }
        public static bool HasGeneratedBorder(WindwardRoomDefinition room, Scene scene) =>
            scene.IsValid() && scene.isLoaded && scene.GetRootGameObjects().Any(g =>
                g.GetComponent<WindwardRoomProtectionPiece>() is { kind: WindwardRoomProtectionKind.Container } m && m.roomId == room.RoomId);
        public static IEnumerable<Rect> Remainders(Rect source, Rect cut)
        {
            float x0=Mathf.Max(source.xMin,cut.xMin),x1=Mathf.Min(source.xMax,cut.xMax),y0=Mathf.Max(source.yMin,cut.yMin),y1=Mathf.Min(source.yMax,cut.yMax);
            if(x1-x0<=.001f||y1-y0<=.001f){yield return source;yield break;}
            foreach(var r in new[]{new Rect(source.xMin,source.yMin,source.width,y0-source.yMin),new Rect(source.xMin,y1,source.width,source.yMax-y1),
                new Rect(source.xMin,y0,x0-source.xMin,y1-y0),new Rect(x1,y0,source.xMax-x1,y1-y0)})
                if(r.width>.001f&&r.height>.001f)yield return r;
        }
        private readonly struct Cover
        {
            public readonly Rect Rect; public readonly string Owner; public readonly bool Native;
            public Cover(Rect rect,string owner,bool native=true){Rect=rect;Owner=owner;Native=native;}
        }
        private static IEnumerable<Rect> SolidCells(UnityEngine.Tilemaps.Tilemap map)
        {
            foreach(var c in map.cellBounds.allPositionsWithin)
                if(map.HasTile(c)&&map.GetColliderType(c)!=UnityEngine.Tilemaps.Tile.ColliderType.None)
                {var a=map.CellToWorld(c);var b=map.CellToWorld(c+new Vector3Int(1,1,0));yield return new Rect(a,b-a);}
        }
        private static List<Cover> SharedCovers(WindwardRoomDefinition room,WindwardRoomProtectionPiece owner)
        {
            var result=new List<Cover>();var graph=owner.sharedGraph;
            if(room.PuzzleGeometryVersion<4||graph==null)return result;
            var layout = graph.layoutMode == WindwardRoomLayoutMode.Blueprint ? WindwardRoomLayout.Solve(graph) : null;
            Vector2 Offset(WindwardRoomDefinition peer) => layout == null ? Vector2.zero : layout[peer.RoomId].Delta - layout[room.RoomId].Delta;
            Rect InSource(Rect rect, WindwardRoomDefinition peer) { rect.position += Offset(peer); return rect; }
            foreach(var peer in graph.nodes.Select(n=>n.room).Where(r=>r!=room&&r!=null&&r.PuzzleGeometryVersion>=4&&r.HasContentScene&&InSource(r.ConnectionBoundary,r).Overlaps(room.ConnectionBoundary)))
            {
                var scene=SceneManager.GetSceneByPath(peer.ContentScenePath);bool preview=!scene.IsValid()||!scene.isLoaded;
                if(preview)scene=EditorSceneManager.OpenPreviewScene(peer.ContentScenePath);
                try
                {
                    var roots=scene.GetRootGameObjects();var peerOwner=roots.Select(g=>g.GetComponent<WindwardRoomProtectionPiece>()).FirstOrDefault(m=>m!=null&&m.kind==WindwardRoomProtectionKind.Container&&m.roomId==peer.RoomId);
                    var maps=(peerOwner?.originalTerrain??Array.Empty<UnityEngine.Tilemaps.Tilemap>()).Concat(
                        peerOwner==null||peerOwner.originalTerrain.Length==0?roots.SelectMany(g=>g.GetComponentsInChildren<UnityEngine.Tilemaps.Tilemap>(true)):
                        Enumerable.Empty<UnityEngine.Tilemaps.Tilemap>()).Distinct();
                    foreach(var map in maps.Where(m=>m!=null&&m.gameObject.activeInHierarchy&&m.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>() is {enabled:true,isTrigger:false,usedByEffector:false}&&!m.transform.root.name.Contains("secret-wall")))
                        result.AddRange(SolidCells(map).Select(r=>InSource(r,peer)).Where(r=>r.Overlaps(room.ConnectionBoundary)).Select(r=>new Cover(r,peer.RoomId)));
                    result.AddRange(roots.SelectMany(g=>g.GetComponentsInChildren<WindwardRoomProtectionPiece>(true)).Where(m=>m.kind==WindwardRoomProtectionKind.RetainedOriginalTerrain)
                        .Select(m=>m.GetComponent<BoxCollider2D>()).Where(c=>c!=null&&c.enabled&&!c.isTrigger).Select(c=>new Cover(InSource(new Rect(c.bounds.min,c.bounds.size),peer),peer.RoomId)));
                    // 新墙互相覆盖时按稳定roomId保留一方；原静态地形优先，避免两边互相停用留下空洞。
                    if(peerOwner!=null)
                        result.AddRange(Regions(peer).Where(r=>!r.OneWay).Select(r=>new Cover(InSource(r.Rect,peer),peer.RoomId,false)));
                }
                finally{if(preview)EditorSceneManager.ClosePreviewScene(scene);}
            }
            return result;
        }
        private static IEnumerable<Region> MissingRegions(WindwardRoomDefinition room, Scene scene, WindwardRoomProtectionPiece owner)
        {
            var masks=new List<Rect>();
            foreach(var map in owner.originalTerrain ?? Array.Empty<UnityEngine.Tilemaps.Tilemap>())
            {
                if(map==null||map.gameObject.scene!=scene||map.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>() is not {enabled:true})
                    throw new InvalidOperationException("原主碰撞层缺失或不属于当前内容，停止补边。");
                if(Vector2.Distance(Ember.LevelAuthoring.Editor.EmberTerrainEditing.GetWorldCellSize(map),Vector2.one)>.001f||Mathf.Abs(Mathf.DeltaAngle(map.transform.eulerAngles.z,0))>.001f)
                    throw new InvalidOperationException("原碰撞层需要单位正交网格，不缩放或猜测地形占用。");
                foreach(var cell in map.cellBounds.allPositionsWithin)
                    if(map.HasTile(cell)&&map.GetColliderType(cell)!=UnityEngine.Tilemaps.Tile.ColliderType.None)
                    {var min=map.CellToWorld(cell);var max=map.CellToWorld(cell+new Vector3Int(1,1,0));masks.Add(new Rect(min,max-min));}
            }
            Physics2D.SyncTransforms();
            masks.AddRange(scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardRoomProtectionPiece>(true))
                .Where(m=>m.roomId==room.RoomId&&m.kind==WindwardRoomProtectionKind.RetainedOriginalTerrain)
                .Select(m=>m.GetComponent<BoxCollider2D>()).Where(c=>c!=null&&c.enabled&&!c.isTrigger).Select(c=>new Rect(c.bounds.min,c.bounds.size)));
            // A native stair may straddle the inner edge of the protection band. Keep its exact shape;
            // the wall fills below it instead of embedding the original one-way support in a new solid cap.
            masks.AddRange((owner.originalLandingSupports??Array.Empty<Collider2D>())
                .Where(c=>c!=null&&c.enabled&&!c.isTrigger&&c.gameObject.scene==scene)
                .Select(c=>new Rect(c.bounds.min,c.bounds.size)));
            var covers=SharedCovers(room,owner);
            // Explicit adopted safety terrain owns its collision independently of the legacy whitebox root.
            masks.AddRange(scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardTransparentSafetyWall>(true))
                .Where(w=>w.RoomId==room.RoomId&&w.gameObject.activeInHierarchy)
                .SelectMany(w=>w.Cells.Select(w.CellRect)));
            foreach(var region in Regions(room))
            {
                if(region.OneWay)
                {
                    var landings=new List<Rect>{region.Rect};
                    foreach(var support in owner.originalLandingSupports??Array.Empty<Collider2D>())
                    {
                        if(support==null||support.gameObject.scene!=scene||!support.enabled||support.isTrigger||
                            support.GetComponentInParent<WindwardRoomProtectionPiece>() is {} marked&&
                            (marked.roomId!=room.RoomId||marked.kind!=WindwardRoomProtectionKind.RetainedOriginalTerrain))
                            throw new InvalidOperationException("原底口支撑登记无效；不会以新平台覆盖原机关。");
                        var b=support.bounds;
                        // Preserve the original support's horizontal footprint even when its top is slightly offset.
                        if(b.max.y<region.Rect.yMin-.5f||b.min.y>region.Rect.yMax+room.AuthoringFootprint.y)continue;
                        var mask=new Rect(b.min.x,region.Rect.yMin,b.size.x,region.Rect.height);
                        landings=landings.SelectMany(r=>Remainders(r,mask)).ToList();
                    }
                    for(int i=0;i<landings.Count;i++)yield return new Region(landings.Count==1&&landings[0]==region.Rect?region.Name:region.Name+"_Gap"+i,landings[i],region.Port,true);
                    continue;
                }
                var parts=new List<Rect>{region.Rect};
                foreach(var mask in masks.Where(m=>m.Overlaps(region.Rect)))parts=parts.SelectMany(r=>Remainders(r,mask)).ToList();
                var partition=parts;
                foreach(var cover in covers.Where(c=>c.Rect.Overlaps(region.Rect)))
                {
                    var next=new List<Rect>();
                    foreach(var part in partition)
                    {
                        float x0=Mathf.Max(part.xMin,cover.Rect.xMin),x1=Mathf.Min(part.xMax,cover.Rect.xMax),y0=Mathf.Max(part.yMin,cover.Rect.yMin),y1=Mathf.Min(part.yMax,cover.Rect.yMax);
                        if(x1-x0<=.001f||y1-y0<=.001f){next.Add(part);continue;}
                        next.Add(Rect.MinMaxRect(x0,y0,x1,y1));next.AddRange(Remainders(part,cover.Rect));
                    }
                    partition=next;
                }
                for(int i=0;i<partition.Count;i++)
                {
                    var part=partition[i];var covering=covers.Where(c=>c.Rect.Contains(part.center)).ToArray();
                    var native=covering.Where(c=>c.Native).Select(c=>c.Owner).Distinct().OrderBy(id=>id,StringComparer.Ordinal).ToArray();
                    var peers=covering.Where(c=>!c.Native).Select(c=>c.Owner).Distinct().OrderBy(id=>id,StringComparer.Ordinal).ToArray();
                    yield return new Region(region.Name+"_Gap"+i,part,region.Port,false,native.FirstOrDefault()??peers.FirstOrDefault(),native,peers);
                }
            }
        }
        public static void Build(WindwardRoomDefinition room,Scene scene) => Build(room,scene,null);
        public static void Build(WindwardRoomDefinition room,Scene scene,UnityEngine.Tilemaps.Tilemap[] originalTerrain,Collider2D[] originalLandingSupports=null)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("先停止试玩再生成白盒保护边。");
            if(room.PuzzleGeometryVersion<3)return;
            if(!scene.IsValid()||!scene.isLoaded||scene.path!=room.ContentScenePath)throw new ArgumentException("需要本房间已保存并加载的内容场景。");
            if(WindwardSafetyWallAuthoring.Synchronize(room,scene)) return;
            var existing=scene.GetRootGameObjects().Where(g=>g.GetComponent<WindwardRoomProtectionPiece>() is {kind:WindwardRoomProtectionKind.Container} m&&m.roomId==room.RoomId).ToArray();
            if(existing.Length>1)throw new InvalidOperationException("保护边生成根重复。");
            var root=existing.SingleOrDefault();
            if(root==null){root=new GameObject("__RoomProtection");SceneManager.MoveGameObjectToScene(root,scene);Undo.RegisterCreatedObjectUndo(root,"生成白盒保护边");var m=root.AddComponent<WindwardRoomProtectionPiece>();m.roomId=room.RoomId;m.kind=WindwardRoomProtectionKind.Container;}
            var rootOwner=root.GetComponent<WindwardRoomProtectionPiece>();
            if(room.PuzzleGeometryVersion>=4&&rootOwner.sharedGraph==null)
            {
                var graphs=AssetDatabase.FindAssets("t:WindwardRoomGraph").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>)
                    .Where(g=>g.nodes.Any(n=>n.room==room)).ToArray();
                if(graphs.Length==1){Undo.RecordObject(rootOwner,"绑定共享墙图");rootOwner.sharedGraph=graphs[0];}
            }
            if(originalTerrain!=null){Undo.RecordObject(rootOwner,"登记原主碰撞层");rootOwner.originalTerrain=originalTerrain;}
            if(originalLandingSupports!=null){Undo.RecordObject(rootOwner,"登记原底口支撑");rootOwner.originalLandingSupports=originalLandingSupports;}
            var white=Whitebox();var retained=new HashSet<GameObject>();
            var terrainLayer=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<UnityEngine.Tilemaps.TilemapCollider2D>(true)).FirstOrDefault(c=>c.enabled&&!c.isTrigger&&!c.usedByEffector);
            foreach(var region in MissingRegions(room,scene,rootOwner))
            {
                var children=root.transform.Cast<Transform>().Where(t=>t.name==region.Name).ToArray();
                if(children.Length>1)throw new InvalidOperationException("保护边子段身份重复。");
                var go=children.SingleOrDefault()?.gameObject;
                if(go==null){go=new GameObject(region.Name);go.transform.SetParent(root.transform,false);Undo.RegisterCreatedObjectUndo(go,"白盒边段");var owner=go.AddComponent<WindwardRoomProtectionPiece>();owner.roomId=room.RoomId;go.AddComponent<SpriteRenderer>();go.AddComponent<BoxCollider2D>();}
                var marker=go.GetComponent<WindwardRoomProtectionPiece>();
                if(marker==null||marker.roomId!=room.RoomId||go.transform.childCount!=0)throw new InvalidOperationException("生成区域存在未声明内容，保留现场。");
                Undo.RecordObjects(new UnityEngine.Object[]{go.transform,marker,go.GetComponent<SpriteRenderer>(),go.GetComponent<BoxCollider2D>()},"更新白盒边段");
                retained.Add(go);marker.coveredByRoomId=region.CoveredBy;marker.nativeCoverRooms=region.NativeOwners;marker.sharedWallRooms=region.SharedOwners;marker.kind=region.OneWay?WindwardRoomProtectionKind.BottomLanding:WindwardRoomProtectionKind.Wall;marker.portKey=region.Port;
                go.transform.position=region.Rect.center;go.transform.localScale=Vector3.one;go.transform.rotation=Quaternion.identity;
                var renderer=go.GetComponent<SpriteRenderer>();if(renderer.sprite==null){renderer.sprite=white;renderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat"));renderer.sortingOrder=10;}renderer.enabled=true;renderer.drawMode=SpriteDrawMode.Tiled;renderer.size=region.Rect.size;
                var shape=go.GetComponent<BoxCollider2D>();if(terrainLayer!=null){go.layer=terrainLayer.gameObject.layer;shape.sharedMaterial=terrainLayer.sharedMaterial;}
                shape.enabled=true;shape.size=region.Rect.size;shape.offset=Vector2.zero;shape.isTrigger=false;shape.usedByEffector=region.OneWay;
                var effector=go.GetComponent<PlatformEffector2D>();
                if(region.OneWay){if(effector==null)effector=Undo.AddComponent<PlatformEffector2D>(go);effector.enabled=true;effector.useOneWay=true;effector.useOneWayGrouping=true;effector.surfaceArc=180;}
                else if(effector!=null)effector.enabled=false;
            }
            foreach(var child in root.transform.Cast<Transform>().Select(t=>t.gameObject).Where(g=>!retained.Contains(g)).ToArray())
            {
                if(scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardTransparentSafetyWall>(true))
                    .Any(w=>w.RoomId==room.RoomId&&w.SupersededPieces.Contains(child))) continue;
                var marker=child.GetComponent<WindwardRoomProtectionPiece>();if(marker==null||marker.roomId!=room.RoomId||child.transform.childCount!=0)throw new InvalidOperationException("保护边包含人工内容，停止自动删除。");Undo.DestroyObjectImmediate(child);
            }
            WindwardRoomProtectionPiece.RefreshSharedCoverage();
            EditorSceneManager.MarkSceneDirty(scene);WindwardRoomSceneGuides.Invalidate();
        }
        public static void BindGraph(WindwardRoomDefinition room,WindwardRoomGraph graph)
        {
            if(room.PuzzleGeometryVersion<4||!room.HasContentScene)return;
            var active=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(room.ContentScenePath);bool opened=!scene.IsValid()||!scene.isLoaded;
            if(opened)scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
            try
            {
                var owner=scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardRoomProtectionPiece>()).FirstOrDefault(m=>m!=null&&m.kind==WindwardRoomProtectionKind.Container&&m.roomId==room.RoomId);
                if(owner==null)return;
                Undo.RecordObject(owner,"绑定共享墙图");owner.sharedGraph=graph;Build(room,scene);
                if(opened)EditorSceneManager.SaveScene(scene);
            }
            finally{if(opened)EditorSceneManager.CloseScene(scene,true);if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);}
        }
        public static bool IsPermittedLanding(Collider2D shape,WindwardRoomDefinition room,WindwardRoomPort port)
        {
            if(room.PuzzleGeometryVersion<3||!port.entrance||shape.isTrigger||!shape.usedByEffector)return false;
            var marker=shape.GetComponent<WindwardRoomProtectionPiece>();var effector=shape.GetComponent<PlatformEffector2D>();
            if(room.PuzzleGeometryVersion>=5&&port.side is (WindwardRoomSide.Bottom or WindwardRoomSide.Top)&&marker==null&&effector is {enabled:true,useOneWay:true})
            {
                var owner=shape.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardRoomProtectionPiece>()).SingleOrDefault(m=>m!=null&&m.kind==WindwardRoomProtectionKind.Container&&m.roomId==room.RoomId);
                var aperture=WindwardRoomPuzzleStandard.Aperture(room,port);var bounds=shape.bounds;
                bool edgeBand=port.side==WindwardRoomSide.Bottom?bounds.min.y>=room.ConnectionBoundary.yMin+1-.01f:
                    bounds.min.y>=room.ConnectionBoundary.yMax-room.AuthoringFootprint.y-.75f;
                // VeryClose 的四格木台共用一个下穿碰撞体，台面在边界上方 0.25 格。
                // 仍需通过下面的登记、单向、宽度、厚度和出生净空检查。
                if (room.RoomId == "wwr-summit-acaa5d947858add3" && port.Key == "Bottom/0" &&
                    Mathf.Abs(bounds.max.y - room.ConnectionBoundary.yMin - .25f) < .01f &&
                    Mathf.Abs(bounds.size.x - aperture.width) < .01f && Mathf.Abs(bounds.size.y - .30f) < .01f)
                    edgeBand = true;
                // 顶口也可显式保留原薄单向平台；登记、边内范围、到达脚底及Effector条件缺一不可。
                if(owner!=null&&(owner.originalLandingSupports??Array.Empty<Collider2D>()).Contains(shape)&&shape is BoxCollider2D&&bounds.size.y<=.35f&&
                    bounds.min.x>=aperture.xMin-.01f&&bounds.max.x<=aperture.xMax+.01f&&edgeBand&&
                    bounds.max.y<=port.spawn.y-room.AuthoringFootprint.y*.5f+.01f)return true;
            }
            if(marker==null||marker.roomId!=room.RoomId||marker.portKey!=port.Key||effector==null||!effector.enabled||!effector.useOneWay||shape.gameObject.scene.path!=room.ContentScenePath)return false;
            var a=WindwardRoomPuzzleStandard.Aperture(room,port);var b=shape.bounds;
            if(port.side==WindwardRoomSide.Bottom&&marker.kind==WindwardRoomProtectionKind.BottomLanding)
                return b.min.x>=a.xMin-.01f&&b.max.x<=a.xMax+.01f&&b.min.y>=room.ConnectionBoundary.yMin+1-.01f&&b.max.y<=room.ConnectionBoundary.yMin+2+.01f;
            if(room.PuzzleGeometryVersion>=4&&port.side is (WindwardRoomSide.Left or WindwardRoomSide.Right)&&marker.kind==WindwardRoomProtectionKind.SideLanding)
            {
                float x=room.Anchor(port).x;
                float approach=room.PuzzleGeometryVersion>=5?6:2;
                bool inside=port.side==WindwardRoomSide.Left?b.min.x>=x-.01f&&b.max.x<=x+approach+.01f:b.min.x>=x-approach-.01f&&b.max.x<=x+.01f;
                // 仅真实单向薄踏板可保留原步行高度；不能用标记豁免墙、危险或不足身体净高的口。
                return inside&&b.size.y<=.25f&&b.min.y>=a.yMin-.01f&&b.max.y<=port.spawn.y-room.AuthoringFootprint.y*.5f+.01f&&
                    a.yMax-b.max.y>=room.AuthoringFootprint.y+.02f;
            }
            return false;
        }
    }
}
