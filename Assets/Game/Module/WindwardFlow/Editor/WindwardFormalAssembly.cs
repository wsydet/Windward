using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.Camera;
using Game.Entity;
using Game.Player;
using Game.Player.Editor;
using Game.SceneFlow;
using Game.WindwardPlayer;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow.Editor
{
    /// <summary>One source identity per formal level; existing candidates are read-only inputs.</summary>
    public static class WindwardFormalAssembly
    {
        public const string ROOT="Assets/Game/Levels/Windward";
        private static readonly Dictionary<string,Sprite> Sprites=new();
        private static readonly Dictionary<string,Tile> Tiles=new();
        private static void Set(UnityEngine.Object o,string field,object value)=>WindwardS4Setup.Set(o,field,value);
        private static Vector2 V(JToken j)=>new((float)j["x"],(float)j["y"]);
        private static Vector3 V3(JToken j)=>new((float)j["x"],(float)j["y"],(float?)j["z"]??0);
        private static Color ColorOf(JToken j)=>new((float)j["r"],(float)j["g"],(float)j["b"],(float)j["a"]);
        private static Matrix4x4 Matrix(JToken j)
        { var m=Matrix4x4.identity; for(int r=0;r<4;r++)for(int c=0;c<4;c++)m[r,c]=(float)j["e"+r+c]; return m; }
        private static void Folder(string path)
        { if(AssetDatabase.IsValidFolder(path))return; Folder(Path.GetDirectoryName(path).Replace('\\','/')); AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\','/'),Path.GetFileName(path)); }
        private static Sprite SpriteOf(string guid,string fileId)
        {
            if(string.IsNullOrEmpty(guid))return null; string key=guid+":"+fileId;
            if(Sprites.TryGetValue(key,out var found))return found;
            string path=AssetDatabase.GUIDToAssetPath(guid);
            foreach(var sprite in AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)).OfType<Sprite>())
            { AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite,out string g,out long id); if(id.ToString()==fileId)return Sprites[key]=sprite; }
            throw new InvalidOperationException("Unresolved imported sprite "+key+" at "+path);
        }
        private static Tile TileOf(JToken cell)
        {
            string key=(string)cell["spriteGuid"]+":"+(string)cell["spriteFileId"]+":"+(int)cell["colliderType"];
            if(Tiles.TryGetValue(key,out var tile))return tile;
            tile=ScriptableObject.CreateInstance<Tile>(); tile.name="SourceTile-"+Tiles.Count;
            tile.sprite=SpriteOf((string)cell["spriteGuid"],(string)cell["spriteFileId"]);
            tile.colliderType=(Tile.ColliderType)(int)cell["colliderType"]; tile.flags=TileFlags.None;
            AssetDatabase.CreateAsset(tile,ROOT+"/Tiles/"+tile.name+".asset"); Tiles.Add(key,tile); return tile;
        }
        public static string Assemble()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardFormalAssembly.Assemble");

            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit scene required.");
            if(Directory.Exists(ROOT))throw new InvalidOperationException("Formal output already exists; inspect and repair specific assets, never replay assembly.");
            var plan=JObject.Parse(File.ReadAllText("Migration/Mountain/s4-formal-assembly-plan.json"));
            string previous=EditorSceneManager.GetActiveScene().path; Folder(ROOT); Folder(ROOT+"/Tiles"); Sprites.Clear(); Tiles.Clear();
            var report=new JObject();
            try
            {
                foreach(string id in new[]{"prologue","forest","summit"})report[id]=Build(plan,id);
                foreach(var pair in new[]{new[]{"prologue","forest"},new[]{"forest","summit"}})
                { var a=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT+"/"+pair[0]+"Level.asset")); Set(a,"_next",AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT+"/"+pair[1]+"Level.asset"))); AssetDatabase.SaveAssetIfDirty(a); }
                report["unresolvedVisualCells"]=plan["unresolvedVisualCells"].DeepClone();
                File.WriteAllText("docs/implementation/evidence/s4-formal-assembly-20261023.json",report.ToString());
            }
            finally { EditorSceneManager.OpenScene(previous); }
            return report.ToString();
        }
        private static JObject Build(JObject plan,string id)
        {
            string scenePath=ROOT+"/"+id+".unity";
            if(!AssetDatabase.CopyAsset(WindwardS4Setup.ROOT+"/WindwardS4A.unity",scenePath))throw new IOException("Scene copy failed.");
            var scene=EditorSceneManager.OpenScene(scenePath);
            foreach(var root in scene.GetRootGameObjects())
                if(root.GetComponent<PlayerController>()==null&&root.GetComponent<GameSceneScope>()==null&&root.GetComponent<EmberCameraRegistration>()==null&&root.GetComponent<Light>()==null&&root.name!="WindwardPlayerOccupancyPolicy")UnityEngine.Object.DestroyImmediate(root);
            var player=scene.GetRootGameObjects().Select(g=>g.GetComponent<PlayerController>()).Single(p=>p!=null);
            var entry=plan["levels"].Single(x=>(string)x["levelId"]==id);
            Vector2 spawn=V(entry["entryPosition"])+Vector2.up*.888868f;
            player.transform.position=spawn;
            Set(player.GetComponent<PlayerCheckpointRecovery>(),"_entryCheckpointId",id+"/entry");
            var registration=scene.GetRootGameObjects().Select(g=>g.GetComponent<EmberCameraRegistration>()).Single(c=>c!=null);
            Set(registration,"_cameraKey","windward-"+id);
            int maps=0,cells=0,supports=0,mechanisms=0,checkpoints=0,hazards=0;
            foreach(var map in plan["maps"].Where(x=>(string)x["levelId"]==id))
            {
                var grid=new GameObject((string)map["id"]).AddComponent<Grid>();
                var wm=map["matrix"]; var matrix=Matrix4x4.identity;
                for(int r=0;r<4;r++)for(int c=0;c<4;c++)matrix[r,c]=(float)wm[r][c];
                grid.transform.position=matrix.GetColumn(3);grid.transform.rotation=matrix.rotation;grid.transform.localScale=matrix.lossyScale;
                var tm=new GameObject("Tiles").AddComponent<Tilemap>();tm.transform.SetParent(grid.transform,false);
                tm.tileAnchor=V3(map["anchor"]);tm.color=ColorOf(map["color"]);
                var renderer=tm.gameObject.AddComponent<TilemapRenderer>();renderer.enabled=(bool)map["renderer"];renderer.sortingOrder=(int)map["sortingOrder"];
                foreach(var cell in map["cells"])
                {
                    var pos=cell["cell"];var xyz=new Vector3Int((int)pos[0],(int)pos[1],(int)pos[2]);
                    tm.SetTile(xyz,TileOf(cell));tm.SetColor(xyz,ColorOf(cell["color"]));tm.SetTransformMatrix(xyz,Matrix(cell["matrix"]));cells++;
                }
                if((bool)map["solid"])
                {
                    var body=tm.gameObject.AddComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Static;
                    var composite=tm.gameObject.AddComponent<CompositeCollider2D>();composite.geometryType=CompositeCollider2D.GeometryType.Polygons;
                    var col=tm.gameObject.AddComponent<TilemapCollider2D>();col.compositeOperation=Collider2D.CompositeOperation.Merge;
                    col.ProcessTilemapChanges();composite.GenerateGeometry();
                }
                grid.gameObject.SetActive((bool)map["active"]);maps++;
            }
            foreach(var support in plan["supports"].Where(x=>(string)x["levelId"]==id))
            {
                var box=new GameObject((string)support["id"]).AddComponent<BoxCollider2D>();box.transform.position=V3(support["position"]);
                box.size=new Vector2(1,.3f);box.offset=new Vector2(0,.35f);box.usedByEffector=true;
                var effector=box.gameObject.AddComponent<PlatformEffector2D>();effector.useOneWay=true;effector.useOneWayGrouping=false;effector.surfaceArc=179.5f;effector.useSideFriction=false;effector.useSideBounce=false;effector.sideArc=1;
                box.gameObject.SetActive((bool)support["active"]);supports++;
            }
            foreach(var source in plan["mechanisms"].Where(x=>(string)x["levelId"]==id))
            {
                var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)source["prefab"])),scene);go.name=(string)source["id"];
                string kind=(string)source["kind"];var cfg=source["configuration"];
                // Secret and collapse prefabs already own resolved world geometry and child curves.
                if(kind!="secret-wall"&&kind!="collapsing-platform")
                {
                    var matrix=Matrix4x4.identity;
                    foreach(var n in source["chain"]){var q=n["rotation"];matrix*=Matrix4x4.TRS(V3(n["position"]),new Quaternion((float)q["x"],(float)q["y"],(float)q["z"],(float)q["w"]),V3(n["scale"]));}
                    go.transform.position=matrix.GetColumn(3);go.transform.rotation=matrix.rotation;go.transform.localScale=matrix.lossyScale;
                }
                var flower=go.GetComponent<WindwardDandelion>();if(flower!=null){Set(flower,"_sourceId",(string)source["id"]);Set(flower,"_sideX",(float)cfg["speedX"]);Set(flower,"_sideY",(float)cfg["speedY"]);Set(flower,"_holdFrames",(int)cfg["mashJumpFrame"]);flower.enabled=(bool)source["enabled"];}
                var mushroom=go.GetComponent<WindwardMushroom>();if(mushroom!=null){mushroom.Configure((string)source["id"],(int)cfg["isUp"]!=0,(int)cfg["dirX"],(float)cfg["mashSpeedY"],(float)cfg["xMashSpeedX"],(float)cfg["xMashSpeedY"],(int)cfg["mashJumpFrame"]);EditorUtility.SetDirty(mushroom);}
                var carrier=go.GetComponent<WindwardCarrierMotion>();
                if(carrier!=null&&kind=="cloud") { Set(carrier,"_cloudSpeed",(float)cfg["speedX"]);Set(carrier,"_cloudAcc",(float)cfg["acc"]);Set(carrier,"_bobSpeed",(float)cfg["tempSpeedY"]);Set(carrier,"_cloudFrames",(int)cfg["maxFrame"]); }
                go.SetActive((bool)source["active"]);mechanisms++;
            }
            Set(player.GetComponent<WindwardLife>(),"_carriers",scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardCarrierPresentation>(true)).Cast<UnityEngine.Object>().ToArray());
            foreach(var cp in plan["checkpoints"].Where(x=>(string)x["levelId"]==id))
            {
                var go=new GameObject((string)cp["checkpointId"]);go.transform.position=V(cp["recoveryPosition"]);
                foreach(var b in cp["triggerBoxes"]){var col=go.AddComponent<BoxCollider2D>();col.isTrigger=true;col.offset=V(b["worldCenter"])-(Vector2)go.transform.position;col.size=V(b["worldAabb"]["max"])-V(b["worldAabb"]["min"]);col.enabled=(bool)b["enabled"]&&(bool)b["activeInHierarchy"];}
                var checkpoint=go.AddComponent<WindwardCheckpoint>();Set(checkpoint,"_checkpointId",(string)cp["checkpointId"]);Set(checkpoint,"_recoveryPosition",V(cp["recoveryPosition"]));checkpoint.enabled=(bool)cp["scriptEnabled"];go.SetActive((bool)cp["activeInHierarchy"]);checkpoints++;
            }
            foreach(var h in plan["hazards"].Where(x=>(string)x["levelId"]==id))
            {
                var box=new GameObject((string)h["id"]).AddComponent<BoxCollider2D>();box.transform.position=V(h["worldCenter"]);box.size=V(h["worldAabb"]["max"])-V(h["worldAabb"]["min"]);box.isTrigger=true;
                var trap=box.gameObject.AddComponent<EntityContactTrap>();Set(trap,"_shape",box);Set(trap,"_stableId",(string)h["id"]);Set(trap,"_payload._damage",10000f);Set(trap,"_payload._stunSeconds",0f);box.gameObject.SetActive((bool)h["enabled"]&&(bool)h["activeInHierarchy"]);hazards++;
            }
            var regions=new List<UnityEngine.Object>{Region(id+"-challenge",new Vector2(-1000,-1000),new Vector2(2000,2000),WindwardRegionKind.Challenge,0)};
            if(id=="prologue")regions.Add(Region("prologue-safe-entry",new Vector2(-19.5f,-7.30f),new Vector2(-17,-4.75f),WindwardRegionKind.Safe,10));
            if(id=="summit")regions.Add(Region("summit-safe-entry",new Vector2(-19.5f,-6.30f),new Vector2(-17.5f,-3.75f),WindwardRegionKind.Safe,10));
            if(id=="forest") { regions.Add(Region("forest-safe-rest",new Vector2(206,95.70f),new Vector2(208,98.25f),WindwardRegionKind.Safe,10));regions.Add(Region("forest-safe-crossroad",new Vector2(225,119.70f),new Vector2(227,122.25f),WindwardRegionKind.Safe,10)); }
            Set(player.GetComponent<PlayerRegionTracker2D>(),"_regions",regions.ToArray());
            foreach(var b in entry["exitTriggerBoxes"])
            {var box=new GameObject(id+"-exit").AddComponent<BoxCollider2D>();box.transform.position=V(b["worldCenter"]);box.size=V(b["worldAabb"]["max"])-V(b["worldAabb"]["min"]);box.isTrigger=true;var exit=box.gameObject.AddComponent<WindwardExit>();Set(exit,"_sourceLevelId",id);Set(exit,"_destinationId",(string)entry["sourceRoute"]["nextLevelId"]);}
            var config=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardS4Setup.ROOT+"/ConfigA.asset")));
            PlayerSchemeConversion.SelectScheme(config,AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardS4LifeSetup.ROOT+"/Scheme.asset")),false);config.Configure(config.Scheme.Graph,spawn);Set(config,"_scene",id);AssetDatabase.CreateAsset(config,ROOT+"/"+id+"Config.asset");
            var level=ScriptableObject.CreateInstance<WindwardLevel>();Set(level,"_levelId",id);Set(level,"_scenePath",scenePath);Set(level,"_entrySpawnId",id+"/entry");Set(level,"_playerConfig",config);AssetDatabase.CreateAsset(level,ROOT+"/"+id+"Level.asset");
            EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssetIfDirty(config);AssetDatabase.SaveAssetIfDirty(level);
            return JObject.FromObject(new{scenePath,maps,cells,supports,mechanisms,checkpoints,hazards,regions=regions.Count,spawn=new{x=spawn.x,y=spawn.y}});
        }
        private static EntityRegion2D Region(string id,Vector2 min,Vector2 max,WindwardRegionKind kind,int priority)
        {var box=new GameObject(id).AddComponent<BoxCollider2D>();box.transform.position=(min+max)*.5f;box.size=max-min;box.isTrigger=true;var region=box.gameObject.AddComponent<EntityRegion2D>();Set(region,"_regionId",id);Set(region,"_area",box);Set(region,"_priority",priority);Set(box.gameObject.AddComponent<WindwardRegion>(),"_kind",(int)kind);return region;}
    }
}
