using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        [Serializable] private sealed class SecretCollection {public SecretInstance[] walls;}
        [Serializable] private sealed class SecretInstance
        {
            public string id; public bool active,enabled; public float fadeTime;
            public Vector3 origin; public Color color; public int sortingOrder; public SecretCell[] cells;
        }
        public static string PrepareSecretCollection()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardSecretCollection.PrepareSecretCollection");

            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit mode required");
            const string folder="Assets/Game/Development/Windward/SecretWalls";
            Directory.CreateDirectory(folder);
            var data=JsonUtility.FromJson<SecretCollection>(File.ReadAllText("Migration/Mountain/s3-secret-all.json"));
            int count=0;
            foreach(var item in data.walls)
            {
                string path=folder+"/"+item.id.Replace('/','_')+".prefab";
                // Existing authored candidates are protected from regeneration.
                if(File.Exists(path))continue;
                var grid=new GameObject(item.id,typeof(Grid));
                try
                {
                    grid.transform.position=item.origin;
                    var go=new GameObject("OriginalSecretVisual");go.transform.SetParent(grid.transform,false);
                    var map=go.AddComponent<Tilemap>();map.color=item.color;
                    go.AddComponent<TilemapRenderer>().sortingOrder=item.sortingOrder;
                    foreach(var cell in item.cells)
                    {
                        var tile=AssetDatabase.LoadAssetAtPath<Tile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(cell.tile));
                        if(tile==null || tile.sprite==null)throw new InvalidOperationException("Missing original Tile "+cell.tile);
                        map.SetTile(new Vector3Int(cell.x,cell.y,0),tile);
                    }
                    go.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Static;
                    var trigger=go.AddComponent<CompositeCollider2D>();trigger.isTrigger=true;
                    trigger.geometryType=CompositeCollider2D.GeometryType.Outlines;
                    go.AddComponent<TilemapCollider2D>().compositeOperation=Collider2D.CompositeOperation.Merge;
                    var wall=go.AddComponent<WindwardSecretWall>();wall.Configure(map,item.fadeTime);wall.enabled=item.enabled;
                    grid.SetActive(item.active);
                    if(PrefabUtility.SaveAsPrefabAsset(grid,path)==null)throw new IOException("Prefab save failed "+path);
                    count++;
                }
                finally{UnityEngine.Object.DestroyImmediate(grid);}
            }
            AssetDatabase.SaveAssets();return "Created "+count+" original-state candidates from "+data.walls.Length+" instances";
        }
        private static async UniTask SecretMushroomRoute()
        {
            const string scene="Assets/Game/Development/Windward/WindwardSecretMushroomRoom.unity";
            const string config="Assets/Game/Development/Windward/WindwardSecretMushroomRoomConfig.asset";
            var p=await Enter(scene,config);
            var all=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardSecretWall>(true)).ToArray();
            var wall=all.Single(w=>w.isActiveAndEnabled);var inactive=all.Single(w=>!w.gameObject.activeInHierarchy);
            var zone=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardMushroom>()).Single();
            var view=zone.GetComponent<WindwardMushroomPresentation>();
            var solids=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<BoxCollider2D>()).Where(c=>!c.isTrigger && c.name.StartsWith("SourceGridRow")).ToArray();
            var before=solids.Select(c=>(c,c.enabled,c.size,c.offset,c.transform.position)).ToArray();
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\talpha\taccepted"};
            double start=Time.realtimeSinceStartupAsDouble;int frame=Time.frameCount;
            async UniTask Until(Func<bool> condition,string label)
            {
                double deadline=Time.realtimeSinceStartupAsDouble+8;
                while(!condition())
                {
                    var v=p.Context.Motor.Velocity;
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{wall.Alpha:F5}\t{view.AcceptedCount}"));
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" pos="+p.transform.position+" state="+p.CurrentStateId);
                    await UniTask.Yield();
                }
                Evidence.Add("OBS mushroom-secret "+label+" pos="+p.transform.position);
            }
            try
            {
                var source=JsonUtility.FromJson<MushroomRouteInput>(File.ReadAllText("Migration/Mountain/s3-mushroom-original-route.json"));
                Check(solids.Length==source.boxes.Length && solids.Length>0,"all original Mushroom room static boxes captured");
                Check(all.Length==2 && !inactive.Revealed && Mathf.Abs(inactive.Alpha-.8784314f)<.00001f,"original inactive duplicate stays inactive with authored tint alpha");
                Check(!wall.Revealed && wall.Alpha==1,"effective root replacement starts opaque");
                Keys(Key.D,Key.Space);await Until(()=>p.transform.position.x>=35.65f,"jump toward original mushroom");Keys();
                await Until(()=>view.AcceptedCount==1,"original mushroom accepts descent");Keys(Key.A);
                await Until(()=>p.Context.Motor.Velocity.y<2 && p.transform.position.y>33,"original mushroom apex before left traverse");
                var session=p.GetComponent<WindwardFlagActor>().Session;
                Keys(Key.D,Key.J);await Until(()=>session.InAction && session.ActionElapsed>=.08f,"right-facing air wave locks left automatic rebound");Keys(Key.A);
                await Until(()=>wall.Revealed || p.CurrentStateId=="wall-slide","left approach reaches original tall wall");
                if(!wall.Revealed)
                {
                    Keys(Key.A);await UniTask.Delay(60);Keys(Key.A,Key.Space);
                    await Until(()=>wall.Revealed,"wall jump reaches secret above original wall");
                }
                Keys();await UniTask.Delay(1200);
                Check(wall.Alpha==0 && wall.RevealCount==1,"Mushroom room original fade completes once");
                Check(before.All(s=>s.c!=null && s.c.enabled==s.enabled && s.c.size==s.size && s.c.offset==s.offset && s.c.transform.position==s.position),"Mushroom room static terrain unchanged after reveal");
                Check(!inactive.gameObject.activeInHierarchy && !inactive.Revealed,"overlapping inactive wall never reveals or activates");
                Keys(Key.D);await Until(()=>p.transform.position.x>=32,"leave original wall toward starting ledge");
                double landingDeadline=Time.realtimeSinceStartupAsDouble+8;
                while(!p.Context.JumpWindow.HasGroundSupport)
                {
                    float vx=p.Context.Motor.Velocity.x;
                    float error=33.5f-(p.transform.position.x+vx*Mathf.Abs(vx)/120f);
                    if(error>.15f)Keys(Key.D);else if(error<-.15f)Keys(Key.A);else Keys();
                    var v=p.Context.Motor.Velocity;
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{wall.Alpha:F5}\t{view.AcceptedCount}"));
                    if(Time.realtimeSinceStartupAsDouble>landingDeadline)throw new TimeoutException("keyboard return to original ledge "+p.transform.position);
                    await UniTask.Yield();
                }
                Keys();
                await Until(()=>p.Context.JumpWindow.HasGroundSupport,"land on original terrain after secret");
                Check(view.AcceptedCount==1 && view.SoundCount==1,"single original mushroom launch and sound");
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frame)/(Time.realtimeSinceStartupAsDouble-start):F3} fixedDt={Time.fixedDeltaTime}; synthetic keyboard; local original-terrain start; no motor placement"));
            }
            finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("secret-mushroom")+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask SecretBounceRoute(bool withCollapse=false)
        {
            const string scene="Assets/Game/Development/Windward/WindwardSecretDandelionBounce.unity";
            const string config="Assets/Game/Development/Windward/WindwardSecretDandelionBounceConfig.asset";
            var p=await Enter(withCollapse?BOUNCE_COLLAPSE:scene,withCollapse?BOUNCE_COLLAPSE_CONFIG:config);
            var wall=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardSecretWall>()).Single();
            var solids=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<BoxCollider2D>()).Where(c=>!c.isTrigger && c.name=="SourceDandelionRoomGrid").ToArray();
            var before=solids.Select(c=>(c,c.enabled,c.size,c.offset,c.transform.position)).ToArray();
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\talpha\tlaunches\tkeys"};
            double start=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            try
            {
                Check(!wall.Revealed && wall.Alpha==1,"original Bounce wall starts opaque");
                Check(solids.Length==74,"all 74 original static room boxes included; moving player excluded");
                int launches=0;
                foreach(var flower in p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardDandelion>()))
                    flower.Launched+=_=>{launches++;Evidence.Add("OBS accepted "+flower.name+" pos="+p.transform.position+" request="+flower.RequestAt(p.transform.position.x).Velocity);};
                Keys(Key.A,Key.Space);
                string keys="A+Space";
                var session=p.GetComponent<WindwardFlagActor>().Session;
                bool waveQueued=false,waveEntered=false;
                double deadline=Time.realtimeSinceStartupAsDouble+8;
                while(!wall.Revealed)
                {
                    var velocity=p.Context.Motor.Velocity;
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{velocity.x:F5}\t{velocity.y:F5}\t{p.CurrentStateId}\t{wall.Alpha:F5}\t{launches}\t{keys}"));
                    // Keyboard-only steering: brake before the target using the approved air deceleration.
                    float target=launches==0?178.75f:180.2f;
                    float predicted=p.transform.position.x+velocity.x*Mathf.Abs(velocity.x)/120f;
                    float error=target-predicted;
                    if(!waveQueued && launches>0 && p.transform.position.y>81.8f)
                    {Keys(Key.A,Key.J);keys="A+J";waveQueued=true;}
                    else if(waveQueued && !waveEntered && !session.InAction)
                    {Keys(Key.A,Key.J);keys="A+J";}
                    else if(waveQueued && session.InAction && session.ActionElapsed<.08f)
                    {Keys(Key.A);keys="A";waveEntered=true;}
                    else if(error>.15f){Keys(Key.D,Key.Space);keys="D+Space";}
                    else if(error<-.15f){Keys(Key.A,Key.Space);keys="A+Space";}
                    else {Keys(Key.Space);keys="Space";}
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("Bounce original approach "+p.transform.position+" state="+p.CurrentStateId);
                    await UniTask.Yield();
                }
                Keys();Evidence.Add("OBS original keyboard entry "+p.transform.position);
                await UniTask.Delay(1200);
                Check(wall.Alpha==0 && wall.RevealCount==1,"original Bounce wall completes one permanent fade");
                Check(before.All(s=>s.c!=null && s.c.enabled==s.enabled && s.c.size==s.size && s.c.offset==s.offset && s.c.transform.position==s.position),"all room solid geometry unchanged by reveal");
                Check(session.GeneratedCount==1 && session.SoundCount==1,"one real airborne wave after original central dandelion launch");
                if(withCollapse)
                {
                    var platform=p.gameObject.scene.GetRootGameObjects().Select(g=>g.GetComponent<Game.Entity.CollapsingPlatform2D>()).Single(c=>c!=null);
                    Check(platform.Phase==Game.Entity.CollapsingPlatformPhase.Ready && platform.GetComponent<BoxCollider2D>().enabled,"coexisting original upper collapse stays ready on lower flower route");
                    Check(platform.GetComponentsInChildren<WindwardCollapsePresentation>().Sum(v=>v.AudibleEventCount)==0,"no spurious collapse sound from lower flower and wind route");
                }
                await Wait(()=>p.Context.JumpWindow.HasGroundSupport,"land on original room terrain after reveal");
                Evidence.Add("OBS final supported position="+p.transform.position);
                Evidence.Add(FormattableString.Invariant($"OBS actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-start):F3} targetFPS={Application.targetFrameRate} fixedDt={Time.fixedDeltaTime}; synthetic keyboard; no direct motor placement"));
            }
            finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName("secret-bounce")+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
