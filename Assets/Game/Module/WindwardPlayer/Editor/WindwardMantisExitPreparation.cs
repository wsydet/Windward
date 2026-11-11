using System;
using System.IO;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Game.WindwardPlayer.Editor
{
 public static partial class WindwardFlagAcceptance
 {
  private const string MANTIS_EXIT_SCENE=CARRIER_FOLDER+"/WindwardMantisRoomExit.unity";
  [Serializable] private sealed class MantisExitData { public RouteBox[] boxes; }
  public static string PrepareMantisRoomExit()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
   string previous=EditorSceneManager.GetActiveScene().path;
   try
   {
    string cfg=CARRIER_FOLDER+"/WindwardMantisRoomExitConfig.asset";
    if(!File.Exists(cfg))
    {
     if(!AssetDatabase.CopyAsset(CARRIER_FOLDER+"/WindwardCarrierRoomMantisConfig.asset",cfg))throw new IOException(cfg);
     var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(cfg));
     using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue="WindwardMantisRoomExit";so.ApplyModifiedPropertiesWithoutUndo();}
     AssetDatabase.SaveAssetIfDirty(config);
    }
    if(File.Exists(MANTIS_EXIT_SCENE))return "Existing exit candidate preserved";
    if(!AssetDatabase.CopyAsset(CarrierRoomPath(WindwardCarrierKind.Mantis),MANTIS_EXIT_SCENE))throw new IOException(MANTIS_EXIT_SCENE);
    var scene=EditorSceneManager.OpenScene(MANTIS_EXIT_SCENE);
    var data=JsonUtility.FromJson<MantisExitData>(File.ReadAllText("Migration/Mountain/s3-mantis-room-exit-extension.json"));
    var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));
    for(int i=0;i<data.boxes.Length;i++)
    {
     var b=data.boxes[i];var g=new GameObject("SourceMantisExitAdjacentGrid-"+i);g.layer=0;g.transform.position=new Vector3(b.x,b.y,0);
     g.AddComponent<BoxCollider2D>().size=new Vector2(b.w,b.h);
     var v=g.AddComponent<SpriteRenderer>();v.sprite=sprite;v.drawMode=SpriteDrawMode.Simple;var size=sprite.bounds.size;var visual=new GameObject("Visual");visual.transform.SetParent(g.transform,false);UnityEngine.Object.DestroyImmediate(v);v=visual.AddComponent<SpriteRenderer>();v.sprite=sprite;visual.transform.localScale=new Vector3(b.w/size.x,b.h/size.y,1);v.color=new Color(.35f,.45f,.5f,1);
    }
    EditorSceneManager.SaveScene(scene);
    return "Independent exit candidate: "+data.boxes.Length+" original adjacent solid boxes; no generated supports; source geometry and approved scheme retained";
   }
   finally{EditorSceneManager.OpenScene(previous);}
  }
 }
}
