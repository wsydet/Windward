using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;
using Ember.LevelAuthoring;
using Newtonsoft.Json.Linq;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Compiles v2 appearance intent into native Ember rules. Old assets and old drafts are untouched.</summary>
    public static class WindwardTerrainPolicy
    {
        public const string Root=WindwardCanonicalArt.Root+"/ConnectionPolicyV2";
        public static string Variant(JToken shape,int seed,string id,bool textured=false)=>(int)shape["mask"]==255&&!textured?(string)shape["main"]:WindwardTerrainSuites.Variant(shape,seed,id);
        public static EmberTerrainTile BodyOther(JToken entry)
        {
            WindwardRuleTerrainAuthoring.Require();var sprite=WindwardCanonicalArt.Sprite(entry);
            if((string)entry["visualRole"]!="Terrain"||sprite.rect.size!=new Vector2(10,10)||sprite.pivot!=new Vector2(5,5))throw new ArgumentException("主体指定片须为原生中心锚点1格");
            string path=Root+"/BodyOther/"+(string)entry["id"]+".asset";var existing=AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));if(existing!=null)return existing;
            WindwardCanonicalArt.Folder(Root+"/BodyOther");var tile=ScriptableObject.CreateInstance<EmberTerrainTile>();
            tile.Configure("canonical-body.manual."+(string)entry["id"]+"-policy2",WindwardTerrainConnectionProfile.Family,Vector2.one,new Vector3(.5f,.5f,0),EmberTerrainPhysics.Decoration,sprite,Color.white,new[]{new EmberTerrainTile.Rule{sprite=sprite,priority=1}});AssetDatabase.CreateAsset(tile,path);return tile;
        }
        public static string TilePath(string id,bool manual,string variant,int seed,bool textured,int virtualMask,Vector3 anchor)
        {
            string stem=manual?"Manual-"+variant:"Auto-"+seed.ToString("D2")+"-"+(textured?"textured":"quiet")+"-V"+virtualMask;
            string suffix=anchor==new Vector3(.5f,.5f,0)?"":"-A"+Mathf.RoundToInt(anchor.x*10000)+"_"+Mathf.RoundToInt(anchor.y*10000);
            return Root+"/"+id+"/"+stem+suffix+".asset";
        }
        public static EmberTerrainTile Resolve(string id,bool manual,string variant,int seed,bool textured,int virtualMask,Vector3 anchor)
        {
            WindwardRuleTerrainAuthoring.Require();var library=WindwardCanonicalArt.Library(id);
            if((string)library["category"]!="Terrain"||seed<0||seed>63||virtualMask<0||virtualMask>255)throw new ArgumentException("主体连接策略参数无效");
            var entry=manual?library["entries"].FirstOrDefault(e=>(string)e["id"]==variant):null;if(manual&&entry==null)throw new ArgumentException("手动图形不属于该材质");
            string path=TilePath(id,manual,variant,seed,textured,virtualMask,anchor);var existing=AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));if(existing!=null)return existing;
            WindwardCanonicalArt.Folder(Path.GetDirectoryName(path).Replace('\\','/'));
            var missing=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve((string)library["missingUnitySprite"]));var sprites=library["entries"].ToDictionary(e=>(string)e["id"],WindwardCanonicalArt.Sprite);
            Func<int,Sprite> choose=mask=>{var shape=library["shapes"].FirstOrDefault(s=>(int)s["mask"]==WindwardForest29.Normalize(mask));return shape==null?missing:sprites[Variant(shape,seed,id,textured)];};
            EmberTerrainTile.Rule[] rules;
            if(manual)rules=new[]{new EmberTerrainTile.Rule{sprite=WindwardCanonicalArt.Sprite(entry),priority=1}};
            else if(virtualMask==0)rules=library["shapes"].Select(s=>new EmberTerrainTile.Rule{required=(int)s["mask"],forbidden=WindwardForest29.Relevant((int)s["mask"])^(int)s["mask"],sprite=sprites[Variant(s,seed,id,textured)],priority=1}).Concat(new[]{new EmberTerrainTile.Rule{sprite=missing,priority=0}}).ToArray();
            else rules=Enumerable.Range(0,256).Select(mask=>new EmberTerrainTile.Rule{required=mask,forbidden=255^mask,sprite=choose(mask|virtualMask),priority=1}).ToArray();
            var tile=ScriptableObject.CreateInstance<EmberTerrainTile>();tile.Configure(id+(manual?".manual."+variant:".auto."+seed)+"-policy2",Game.WindwardFlow.WindwardTerrainConnectionProfile.Family,Vector2.one,anchor,EmberTerrainPhysics.Decoration,manual?WindwardCanonicalArt.Sprite(entry):missing,Color.white,rules);AssetDatabase.CreateAsset(tile,path);return tile;
        }
        public static EmberTerrainTile ForCell(string id,bool manual,string variant,int seed,Tilemap target,Vector3Int cell)
        {
            if(target==null||target.layoutGrid==null||Ember.LevelAuthoring.Editor.EmberTerrainEditing.GetWorldCellSize(target)!=Vector2.one)throw new InvalidOperationException("主体策略需要原生1×1世界网格");
            var profile=target.GetComponent<WindwardTerrainConnectionProfile>();var old=target.GetTile<EmberTerrainTile>(cell);var anchor=old==null?target.tileAnchor:old.Anchor;
            return Resolve(id,manual,variant,seed,profile!=null&&profile.interior==WindwardTerrainInterior.Textured,profile==null?0:profile.VirtualMask(cell),anchor);
        }
        public static int Apply(Tilemap target)
        {
            WindwardRuleTerrainAuthoring.Require();if(target==null||target.layoutGrid==null||Ember.LevelAuthoring.Editor.EmberTerrainEditing.GetWorldCellSize(target)!=Vector2.one)throw new InvalidOperationException("主体策略需要原生1×1世界网格");
            var profile=target.GetComponent<WindwardTerrainConnectionProfile>();if(profile!=null&&(profile.frame.size.x<1||profile.frame.size.y<1))throw new InvalidOperationException("画面格框宽高必须为正整数");
            var changes=new List<KeyValuePair<Vector3Int,EmberTerrainTile>>();
            foreach(var cell in target.cellBounds.allPositionsWithin){var old=target.GetTile<EmberTerrainTile>(cell);if(old==null)continue;string id=WindwardTerrainSuites.Ids.FirstOrDefault(v=>old.Id.StartsWith(v+".auto.")||old.Id.StartsWith(v+".manual."));if(id==null)continue;
                bool manual=old.Id.StartsWith(id+".manual.");string tail=old.Id.Substring(id.Length+(manual?8:6));int seed=manual?0:int.Parse(tail.Split('-')[0]);string variant=manual?tail.Split(new[]{"-policy2","-Aligned-"},StringSplitOptions.None)[0]:null;
                changes.Add(new KeyValuePair<Vector3Int,EmberTerrainTile>(cell,ForCell(id,manual,variant,seed,target,cell)));
            }
            Undo.RegisterCompleteObjectUndo(target,"应用新版主体连接策略（保留手动图形）");
            foreach(var change in changes){var matrix=target.GetTransformMatrix(change.Key);var color=target.GetColor(change.Key);target.SetTile(change.Key,change.Value);target.SetTileFlags(change.Key,TileFlags.None);target.SetTransformMatrix(change.Key,matrix);target.SetColor(change.Key,color);}
            target.RefreshAllTiles();EditorSceneManager.MarkSceneDirty(target.gameObject.scene);AssetDatabase.SaveAssets();return changes.Count;
        }
        public static void Draw(Tilemap target)
        {
            if(target==null)return;var profile=target.GetComponent<WindwardTerrainConnectionProfile>();
            EditorGUILayout.HelpBox("主体跨材质连续连接；内部默认主选填充。手动图形优先。画外延伸只影响视觉，不增加占格／碰撞。",MessageType.Info);
            if(profile==null){if(GUILayout.Button("为目标层添加画外延伸设置")){WindwardRuleTerrainAuthoring.Require();Undo.AddComponent<WindwardTerrainConnectionProfile>(target.gameObject);}return;}
            var so=new SerializedObject(profile);so.Update();EditorGUILayout.PropertyField(so.FindProperty("interior"),new GUIContent("内部变体"));EditorGUILayout.PropertyField(so.FindProperty("frame"),new GUIContent("画面格框"));EditorGUILayout.PropertyField(so.FindProperty("continuation"),new GUIContent("画外延伸方向"));so.ApplyModifiedProperties();
            if(GUILayout.Button("将策略应用到目标层（保留手动指定）"))Apply(target);
        }
    }
}
