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
        private const string COLLAPSE_ROOM="Assets/Game/Development/Windward/WindwardCollapseCrossroad.unity";
        private const string COLLAPSE_CONFIG="Assets/Game/Development/Windward/WindwardCollapseCrossroadConfig.asset";
        private const string COLLAPSE_EXIT_ROOM="Assets/Game/Development/Windward/WindwardCollapseCrossroadExit.unity";
        private const string COLLAPSE_EXIT_CONFIG="Assets/Game/Development/Windward/WindwardCollapseCrossroadExitConfig.asset";
        public static string PrepareCollapseExitRoom()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseRoom.PrepareCollapseExitRoom");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit scene required");
            if(!File.Exists(COLLAPSE_EXIT_CONFIG))
            {
                if(!AssetDatabase.CopyAsset(COLLAPSE_CONFIG,COLLAPSE_EXIT_CONFIG))throw new IOException("Config copy failed");
                var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(COLLAPSE_EXIT_CONFIG));
                config.Configure(config.Graph,new Vector2(239,162));
                using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue="WindwardCollapseCrossroadExit";so.ApplyModifiedPropertiesWithoutUndo();}
                AssetDatabase.SaveAssetIfDirty(config);
            }
            if(File.Exists(COLLAPSE_EXIT_ROOM))return "Existing exit scene preserved; paired config ready";
            string previous=EditorSceneManager.GetActiveScene().path;
            if(!AssetDatabase.CopyAsset(COLLAPSE_ROOM,COLLAPSE_EXIT_ROOM))throw new IOException("Scene copy failed");
            try
            {
                var scene=EditorSceneManager.OpenScene(COLLAPSE_EXIT_ROOM);
                var input=JsonUtility.FromJson<DandelionRoomData>(File.ReadAllText("Migration/Mountain/s3-dandelion-original-room.json"));
                var white=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/S2/WindWhite.png"));
                foreach(var b in input.boxes)
                {
                    var g=new GameObject("SourceAdjacentPlatformlessGrid");g.transform.position=new Vector3(b.x,b.y);
                    g.AddComponent<BoxCollider2D>().size=new Vector2(b.w,b.h);
                    var v=g.AddComponent<SpriteRenderer>();v.sprite=white;v.drawMode=SpriteDrawMode.Sliced;v.size=new Vector2(b.w,b.h);v.color=new Color(.3f,.45f,.35f);
                }
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Scene save failed");
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return "Independent candidate: unchanged Crossroad plus all 40 adjacent original collision boxes; no adjacent mechanism/full route claim";
        }
        public static string PrepareCollapseRoom()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseRoom.PrepareCollapseRoom");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Saved Edit scene required");
            int layer=LayerMask.NameToLayer("WindwardPlayer");
            if(layer<0 || Physics2D.GetIgnoreLayerCollision(layer,0)) throw new InvalidOperationException("Player/terrain layer unavailable or ignored");
            if(!File.Exists(COLLAPSE_ROOM))
            {
                string previous=EditorSceneManager.GetActiveScene().path;
                if(!AssetDatabase.CopyAsset(FlowerScene("1658144489"),COLLAPSE_ROOM))throw new IOException("Scene copy failed");
                try
                {
                    var scene=EditorSceneManager.OpenScene(COLLAPSE_ROOM);
                    new GameObject("WindwardPlayerOccupancyPolicy").AddComponent<WindwardPlayerOccupancyLayer>();
                    var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(COLLAPSE_PREFAB)),scene);
                    go.name="forest/84070461/collapsing-platform-2576857570966069325";
                    go.transform.position=new Vector3(231.5f,144.25f);
                    using(var so=new SerializedObject(go.GetComponent<CollapsingPlatform2D>()))
                    {
                        so.FindProperty("_stableId").stringValue=go.name;
                        so.FindProperty("_occupants").intValue=1<<layer;
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    if(!EditorSceneManager.SaveScene(scene))throw new IOException("Scene save failed");
                }
                finally{EditorSceneManager.OpenScene(previous);}
            }
            if(!File.Exists(COLLAPSE_CONFIG))
            {
                if(!AssetDatabase.CopyAsset(FlowerConfig("1658144489"),COLLAPSE_CONFIG))throw new IOException("Config copy failed");
                var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(COLLAPSE_CONFIG));
                config.Configure(config.Graph,new Vector2(231.5f,147));
                using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue="WindwardCollapseCrossroad";so.ApplyModifiedPropertiesWithoutUndo();}
                AssetDatabase.SaveAssetIfDirty(config);
            }
            return "First source platform at 231.5,144.25; source width3; occupancy layer="+layer+"; second width2 platform remains pending";
        }
        public static string PrepareSecondCollapseRoomPlatform()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseRoom.PrepareSecondCollapseRoomPlatform");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit scene required");
            const string prefab="Assets/Game/Development/Windward/WindwardCollapseTwoTileCandidate.prefab";
            if(!File.Exists(prefab))
            {
                var root=PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(COLLAPSE_PREFAB));
                try
                {
                    root.GetComponent<BoxCollider2D>().size=new Vector2(2,1);
                    using(var so=new SerializedObject(root.GetComponent<CollapsingPlatform2D>()))
                    {
                        ((BoxCollider2D)so.FindProperty("_standingProbe").objectReferenceValue).size=new Vector2(1.9f,.16f);
                        ((BoxCollider2D)so.FindProperty("_clearanceProbe").objectReferenceValue).size=new Vector2(2.04f,1.04f);
                    }
                    UnityEngine.Object.DestroyImmediate(root.transform.Find("OriginalTile0").gameObject);
                    root.transform.Find("OriginalTile-1").localPosition=new Vector3(-.5f,0);
                    root.transform.Find("OriginalTile1").localPosition=new Vector3(.5f,0);
                    PrefabUtility.SaveAsPrefabAsset(root,prefab);
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            string previous=EditorSceneManager.GetActiveScene().path;
            try
            {
                var scene=EditorSceneManager.OpenScene(COLLAPSE_ROOM);
                const string id="forest/755032477/collapsing-platform-3726028958213126783";
                if(!scene.GetRootGameObjects().Any(g=>g.name==id))
                {
                    var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(prefab)),scene);
                    go.name=id;go.transform.position=new Vector3(237,158.25f);
                    using(var so=new SerializedObject(go.GetComponent<CollapsingPlatform2D>()))
                    {
                        so.FindProperty("_stableId").stringValue=id;so.FindProperty("_occupants").intValue=1<<LayerMask.NameToLayer("WindwardPlayer");so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    if(!EditorSceneManager.SaveScene(scene))throw new IOException("Scene save failed");
                }
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return "Second original 2x1 at 237,158.25; two visual anchors +/-0.5, original sound volumes retained";
        }
        private static async UniTask CollapseContinuousRoute(bool serialExit=false)
        {
            var p=await Enter(serialExit?COLLAPSE_EXIT_ROOM:COLLAPSE_ROOM,serialExit?COLLAPSE_EXIT_CONFIG:COLLAPSE_CONFIG,true,serialExit?new Vector2(239,162):new Vector2(240,148));
            var platform=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null && c.StableId.StartsWith("forest/84070461/"));
            var rows=new System.Collections.Generic.List<string>{PROBE_HEADER};
            var target=p.GetComponent<PlayerLaunchTarget2D>();
            double start=p.Context.MotionTrace.Time, rt=Time.realtimeSinceStartupAsDouble;
            int frame=Time.frameCount;
            async UniTask Until(Func<bool> condition,string label,float seconds=5)
            {
                double deadline=Time.realtimeSinceStartupAsDouble+seconds;
                while(!condition())
                {
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" pos="+p.transform.position+" phase="+platform.Phase);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    rows.Add(ProbeRow(p,target,start));
                }
                Evidence.Add("OBS continuous route "+label+" pos="+p.transform.position);
            }
            try
            {
                if(serialExit)
                {
                    var upper=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null && c.StableId.StartsWith("forest/755032477/"));
                    Check(p.Context.JumpWindow.HasGroundSupport && p.transform.position.y>161,"diagnostic entry on original upper static ledge");
                    Keys(Key.A);await Until(()=>p.transform.position.x<237.7f,"walk into upper platform shaft");Keys();
                    await Until(()=>upper.Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport,"stand on second source platform");
                    await Until(()=>upper.Phase==CollapsingPlatformPhase.Hidden,"upper platform collapses under player");
                    Keys(Key.A);await Until(()=>p.transform.position.x<232.3f,"descend toward first source platform");Keys();
                }
                else
                {
                Check(p.transform.position.x>238 && p.transform.position.y>147,"diagnostic entry grounded on original right ledge");
                Keys(Key.A);
                await Until(()=>p.transform.position.x<238.2f,"run to original ledge edge below ceiling");
                Keys(Key.A,Key.Space);
                await Until(()=>p.transform.position.x<232.3f,"left jump reaches source platform");
                Keys();
                }
                await Until(()=>platform.Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport,"real standing on source collapse platform");
                Keys(Key.D,Key.Space);
                await Until(()=>!p.Context.JumpWindow.HasGroundSupport,"jump leaves countdown platform");
                await Until(()=>p.CurrentStateId=="wall-slide","return jump contacts original ledge wall");
                Keys(Key.D);
                await UniTask.Delay(60);
                Keys(Key.D,Key.Space);
                await Until(()=>p.GetComponent<EntityMotor2D>().Velocity.y>5,"wall jump climbs original ledge");
                await Until(()=>p.transform.position.x>238.5f,"right jump reaches original ledge");
                Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport,"return landing on original terrain");
                Check(p.transform.position.y>147 && p.transform.position.y<149,"returned to original ledge height");
                await Until(()=>platform.Phase==CollapsingPlatformPhase.Ready,"platform recovers after route");
                if(serialExit)
                {
                    Keys(Key.D);await Until(()=>p.transform.position.x>245,"cross original lower right opening into adjacent room");Keys();
                    await Until(()=>p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.GetComponent<EntityMotor2D>().Velocity.x)<.05f,"stop grounded beyond Crossroad boundary on adjacent original terrain");
                    Check(p.transform.position.x>243 && p.transform.position.y>147 && p.transform.position.y<149,"original exit geometry crossed without falling out of isolated map");
                    var both=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<CollapsingPlatform2D>()).Where(c=>c!=null).ToArray();
                    Check(both.Length==2 && both.All(c=>c.Phase==CollapsingPlatformPhase.Ready && c.GetComponent<BoxCollider2D>().enabled),"both original platforms recover after continuous route");
                    Check(both.All(c=>c.GetComponentsInChildren<WindwardCollapsePresentation>().Sum(v=>v.AudibleEventCount)==1),"each source platform produces one audible event during serial route");
                }
                Evidence.Add(FormattableString.Invariant($"OBS keyboard-only continuous segment; diagnostic entry only; no motor placement; targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime:F7}; lower geometric exit verified={serialExit}; not checkpoint-to-exit, ascending route, or level transition signoff"));
            }
            finally
            {
                Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(serialExit?"collapse-serial-exit":"collapse-continuous-route")+".tsv",rows);
                await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }
        private static async UniTask CollapseOriginalRoomLayers(bool second = false)
        {
            var p=await Enter(COLLAPSE_ROOM,COLLAPSE_CONFIG,false);
            var platform=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null && c.StableId.StartsWith(second?"forest/755032477/":"forest/84070461/"));
            var original=second?new Vector3(237,158.25f):new Vector3(231.5f,144.25f);
            var solid=platform.GetComponent<BoxCollider2D>();
            var motor=p.GetComponent<EntityMotor2D>();
            try
            {
                await Wait(()=>p.Context.Sensors.Shape.gameObject.layer==LayerMask.NameToLayer("WindwardPlayer"),"scene policy assigns player occupancy layer");
                Check(!Physics2D.GetIgnoreLayerCollision(8,0),"player terrain collision pair remains enabled");
                motor.Freeze();try{motor.Apply(new Vector2(215.5f,147),Vector2.zero,p.Context.Feel.GravityScale);}finally{motor.Resume();}
                await Wait(()=>p.Context.JumpWindow.HasGroundSupport,"original static terrain still supports player");
                Keys(Key.Space);await Wait(()=>!p.Context.JumpWindow.HasGroundSupport && motor.Velocity.y>5,"ordinary jump works on original terrain");Keys();
                await Wait(()=>p.Context.JumpWindow.HasGroundSupport,"ordinary jump lands on original terrain");
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"original platform clear before test");
                motor.Freeze();try{motor.Apply((Vector2)original+Vector2.up*1.75f,Vector2.zero,p.Context.Feel.GravityScale);}finally{motor.Resume();}
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport,"original platform real standing with filtered occupancy");
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Hidden,"original platform collapses",2);
                await Wait(()=>p.Context.Sensors.Shape.bounds.max.y<platform.transform.position.y-.55f,"real player clears collapsed source volume",2);
                // A terrain-layer diagnostic overlapping the recovery volume must not impersonate an actor.
                var terrain=new GameObject("DiagnosticTerrainNotOccupant");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(terrain,p.gameObject.scene);
                terrain.transform.position=platform.transform.position+Vector3.right*(second?.75f:1.25f);terrain.AddComponent<BoxCollider2D>().size=Vector2.one*.1f;
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"terrain-layer overlap does not block recovery",4);
                Check(solid.enabled && platform.transform.position==original && solid.size==new Vector2(second?2:3,1),"source platform recovers at unchanged position and size");
                if(second)
                {
                    var views=platform.GetComponentsInChildren<WindwardCollapsePresentation>();
                    Check(views.Length==2 && views.Sum(v=>v.AudibleEventCount)==1,"original two-tile platform one audible collapse event");
                }
                terrain.SetActive(false);
                Evidence.Add("OBS original Crossroad collapse platform="+platform.StableId+"; player layer8 terrain0; matrix unchanged; diagnostic motor placements and diagnostic terrain; no full route or carrier signoff");
            }
            finally {Keys();await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
