using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private const string SECRET_ROOM="Assets/Game/Development/Windward/WindwardSecretCrossroad.unity";
        private const string SECRET_CONFIG="Assets/Game/Development/Windward/WindwardSecretCrossroadConfig.asset";
        [Serializable] private sealed class SecretData {public SecretCell[] cells;}
        [Serializable] private sealed class SecretCell {public int x,y;public string tile;}
        public static string PrepareSecretRoom()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardSecretAcceptance.PrepareSecretRoom");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit scene required");
            if(!File.Exists(SECRET_ROOM))
            {
                string previous=EditorSceneManager.GetActiveScene().path;
                if(!AssetDatabase.CopyAsset(ASCENT_ROOM,SECRET_ROOM))throw new IOException("Scene copy failed");
                try
                {
                    var scene=EditorSceneManager.OpenScene(SECRET_ROOM);
                    var grid=new GameObject("OriginalSecretGrid",typeof(Grid));grid.transform.position=new Vector3(223,128.75f);
                    var go=new GameObject("forest/1658144489/secret-wall-4005236258291771489");go.transform.SetParent(grid.transform,false);
                    var map=go.AddComponent<Tilemap>();go.AddComponent<TilemapRenderer>().sortingOrder=4;
                    var input=JsonUtility.FromJson<SecretData>(File.ReadAllText("Migration/Mountain/s3-secret-crossroad.json"));
                    foreach(var c in input.cells)
                    {
                        var tile=AssetDatabase.LoadAssetAtPath<Tile>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(c.tile));if(tile==null||tile.sprite==null)throw new InvalidOperationException("Missing original tile/sprite "+c.tile);
                        map.SetTile(new Vector3Int(c.x,c.y,0),tile);
                    }
                    go.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Static;
                    var composite=go.AddComponent<CompositeCollider2D>();composite.isTrigger=true;composite.geometryType=CompositeCollider2D.GeometryType.Outlines;
                    go.AddComponent<TilemapCollider2D>().compositeOperation=Collider2D.CompositeOperation.Merge;
                    go.AddComponent<WindwardSecretWall>().Configure(map,1);
                    if(!EditorSceneManager.SaveScene(scene))throw new IOException("Scene save failed");
                }
                finally{EditorSceneManager.OpenScene(previous);}
            }
            if(!File.Exists(SECRET_CONFIG))
            {
                if(!AssetDatabase.CopyAsset(ASCENT_CONFIG,SECRET_CONFIG))throw new IOException("Config copy failed");
                var config=AssetDatabase.LoadAssetAtPath<PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(SECRET_CONFIG));config.Configure(config.Graph,new Vector2(210,144));
                using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue="WindwardSecretCrossroad";so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(config);
            }
            return "Original 19 Tile cells, 13 Tile assets/2 textures; original fade1s and generated outline trigger; original solid terrain retained";
        }
        private static async UniTask SecretDestroyAcceptance()
        {
            var p=await Enter(SECRET_ROOM,SECRET_CONFIG);
            var wall=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardSecretWall>()).Single();
            var solids=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<BoxCollider2D>()).Where(c=>!c.isTrigger && c.gameObject.name.StartsWith("Source")).ToArray();
            try
            {
                var probe=new GameObject("DiagnosticNonPlayer");UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(probe,p.gameObject.scene);
                probe.transform.position=new Vector3(206.5f,146.5f);probe.AddComponent<Rigidbody2D>().gravityScale=0;probe.AddComponent<BoxCollider2D>().isTrigger=true;
                await UniTask.Delay(200);Check(!wall.Revealed && wall.Alpha==1,"non-player collider cannot reveal wall");
                probe.transform.position=new Vector3(212,146.5f);await UniTask.Delay(100);
                probe.transform.SetParent(p.transform,true);probe.transform.position=new Vector3(206.5f,146.5f);Physics2D.SyncTransforms();
                await Wait(()=>wall.Revealed && wall.Alpha<.95f,"diagnostic player child begins real trigger fade");
                Check(wall.Alpha>0,"destroy during active fade");
                UnityEngine.Object.Destroy(wall.gameObject);UnityEngine.Object.Destroy(probe);await UniTask.Delay(150);
                Check(wall==null && solids.All(c=>c!=null && c.enabled),"destroying visual owner leaves all original solid terrain alive");
            }
            finally{Keys();await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
            p=await Enter(SECRET_ROOM,SECRET_CONFIG);
            try
            {
                wall=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardSecretWall>()).Single();
                Check(!wall.Revealed && wall.Alpha==1 && wall.RevealCount==0,"fresh scene restores authored opacity without persisted reveal");
            }
            finally{Keys();await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
        private static async UniTask SecretWallAcceptance(bool lifecycle=false)
        {
            var p=await Enter(SECRET_ROOM,SECRET_CONFIG);
            var wall=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardSecretWall>()).Single();
            var map=wall.GetComponent<Tilemap>();var trigger=wall.GetComponent<CompositeCollider2D>();
            var solids=p.gameObject.scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<BoxCollider2D>()).Where(c=>!c.isTrigger && c.gameObject.name.StartsWith("Source")).ToArray();
            var states=solids.Select(c=>(c,c.enabled,c.size,c.offset,c.transform.position)).ToArray();
            var rows=new System.Collections.Generic.List<string>{"time\talpha\treveals\tx\ty\tground"};
            double start=Time.timeAsDouble;
            async UniTask Observe(float seconds)
            {
                double end=Time.realtimeSinceStartupAsDouble+seconds;
                while(Time.realtimeSinceStartupAsDouble<end)
                {
                    rows.Add(FormattableString.Invariant($"{Time.timeAsDouble-start:F5}\t{wall.Alpha:F5}\t{wall.RevealCount}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{p.Context.JumpWindow.HasGroundSupport}"));await UniTask.Yield();
                }
            }
            async UniTask Until(Func<bool> condition,string label)
            {
                double deadline=Time.realtimeSinceStartupAsDouble+6;
                while(!condition())
                {
                    if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException(label+" pos="+p.transform.position+" state="+p.CurrentStateId);
                    await Observe(.01f);
                }
                Evidence.Add("OBS secret "+label+" pos="+p.transform.position);
            }
            try
            {
                Check(!wall.Revealed && wall.Alpha==1 && trigger.isTrigger && trigger.pathCount>0,"fresh original wall has generated trigger and full opacity");
                Check(map.GetUsedTilesCount()==13,"all original 13 Tile references resolve");
                if(!lifecycle)
                {
                    Keys(Key.Space);await Until(()=>p.transform.position.y>147,"rise outside original entrance overhang");Keys(Key.A,Key.Space);
                    await Until(()=>p.CurrentStateId=="wall-slide","real player contacts original entrance wall");
                    Keys(Key.A);await Observe(.06f);Keys(Key.A,Key.Space);
                    await Until(()=>wall.Revealed,"real player wall jump enters original hidden wall");Keys();
                    Evidence.Add("OBS real secret trigger player="+p.transform.position+" paths="+trigger.pathCount+" points="+trigger.pointCount);
                    await Observe(1.2f);
                    Check(wall.Alpha==0 && wall.RevealCount==1,"original one-second permanent fade completes once");
                    await Wait(()=>p.Context.JumpWindow.HasGroundSupport,"player still lands on original solid terrain");
                }
                else
                {
                    var a=new GameObject("DiagnosticPlayerColliderA");a.transform.SetParent(p.transform,false);a.transform.position=new Vector3(206.5f,146.5f);a.AddComponent<BoxCollider2D>().isTrigger=true;
                    var b=new GameObject("DiagnosticPlayerColliderB");b.transform.SetParent(p.transform,false);b.transform.position=a.transform.position+Vector3.up*.2f;b.AddComponent<BoxCollider2D>().isTrigger=true;
                    Physics2D.SyncTransforms();await Wait(()=>wall.Revealed,"two player child colliders enter generated wall trigger");
                    float alpha=wall.Alpha;double t=Time.timeAsDouble;await Observe(.2f);
                    Check(Mathf.Abs((alpha-wall.Alpha)-(float)(Time.timeAsDouble-t))<.06f && wall.RevealCount==1,"multiple colliders do not accelerate or duplicate fade");
                    a.SetActive(false);UnityEngine.Object.Destroy(b);await Observe(.1f);
                    Check(wall.Alpha<alpha,"exit disable and destroy do not reverse reveal");
                    float before=wall.Alpha;Time.timeScale=0;await Observe(.15f);Check(wall.Alpha==before,"scaled-time pause freezes original fade");Time.timeScale=1;
                    wall.enabled=false;before=wall.Alpha;await Observe(.15f);Check(wall.Alpha==before,"component disable freezes fade without restoring opacity");wall.enabled=true;
                    wall.gameObject.SetActive(false);await Observe(.1f);Check(wall.Alpha==before,"object disable preserves reveal state");wall.gameObject.SetActive(true);
                    a.SetActive(true);Physics2D.SyncTransforms();await Observe(1.1f);
                    Check(wall.Alpha==0 && wall.RevealCount==1,"resume and reentry finish one permanent reveal");
                    UnityEngine.Object.Destroy(a);
                }
                Check(states.All(s=>s.c!=null && s.c.enabled==s.enabled && s.c.size==s.size && s.c.offset==s.offset && s.c.transform.position==s.position),"all original solid boxes remain enabled with unchanged geometry");
                Check(trigger.enabled && trigger.isTrigger,"fade never disables or solidifies secret trigger");
            }
            finally
            {
                Time.timeScale=1;Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(lifecycle?"secret-life":"secret-room")+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);
            }
        }
    }
}
