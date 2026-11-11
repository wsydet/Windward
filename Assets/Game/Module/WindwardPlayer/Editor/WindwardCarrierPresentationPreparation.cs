using System;
using System.IO;
using System.Linq;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Game.WindwardPlayer.Editor
{
 public static partial class WindwardFlagAcceptance
 {
  private static string PresentationScene(WindwardCarrierKind kind)=>CARRIER_FOLDER+"/Windward"+kind+"Presentation.unity";
  private static string PresentationConfig(WindwardCarrierKind kind)=>PresentationScene(kind).Replace(".unity","Config.asset");
  public static string PrepareCarrierPresentation()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
   string previous=EditorSceneManager.GetActiveScene().path;
   try{foreach(var kind in new[]{WindwardCarrierKind.Mantis,WindwardCarrierKind.Cloud})
   {
    string source=kind==WindwardCarrierKind.Mantis?MANTIS_EXIT_SCENE:CLOUD_EXIT_SCENE,dest=PresentationScene(kind),cfg=PresentationConfig(kind);
    if(!File.Exists(cfg)){if(!AssetDatabase.CopyAsset(source.Replace(".unity","Config.asset"),cfg))throw new IOException(cfg);var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(cfg));using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue=Path.GetFileNameWithoutExtension(dest);so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(config);}
    if(File.Exists(dest))continue;
    if(!AssetDatabase.CopyAsset(source,dest))throw new IOException(dest);
    var scene=EditorSceneManager.OpenScene(dest);var motion=scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(c=>c!=null);var g=motion.gameObject;
    if(PrefabUtility.IsPartOfPrefabInstance(g))PrefabUtility.UnpackPrefabInstance(g,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
    foreach(var view in g.GetComponentsInChildren<SpriteRenderer>())if(view.gameObject!=g)UnityEngine.Object.DestroyImmediate(view.gameObject);
    var renderer=g.AddComponent<SpriteRenderer>();string guid=kind==WindwardCarrierKind.Mantis?"b99d608b6f9be2741851cc1d0f648007":"6dac960a3584a95458cbe4f4a5905983";long spriteId=kind==WindwardCarrierKind.Mantis?-558790839:-2066137002;
    renderer.sprite=AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath(guid))).OfType<Sprite>().Single(s=>{string assetGuid;long id;AssetDatabase.TryGetGUIDAndLocalFileIdentifier(s,out assetGuid,out id);return id==spriteId;});
    var animator=g.AddComponent<Animator>();animator.runtimeAnimatorController=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath(kind==WindwardCarrierKind.Mantis?"e5c90d1308437294989b297ecf66de2f":"55c5d634558048845844e52e839feb07")));animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
    g.AddComponent<WindwardCarrierPresentation>();if(kind==WindwardCarrierKind.Mantis)MergeMantisPresentationSeam();EditorSceneManager.SaveScene(scene);
   }}finally{EditorSceneManager.OpenScene(previous);}
   return "Independent original-controller/sprite presentation rooms created; source geometry and existing candidates preserved";
  }
  public static string RepairMantisPresentationSeam()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
   string previous=EditorSceneManager.GetActiveScene().path;
   try{var scene=EditorSceneManager.OpenScene(PresentationScene(WindwardCarrierKind.Mantis));string result=MergeMantisPresentationSeam();EditorSceneManager.SaveScene(scene);return result;}
   finally{EditorSceneManager.OpenScene(previous);}
  }
  private static string MergeMantisPresentationSeam()
  {
   const string name="SourceMantisExitAdjacentGrid-SeamUnion";
   var roots=EditorSceneManager.GetActiveScene().GetRootGameObjects();if(roots.Any(g=>g.name==name))return "Existing seam union preserved";
   var boxes=roots.SelectMany(g=>g.GetComponents<BoxCollider2D>()).Where(b=>Mathf.Abs(b.transform.position.y-57.25f)<.001f&&((Mathf.Abs(b.transform.position.x-90)<.001f&&b.size==new Vector2(2,1))||(Mathf.Abs(b.transform.position.x-94.5f)<.001f&&b.size==new Vector2(7,1)))).ToArray();
   if(boxes.Length!=2)throw new InvalidOperationException("Expected exact two source seam boxes, found "+boxes.Length);
   foreach(var b in boxes)b.enabled=false;
   var merged=new GameObject(name);merged.layer=boxes[0].gameObject.layer;merged.transform.position=new Vector3(93.5f,57.25f,0);merged.AddComponent<BoxCollider2D>().size=new Vector2(9,1);
   return "Exact footprint union X[89,91]+[91,98]=[89,98], Y[56.75,57.75]; visuals preserved; no geometry added";
  }
 }
}
