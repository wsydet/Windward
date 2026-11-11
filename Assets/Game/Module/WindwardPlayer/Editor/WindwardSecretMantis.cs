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
        private static string MantisSecretScene(string id)=>"Assets/Game/Development/Windward/WindwardSecretMantis"+id+".unity";
        private static string MantisSecretConfig(string id)=>"Assets/Game/Development/Windward/WindwardSecretMantis"+id+"Config.asset";
        private static string MantisSecretData(string id)=>"Migration/Mountain/s3-secret-mantis-"+id+".json";
        public static string PrepareSecretMantisRooms()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
            foreach(string id in new[]{"237546509","1128353692"})
            {
                string path=MantisSecretScene(id);
                if(File.Exists(path))continue;
                PrepareDandelionRoom(MantisSecretData(id),path,MantisSecretConfig(id));
                string previous=EditorSceneManager.GetActiveScene().path;
                try
                {
                    var scene=EditorSceneManager.OpenScene(path);
                    foreach(var g in scene.GetRootGameObjects().Where(g=>g.name=="SourceDandelionRoomGrid"))g.name="SourceMantisSecretGrid";
                    var input=JsonUtility.FromJson<RestInput>(File.ReadAllText(MantisSecretData(id)));
                    foreach(var platform in input.platforms)
                    {
                        var g=new GameObject(platform.id);g.transform.position=platform.worldOrigin;
                        var c=g.AddComponent<BoxCollider2D>();c.offset=new Vector2(0,.35f);c.size=new Vector2(1,.3f);c.usedByEffector=true;
                        var e=g.AddComponent<PlatformEffector2D>();e.useColliderMask=true;e.colliderMask=~0;e.useOneWay=true;e.useOneWayGrouping=false;e.surfaceArc=179.5f;e.sideArc=1;e.useSideFriction=false;e.useSideBounce=false;
                    }
                    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Development/Windward/SecretWalls/forest_"+id+"_secret-wall-6758363641896236044.prefab"));
                    if(prefab==null)throw new InvalidOperationException("Original wall missing "+id);
                    PrefabUtility.InstantiatePrefab(prefab,scene);
                    if(!EditorSceneManager.SaveScene(scene))throw new IOException("Mantis static candidate save failed");
                }
                finally{EditorSceneManager.OpenScene(previous);}
            }
            return "Two independent static original-wall candidates; no replacement carrier or full original solution acceptance";
        }
        private static async UniTask SecretMantisLocal(string id)
        {
            bool flying=id=="237546509";
            var p=await Enter(MantisSecretScene(id),MantisSecretConfig(id));
            var roots=p.gameObject.scene.GetRootGameObjects();
            var wall=roots.SelectMany(g=>g.GetComponentsInChildren<WindwardSecretWall>()).Single();
            var solids=roots.SelectMany(g=>g.GetComponentsInChildren<BoxCollider2D>()).Where(c=>c.name=="SourceMantisSecretGrid" || c.GetComponent<PlatformEffector2D>()!=null).ToArray();
            var before=solids.Select(c=>(c,c.enabled,c.size,c.offset,c.transform.position)).ToArray();
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\talpha"};
            double start=Time.realtimeSinceStartupAsDouble;int frame=Time.frameCount;
            async UniTask Until(Func<bool> condition,string label)
            {
                double deadline=Time.realtimeSinceStartupAsDouble+6;
                while(!condition())
                {
                    var v=p.Context.Motor.Velocity;
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{wall.Alpha:F5}"));
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(id+" "+label+" pos="+p.transform.position);
                    await UniTask.Yield();
                }
                Evidence.Add("OBS Mantis-local "+id+" "+label+" pos="+p.transform.position);
            }
            try
            {
                Check(solids.Count(c=>c.name=="SourceMantisSecretGrid")== (flying?66:64),"original static box count "+id);
                Check(solids.Count(c=>c.GetComponent<PlatformEffector2D>()!=null)==(flying?2:0),"original generated support count "+id);
                Check(!wall.Revealed && wall.Alpha==1,"local entry begins outside opaque original secret "+id);
                Evidence.Add("SCOPE diagnostic original ledge entry only; carriers and excluded mechanisms not instantiated; P01/P04 not bypassed or signed off");
                Keys(flying?Key.D:Key.A);await Until(()=>wall.Revealed,"walk through original secret entrance");Keys();
                await UniTask.Delay(1200);
                Check(wall.Alpha==0 && wall.RevealCount==1,"original permanent fade completes once "+id);
                Check(before.All(s=>s.c!=null && s.c.enabled==s.enabled && s.c.size==s.size && s.c.offset==s.offset && s.c.transform.position==s.position),"all source solid and one-way geometry unchanged "+id);
                await Until(()=>p.Context.JumpWindow.HasGroundSupport,"settle on original terrain after reveal");
                Check(p.GetComponent<WindwardFlagActor>().Session.GeneratedCount==0,"local entrance needs no substitute own wind "+id);
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-start):F3} fixedDt={Time.fixedDeltaTime}; synthetic keyboard; no post-entry motor placement; local-only"));
            }
            finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("secret-mantis-"+id)+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
