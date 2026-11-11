using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Entity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private const string COLLAPSE_COLLECTION="Migration/Mountain/s3-collapse-collection.json";
        private const string BROKEN_ROAD="Assets/Game/Development/Windward/WindwardCollapseBrokenRoad.unity";
        private const string BROKEN_ROAD_CONFIG="Assets/Game/Development/Windward/WindwardCollapseBrokenRoadConfig.asset";
        private const string PLATFORMLESS_COLLAPSE="Assets/Game/Development/Windward/WindwardCollapsePlatformless.unity";
        private const string PLATFORMLESS_COLLAPSE_CONFIG="Assets/Game/Development/Windward/WindwardCollapsePlatformlessConfig.asset";
        [Serializable] private sealed class CollapseCollection {public CollapseSource[] items;}
        [Serializable] private sealed class CollapseSource {public string id,room;public Vector3 position;public float width,height,collapseDelay,recoveryDelay;public bool active,enabled,canRecover;public CollapseSourceTile[] tiles;}
        [Serializable] private sealed class CollapseSourceTile {public float offset,volume,pitch;public string clip;public bool audioAbsent;}
        private static string CollapseSourcePrefab(string id)=>"Assets/Game/Development/Windward/CollapseSources/"+id.Replace('/','_')+".prefab";
        public static string PrepareCollapseCollection()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseCollection.PrepareCollapseCollection");

            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Edit required");
            const string folder="Assets/Game/Development/Windward/CollapseSources";
            if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Game/Development/Windward","CollapseSources");
            var input=JsonUtility.FromJson<CollapseCollection>(File.ReadAllText(COLLAPSE_COLLECTION));int made=0;
            foreach(var item in input.items)
            {
                string path=CollapseSourcePrefab(item.id);if(File.Exists(path))continue;
                var root=PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(COLLAPSE_PREFAB));
                try
                {
                    root.name=item.id;root.transform.position=item.position;
                    root.GetComponent<BoxCollider2D>().size=new Vector2(item.width,item.height);
                    var old=root.GetComponentsInChildren<WindwardCollapsePresentation>().Select(v=>v.transform.parent.gameObject).ToArray();
                    for(int i=0;i<item.tiles.Length;i++)
                    {
                        var tile=item.tiles[i];var anchor=UnityEngine.Object.Instantiate(old[0],root.transform);anchor.name="SourceTile"+i;anchor.transform.localPosition=new Vector3(tile.offset,0);
                        var audio=anchor.GetComponentInChildren<AudioSource>();audio.enabled=!tile.audioAbsent;audio.volume=tile.volume;audio.pitch=tile.pitch;audio.playOnAwake=false;
                        audio.clip=tile.audioAbsent?null:AssetDatabase.LoadAssetAtPath<AudioClip>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(AssetDatabase.GUIDToAssetPath(tile.clip)));
                        if(!tile.audioAbsent && audio.clip==null)throw new InvalidOperationException("Missing original clip "+item.id);
                    }
                    foreach(var o in old)UnityEngine.Object.DestroyImmediate(o);
                    var component=root.GetComponent<CollapsingPlatform2D>();component.enabled=item.enabled;
                    using(var so=new SerializedObject(component))
                    {
                        so.FindProperty("_stableId").stringValue=item.id;so.FindProperty("_occupants").intValue=1<<LayerMask.NameToLayer("WindwardPlayer");
                        so.FindProperty("_collapseDelay").floatValue=item.collapseDelay;so.FindProperty("_recoveryDelay").floatValue=item.recoveryDelay;so.FindProperty("_canRecover").boolValue=item.canRecover;
                        ((BoxCollider2D)so.FindProperty("_standingProbe").objectReferenceValue).size=new Vector2(item.width-.1f,.16f);
                        ((BoxCollider2D)so.FindProperty("_clearanceProbe").objectReferenceValue).size=new Vector2(item.width+.04f,item.height+.04f);
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                    root.SetActive(item.active);PrefabUtility.SaveAsPrefabAsset(root,path);made++;
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            return "Original instance prefabs created="+made+" total="+input.items.Length+"; existing candidates preserved, not runtime acceptance";
        }
        public static string PrepareBrokenRoad()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseCollection.PrepareBrokenRoad");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
            if(File.Exists(BROKEN_ROAD))throw new InvalidOperationException("Existing candidate protected");
            PrepareDandelionRoom("Migration/Mountain/s3-collapse-broken-road.json",BROKEN_ROAD,BROKEN_ROAD_CONFIG);
            string previous=EditorSceneManager.GetActiveScene().path;
            try
            {
                var scene=EditorSceneManager.OpenScene(BROKEN_ROAD);
                new GameObject("WindwardPlayerOccupancyPolicy").AddComponent<WindwardPlayerOccupancyLayer>();
                foreach(var g in scene.GetRootGameObjects().Where(g=>g.name=="SourceDandelionRoomGrid"))g.name="SourceBrokenRoadGrid";
                var input=JsonUtility.FromJson<CollapseCollection>(File.ReadAllText(COLLAPSE_COLLECTION));
                foreach(var item in input.items.Where(i=>i.room=="forest/518576824"))PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CollapseSourcePrefab(item.id))),scene);
                var supports=JsonUtility.FromJson<RestInput>(File.ReadAllText("Migration/Mountain/s3-collapse-broken-road.json"));
                foreach(var p in supports.platforms)
                {
                    var g=new GameObject(p.id);g.transform.position=p.worldOrigin;var c=g.AddComponent<BoxCollider2D>();c.size=new Vector2(1,.3f);c.offset=new Vector2(0,.35f);c.usedByEffector=true;
                    var e=g.AddComponent<PlatformEffector2D>();e.useColliderMask=true;e.colliderMask=~0;e.useOneWay=true;e.useOneWayGrouping=false;e.surfaceArc=179.5f;e.sideArc=1;e.useSideBounce=false;e.useSideFriction=false;
                }
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return "Broken Road: 74 original static boxes, two original one-way supports, three original collapse instances";
        }
        public static string PreparePlatformlessCollapse()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardCollapseCollection.PreparePlatformlessCollapse");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved Edit required");
            if(File.Exists(PLATFORMLESS_COLLAPSE)||File.Exists(PLATFORMLESS_COLLAPSE_CONFIG))throw new InvalidOperationException("Existing candidate protected");
            string previous=EditorSceneManager.GetActiveScene().path;
            if(!AssetDatabase.CopyAsset(DANDELION_ROOM,PLATFORMLESS_COLLAPSE))throw new IOException("Copy failed");
            try
            {
                var scene=EditorSceneManager.OpenScene(PLATFORMLESS_COLLAPSE);
                new GameObject("WindwardPlayerOccupancyPolicy").AddComponent<WindwardPlayerOccupancyLayer>();
                var input=JsonUtility.FromJson<CollapseCollection>(File.ReadAllText(COLLAPSE_COLLECTION));
                foreach(var item in input.items.Where(i=>i.room=="forest/1778836078"))PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CollapseSourcePrefab(item.id))),scene);
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Save failed");
                if(!AssetDatabase.CopyAsset(DANDELION_CONFIG,PLATFORMLESS_COLLAPSE_CONFIG))throw new IOException("Config copy failed");
                var config=AssetDatabase.LoadAssetAtPath<Game.Player.PlayerConfig>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(PLATFORMLESS_COLLAPSE_CONFIG));
                using(var so=new SerializedObject(config)){so.FindProperty("_scene").stringValue="WindwardCollapsePlatformless";so.ApplyModifiedPropertiesWithoutUndo();}AssetDatabase.SaveAssetIfDirty(config);
            }
            finally{EditorSceneManager.OpenScene(previous);}
            return "Two original collapse platforms added to independent original two-flower room";
        }
        private static async UniTask BrokenRoadRoute(bool platformless=false)
        {
            var p=await Enter(platformless?PLATFORMLESS_COLLAPSE:BROKEN_ROAD,platformless?PLATFORMLESS_COLLAPSE_CONFIG:BROKEN_ROAD_CONFIG,true,platformless?new Vector2(264,145.7f):new Vector2(29,1.7f));
            var roots=p.gameObject.scene.GetRootGameObjects();
            var platforms=roots.Select(g=>g.GetComponent<CollapsingPlatform2D>()).Where(c=>c!=null).OrderBy(c=>c.transform.position.x).ToArray();
            var rows=new System.Collections.Generic.List<string>{"time\tx\ty\tvx\tvy\tstate\tground\tphases"};
            double rt=Time.realtimeSinceStartupAsDouble;int frames=Time.frameCount;
            try
            {
                Check(platforms.Length==(platformless?2:3),"all original collapse instances present");
                foreach(float target in platformless?new[]{266.5f,274.5f,277.2f}:new[]{35f,41.5f,48.5f,55.2f})
                {
                    Keys();await UniTask.Delay(60);Keys(Key.Space,Key.D);
                    await Wait(()=>!p.Context.JumpWindow.HasGroundSupport,"new real jump from previous support");
                    double deadline=Time.realtimeSinceStartupAsDouble+7;
                    bool landed=false;
                    while(!landed)
                    {
                        var v=p.Context.Motor.Velocity;float error=target-(p.transform.position.x+v.x*Mathf.Abs(v.x)/120f);
                        if(error>.12f)Keys(Key.D,Key.Space);else if(error<-.12f)Keys(Key.A,Key.Space);else Keys(Key.Space);
                        rows.Add(FormattableString.Invariant($"{Time.timeAsDouble:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{v.x:F5}\t{v.y:F5}\t{p.CurrentStateId}\t{p.Context.JumpWindow.HasGroundSupport}\t{string.Join(",",platforms.Select(c=>c.Phase))}"));
                        landed=p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.transform.position.x-target)<1;
                        if(Time.realtimeSinceStartupAsDouble>deadline)throw new TimeoutException("target="+target+" pos="+p.transform.position);
                        await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate);
                    }
                    Keys();Evidence.Add("OBS keyboard landing target="+target+" pos="+p.transform.position);
                    var landedPlatform=platforms.SingleOrDefault(c=>Mathf.Abs(c.transform.position.x-target)<.1f);
                    if(landedPlatform!=null)Check(landedPlatform.Phase==CollapsingPlatformPhase.Counting,"real original platform standing "+target);
                }
                await Wait(()=>platforms.All(c=>c.Phase==CollapsingPlatformPhase.Ready),"all original platforms recover",5);
                Check(platforms.All(c=>c.GetComponentsInChildren<WindwardCollapsePresentation>().Sum(v=>v.AudibleEventCount)==1),"one original audible event per platform");
                Check(roots.SelectMany(g=>g.GetComponents<BoxCollider2D>()).Count(c=>c.name==(platformless?"SourceDandelionRoomGrid":"SourceBrokenRoadGrid") && c.enabled)==(platformless?40:74),"all source solids remain enabled");
                Evidence.Add(FormattableString.Invariant($"OBS targetFPS={Application.targetFrameRate} actualFPS={(Time.frameCount-frames)/(Time.realtimeSinceStartupAsDouble-rt):F3} fixedDt={Time.fixedDeltaTime}; continuous synthetic keyboard, original left ledge to right ledge; no motor placement; P01/P04 not accepted"));
            }
            finally{Keys();File.WriteAllLines("docs/implementation/evidence/"+RegressionTraceName(platformless?"platformless-collapse":"broken-road")+".tsv",rows);await Leave(p,p.GetComponent<WindwardFlagActor>().Session.SelfField);}
        }
    }
}
