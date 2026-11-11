using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private const string REST_SCENE="Assets/Game/Development/Windward/WindwardSecretRest.unity";
        private const string REST_CONFIG="Assets/Game/Development/Windward/WindwardSecretRestConfig.asset";
        private const string REST_DATA="Migration/Mountain/s3-secret-rest-room.json";
        [Serializable] private sealed class RestInput {public RestPlatform[] platforms;}
        [Serializable] private sealed class RestPlatform {public string id;public Vector3 worldOrigin;}
        public static string PrepareSecretRest()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardSecretRest.PrepareSecretRest");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
            if(File.Exists(REST_SCENE))return "Protected existing Rest candidate";
            PrepareDandelionRoom(REST_DATA,REST_SCENE,REST_CONFIG);
            string previous=EditorSceneManager.GetActiveScene().path;
            try
            {
                var scene=EditorSceneManager.OpenScene(REST_SCENE);
                foreach(var g in scene.GetRootGameObjects().Where(g=>g.name=="SourceDandelionRoomGrid"))g.name="SourceRestGrid";
                var input=JsonUtility.FromJson<RestInput>(File.ReadAllText(REST_DATA));
                foreach(var platform in input.platforms)
                {
                    var g=new GameObject(platform.id);g.transform.position=platform.worldOrigin;
                    var box=g.AddComponent<BoxCollider2D>();box.offset=new Vector2(0,.35f);box.size=new Vector2(1,.3f);box.usedByEffector=true;
                    var e=g.AddComponent<PlatformEffector2D>();e.useColliderMask=true;e.colliderMask=~0;e.useOneWay=true;e.useOneWayGrouping=false;e.surfaceArc=179.5f;e.useSideFriction=false;e.useSideBounce=false;e.sideArc=1;
                }
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/SecretWalls/forest_572031565_secret-wall-6758363641896236044.prefab"));
                if(prefab==null)throw new InvalidOperationException("Original Rest wall prefab missing");
                PrefabUtility.InstantiatePrefab(prefab,scene);
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Rest scene save failed");
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return "Rest candidate: 447 original solid cells / 58 boxes, six original one-way supports, 88 original secret visual cells; checkpoint business pending";
        }
        private static async UniTask SecretRestOneWay()
        {
            var p=await Enter(REST_SCENE,REST_CONFIG,true,new Vector2(228.5f,111.2f));
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tfeet\tvy\tground"};
            double start=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            async UniTask Until(Func<bool> condition,string label)
            {
                double deadline=Time.realtimeSinceStartupAsDouble+6;
                while(!condition())
                {
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{p.Context.Sensors.Shape.bounds.min.y:F5}\t{p.Context.Motor.Velocity.y:F5}\t{p.Context.JumpWindow.HasGroundSupport}"));
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" position="+p.transform.position);
                    await UniTask.Yield();
                }
                Evidence.Add("OBS Rest one-way "+label+" position="+p.transform.position+" feet="+p.Context.Sensors.Shape.bounds.min.y);
            }
            try
            {
                Check(Mathf.Abs(p.Context.Sensors.Shape.bounds.min.y-109.75f)<.05f,"diagnostic formal entry rests on original solid below upper support");
                Keys(Key.Space);
                await Until(()=>p.Context.Sensors.Shape.bounds.min.y>112.85f && p.Context.Motor.Velocity.y>0,"ordinary jump passes upward through original one-way support");
                Keys();await Until(()=>p.Context.JumpWindow.HasGroundSupport,"descending player lands on original upper support");
                Check(Mathf.Abs(p.Context.Sensors.Shape.bounds.min.y-112.75f)<.05f && Mathf.Abs(p.transform.position.x-228.5f)<.05f,"original one-way top supports real player at unchanged position");
                var box=p.gameObject.scene.GetRootGameObjects().Single(g=>g.name=="forest/572031565/tilemap-6271823671007955331/spawn-5,6,0");
                Check(box.GetComponent<BoxCollider2D>().enabled,"original support remains enabled after up/down traversal");
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-start):F3} fixedDt={Time.fixedDeltaTime}; synthetic keyboard; formal diagnostic spawn on original floor; no post-entry motor placement; one upper support tested"));
            }
            finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("secret-rest-oneway")+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask SecretRestRoute()
        {
            var p=await Enter(REST_SCENE,REST_CONFIG);
            var roots=p.gameObject.scene.GetRootGameObjects();
            var wall=roots.SelectMany(g=>g.GetComponentsInChildren<WindwardSecretWall>()).Single();
            var solids=roots.SelectMany(g=>g.GetComponentsInChildren<BoxCollider2D>()).Where(c=>c.name=="SourceRestGrid" || c.GetComponent<PlatformEffector2D>()!=null).ToArray();
            var before=solids.Select(c=>(c,c.enabled,c.size,c.offset,c.transform.position)).ToArray();
            var input=JsonUtility.FromJson<RestInput>(File.ReadAllText(REST_DATA));
            var supports=solids.Where(c=>c.GetComponent<PlatformEffector2D>()!=null).ToArray();
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\talpha"};
            double start=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            async UniTask Until(Func<bool> condition,string label)
            {
                double deadline=Time.realtimeSinceStartupAsDouble+8;
                while(!condition())
                {
                    var v=p.Context.Motor.Velocity;
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{wall.Alpha:F5}"));
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" position="+p.transform.position+" state="+p.CurrentStateId);
                    await UniTask.Yield();
                }
                Evidence.Add("OBS Rest "+label+" position="+p.transform.position);
            }
            try
            {
                Check(solids.Length==64 && supports.Length==6,"Rest includes 58 original solid boxes and six generated supports");
                Check(input.platforms.All(s=>supports.Any(c=>c.name==s.id && c.transform.position==s.worldOrigin && c.size==new Vector2(1,.3f) && c.offset==new Vector2(0,.35f) && c.usedByEffector)),"all original generated support positions and boxes match");
                Check(supports.All(c=>{var e=c.GetComponent<PlatformEffector2D>();return !c.isTrigger && e.useOneWay && !e.useOneWayGrouping && Mathf.Abs(e.surfaceArc-179.5f)<.001f && e.colliderMask==-1;}),"Rest original one-way effector policy retained");
                Check(!wall.Revealed && wall.Alpha==1,"Rest starts with opaque original visual");
                Keys(Key.D,Key.Space);await Until(()=>wall.Revealed,"jump from original left ground into secret");Keys();
                await UniTask.Delay(1200);
                Check(wall.Alpha==0 && wall.RevealCount==1,"Rest original one-second fade completes once");
                Check(before.All(s=>s.c!=null && s.c.enabled==s.enabled && s.c.size==s.size && s.c.offset==s.offset && s.c.transform.position==s.position),"all original Rest solid and one-way geometry unchanged by fade");
                await Until(()=>p.Context.JumpWindow.HasGroundSupport,"land on original Rest terrain after reveal");
                var session=p.GetComponent<WindwardFlagActor>().Session;
                Check(session.GeneratedCount==0,"Rest local route uses ordinary jump without substitute wind");
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-start):F3} fixedDt={Time.fixedDeltaTime}; synthetic keyboard; local original-ground start; not checkpoint restore"));
            }
            finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("secret-rest")+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}

