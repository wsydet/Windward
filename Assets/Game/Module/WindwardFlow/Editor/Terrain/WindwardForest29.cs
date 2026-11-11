using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using Newtonsoft.Json.Linq;
using Ember.LevelAuthoring;
using Ember.LevelAuthoring.Editor;

namespace Game.WindwardFlow.Editor
{
    // Seed is represented by a persistent Tile asset, not volatile GetTileData randomness.
    public static class WindwardForest29
    {
        public const string Root="Assets/GameResource/Windward/Terrain/Themes/Forest";
        public const string Revision="forest29-20261104-r1";
        public static JObject Catalog()=>WindwardAuthoringAssets.ResolveCatalogPaths(JObject.Parse(System.IO.File.ReadAllText(Root+"/catalog.json")));
        public static uint Hash(string value){uint h=2166136261;unchecked{foreach(char c in value){h^=c;h*=16777619;}}return h;}
        public static int Seed(string room,int x,int y)=>(int)(Hash(room+"|"+x+"|"+y)%64);
        public static int Relevant(int m){int r=15;if((m&3)==3)r|=16;if((m&6)==6)r|=32;if((m&12)==12)r|=64;if((m&9)==9)r|=128;return r;}
        public static int Normalize(int mask)=>mask&Relevant(mask);
        public static string Variant(JToken shape,int seed){var a=shape["variants"].Values<string>().ToArray();return a[Hash("forest1-29|"+seed+"|"+(int)shape["mask"])%(uint)a.Length];}
        public static string AutoPath(int seed)=>Root+"/Tiles/Auto-"+seed.ToString("D2")+".asset";
        public static string ManualPath(string id)=>Root+"/Tiles/Manual-"+id+".asset";
        static Sprite SpriteAt(string path)=>AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path))??throw new InvalidOperationException("缺少Sprite："+path);
        public static object Generate()
        {
            if(WindwardCanonicalArt.Available)return WindwardCanonicalArt.RegisterLibrary(WindwardCanonicalArt.Library("forest1-29"));
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("Legacy forest sprite generation");
            WindwardRuleTerrainAuthoring.Require();var c=Catalog();
            foreach(var e in c["entries"].Concat(new[]{new JObject{["unitySprite"]=(string)c["missingUnitySprite"]}}))
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)e["unitySprite"]));
                var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
                settings.spriteMeshType=SpriteMeshType.FullRect;settings.spriteAlignment=(int)SpriteAlignment.Center;
                importer.SetTextureSettings(settings);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.spritePixelsPerUnit=10;importer.spritePivot=new Vector2(.5f,.5f);importer.filterMode=FilterMode.Point;
                importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;importer.SaveAndReimport();
            }
            var sprites=c["entries"].ToDictionary(e=>(string)e["id"],e=>SpriteAt((string)e["unitySprite"]));
            var missing=SpriteAt((string)c["missingUnitySprite"]);
            if(!AssetDatabase.IsValidFolder(Root+"/Tiles"))AssetDatabase.CreateFolder(Root,"Tiles");
            void Save(string path,string id,Sprite fallback,EmberTerrainTile.Rule[] rules){
                var t=EmberLevelAssetService.Upsert<EmberTerrainTile>(path,tile=>tile.Configure(id,"windward.ground",Vector2.one,new Vector3(.5f,.5f,0),EmberTerrainPhysics.Decoration,fallback,Color.white,rules));
                if(EmberTerrainEditing.ValidateRules(t).Length>0)throw new InvalidOperationException("规则冲突："+path);
            }
            for(int seed=0;seed<64;seed++)Save(AutoPath(seed),"forest1-29.auto."+seed,missing,c["shapes"].Select(s=>new EmberTerrainTile.Rule{required=(int)s["mask"],forbidden=Relevant((int)s["mask"])^(int)s["mask"],priority=1,sprite=sprites[Variant(s,seed)]}).Concat(new[]{new EmberTerrainTile.Rule{sprite=missing,priority=0}}).ToArray());
            foreach(var e in c["entries"])Save(ManualPath((string)e["id"]),"forest1-29.manual."+(string)e["id"],sprites[(string)e["id"]],new[]{new EmberTerrainTile.Rule{sprite=sprites[(string)e["id"]],priority=1}});
            AssetDatabase.SaveAssets();return new{revision=Revision,automatic=64,manual=56};
        }
        public static EmberTerrainTile Resolve(JObject item)
        {
            string path;
            if((string)item["terrainFill"]=="manual"){
                string id=(string)item["terrainVariant"];
                if(!Catalog()["entries"].Any(e=>(string)e["id"]==id))throw new ArgumentException("森林Ⅰ手动图形无效");path=ManualPath(id);
            }else{
                int seed=(int?)item["terrainSeed"]??-1;
                if(seed<0||seed>=64)throw new ArgumentException("森林Ⅰ缺少有效的稳定变体种子");
                if(item["terrainUnsupportedMask"]!=null)throw new ArgumentException("森林Ⅰ该邻域形状尚未制作，需先手动指定");path=AutoPath(seed);
            }
            return AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path))??throw new InvalidOperationException("请先生成森林Ⅰ资源："+path);
        }
    }
    public sealed class WindwardForest29Window:EditorWindow
    {
        Tilemap body,collision;TileBase physical;bool paint,automatic=true;string selected;Vector2 scroll;Vector3Int? last;
        JObject catalog;[SerializeField]string suiteId="forest1-29";
        [MenuItem("Windward/关卡/森林Ⅰ·29种瓦片")]
        static void Open()=>ShowSuite("forest1-29");
        [MenuItem("Windward/关卡/森林岩石·29种瓦片")]
        static void OpenRock()=>ShowSuite("forest-rock-29");
        public static void ShowSuite(string id){if(WindwardCanonicalArt.Available){WindwardCanonicalArtWindow.Open();return;}var window=GetWindow<WindwardForest29Window>("29种瓦片图库");window.suiteId=id;window.catalog=WindwardTerrainSuites.Catalog(id);window.selected=null;window.paint=false;window.last=null;window.Repaint();}
        void OnEnable(){catalog=WindwardTerrainSuites.Catalog(suiteId);SceneView.duringSceneGui+=SceneGUI;}
        void OnDisable()=>SceneView.duringSceneGui-=SceneGUI;
        void TileButton(string id,string label,float size=48){var e=catalog["entries"].First(t=>(string)t["id"]==id);var s=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)e["unitySprite"]));var old=GUI.backgroundColor;GUI.backgroundColor=!automatic&&selected==id?new Color(1,.75f,.2f):old;
            if(GUILayout.Button(new GUIContent(s!=null?s.texture:null,label+" · "+id),GUILayout.Width(size),GUILayout.Height(size))){selected=id;automatic=false;}GUI.backgroundColor=old;}
        void OnGUI(){
            if(catalog==null)catalog=WindwardTerrainSuites.Catalog(suiteId);
            var ids=WindwardTerrainSuites.Ids;int active=Array.IndexOf(ids,suiteId);int next=EditorGUILayout.Popup("瓦片套件",active,ids.Select(id=>(string)WindwardTerrainSuites.Catalog(id)["label"]).ToArray());if(next!=active){suiteId=ids[next];catalog=WindwardTerrainSuites.Catalog(suiteId);selected=null;paint=false;last=null;}
            EditorGUILayout.HelpBox("只编辑明确选择的图层。自动：按连接形状稳定选变体；手动：固定同一图库中的图形。红叉表示29种未覆盖的邻域。碰撞跟随，支持撤销。",MessageType.Info);
            body=(Tilemap)EditorGUILayout.ObjectField("主体",body,typeof(Tilemap),true);collision=(Tilemap)EditorGUILayout.ObjectField("碰撞",collision,typeof(Tilemap),true);physical=(TileBase)EditorGUILayout.ObjectField("原实体碰撞瓦片",physical,typeof(TileBase),false);
            if(GUILayout.Button("从所选主体自动绑定"))Bind();
            paint=EditorGUILayout.Toggle("启用场景绘制",paint);automatic=EditorGUILayout.Toggle("自动连接＋稳定变体",automatic);
            if(GUILayout.Button("森林Ⅰ · 三套独立装饰（手动）"))WindwardForestDecorationWindow.Open();
            scroll=EditorGUILayout.BeginScrollView(scroll);
            var shapes=catalog["shapes"].ToArray();EditorGUILayout.LabelField("基础16格（按地形位置）");int[] order={0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15};
            for(int y=0;y<4;y++){EditorGUILayout.BeginHorizontal();for(int x=0;x<4;x++){var s=shapes[order[y*4+x]];TileButton((string)s["main"],(string)s["label"]);}EditorGUILayout.EndHorizontal();}
            EditorGUILayout.LabelField("十字中心");TileButton((string)shapes[16]["main"],"十字中心");
            EditorGUILayout.LabelField("12种转角 · 黄色位置是可选择的位置");
            foreach(var context in catalog["contexts"]){var cells=context["cells"].ToArray();int width=cells.Max(p=>(int)p["x"])+1,height=cells.Max(p=>(int)p["y"])+1;for(int y=0;y<height;y++){EditorGUILayout.BeginHorizontal();for(int x=0;x<width;x++){var cell=cells.FirstOrDefault(p=>(int)p["x"]==x&&(int)p["y"]==y);var s=cell==null?null:shapes.First(p=>(string)p["id"]==(string)cell["shapeId"]);if(s==null)GUILayout.Space(32);else if(cell["index"].Type!=JTokenType.Null){var old=GUI.backgroundColor;GUI.backgroundColor=new Color(1,.75f,.2f);TileButton((string)s["main"],(string)s["label"],32);GUI.backgroundColor=old;}else{var e=catalog["entries"].First(p=>(string)p["id"]==(string)s["main"]);GUILayout.Label(AssetDatabase.LoadAssetAtPath<Texture2D>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)e["unitySprite"])),GUILayout.Width(32),GUILayout.Height(32));}}EditorGUILayout.EndHorizontal();}GUILayout.Space(8);}
            var current=shapes.FirstOrDefault(s=>s["variants"].Values<string>().Contains(selected));
            if(current!=null){EditorGUILayout.LabelField("所选形状的主选与变体");EditorGUILayout.BeginHorizontal();foreach(string id in current["variants"].Values<string>())TileButton(id,(string)current["label"]);EditorGUILayout.EndHorizontal();}
            EditorGUILayout.LabelField("额外特殊瓦片 · 仅手动指定");int n=0;foreach(var e in catalog["entries"].Where(e=>(bool)e["manualOnly"])){if(n%5==0)EditorGUILayout.BeginHorizontal();TileButton((string)e["id"],(string)e["label"]);n++;if(n%5==0)EditorGUILayout.EndHorizontal();}if(n%5!=0)EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndScrollView();
        }
        void Bind(){
            body=Selection.activeGameObject?.GetComponent<Tilemap>();if(body==null)return;
            var c=WindwardRuleTerrainAuthoring.Catalog();string id=GlobalObjectId.GetGlobalObjectIdSlow(body).targetObjectId.ToString();var b=((JObject)c["rooms"]).Properties().FirstOrDefault(p=>(string)p.Value["bodyLayer"]==id)?.Value;
            if(b==null){ShowNotification(new GUIContent("该主体尚无碰撞绑定，请手动选择两层"));return;}
            collision=body.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Tilemap>(true)).Single(m=>GlobalObjectId.GetGlobalObjectIdSlow(m).targetObjectId.ToString()==(string)b["collisionLayer"]);
            physical=AssetDatabase.LoadAssetAtPath<TileBase>(WindwardAuthoringAssets.ResolveResourcePath((string)c["tiles"][(int)b["collisionTile"]]["path"]));
        }
        void SceneGUI(SceneView view){if(!paint||body==null||collision==null||physical==null)return;var e=Event.current;if(e.alt||e.button!=0)return;HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));if(e.type==EventType.MouseUp){last=null;return;}if(e.type!=EventType.MouseDown&&e.type!=EventType.MouseDrag)return;
            var ray=HandleUtility.GUIPointToWorldRay(e.mousePosition);var plane=new Plane(body.transform.forward,body.transform.position);if(!plane.Raycast(ray,out float distance))return;var cell=body.WorldToCell(ray.GetPoint(distance));if(last==cell)return;
            var existing=body.GetTile<EmberTerrainTile>(cell);var id=GlobalObjectId.GetGlobalObjectIdSlow(body).ToString();int seed=WindwardForest29.Seed(id,cell.x,-cell.y);if(existing!=null&&existing.Id.StartsWith(suiteId+".auto."))int.TryParse(existing.Id.Split('.')[2].Split('-')[0],out seed);
            var item=automatic?new JObject{["terrainSeed"]=seed}:new JObject{["terrainFill"]="manual",["terrainVariant"]=selected??(string)catalog["shapes"][0]["main"]};
            item["terrainGroup"]=suiteId;
            try{WindwardRuleTerrainAuthoring.Paint(body,collision,cell,WindwardTerrainSuites.Resolve(item),physical,Matrix4x4.identity,e.shift);last=cell;}catch(Exception ex){ShowNotification(new GUIContent(ex.Message));paint=false;}e.Use();view.Repaint();
        }
    }
}
