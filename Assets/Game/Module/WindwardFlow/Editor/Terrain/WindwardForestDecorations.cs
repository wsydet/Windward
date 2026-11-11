using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using Ember.LevelAuthoring.Editor;
using Newtonsoft.Json.Linq;

namespace Game.WindwardFlow.Editor
{
    public static class WindwardForestDecorations
    {
        public const string Root="Assets/GameResource/Windward/Art/Decorations/Forest";
        public const string Revision="forest-decorations-20261104-r1";
        public static JObject Catalog()=>WindwardAuthoringAssets.ResolveCatalogPaths(JObject.Parse(System.IO.File.ReadAllText(Root+"/catalog.json")));
        public static Sprite Source(JToken entry){if(WindwardCanonicalArt.Available){var canonical=WindwardCanonicalArt.FindManual((string)entry["id"]);if(canonical!=null)return canonical;}string guid=(string)entry["sourceGuid"];long fileId=long.Parse((string)entry["sourceFileID"]);return AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath(guid))).OfType<Sprite>().Single(s=>AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out string g,out long f)&&f==fileId);}
        public static void Require(){var reason=Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-decoration");if(!string.IsNullOrEmpty(reason))throw new InvalidOperationException(reason);if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)throw new InvalidOperationException("需要空闲编辑模式");}
        public static string[] Register(){Require();foreach(string name in new[]{"Materials","Tiles"})if(!AssetDatabase.IsValidFolder(Root+"/"+name))AssetDatabase.CreateFolder(Root,name);
            return Catalog()["sets"].SelectMany(s=>s["entries"]).Select(e=>{
                string id="windward.forest-decoration."+(string)e["id"];var sprite=Source(e);string label=(string)e["label"];
                var material=EmberLevelAssetService.SaveMaterial((string)e["unityMaterial"],id,m=>m.Configure(id,label,EmberLevelMaterialKind.Decoration,null,sprite,null,rotation:false,scale:false,mirror:false,hasPhysics:false,description:"森林Ⅰ独立装饰；仅手动放置；原生10×10、PPU10、原Pivot；不参与地形连接，无碰撞。"));
                var tile=AssetDatabase.LoadAssetAtPath<Tile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)e["unityTile"]));
                if(tile==null){tile=ScriptableObject.CreateInstance<Tile>();AssetDatabase.CreateAsset(tile,(string)e["unityTile"]);}
                tile.sprite=sprite;tile.colliderType=Tile.ColliderType.None;tile.color=Color.white;tile.transform=Matrix4x4.identity;EditorUtility.SetDirty(tile);AssetDatabase.SaveAssetIfDirty(tile);
                return AssetDatabase.GetAssetPath(material);
            }).ToArray();
        }
        public static Tile ResolveTile(string setId,string variant){var e=Catalog()["sets"].FirstOrDefault(s=>(string)s["id"]==setId)?["entries"].FirstOrDefault(x=>(string)x["id"]==variant);if(e==null)throw new ArgumentException("未知森林装饰身份");return AssetDatabase.LoadAssetAtPath<Tile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)e["unityTile"]))??throw new InvalidOperationException("装饰尚未登记");}
    }
    public sealed class WindwardForestDecorationWindow:EditorWindow
    {
        JObject catalog;int group;string selected;bool paint;Vector2 scroll;
        [MenuItem("Windward/关卡/森林Ⅰ·三套装饰")]
        public static void Open()=>WindwardCanonicalArtWindow.Open();
        void OnEnable(){catalog=WindwardForestDecorations.Catalog();SceneView.duringSceneGui+=SceneGUI;}
        void OnDisable()=>SceneView.duringSceneGui-=SceneGUI;
        void OnGUI(){
            if(catalog==null)catalog=WindwardForestDecorations.Catalog();
            EditorGUILayout.HelpBox("三套独立装饰，仅手动放置，不参与地形连接、不改变主体和碰撞。原尺寸、原切片。选择图后启用场景放置，单击放一张；支持撤销。",MessageType.Info);
            var sets=catalog["sets"].ToArray();group=GUILayout.Toolbar(group,new[]{"亮绿苔藓","绿色碎苔","灰绿碎片"});
            EditorGUILayout.LabelField((string)sets[group]["label"]+" · "+sets[group]["entries"].Count()+"张");
            paint=EditorGUILayout.Toggle("启用场景手动放置",paint);scroll=EditorGUILayout.BeginScrollView(scroll);
            var entries=sets[group]["entries"].ToArray();int columns=Math.Max(1,(int)(position.width/52));
            for(int i=0;i<entries.Length;i++){
                if(i%columns==0)EditorGUILayout.BeginHorizontal();var e=entries[i];var sprite=WindwardForestDecorations.Source(e);var rect=GUILayoutUtility.GetRect(48,48,GUILayout.Width(48),GUILayout.Height(48));var old=GUI.backgroundColor;if(selected==(string)e["id"])GUI.backgroundColor=new Color(1,.75f,.2f);
                if(GUI.Button(rect,new GUIContent("",(string)e["label"]))){selected=(string)e["id"];Selection.activeObject=AssetDatabase.LoadAssetAtPath<EmberLevelMaterial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)e["unityMaterial"]));}
                GUI.backgroundColor=old;var sr=sprite.rect;GUI.DrawTextureWithTexCoords(new Rect(rect.x+4,rect.y+4,40,40),sprite.texture,new Rect(sr.x/sprite.texture.width,sr.y/sprite.texture.height,sr.width/sprite.texture.width,sr.height/sprite.texture.height));
                if(i%columns==columns-1||i==entries.Length-1)EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.LabelField("当前："+(selected??"请选择装饰"));EditorGUILayout.LabelField("无物理交互 · 固定原比例 · 默认排序3");EditorGUILayout.EndScrollView();
        }
        void SceneGUI(SceneView view){if(!paint||selected==null)return;var e=Event.current;if(e.alt)return;if(e.type==EventType.Layout)HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));if(e.type!=EventType.MouseDown||e.button!=0)return;
            try{WindwardForestDecorations.Require();var ray=HandleUtility.GUIPointToWorldRay(e.mousePosition);if(!new Plane(Vector3.forward,Vector3.zero).Raycast(ray,out float distance))return;var p=ray.GetPoint(distance);var entry=catalog["sets"].SelectMany(s=>s["entries"]).Single(x=>(string)x["id"]==selected);var material=AssetDatabase.LoadAssetAtPath<EmberLevelMaterial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)entry["unityMaterial"]));
                Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();var placed=EmberLevelObjectEditing.Place(material,SceneManager.GetActiveScene(),new Vector3(Mathf.Floor(p.x)+.5f,Mathf.Floor(p.y)+.5f,0),Quaternion.identity,Vector3.one);EmberLevelObjectEditing.ConfigureRenderer(placed.GetComponent<SpriteRenderer>(),Color.white,0,3,Vector2.one,false);Undo.CollapseUndoOperations(undo);
            }catch(Exception ex){ShowNotification(new GUIContent(ex.Message));paint=false;}e.Use();view.Repaint();
        }
    }
}
