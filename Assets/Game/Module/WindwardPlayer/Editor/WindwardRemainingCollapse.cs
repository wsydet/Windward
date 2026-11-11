using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        [Serializable] private sealed class RemainingRoomList {public string[] paths;}
        [Serializable] private sealed class RemainingRoom {public string sourceRoom;public Vector2 spawn;public RestPlatform[] platforms;public RemainingSpring[] mushrooms;public RouteBox[] boxes;}
        [Serializable] private sealed class RemainingSpring {public string id;public Vector3 position,scale;public float angle,upSpeed,sideX,sideY;public bool up,active,enabled;public int direction,frames;public Vector2 size,offset;}
        private static string RemainingScene(string key)=>"Assets/Game/Development/Windward/WindwardCollapseRoom"+key+".unity";
        private static string RemainingConfig(string key)=>"Assets/Game/Development/Windward/WindwardCollapseRoom"+key+"Config.asset";
        public static string PrepareRemainingCollapseRooms()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
            var sources=JsonUtility.FromJson<CollapseCollection>(File.ReadAllText(COLLAPSE_COLLECTION));
            var paths=JsonUtility.FromJson<RemainingRoomList>(File.ReadAllText("Migration/Mountain/s3-collapse-remaining-rooms.json"));
            int made=0;
            foreach(string path in paths.paths)
            {
                var input=JsonUtility.FromJson<RemainingRoom>(File.ReadAllText(path));string key=input.sourceRoom.Replace('/','_');string scenePath=RemainingScene(key),configPath=RemainingConfig(key);
                if(File.Exists(scenePath))continue;
                bool between=key=="forest_1399359012";
                if(between)
                {
                    if(!AssetDatabase.CopyAsset(FlowerScene("1399359012"),scenePath)||!AssetDatabase.CopyAsset(FlowerConfig("1399359012"),configPath))throw new IOException("Copy original flower room failed");
                    var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(configPath));
                    using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue=Path.GetFileNameWithoutExtension(scenePath);so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(config);
                }
                else PrepareDandelionRoom(path,scenePath,configPath);
                string previous=EditorSceneManager.GetActiveScene().path;
                try
                {
                    var scene=EditorSceneManager.OpenScene(scenePath);
                    new GameObject("WindwardPlayerOccupancyPolicy").AddComponent<WindwardPlayerOccupancyLayer>();
                    foreach(var item in sources.items.Where(i=>i.room==input.sourceRoom))PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CollapseSourcePrefab(item.id))),scene);
                    foreach(var p in input.platforms)
                    {
                        var g=new GameObject(p.id);g.transform.position=p.worldOrigin;var c=g.AddComponent<BoxCollider2D>();c.size=new Vector2(1,.3f);c.offset=new Vector2(0,.35f);c.usedByEffector=true;
                        var e=g.AddComponent<PlatformEffector2D>();e.useColliderMask=true;e.colliderMask=~0;e.useOneWay=true;e.useOneWayGrouping=false;e.surfaceArc=179.5f;e.sideArc=1;e.useSideBounce=false;e.useSideFriction=false;
                    }
                    foreach(var m in input.mushrooms)
                    {
                        string variant=m.up?"Up":m.direction>0?"Right":"Left";
                        var g=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/Mushrooms/WindwardMushroom"+variant+".prefab")),scene);
                        g.name=m.id;g.transform.position=m.position;g.transform.rotation=Quaternion.Euler(0,0,m.angle);g.transform.localScale=m.scale;
                        var c=g.GetComponent<BoxCollider2D>();c.size=m.size;c.offset=m.offset;
                        g.GetComponent<SpriteRenderer>().drawMode=SpriteDrawMode.Simple;
                        var spring=g.GetComponent<WindwardMushroom>();spring.Configure(m.id,m.up,m.direction,m.upSpeed,m.sideX,m.sideY,m.frames);spring.ConfigureTail(MushroomLegacyTail);spring.enabled=m.enabled;g.SetActive(m.active);
                        foreach(var component in g.GetComponents<Component>())PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                    }
                    if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");made++;
                }
                finally{EditorSceneManager.OpenScene(previous);}
            }
            return "Created "+made+" protected original room candidates; no carrier substitution or runtime acceptance";
        }
        private static async UniTask RemainingCollapseRoute(string key,int index,Vector2 start,bool walk=false,bool chain=false,bool betweenCombo=false)
        {
            var p=await Enter(RemainingScene(key),RemainingConfig(key),true,start);
            var roots=p.gameObject.scene.GetRootGameObjects();
            var platform=roots.Select(g=>g.GetComponent<CollapsingPlatform2D>()).Where(c=>c!=null).OrderBy(c=>c.transform.position.x).ElementAt(index);
            var views=platform.GetComponentsInChildren<WindwardCollapsePresentation>();
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\tground\tphase\taudio"};
            double rt=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            bool bounce=key=="forest_828152402";int launched=0;
            bool highSticker=key=="forest_754588450" && index==1;
            int lowerLaunched=0;
            var flowerCounts=new System.Collections.Generic.Dictionary<string,int>();
            if(betweenCombo)
            {
                roots.Select(g=>g.GetComponent<WindwardMushroom>()).Single(m=>m!=null).Launched+=_=>launched++;
                foreach(var flower in roots.Select(g=>g.GetComponent<WindwardDandelion>()).Where(f=>f!=null))
                {
                    var captured=flower;flowerCounts[captured.name]=0;
                    captured.Launched+=_=>{flowerCounts[captured.name]++;Evidence.Add("OBS between flower="+captured.name+" pos="+p.transform.position);};
                }
            }
            if(highSticker)roots.Select(g=>g.GetComponent<WindwardMushroom>()).Single(m=>m!=null && Mathf.Abs(m.transform.position.x-110)<.01f).Launched+=_=>lowerLaunched++;
            if(bounce)roots.Select(g=>g.GetComponent<WindwardMushroom>()).Single(m=>m!=null && Mathf.Abs(m.transform.position.x-126)<.01f).Launched+=_=>launched++;
            if(highSticker)roots.Select(g=>g.GetComponent<WindwardMushroom>()).Single(m=>m!=null && Mathf.Abs(m.transform.position.x-116)<.01f).Launched+=_=>launched++;
            async UniTask MoveTo(float target,bool jump,Func<bool> finish,string label)
            {
                Keys();await UniTask.Delay(60);
                double deadline=Time.realtimeSinceStartupAsDouble+8;
                bool airborne=!jump;
                while(true)
                {
                    var v=p.Context.Motor.Velocity;
                    if(!p.Context.JumpWindow.HasGroundSupport)airborne=true;
                    if(airborne && finish())break;
                    float error=target-(p.transform.position.x+v.x*Mathf.Abs(v.x)/120f);
                    if(error>.1f){if(jump)Keys(Key.D,Key.Space);else Keys(Key.D);}
                    else if(error<-.1f){if(jump)Keys(Key.A,Key.Space);else Keys(Key.A);}
                    else {if(jump)Keys(Key.Space);else Keys();}
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{p.Context.JumpWindow.HasGroundSupport}\t{platform.Phase}\t{views.Sum(x=>x.AudibleEventCount)}"));
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" pos="+p.transform.position+" state="+p.CurrentStateId+" phase="+platform.Phase);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
                Keys();Evidence.Add("OBS "+label+" pos="+p.transform.position);
            }
            try
            {
                Check(platform.Phase==CollapsingPlatformPhase.Ready,"original platform ready from original ledge start");
                if(bounce)await MoveTo(125.7f,true,()=>launched==1,"original side mushroom trigger");
                if(highSticker)
                {
                    await MoveTo(110f,true,()=>lowerLaunched==1,"original lower mushroom trigger");
                    await MoveTo(116f,false,()=>launched==1,"original upper mushroom trigger");
                    await MoveTo(109.5f,false,()=>p.transform.position.y>92 && p.Context.Motor.Velocity.y<2,"upper mushroom apex toward platform");
                    var session=p.GetComponent<WindwardFlagActor>().Session;
                    Keys(Key.D,Key.J);
                    await Wait(()=>session.InAction && session.ActionElapsed>=.06f,"air wave preparation facing right",2);
                    Keys(Key.A);
                }
                await MoveTo(platform.transform.position.x,!walk && !bounce,()=>platform.Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.transform.position.x-platform.transform.position.x)<.6f,"keyboard original platform landing");
                if(betweenCombo)
                {
                    await Wait(()=>platform.Phase==CollapsingPlatformPhase.Hidden,"between platform collapse",2);
                    await Wait(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y<121,"between original lower floor",4);
                    await MoveTo(252.4f,false,()=>p.transform.position.x>252.2f && p.Context.JumpWindow.HasGroundSupport,"clear original mushroom wall underside");
                    await MoveTo(251.8f,true,()=>launched==1,"between original side mushroom accepted");
                    await MoveTo(260f,false,()=>flowerCounts.Values.Sum()>0,"between original flower relay");
                    await MoveTo(260f,false,()=>p.transform.position.y>126 && p.Context.Motor.Velocity.y<2,"between side flower apex");
                    var flag=p.GetComponent<WindwardFlagActor>().Session;
                    Keys(Key.A,Key.J);await Wait(()=>flag.InAction && flag.ActionElapsed>=.06f,"between left-facing air wave",2);Keys(Key.D);
                    await MoveTo(260f,false,()=>flowerCounts.Values.Sum()==2,"between upper flower relay");
                    await MoveTo(260f,false,()=>p.transform.position.y>129 && p.Context.Motor.Velocity.y<2,"between upper flower side apex");
                    Keys(Key.D,Key.J);await Wait(()=>flag.InAction && flag.ActionElapsed>=.06f,"between second right-facing air wave",2);Keys(Key.D);
                    await MoveTo(260f,false,()=>p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.transform.position.x-260)<.8f && Mathf.Abs(p.transform.position.y-123.65f)<.25f,"between original flower pedestal landing");
                    Check(flag.GeneratedCount==2 && flag.SoundCount==2,"between follow-up own wind and audio twice");
                    Check(launched==1,"between original mushroom accepted once");
                    Check(flowerCounts.Values.Sum()>0 && flowerCounts.Values.All(n=>n<=1),"between real flowers accepted without duplicate source");
                }
                else if(key=="forest_754588450" && index==0)
                {
                    await Wait(()=>platform.Phase==CollapsingPlatformPhase.Hidden,"let original platform collapse",2);
                    await Wait(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y<83,"land on original lower one-way support",4);
                    Evidence.Add("OBS original lower support landing="+p.transform.position);
                }
                else if(highSticker)
                {
                    if(chain)
                    {
                        await MoveTo(100.5f,true,()=>p.transform.position.x<105 && p.Context.Motor.Velocity.y<2,"high platform jump toward original divider top");
                        var flag=p.GetComponent<WindwardFlagActor>().Session;
                        Keys(Key.D,Key.J);await Wait(()=>flag.InAction && flag.ActionElapsed>=.06f,"divider crossing air wave preparation",2);Keys(Key.A);
                        await MoveTo(100.5f,false,()=>p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.transform.position.y-94.65f)<.25f,"original divider top landing");
                    }
                    else await MoveTo(start.x,true,()=>p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.transform.position.x-start.x)<.8f && Mathf.Abs(p.transform.position.y-start.y)<.25f,"keyboard return to original lower ledge");
                    Check(launched==1,"original upper mushroom accepted once");
                }
                else await MoveTo(start.x,true,()=>p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.transform.position.x-start.x)<.8f && Mathf.Abs(p.transform.position.y-start.y)<.25f,"keyboard return to original ledge");
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"original platform recovers",5);
                Check(views.Sum(x=>x.AudibleEventCount)==1,"one original audible collapse event");
                Check(platform.GetComponent<BoxCollider2D>().enabled,"original platform solid restored");
                if(chain)
                {
                    Check(highSticker,"chain is restricted to original sticker room");
                    Check(lowerLaunched==1 && launched==1,"both original mushrooms accepted once before second platform");
                    var low=roots.Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null && c!=platform);
                    var flag=p.GetComponent<WindwardFlagActor>().Session;
                    await MoveTo(low.transform.position.x,false,()=>low.Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.transform.position.x-low.transform.position.x)<.6f,"continuous second original platform landing");
                    Check(flag.GeneratedCount==2 && flag.SoundCount==2,"two real air waves across continuous chain");
                    await Wait(()=>low.Phase==CollapsingPlatformPhase.Hidden,"second original platform collapses",2);
                    await Wait(()=>p.Context.JumpWindow.HasGroundSupport && p.transform.position.y<83,"chain ends on original one-way support",4);
                    Evidence.Add("OBS chain final support="+p.transform.position);
                    await Wait(()=>low.Phase==CollapsingPlatformPhase.Ready,"second original platform recovers",5);
                    Check(low.GetComponentsInChildren<WindwardCollapsePresentation>().Sum(x=>x.AudibleEventCount)==1 && low.GetComponent<BoxCollider2D>().enabled,"second original platform audio once and solid restored");
                }
                if(bounce)Check(launched==1,"original side mushroom accepted exactly once");
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime}; synthetic keyboard, no motor placement; local original ledge return only; key={key}; index={index}; P01/P04 not signed"));
            }
            finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("remaining-"+key+"-"+index+(chain?"-chain":"")+(betweenCombo?"-combo":""))+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
