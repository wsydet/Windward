using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using Ember.LevelAuthoring;
using Ember.LevelAuthoring.Editor;
using Newtonsoft.Json.Linq;

namespace Game.WindwardFlow.Editor
{
    // Product material catalog; rules are shared with the web editor verbatim.
    public static class WindwardRuleTerrainAuthoring
    {
        public const string CatalogPath="Assets/Game/Development/Windward/TerrainRules20261102/terrain-rules.json";
        public static JObject Catalog()=>WindwardAuthoringAssets.ResolveCatalogPaths(JObject.Parse(System.IO.File.ReadAllText(CatalogPath)));
        public static void Require()
        {
            var reason=Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-terrain");
            if(!string.IsNullOrEmpty(reason))throw new InvalidOperationException(reason);
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)throw new InvalidOperationException("需要空闲编辑模式");
        }
        public static Sprite SourceSprite(JObject catalog,int tile)
        {
            string[] key=((string)catalog["sprites"][(int)catalog["tiles"][tile]["sprite"]]["id"]).Split(':');
            return AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath(key[0]))).OfType<Sprite>().Single(s=>AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string g,out long f)&&f==long.Parse(key[1]));
        }
        public static string[] Generate()
        {
            Require();var c=Catalog();var result=new List<string>();var spriteCache=new Dictionary<int,Sprite>();Sprite SpriteFor(int ti){if(!spriteCache.TryGetValue(ti,out var sp)){sp=SourceSprite(c,ti);spriteCache[ti]=sp;}return sp;}
            foreach(var group in ((JObject)c["groups"]).Properties())
            {
                void Save(string path,int preserve=-1)
                {
                    var masks=preserve<0?new HashSet<int>():new HashSet<int>(group.Value["variants"][preserve.ToString()]["preserveMasks"].Values<int>());
                    var rules=Enumerable.Range(0,256).Select(m=>new EmberTerrainTile.Rule{required=m,forbidden=255^m,priority=1,sprite=SpriteFor(masks.Contains(m)?preserve:(int)group.Value["table"][m])}).ToArray();
                    var tile=EmberLevelAssetService.Upsert<EmberTerrainTile>(path,t=>t.Configure("windward.ground."+group.Name+"."+preserve,"windward.ground",Vector2.one,new Vector3(.5f,.5f,0),EmberTerrainPhysics.Decoration,SpriteFor((int)group.Value["table"][255]),Color.white,rules));
                    if(EmberTerrainEditing.ValidateRules(tile).Length!=0)throw new InvalidOperationException("Invalid rules "+path);result.Add(path);
                }
                Save((string)group.Value["asset"]);
                foreach(var variant in ((JObject)group.Value["variants"]).Properties())Save((string)variant.Value["asset"],int.Parse(variant.Name));
            }
            return result.ToArray();
        }
        public static EmberTerrainTile ForMapStyle(Tilemap map,EmberTerrainTile source)
        {
            // Policy tiles with an explicit anchor already preserve this cell's native alignment.
            if(source.Id.Contains("-policy2")&&AssetDatabase.GetAssetPath(source).Contains("-A"))return source;
            var catalog=Catalog();string id=GlobalObjectId.GetGlobalObjectIdSlow(map).targetObjectId.ToString();
            var binding=((JObject)catalog["rooms"]).Properties().Select(p=>p.Value).SingleOrDefault(p=>(string)p["bodyLayer"]==id);
            if(binding?["unityAlignment"]==null)return source;
            string suffix="-Aligned-"+id;string path=AssetDatabase.GetAssetPath(source);if(path.Contains(suffix))return source;
            string target=path.Substring(0,path.Length-6)+suffix+".asset";var existing=AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(target));if(existing!=null)return existing;
            var delta=binding["unityAlignment"];var anchor=source.Anchor-new Vector3((float)delta[0],(float)delta[1],0);
            return EmberLevelAssetService.Upsert<EmberTerrainTile>(target,t=>t.Configure(source.Id+suffix,source.ConnectionGroup,source.CellSize,anchor,source.Physics,source.Fallback,Color.white,source.Rules));
        }
        public static EmberTerrainTile ResolveDraftTile(Tilemap map,JObject item)
        {
            Require();if(WindwardLayeredDecorations.IsOwned(item))return WindwardLayeredDecorations.ResolveDraftTile(map,item) as EmberTerrainTile??throw new ArgumentException("顶层固定装饰请使用WindwardLayeredDecorations.ResolveDraftTile返回的TileBase");if(WindwardTerrainSuites.Contains((string)item["terrainGroup"]))return ForMapStyle(map,WindwardTerrainSuites.Resolve(item));var catalog=Catalog();string group=(string)item["terrainGroup"];var definition=catalog["groups"]?[group];
            if(definition==null)throw new ArgumentException("未知地形规则材质");
            if((string)item["terrainFill"]=="manual")
            {
                int selected=(int?)item["terrainTile"]??-1;
                if(selected<0||(string)catalog["tileGroups"]?[selected.ToString()]!=group)
                    throw new ArgumentException("手动外观必须属于选定的规则材质。");
                string manualPath=((string)definition["asset"]).Replace(".asset","-Manual-"+selected+".asset");
                var manual=AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(manualPath));
                if(manual==null)
                {
                    var sprite=SourceSprite(catalog,selected);
                    manual=EmberLevelAssetService.Upsert<EmberTerrainTile>(manualPath,t=>t.Configure(
                        "windward.ground."+group+".manual."+selected,"windward.ground",Vector2.one,
                        new Vector3(.5f,.5f,0),EmberTerrainPhysics.Decoration,sprite,Color.white,
                        new[]{new EmberTerrainTile.Rule{required=0,forbidden=0,priority=1,sprite=sprite}}));
                }
                return ForMapStyle(map,manual);
            }
            int source=(int?)item["ruleSourceTile"]??-1;
            var variant=definition["variants"]?[source.ToString()];string path=(string)(variant?["asset"]??definition["asset"]);
            var style=AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));if(style==null)throw new InvalidOperationException("缺少已登记规则地形 "+path);
            return ForMapStyle(map,style);
        }
        // Existing collision Tilemap remains authoritative. Every brush stroke updates both maps atomically.
        public static void Paint(Tilemap visual,Tilemap collision,Vector3Int cell,EmberTerrainTile style,TileBase physical,Matrix4x4 offset,bool erase)
        {
            Require();if(visual==null||collision==null||visual==collision||style==null||physical==null)throw new ArgumentException("请选择主体、碰撞层和材质");
            if(EmberTerrainEditing.GetWorldCellSize(visual)!=Vector2.one||EmberTerrainEditing.GetWorldCellSize(collision)!=Vector2.one)throw new InvalidOperationException("需要1×1世界网格");
            style=ForMapStyle(visual,style);
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Windward规则地形");
            try
            {
                Undo.RegisterCompleteObjectUndo(new UnityEngine.Object[]{visual,collision},"规则地形和碰撞");
                var low=visual.transform.TransformPoint(visual.CellToLocalInterpolated((Vector3)cell+visual.tileAnchor)+new Vector3(.5f-style.Anchor.x,.5f-style.Anchor.y,0))-new Vector3(.5f,.5f,0);
                var physicalCell=collision.WorldToCell(low+new Vector3(.5f,.5f,0));
                visual.SetTile(cell,erase?null:style);if(!erase){visual.SetTileFlags(cell,TileFlags.None);visual.SetTransformMatrix(cell,Matrix4x4.identity);}
                collision.SetTile(physicalCell,erase?null:physical);if(!erase){collision.SetTileFlags(physicalCell,TileFlags.None);collision.SetTransformMatrix(physicalCell,Matrix4x4.Translate(collision.transform.InverseTransformPoint(low)-collision.CellToLocal(physicalCell)));collision.SetColliderType(physicalCell,Tile.ColliderType.Grid);}
                EmberTerrainEditing.Refresh(visual,new BoundsInt(cell,Vector3Int.one));EmberTerrainEditing.Refresh(collision,new BoundsInt(physicalCell,Vector3Int.one));EditorSceneManager.MarkSceneDirty(visual.gameObject.scene);Undo.CollapseUndoOperations(group);
            }catch{Undo.RevertAllDownToGroup(group);throw;}
        }
    }
    public sealed class WindwardRuleTerrainWindow:EditorWindow
    {
        Tilemap body,collision;TileBase physical;EmberTerrainTile style;bool paint;Matrix4x4 offset=Matrix4x4.identity;Vector3Int? last;
        [MenuItem("Windward/关卡/规则地形画笔")]
        static void Open()=>GetWindow<WindwardRuleTerrainWindow>("规则地形画笔");
        void OnEnable()=>SceneView.duringSceneGui+=DuringScene;
        void OnDisable()=>SceneView.duringSceneGui-=DuringScene;
        void OnGUI()
        {
            EditorGUILayout.HelpBox("主体使用规则地形，草皮/装饰/平台独立。选择主体和原实体碰撞Tilemap；绘制与擦除同步碰撞，可Undo。",MessageType.Info);
            body=(Tilemap)EditorGUILayout.ObjectField("主体Tilemap",body,typeof(Tilemap),true);collision=(Tilemap)EditorGUILayout.ObjectField("实体碰撞Tilemap",collision,typeof(Tilemap),true);
            style=(EmberTerrainTile)EditorGUILayout.ObjectField("规则材质",style,typeof(EmberTerrainTile),false);physical=(TileBase)EditorGUILayout.ObjectField("原实体Tile",physical,typeof(TileBase),false);
            if(GUILayout.Button("从所选主体自动绑定"))Bind();paint=EditorGUILayout.Toggle("启用Scene画笔",paint);EditorGUILayout.LabelField("左键铺设，Shift+左键擦除；Alt保留Scene浏览。");
        }
        void Bind()
        {
            body=Selection.activeGameObject?.GetComponent<Tilemap>();if(body==null)return;
            var c=WindwardRuleTerrainAuthoring.Catalog();string id=GlobalObjectId.GetGlobalObjectIdSlow(body).targetObjectId.ToString();var binding=((JObject)c["rooms"]).Properties().Single(p=>(string)p.Value["bodyLayer"]==id).Value;
            collision=body.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Tilemap>(true)).Single(m=>GlobalObjectId.GetGlobalObjectIdSlow(m).targetObjectId.ToString()==(string)binding["collisionLayer"]);
            physical=AssetDatabase.LoadAssetAtPath<TileBase>(WindwardAuthoringAssets.ResolveResourcePath((string)c["tiles"][(int)binding["collisionTile"]]["path"]));style=AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)c["groups"][(string)binding["group"]]["asset"]));
            foreach(var p in body.cellBounds.allPositionsWithin)if(body.GetTile(p) is EmberTerrainTile){offset=body.GetTransformMatrix(p);break;}
        }
        void DuringScene(SceneView scene)
        {
            if(!paint||body==null||collision==null||style==null)return;var e=Event.current;if(e.alt)return;
            if(e.type==EventType.Layout)HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
            if(e.type==EventType.MouseUp){last=null;return;}
            if((e.type!=EventType.MouseDown&&e.type!=EventType.MouseDrag)||e.button!=0)return;
            var ray=HandleUtility.GUIPointToWorldRay(e.mousePosition);var plane=new Plane(Vector3.forward,body.transform.position);if(!plane.Raycast(ray,out float distance))return;
            var cell=body.WorldToCell(ray.GetPoint(distance));if(last==cell)return;last=cell;
            try{WindwardRuleTerrainAuthoring.Paint(body,collision,cell,style,physical,offset,e.shift);}catch(Exception ex){ShowNotification(new GUIContent(ex.Message));paint=false;}e.Use();scene.Repaint();
        }
    }
}
