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
        private const string FLYING_COLLAPSE="Assets/Game/Development/Windward/WindwardCollapseFlying.unity";
        private const string FLYING_COLLAPSE_CONFIG="Assets/Game/Development/Windward/WindwardCollapseFlyingConfig.asset";
        [Serializable] private sealed class FlyingAudioData { public FlyingAudioTile[] tiles; }
        [Serializable] private sealed class FlyingAudioTile { public int offset; public float volume,pitch; public string clip; public bool audioAbsent; }
        public static string BindFlyingCollapseAudio()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
            string previous=EditorSceneManager.GetActiveScene().path;
            try
            {
                var scene=EditorSceneManager.OpenScene(FLYING_COLLAPSE);
                var platform=scene.GetRootGameObjects().Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null);
                var input=JsonUtility.FromJson<FlyingAudioData>(File.ReadAllText("Migration/Mountain/s3-collapse-flying-audio.json"));
                foreach(var tile in input.tiles)
                {
                    var audio=platform.transform.Find("OriginalTile"+tile.offset).GetComponentInChildren<AudioSource>();
                    audio.volume=tile.volume;audio.pitch=tile.pitch;audio.playOnAwake=false;
                    audio.clip=tile.audioAbsent?null:AssetDatabase.LoadAssetAtPath<AudioClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath(tile.clip)));
                    audio.enabled=!tile.audioAbsent;
                    if(!tile.audioAbsent && audio.clip==null)throw new InvalidOperationException("Missing source audio");
                    PrefabUtility.RecordPrefabInstancePropertyModifications(audio);
                }
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return "Seven effective audio mappings saved; four absent sources disabled with null clips; only offset -1 audible";
        }
        private static async UniTask CollapseFlyingEdge(int side,bool early=false,bool route=false)
        {
            var p=await Enter(FLYING_COLLAPSE,FLYING_COLLAPSE_CONFIG,true,route?new Vector2(137.5f,92):new Vector2(140.5f,83.7f));
            var roots=p.gameObject.scene.GetRootGameObjects();
            var platform=roots.Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null);
            var solid=platform.GetComponent<BoxCollider2D>();var motor=p.GetComponent<EntityMotor2D>();
            var views=platform.GetComponentsInChildren<WindwardCollapsePresentation>();
            int soundBefore=views.Sum(v=>v.AudibleEventCount);
            double rt=Time.realtimeSinceStartupAsDouble;int frame=Time.frameCount;
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\tphase\tremaining\tground\taudioEvents"};
            async UniTask Until(Func<bool> predicate,string label,float seconds=5)
            {
                double end=Time.realtimeSinceStartupAsDouble+seconds;
                while(!predicate())
                {
                    var v=motor.Velocity;
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{platform.Phase}\t{platform.RemainingSeconds:F5}\t{p.Context.JumpWindow.HasGroundSupport}\t{views.Sum(a=>a.AudibleEventCount)}"));
                    if(Time.realtimeSinceStartupAsDouble>end)throw new TimeoutException(label+" pos="+p.transform.position+" phase="+platform.Phase);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                }
                Evidence.Add("OBS "+label+" pos="+p.transform.position+" phase="+platform.Phase);
            }
            try
            {
                Check(views.Length==7 && views.Count(v=>v.GetComponent<AudioSource>().clip!=null)==3,"seven visual anchors, exactly three original audio sources");
                var audible=views.Single(v=>v.GetComponent<AudioSource>().volume>0);
                Check(Mathf.Approximately(audible.transform.position.x,141.5f) && audible.GetComponent<AudioSource>().pitch==.8f,"original audible tile position and pitch");
                await Until(()=>platform.Phase==CollapsingPlatformPhase.Ready,"platform initially ready");
                if(route)
                {
                    Check(p.transform.position.x<139 && p.transform.position.y>91,"original left ledge start");
                    Evidence.Add("SCOPE continuous synthetic keyboard from original left ledge; no motor placement; not full carrier route");
                    Keys(Key.D);await Until(()=>p.transform.position.x>139.7f,"walk off original ledge toward collapse");Keys();
                }
                else
                {
                    float x=side<0?139.5f:145.5f;
                    motor.Freeze();try{motor.Apply(new Vector2(x,91.3f),Vector2.zero,p.Context.Feel.GravityScale);}finally{motor.Resume();}
                    Evidence.Add("SCOPE edge diagnostic placement side="+side+" early="+early);
                }
                await Until(()=>platform.Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport,"edge real standing");
                double countingAt=Time.timeAsDouble;
                if(early){Keys(Key.Space);await Until(()=>!p.Context.JumpWindow.HasGroundSupport,"jump leaves before countdown");Keys();}
                await Until(()=>platform.Phase==CollapsingPlatformPhase.Hidden,"collapse after standing or early leave",2);
                double elapsed=Time.timeAsDouble-countingAt;
                if(early)Check(elapsed<.5,"early leave collapses before full 40/60 countdown");
                Check(!solid.enabled,"collapse solid disabled");
                await Until(()=>p.Context.Sensors.Shape.bounds.max.y<88.7f,"player clears original platform volume",5);
                await Until(()=>platform.Phase==CollapsingPlatformPhase.Ready,"recover after original delay",4);
                Check(solid.enabled && solid.size==new Vector2(7,1),"original platform restored");
                Check(views.Sum(v=>v.AudibleEventCount)-soundBefore==1,"one audible original animation event per collapse");
                Check(roots.SelectMany(g=>g.GetComponents<BoxCollider2D>()).Where(c=>c.name=="SourceMantisSecretGrid").All(c=>c.enabled),"original terrain still solid");
                await Until(()=>p.Context.JumpWindow.HasGroundSupport,"land on original lower support");
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime} collapseElapsed={elapsed:F4}; input=synthetic keyboard; route={route}; audio event only, listening pending"));
            }
            finally
            {
                Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("flying-"+side+"-"+early+"-"+route)+".tsv",rows);
                await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }
        public static string PrepareFlyingCollapse()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseFlying.PrepareFlyingCollapse");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
            if(File.Exists(FLYING_COLLAPSE))throw new InvalidOperationException("Existing candidate protected");
            string previous=EditorSceneManager.GetActiveScene().path;
            if(!AssetDatabase.CopyAsset(MantisSecretScene("237546509"),FLYING_COLLAPSE))throw new IOException("Scene copy failed");
            try
            {
                var scene=EditorSceneManager.OpenScene(FLYING_COLLAPSE);
                int layer=LayerMask.NameToLayer("WindwardPlayer");
                if(layer<0 || Physics2D.GetIgnoreLayerCollision(layer,0))throw new InvalidOperationException("Occupancy layer incompatible");
                new GameObject("WindwardPlayerOccupancyPolicy").AddComponent<WindwardPlayerOccupancyLayer>();
                var go=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(COLLAPSE_PREFAB)),scene);
                go.name="forest/177000620/collapsing-platform-2576857570966069325";go.transform.position=new Vector3(142.5f,89.25f);
                go.GetComponent<BoxCollider2D>().size=new Vector2(7,1);
                using(var so=new SerializedObject(go.GetComponent<CollapsingPlatform2D>()))
                {
                    so.FindProperty("_stableId").stringValue=go.name;so.FindProperty("_occupants").intValue=1<<layer;
                    ((BoxCollider2D)so.FindProperty("_standingProbe").objectReferenceValue).size=new Vector2(6.9f,.16f);
                    ((BoxCollider2D)so.FindProperty("_clearanceProbe").objectReferenceValue).size=new Vector2(7.04f,1.04f);
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                for(int i=-3;i<=3;i++)
                {
                    if(i>=-1 && i<=1)continue;
                    var tile=UnityEngine.Object.Instantiate(go.transform.Find("OriginalTile0").gameObject,go.transform);
                    tile.name="OriginalTile"+i;tile.transform.localPosition=new Vector3(i,0);
                }
                // Physics candidate only: original per-instance audio overrides still require mapping.
                foreach(var audio in go.GetComponentsInChildren<AudioSource>())audio.volume=0;
                PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
                foreach(var component in go.GetComponentsInChildren<Component>())if(component!=null)PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
                if(!AssetDatabase.CopyAsset(MantisSecretConfig("237546509"),FLYING_COLLAPSE_CONFIG))throw new IOException("Config copy failed");
                var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(FLYING_COLLAPSE_CONFIG));
                config.Configure(config.Graph,new Vector2(140.5f,91.3f));
                using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue="WindwardCollapseFlying";so.ApplyModifiedPropertiesWithoutUndo();}
                AssetDatabase.SaveAssetIfDirty(config);
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return "Independent original 7x1 platform physics candidate; diagnostic spawn, audio muted pending exact override mapping; no carrier route acceptance";
        }
        private static async UniTask CollapseFlyingLocal()
        {
            var p=await Enter(FLYING_COLLAPSE,FLYING_COLLAPSE_CONFIG,false,new Vector2(140.5f,91.3f));
            var roots=p.gameObject.scene.GetRootGameObjects();
            var platform=roots.Select(g=>g.GetComponent<CollapsingPlatform2D>()).Single(c=>c!=null);
            var solid=platform.GetComponent<BoxCollider2D>();
            var terrain=roots.SelectMany(g=>g.GetComponents<BoxCollider2D>()).Where(c=>c.name=="SourceMantisSecretGrid").ToArray();
            double start=Time.realtimeSinceStartupAsDouble;int frame=Time.frameCount;
            try
            {
                Check(terrain.Length==66,"66 original solid boxes retained");
                Check(platform.transform.position==new Vector3(142.5f,89.25f) && solid.size==new Vector2(7,1),"source 7x1 override retained");
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"platform clear after entry transition",4);
                var motor=p.GetComponent<EntityMotor2D>();
                motor.Freeze();try{motor.Apply(new Vector2(140.5f,91.3f),Vector2.zero,p.Context.Feel.GravityScale);}finally{motor.Resume();}
                Evidence.Add("SCOPE explicit diagnostic placement after formal entry; not a continuous keyboard route");
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Counting && p.Context.JumpWindow.HasGroundSupport,"formal diagnostic spawn lands on original platform",3);
                Evidence.Add("OBS standing="+p.transform.position+" remaining="+platform.RemainingSeconds);
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Hidden,"original 40/60 countdown collapses",2);
                Check(!solid.enabled,"collapse removes platform solid only");
                await Wait(()=>p.Context.Sensors.Shape.bounds.max.y<88.7f,"player clears original collapse volume",3);
                await Wait(()=>platform.Phase==CollapsingPlatformPhase.Ready,"original 120/60 recovery completes",4);
                Check(solid.enabled && terrain.All(c=>c.enabled),"platform recovery and static terrain retained");
                Check(platform.GetComponentsInChildren<WindwardCollapsePresentation>().Length==7,"seven original visual anchors present");
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-start):F3} fixedDt={Time.fixedDeltaTime}; explicit diagnostic placement; physics-only diagnostic; audio not asserted by this case; carrier route pending P01/P04"));
            }
            finally{Evidence.Add("OBS final pos="+p.transform.position+" phase="+platform.Phase+" solid="+solid.enabled+" layer="+p.Context.Sensors.Shape.gameObject.layer);Keys();await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
