using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Ember.LevelAuthoring;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.Player;
using Game.SceneFlow;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow.Editor
{
    /// <summary>仅由明确验收命令调用；不在编辑器更新中扫描关卡。</summary>
    public static class WindwardAuthoringAcceptance
    {
        private static readonly List<string> Checks = new();
        private static void Check(bool pass, string text) { if (!pass) throw new InvalidOperationException(text); Checks.Add(text); }
        public static string RunEditing()
        {
            Checks.Clear(); var timer = Stopwatch.StartNew(); string failure = null;
            try
            {
                var root = WindwardAuthoringAssets.Root;
                var a = WindwardLevelAuthoringAdapter.Instance;
                var d = a.Discover().Single(l => l.ScenePath.EndsWith("/AuthoringCandidate.unity"));
                var scene = SceneManager.GetSceneByPath(d.ScenePath);
                if (!scene.IsValid() || !scene.isLoaded) scene = EditorSceneManager.OpenScene(d.ScenePath);
                Check(!scene.isDirty, "candidate saved before editing");
                var paths = WindwardAuthoringAssets.InstallMaterials();
                var ids = paths.Select(AssetDatabase.AssetPathToGUID).ToArray();
                WindwardAuthoringAssets.InstallMaterials();
                Check(paths.Select(AssetDatabase.AssetPathToGUID).SequenceEqual(ids), "four skills update preserves paths/GUIDs");
                var gridGo = new GameObject("AuthoringRuleBoard"); SceneManager.MoveGameObjectToScene(gridGo,scene);
                gridGo.transform.position = new Vector3(-24,-8,0); gridGo.AddComponent<Grid>().cellSize = new Vector3(.5f,.5f,1);
                var go = new GameObject("Solid"); go.transform.SetParent(gridGo.transform,false);
                var map = go.AddComponent<Tilemap>(); go.AddComponent<TilemapRenderer>().sortingOrder=0;
                map.gameObject.layer=LayerMask.NameToLayer("Ground") >= 0 ? LayerMask.NameToLayer("Ground") : 0;
                map.gameObject.AddComponent<TilemapCollider2D>();
                var terrain = AssetDatabase.LoadAssetAtPath<EmberTerrainTile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/LevelAuthoring/Solid.asset"));
                foreach (var size in new[]{new Vector2(.5f,.5f),Vector2.one,new Vector2(.5f,10),new Vector2(10,.5f)})
                {
                    var count = EmberTerrainEditing.GetCellCount(size,EmberTerrainEditing.GetWorldCellSize(map));
                    Check(Vector2.Distance(Vector2.Scale(count,new Vector2(.5f,.5f)),size)<.0001f,"W13 size "+size+" occupies "+count);
                }
                bool rejected=false; try { EmberTerrainEditing.GetCellCount(new Vector2(.7f,.5f),new Vector2(.5f,.5f)); } catch(ArgumentException) { rejected=true; }
                Check(rejected,"W13 incompatible size rejected");
                EmberTerrainEditing.Paint(map,new BoundsInt(0,0,0,12,3,1),terrain);
                EmberTerrainEditing.Paint(map,new BoundsInt(4,1,0,2,1,1),terrain,true);
                Check(!map.HasTile(new Vector3Int(4,1,0)) && map.HasTile(new Vector3Int(3,1,0)),"W14 hole affects selected cells only");
                Undo.PerformUndo(); Check(map.HasTile(new Vector3Int(4,1,0)),"W02 terrain erase Undo");
                Undo.PerformRedo(); Check(!map.HasTile(new Vector3Int(4,1,0)),"W02 terrain erase Redo");
                EmberTerrainEditing.Move(map,new BoundsInt(0,0,0,12,3,1),new Vector3Int(0,-5,0),terrain);
                Check(!map.HasTile(Vector3Int.zero)&&map.HasTile(new Vector3Int(0,-5,0)),"W14 move occupancy");
                Undo.PerformUndo(); Check(map.HasTile(Vector3Int.zero),"W14 move Undo");
                var custom = AssetDatabase.LoadAssetAtPath<EmberTerrainPreset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(root+"/PlatformSize.asset"));
                EmberTerrainEditing.Stamp(map,new Vector3Int(15,0,0),custom);
                Check(map.HasTile(new Vector3Int(21,0,0))&&!map.HasTile(new Vector3Int(22,0,0)),"W13 custom 3.5x0.5 stamp exactly seven cells");
                var objAdapter=new WindwardObjectAdapter();
                foreach (var material in EmberLevelAssetService.Find<EmberLevelMaterial>().Where(m=>m.Id.StartsWith("windward.mechanism.")).ToArray())
                {
                    var instance=EmberLevelObjectEditing.Place(material,scene,new Vector3(-35-Checks.Count,0,0),Quaternion.identity,Vector3.one);
                    Check(PrefabUtility.IsPartOfPrefabInstance(instance),"W03 place Prefab "+material.Id);
                    var copy=EmberLevelObjectEditing.Duplicate(instance,objAdapter);
                    Check(PrefabUtility.GetCorrespondingObjectFromSource(copy)==material.Prefab,"W03 duplicate Prefab "+material.Id);
                    EmberLevelObjectEditing.Delete(copy,objAdapter); Undo.PerformUndo();
                    Check(copy!=null,"W03 delete Undo "+material.Id);
                    Undo.PerformRedo(); Check(copy==null,"W03 delete Redo "+material.Id);
                }
                var bg=AssetDatabase.LoadAssetAtPath<EmberLevelMaterial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(root+"/Materials/Background.asset"));
                var background=EmberLevelObjectEditing.Place(bg,scene,new Vector3(-20,-5,4),Quaternion.identity,Vector3.one);
                var renderer=background.GetComponent<SpriteRenderer>();
                EmberLevelObjectEditing.ConfigureRenderer(renderer,new Color(.2f,.3f,.4f,.4f),0,-100,new Vector2(10,6),true);
                var parallax=Undo.AddComponent<EmberParallaxLayer>(background); parallax.Configure(null,new Vector2(.15f,.1f),background.transform.position);
                Check(parallax.Evaluate(new Vector3(10,10,0),Vector3.zero)==parallax.Baseline+new Vector3(1.5f,1,0),"W16 parallax from fixed baseline");
                EmberLevelObjectEditing.SetEditorVisibility(background,false,true);
                Check(background.activeSelf&&renderer.enabled,"W16 editor hide keeps runtime enable");
                EmberLevelObjectEditing.SetEditorVisibility(background,true,false);
                var decor=AssetDatabase.LoadAssetAtPath<EmberLevelMaterial>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(root+"/Materials/Decoration.asset"));
                var decoration=EmberLevelObjectEditing.Place(decor,scene,new Vector3(-22,-5,0),Quaternion.Euler(0,0,15),new Vector3(.5f,.5f,1));
                Check(decoration.GetComponentsInChildren<Collider2D>().Length==0,"W17 decoration has no physics");
                var dc=EmberLevelObjectEditing.Duplicate(decoration); EmberLevelObjectEditing.Delete(dc); Undo.PerformUndo(); Check(dc!=null,"W17 decoration copy/delete Undo"); Undo.PerformRedo();
                var participant=gridGo.AddComponent<WindwardAuthoringPresentation>(); participant.Configure(new[]{parallax});
                var scope=WindwardLevelAuthoringAdapter.Components<GameSceneScope>(scene).Single();
                using(var so=new SerializedObject(scope)) { var p=so.FindProperty("_participants");int n=p.arraySize;p.arraySize=n+1;p.GetArrayElementAtIndex(n).objectReferenceValue=participant;so.ApplyModifiedPropertiesWithoutUndo(); }
                EditorSceneManager.SaveScene(scene);
                string path=scene.path; EditorSceneManager.OpenScene("Assets/Game/Scenes/FrameworkScene.unity"); scene=EditorSceneManager.OpenScene(path);
                Check(WindwardLevelAuthoringAdapter.Components<EmberParallaxLayer>(scene).Any(),"W16 save/reopen layer");
                Check(WindwardLevelAuthoringAdapter.Components<Tilemap>(scene).Single(m=>m.name=="Solid").HasTile(new Vector3Int(21,0,0)),"W02 save/reopen occupancy");
                d=a.Discover().Single(l=>l.ScenePath==path);
                Check(!a.Validate(d,null).Any(i=>i.Severity==EmberLevelSeverity.Error),"W01 candidate after editing validation");
            }
            catch(Exception error) { failure=error.ToString(); }
            var result=Newtonsoft.Json.JsonConvert.SerializeObject(new{result=failure==null?"PASSED":"FAILED",checks=Checks.ToArray(),failure,milliseconds=timer.ElapsedMilliseconds},Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(".utmp/level-authoring-20261027/editing-"+DateTime.Now.ToString("HHmmss")+".json",result); return result;
        }
    }
}
