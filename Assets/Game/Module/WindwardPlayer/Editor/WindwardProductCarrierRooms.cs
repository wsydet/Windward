using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Game.WindwardPlayer.Editor
{
 public static partial class WindwardFlagAcceptance
 {
  private static string CarrierRoomName(WindwardCarrierKind k)=>"WindwardCarrierRoom"+k;
  private static string CarrierRoomPath(WindwardCarrierKind k)=>"Assets/Game/Development/Windward/Carriers/"+CarrierRoomName(k)+".unity";
  private static Vector2 CarrierOriginalPosition(WindwardCarrierKind k)=>k==WindwardCarrierKind.Mantis?new Vector2(65,53.5f):new Vector2(151.5f,32.25f);
  public static string PrepareProductCarrierRooms()
  {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardProductCarrierRooms.PrepareProductCarrierRooms");

   if(EditorApplication.isPlayingOrWillChangePlaymode||EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
   string previous=EditorSceneManager.GetActiveScene().path;
   try{foreach(var kind in new[]{WindwardCarrierKind.Mantis,WindwardCarrierKind.Cloud})
   {
    string source="Assets/Game/Development/Windward/WindwardCollapseRoom"+(kind==WindwardCarrierKind.Mantis?"forest_1820702166":"summit_519855983")+".unity";
    string dest=CarrierRoomPath(kind);
    string cfg=CARRIER_FOLDER+"/"+CarrierRoomName(kind)+"Config.asset";if(!File.Exists(cfg)){if(!AssetDatabase.CopyAsset(source.Replace(".unity","Config.asset"),cfg))throw new IOException(cfg);var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(cfg));using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue=CarrierRoomName(kind);so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(config);}
    if(File.Exists(dest))continue;
    if(!AssetDatabase.CopyAsset(source,dest))throw new IOException(source);
    var scene=EditorSceneManager.OpenScene(dest);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CARRIER_FOLDER+"/Windward"+kind+"Candidate.prefab"));
    var g=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);g.transform.position=CarrierOriginalPosition(kind);g.layer=0;
    g.name=kind==WindwardCarrierKind.Mantis?"forest/950470810/wind-machine-7338410049439587099":"summit/76595666/cloud-6456879110428914513";
    var view=g.GetComponentInChildren<SpriteRenderer>();view.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));
    EditorSceneManager.SaveScene(scene);
   }}finally{EditorSceneManager.OpenScene(previous);}
   return "Two independent original-room candidates; existing collision, generated one-way supports and collapse instances preserved; original carrier position; visual placeholder; not complete route acceptance";
  }
  private static async UniTask ProductOriginalRoom(WindwardCarrierKind kind)
  {
   string sourceConfig="Assets/Game/Development/Windward/WindwardCollapseRoom"+(kind==WindwardCarrierKind.Mantis?"forest_1820702166":"summit_519855983")+"Config.asset";
   Vector2 spawn=kind==WindwardCarrierKind.Mantis?new Vector2(62,53.65f):new Vector2(148.6f,31.65f);
   var p=await Enter(CarrierRoomPath(kind),CARRIER_FOLDER+"/"+CarrierRoomName(kind)+"Config.asset",true,spawn);
   var c=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardCarrierMotion>()).Single(x=>x!=null);
   var rows=new System.Collections.Generic.List<string>{"time\tplayerX\tplayerY\tcarrierX\tcarrierY\tcarrierVX\tcarrierVY\triding"};
   async UniTask Until(Func<bool> condition,string label)
   {
    double deadline=Time.realtimeSinceStartupAsDouble+8;
    while(!condition())
    {
     if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" pos="+p.transform.position+" velocity="+p.Context.Motor.Velocity);
     await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
     rows.Add(FormattableString.Invariant($"{Time.fixedTime:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{c.transform.position.x:F5}\t{c.transform.position.y:F5}\t{c.Support.Velocity.x:F5}\t{c.Support.Velocity.y:F5}\t{p.Context.Support.Source==c.Support}"));
    }
   }
   try
   {
    Check(c.transform.position.x==CarrierOriginalPosition(kind).x,"original carrier X retained");
    Evidence.Add("ROOM "+kind+" diagnostic original ledge spawn="+spawn+"; original terrain/support/collapse preserved; local segment only");
    Keys(Key.Space);await Until(()=>p.Context.Sensors.Shape.bounds.min.y>c.GetComponents<BoxCollider2D>().Max(x=>x.bounds.max.y)+.05f&&p.Context.Motor.Velocity.y>0,"original room jump clears carrier top");
    Keys(Key.D);await Until(()=>p.transform.position.x>=c.transform.position.x-.15f,"original room keyboard approaches carrier");Keys();
    await Until(()=>p.Context.Support.Source==c.Support,"original room actual carrier boarding");float x=c.transform.position.x;
    ProductField(p,c.transform.position,1,true);
    for(int i=0;i<25;i++){await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);rows.Add(FormattableString.Invariant($"{Time.fixedTime:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{c.transform.position.x:F5}\t{c.transform.position.y:F5}\t{c.Support.Velocity.x:F5}\t{c.Support.Velocity.y:F5}\t{p.Context.Support.Source==c.Support}"));Check(p.Context.Support.Source==c.Support,"original room rider support retained");}
    Check(c.transform.position.x>x+.5f,"original room wind-driven rider segment");
    Evidence.Add("Controlled actual WindField fixture; original player wave-to-carrier and complete exit route remain pending");
   }
   finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("original-room-"+kind)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
  }
 }
}
