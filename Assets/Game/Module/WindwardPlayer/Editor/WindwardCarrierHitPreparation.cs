using System;
using System.IO;
using Game.Player;
using Game.Entity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Game.WindwardPlayer.Editor
{
 public static partial class WindwardFlagAcceptance
 {
  private const string CARRIER_HIT_SCENE=CARRIER_FOLDER+"/WindwardTravelMantisHit.unity";
  private const string CARRIER_HIT_CONFIG=CARRIER_FOLDER+"/WindwardTravelMantisHitConfig.asset";
  public static string PrepareCarrierHitLifecycle()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
   string previous=EditorSceneManager.GetActiveScene().path;
   try
   {
    if(!File.Exists(CARRIER_HIT_SCENE))
    {
     if(!AssetDatabase.CopyAsset(TRAVEL_SCENE,CARRIER_HIT_SCENE))throw new IOException("scene copy");
     var scene=EditorSceneManager.OpenScene(CARRIER_HIT_SCENE);var g=new GameObject("IndependentCarrierContactTrap");g.transform.position=new Vector3(1000,1000);
     var box=g.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=Vector2.one*3;box.enabled=false;
     var trap=g.AddComponent<EntityContactTrap>();using(var so=new SerializedObject(trap)){so.FindProperty("_stableId").stringValue="carrier-contact-damage";so.FindProperty("_shape").objectReferenceValue=box;so.FindProperty("_interval").floatValue=10;so.ApplyModifiedPropertiesWithoutUndo();}
     EditorSceneManager.SaveScene(scene);
    }
    if(!File.Exists(CARRIER_HIT_CONFIG))
    {
     if(!AssetDatabase.CopyAsset(TRAVEL_CONFIG,CARRIER_HIT_CONFIG))throw new IOException("config copy");
     var cfg=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CARRIER_HIT_CONFIG));using(var so=new SerializedObject(cfg)){so.FindProperty("_scene").stringValue="WindwardTravelMantisHit";so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(cfg);
    }
    return "Independent original-room hit candidate; approved scheme unchanged";
   }
   finally{EditorSceneManager.OpenScene(previous);}
  }
 }
}
