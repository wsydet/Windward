using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private const string DANDELION_PREFAB = "Assets/Game/Development/Windward/WindwardDandelionCandidate.prefab";
        private const string DANDELION_ROOM = "Assets/Game/Development/Windward/WindwardDandelionRoom.unity";
        private const string DANDELION_CONFIG = "Assets/Game/Development/Windward/WindwardDandelionRoomConfig.asset";
        [Serializable] private sealed class DandelionRoomData { public Vector2 spawn; public RouteBox[] boxes; public DandelionPlacement[] flowers; }
        [Serializable] private sealed class DandelionPlacement { public string id; public Vector3 position; }

        public static string PrepareDandelionRoom(string inputPath = "Migration/Mountain/s3-dandelion-original-room.json", string scenePath = DANDELION_ROOM, string configPath = DANDELION_CONFIG)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardDandelionRoom.PrepareDandelionRoom");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Saved edit scene required");
            var gate = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-tune-feel");
            if (gate != null) throw new InvalidOperationException(gate);
            var input = JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText(inputPath));
            if (!File.Exists(DANDELION_PREFAB))
            {
                var go = new GameObject("WindwardDandelionCandidate");
                try
                {
                    var shape = go.AddComponent<BoxCollider2D>(); shape.size = Vector2.one * 1.5f;
                    var child = new GameObject("WindProbe"); child.transform.SetParent(go.transform, false);
                    var probe = child.AddComponent<BoxCollider2D>(); probe.size = Vector2.one * 1.5f;
                    go.AddComponent<WindwardDandelion>().Configure("dandelion-candidate",shape,probe,MushroomLegacyTail);
                    // Old layer11 never collides with Player/ground/Machine. Keep both shapes
                    // triggers here: probe is detection geometry, never terrain or support.
                    var view = go.AddComponent<SpriteRenderer>();
                    view.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));
                    view.drawMode = SpriteDrawMode.Sliced; view.size = Vector2.one * 1.5f;
                    view.color = new Color(.9f,.75f,.3f,.5f);
                    PrefabUtility.SaveAsPrefabAsset(go,DANDELION_PREFAB);
                }
                finally { UnityEngine.Object.DestroyImmediate(go); }
            }
            if (!File.Exists(scenePath))
            {
                string previous = EditorSceneManager.GetActiveScene().path;
                if (!AssetDatabase.CopyAsset(S3_PROBE_SCENE,scenePath)) throw new IOException("Scene copy failed");
                try
                {
                    var scene = EditorSceneManager.OpenScene(scenePath);
                    var surfaces = scene.GetRootGameObjects().Where(g=>g.name.StartsWith("WhiteboxSurface")).ToArray();
                    int layer = surfaces.First().layer;
                    foreach (var g in surfaces) UnityEngine.Object.DestroyImmediate(g);
                    var white = AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));
                    foreach (var b in input.boxes)
                    {
                        var g = new GameObject("SourceDandelionRoomGrid") { layer=layer };
                        g.transform.position = new Vector3(b.x,b.y);
                        g.AddComponent<BoxCollider2D>().size = new Vector2(b.w,b.h);
                        var v = g.AddComponent<SpriteRenderer>(); v.sprite=white; v.drawMode=SpriteDrawMode.Sliced;
                        v.size=new Vector2(b.w,b.h); v.color=new Color(.3f,.45f,.35f);
                    }
                    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(DANDELION_PREFAB));
                    foreach(var f in input.flowers)
                    {
                        var g=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);
                        g.name=f.id; g.transform.position=f.position;
                        var boxes=g.GetComponentsInChildren<BoxCollider2D>();
                        g.GetComponent<WindwardDandelion>().Configure(f.id,boxes[0],boxes[1],MushroomLegacyTail);
                    }
                    if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Scene save failed");
                }
                finally { EditorSceneManager.OpenScene(previous); }
            }
            if (!File.Exists(configPath))
            {
                if(!AssetDatabase.CopyAsset(S3_PROBE_CONFIG,configPath)) throw new IOException("Config copy failed");
                var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(configPath));
                PlayerSchemeConversion.SelectScheme(config,AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WAVE_TRAJECTORY_SCHEME)),false);
                config.Configure(config.Graph,input.spawn);
                using var so=new SerializedObject(config); so.FindProperty("_scene").stringValue=Path.GetFileNameWithoutExtension(scenePath);
                so.ApplyModifiedProperties(); AssetDatabase.SaveAssetIfDirty(config);
            }
            return scenePath+" boxes="+input.boxes.Length+" flowers="+input.flowers.Length+"; existing assets preserved.";
        }

        private static async UniTask DandelionOriginalRoom(bool continueWave = false, bool occupancyLayer = false, bool collapseRoom=false)
        {
            var p=await Enter(collapseRoom?PLATFORMLESS_COLLAPSE:DANDELION_ROOM,collapseRoom?PLATFORMLESS_COLLAPSE_CONFIG:DANDELION_CONFIG);
            if(occupancyLayer)
            {
                var policy=new GameObject("DiagnosticOriginalRouteOccupancyPolicy");
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(policy,p.gameObject.scene);
                policy.AddComponent<WindwardPlayerOccupancyLayer>();
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                Check(p.Context.Sensors.Shape.gameObject.layer==LayerMask.NameToLayer("WindwardPlayer"),"original route uses player occupancy layer");
            }
            var flowers=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>())
                .Where(d=>d!=null).OrderBy(d=>d.transform.position.x).ToArray();
            var counts=new int[flowers.Length];
            var target=p.GetComponent<PlayerLaunchTarget2D>();
            var rows=new List<string>{PROBE_HEADER};
            double start=p.Context.MotionTrace.Time, rt=Time.realtimeSinceStartupAsDouble;
            int frame=Time.frameCount;
            for(int i=0;i<flowers.Length;i++)
            {
                int index=i;
                flowers[i].Launched += _ => {
                    counts[index]++;
                    Evidence.Add("OBS source dandelion accepted index="+index+" player="+p.transform.position+
                        " request="+flowers[index].RequestAt(p.transform.position.x).Velocity);
                };
            }
            async UniTask Until(Func<bool> condition,string label)
            {
                double deadline=Time.realtimeSinceStartupAsDouble+8,last=-1;
                while(!condition())
                {
                    if(Time.realtimeSinceStartupAsDouble>deadline) throw new TimeoutException(label+" pos="+p.transform.position);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    if(last==p.Context.MotionTrace.Time) continue;
                    last=p.Context.MotionTrace.Time; rows.Add(ProbeRow(p,target,start));
                }
            }
            try
            {
                Check(flowers.Length==2 && flowers[0].transform.position==new Vector3(258.5f,153.75f) &&
                    flowers[1].transform.position==new Vector3(265,153.75f), "original room flower positions unchanged");
                Check(flowers.All(d=>d.GetComponentsInChildren<BoxCollider2D>().All(c=>c.isTrigger)),
                    "source sensor cannot become solid ground/wall");
                Keys(Key.D);
                await Until(()=>p.transform.position.x>=251,"run to original ledge edge before jump");
                Keys(Key.D,Key.Space);
                await Until(()=>p.transform.position.x>=258.15f,"approach first flower");
                Keys();
                await Until(()=>counts[0]==1,"first source flower real trigger");
                Keys(Key.D);
                await Until(()=>p.transform.position.x>=264.65f,"cross to second flower");
                Keys();
                await Until(()=>counts[1]==1,"second source flower real trigger");
                Keys(Key.D);
                await Until(()=>p.CurrentStateId=="wall-slide","original right ledge wall reached");
                Check(p.Context.Wall.VerticalAvailable,"dandelion leaves first vertical wall jump available");
                Keys(Key.D,Key.Space);
                await Until(()=>p.Context.ExternalMotion.SelfVelocity.y>1,"real wall jump after dandelion");
                Keys(Key.D);
                await Until(()=>p.transform.position.x>=272,"approach original right ledge");
                Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport && p.CurrentStateId=="idle","right ledge stable landing");
                Check(p.transform.position.x>=271 && p.transform.position.x<=274 &&
                    Mathf.Abs(p.Context.Sensors.Shape.bounds.min.y-156.75f)<.15f,"original right ledge support");
                Check(counts.All(c=>c==1) && !p.Context.VerticalMotion.HasFlightPolicy,"two entries only and tail cleared");
                if(continueWave)
                {
                    var session=p.GetComponent<WindwardFlagActor>().Session;
                    Keys(Key.Space);
                    await Wait(()=>!p.Context.JumpWindow.HasGroundSupport && p.Context.ExternalMotion.SelfVelocity.y>5,"ordinary jump after original dandelion route");
                    Keys(Key.J);
                    await Wait(()=>session.InAction,"air wave after original route landing"); Keys();
                    await Wait(()=>session.GeneratedCount==1 && !session.InAction,"original route follow-up wave completes");
                    Check(session.SelfField!=null && session.SelfField.IsAlive && session.SoundCount==1,"route follow-up creates one live own wind and sound");
                    Check(counts.All(c=>c==1),"follow-up action does not spuriously relaunch distant flowers");
                }
                Evidence.Add(FormattableString.Invariant($"OBS original dandelion local route targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}"));
            }
            finally
            {
                Keys(); SaveShortTrace(p,"dandelion-original-room");
                File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("dandelion-original-room")+".tsv",rows);
                await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }

        private static async UniTask DandelionRoomWindPass(bool expireOccupied = false)
        {
            var p=await Enter(DANDELION_ROOM,DANDELION_CONFIG);
            var session=p.GetComponent<WindwardFlagActor>().Session;
            var flower=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<WindwardDandelion>())
                .Where(d=>d!=null).OrderBy(d=>d.transform.position.x).First();
            var field=Field(session,p,1,true);
            int accepted=0; flower.Launched+=_=>accepted++;
            double rt=Time.realtimeSinceStartupAsDouble; int frame=Time.frameCount;
            try
            {
                field.transform.position=flower.transform.position;
                field.GetComponent<BoxCollider2D>().size=Vector2.one*2;
                Physics2D.SyncTransforms();
                await Wait(()=>flower.InWind && !flower.LaunchEnabled,"original probe detects actual wind before arrival");
                Keys(Key.D);
                await Wait(()=>p.transform.position.x>=251,"wind pass edge run");
                Keys(Key.D,Key.Space);
                await Wait(()=>p.transform.position.x>=257.1f,"reach original wind-disabled flower");
                if(expireOccupied)
                {
                    await Wait(()=>flower.Occupied,"real player occupies original wind-disabled trigger");
                    field.Expire(); Physics2D.SyncTransforms(); flower.RefreshGate();
                    Check(!flower.InWind && flower.Occupied && !flower.LaunchEnabled,"original room wind expiry retains occupied gate");
                    await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                    Check(flower.GetComponentInChildren<Animator>().GetBool("isDis") && accepted==0,"original room occupied visual stays hidden without launch");
                }
                while(p.transform.position.x<260)
                {
                    if(Time.realtimeSinceStartupAsDouble-rt>10) throw new TimeoutException("wind probe passage "+p.transform.position);
                    Check(!p.Context.JumpWindow.HasGroundSupport && p.Context.ContactWall==0,
                        "original wind probe creates neither support nor wall");
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
                Keys();
                Check(accepted==0 && (expireOccupied || flower.InWind && !flower.LaunchEnabled),"crossed old probe volume without launch or obstacle");
                field.Expire();
                await Wait(()=>!flower.InWind && !flower.Occupied && flower.LaunchEnabled,"original flower restores after wind and occupant leave");
                Evidence.Add(FormattableString.Invariant($"OBS original probe passage targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}"));
            }
            finally
            {
                Keys(); if(field!=null) field.Expire();
                SaveShortTrace(p,"dandelion-room-wind-pass");
                await Leave(p,session.SelfField);
            }
        }
    }
}
