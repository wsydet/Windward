using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Player;
using Game.SceneFlow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>从已保护的A/B候选扩展序章。只在新目录制作，不改正式场景或上一轮样板。</summary>
    public static class WindwardRoomCoverageBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/RoomCoverage20261028";
        private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
        { using var so = new SerializedObject(target); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Text(UnityEngine.Object target, string field, string value)
        { using var so = new SerializedObject(target); so.FindProperty(field).stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static IEnumerable<T> Components<T>(Scene scene) where T : Component => WindwardLevelAuthoringAdapter.Components<T>(scene);
        private static void Define(WindwardRoomDefinition room, string id, string path, Rect bounds, WindwardRoomPort[] ports, string[] checkpoints)
        {
            Text(room, "_roomId", id); Text(room, "_contentScenePath", path);
            Text(room, "_contentSceneGuid", AssetDatabase.AssetPathToGUID(path)); Set(room, "_contentScene", AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)));
            using var so = new SerializedObject(room);
            so.FindProperty("_connectionBoundary").rectValue = bounds;
            var array = so.FindProperty("_ports"); array.arraySize = ports.Length;
            for (int i = 0; i < ports.Length; i++)
            {
                var p = array.GetArrayElementAtIndex(i); var v = ports[i];
                p.FindPropertyRelative("side").enumValueIndex = (int)v.side; p.FindPropertyRelative("slot").intValue = v.slot;
                p.FindPropertyRelative("enabled").boolValue = v.enabled;
                p.FindPropertyRelative("entrance").boolValue = p.FindPropertyRelative("exit").boolValue = true;
                p.FindPropertyRelative("spawn").vector2Value = v.spawn; p.FindPropertyRelative("triggerSize").vector2Value = v.triggerSize;
            }
            array = so.FindProperty("_checkpointIds"); array.arraySize = checkpoints.Length;
            for (int i = 0; i < checkpoints.Length; i++) array.GetArrayElementAtIndex(i).stringValue = checkpoints[i];
            so.ApplyModifiedPropertiesWithoutUndo(); room.Validate();
        }
        public static string CreatePrologue()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardRoomCoverageBuilder.CreatePrologue");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new InvalidOperationException("需要编译完成的编辑模式。");
            for (int i = 0; i < SceneManager.sceneCount; i++) if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("场景未保存，保留现场。");
            var block = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-mechanism");
            if (!string.IsNullOrEmpty(block)) throw new InvalidOperationException(block);
            if (AssetDatabase.IsValidFolder(Root)) throw new InvalidOperationException("候选已存在，拒绝覆盖。");
            AssetDatabase.CreateFolder(Path.GetDirectoryName(Root).Replace('\\','/'), Path.GetFileName(Root));
            var original = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/prologueLevel.asset"));
            var source = EditorSceneManager.OpenScene(original.ScenePath, OpenSceneMode.Additive);
            var ids = new[] { "wwr-prologue-e918f1e550fd598f", "wwr-prologue-80db955d83d136f9", "wwr-prologue-4731e58e3d55a12c", "wwr-prologue-51717eda4b6b2efa" };
            var blocks = new[] { "prologue/690271518/", "prologue/15945071/", "prologue/1194812985/", "prologue/1791416312/" };
            var rooms = new List<WindwardRoomDefinition>(); var mapping = new List<object>();
            try
            {
                for (int index = 0; index < 4; index++)
                {
                    string letter = ((char)('A' + index)).ToString(), path = Root + "/Prologue" + letter + "_Content.unity";
                    string from = index < 2 ? WindwardRoomSampleBuilder.Root + "/Prologue" + letter + "_Content.unity" : original.ScenePath;
                    if (!AssetDatabase.CopyAsset(from, path)) throw new IOException("内容复制失败。");
                    var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                    try
                    {
                        SceneManager.SetActiveScene(scene);
                        if (index >= 2)
                            foreach (var root in scene.GetRootGameObjects())
                                if (!root.name.StartsWith(blocks[index], StringComparison.Ordinal) &&
                                    !(index == 2 && root.name == "prologue/204155489/danger-9159914072777334422") &&
                                    !(index == 3 && root.name == "WindwardPickup.prologue-sticker-13")) UnityEngine.Object.DestroyImmediate(root);
                        var definition = index < 2 ? UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardRoomSampleBuilder.Root + "/Prologue" + letter + ".asset")))
                            : ScriptableObject.CreateInstance<WindwardRoomDefinition>();
                        definition.name = "Prologue" + letter;
                        var triggerSource = Components<WindwardRoomCameraTrigger>(source).Single(c => c.SourceId.StartsWith(blocks[index], StringComparison.Ordinal));
                        Text(definition, "_sourceSceneGuid", AssetDatabase.AssetPathToGUID(original.ScenePath)); Text(definition, "_legacyLevelId", "prologue");
                        Text(definition, "_sourceCameraKey", triggerSource.Registration.CameraKey);
                        var boundary = new Rect(index * 40 - 20, index < 2 ? -12.25f : index == 2 ? -4.9166665f : 2.4166665f, 40, 22);
                        var ports = Enum.GetValues(typeof(WindwardRoomSide)).Cast<WindwardRoomSide>()
                            .SelectMany(side => Enumerable.Range(0,3).Select(slot => new WindwardRoomPort { side = side, slot = slot })).ToArray();
                        void Enable(WindwardRoomSide side, int slot, Vector2 spawn)
                        { var p = ports.Single(p => p.side == side && p.slot == slot); p.enabled = true; p.spawn = spawn; p.triggerSize = new Vector2(1,6); }
                        if (index == 0) Enable(WindwardRoomSide.Right, 1, new Vector2(18.75f,-2.34f));
                        if (index == 1) { Enable(WindwardRoomSide.Left,1,new Vector2(21.25f,-2.34f)); Enable(WindwardRoomSide.Right,0,new Vector2(58.75f,5.66f)); }
                        if (index == 2) { Enable(WindwardRoomSide.Left,1,new Vector2(61.25f,5.66f)); Enable(WindwardRoomSide.Right,1,new Vector2(98.75f,6.66f)); }
                        if (index == 3) Enable(WindwardRoomSide.Left,2,new Vector2(104.5f,6.66f));
                        if (index < 2) foreach (var p in ports.Where(p=>p.enabled && p.side == (index==0?WindwardRoomSide.Right:WindwardRoomSide.Left) && p.slot==1)) p.triggerSize = new Vector2(1,4);
                        var content = Components<WindwardRoomContent>(scene).SingleOrDefault();
                        if (content == null)
                        {
                            content = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); content.roomId = ids[index];
                            var camera = UnityEngine.Object.Instantiate(triggerSource.Registration.gameObject); camera.name = triggerSource.Registration.name;
                            SceneManager.MoveGameObjectToScene(camera,scene); camera.transform.SetParent(content.transform,true);
                            var trigger = UnityEngine.Object.Instantiate(triggerSource.gameObject); trigger.name = triggerSource.name;
                            SceneManager.MoveGameObjectToScene(trigger,scene); trigger.transform.SetParent(content.transform,true);
                            content.cameraTrigger = trigger.GetComponent<WindwardRoomCameraTrigger>();
                            Set(content.cameraTrigger,"_owner",null); Set(content.cameraTrigger,"_registration",camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                        }
                        var cameraBox = content.cameraTrigger.GetComponent<BoxCollider2D>(); cameraBox.offset = Vector2.zero;
                        cameraBox.size = new Vector2(40,cameraBox.size.y);
                        cameraBox.transform.position = new Vector3(index * 40, triggerSource.GetComponent<BoxCollider2D>().bounds.center.y, 0);
                        foreach (var old in Components<WindwardRoomPortal>(scene).ToArray()) UnityEngine.Object.DestroyImmediate(old.gameObject);
                        foreach (var p in ports.Where(p=>p.enabled))
                        {
                            var portal = new GameObject("Port_" + p.Key.Replace('/','_')).AddComponent<WindwardRoomPortal>();
                            portal.transform.SetParent(content.transform,false); portal.transform.position = p.Anchor(boundary);
                            portal.content=content; portal.portKey=p.Key; portal.side=p.side; portal.anchor=p.Anchor(boundary);
                            portal.GetComponent<BoxCollider2D>().isTrigger=true; portal.GetComponent<BoxCollider2D>().size=p.triggerSize;
                        }
                        if (index == 3)
                        {
                            var cp = Components<WindwardCheckpoint>(scene).Single(); cp.transform.position=new Vector3(104.5f,6.66f,0);
                            cp.GetComponent<BoxCollider2D>().size=new Vector2(3,4);
                            using var so=new SerializedObject(cp); so.FindProperty("_recoveryPosition").vector2Value=cp.transform.position; so.ApplyModifiedPropertiesWithoutUndo();
                        }
                        Define(definition,ids[index],path,boundary,ports,Components<WindwardCheckpoint>(scene).Select(c=>c.CheckpointId).ToArray());
                        Text(definition,"_validationStatus","独立候选已制作，接口/完整路线待验；未评级");
                        Text(definition,"_challengeEvidence",index==2 ? "完整源挥旗学习段，两处原空隙和原致死区；需已有挥旗与普通跳跃配合，具体评级未定。" : index==3 ? "原台阶、墙面与秘密贴纸；保留原pickupId，章节出口尚未采用。" : "沿用已规范化A/B内部内容，新增序章邻接连接；完整内部路线未签收。");
                        Text(definition,"_normalization",index==2 ? "B右上→C左中锚点(60,6.083333)；C右中→D左下锚点(100,6.083333)。C连接框y[-4.916667,17.083333]固定，原地图零位移，原危险区完整保留。" : index==3 ? "D左下对接C右中；出生由候选(101.25,6.66)内移至(104.5,6.66)，防单关挥旗反冲离界。原检查点(104.5,10.75)/4×10→(104.5,6.66)/3×4；ID不变。贴纸(131,6.75)及pickupId保持，未接通正式森林路线。" : definition.name + "内部地图与上一轮样板相同；B新增右上端口(60,6.083333)，出生(58.75,5.66)，其他接口保持。");
                        AssetDatabase.CreateAsset(definition,Root+"/Prologue"+letter+".asset"); rooms.Add(definition);
                        EditorSceneManager.SaveScene(scene);
                        mapping.Add(new{roomId=ids[index],sourceBlock=blocks[index],contentPath=path,ports=ports.Where(p=>p.enabled).Select(p=>new{p.Key,anchor=p.Anchor(boundary).ToString(),spawn=p.spawn.ToString(),size=p.triggerSize.ToString()}).ToArray(),sourceRoots=scene.GetRootGameObjects().Where(r=>r.GetComponent<WindwardRoomContent>()==null).Select(r=>r.name).ToArray()});
                    }
                    finally { EditorSceneManager.CloseScene(scene,true); }
                }
                var graph=ScriptableObject.CreateInstance<WindwardRoomGraph>();
                graph.nodes=rooms.Select((r,i)=>new WindwardRoomNode{room=r,graphPosition=new Vector2(30+i*310,140-i*25),authoredWorldOrigin=Vector2.zero}).ToArray();
                graph.connections=new[]{
                    new WindwardRoomConnection{fromRoom=ids[0],fromPort="Right/1",toRoom=ids[1],toPort="Left/1"},
                    new WindwardRoomConnection{fromRoom=ids[1],fromPort="Right/0",toRoom=ids[2],toPort="Left/1"},
                    new WindwardRoomConnection{fromRoom=ids[2],fromPort="Right/1",toRoom=ids[3],toPort="Left/2"}};
                graph.Validate(); AssetDatabase.CreateAsset(graph,Root+"/Prologue_Graph.asset");
                string hostPath=Root+"/PrologueChapterHost.unity";
                if(!AssetDatabase.CopyAsset(original.ScenePath,hostPath))throw new IOException("宿主复制失败。");
                var host=EditorSceneManager.OpenScene(hostPath,OpenSceneMode.Additive);
                try
                {
                    var shared=new HashSet<string>{"WindwardPlayer","WindwardSceneScope","WindwardCamera","WhiteboxLight","WindwardPlayerOccupancyPolicy","prologue-challenge","prologue-safe-entry","prologue-exit","WindwardOriginalPresentation"};
                    foreach(var root in host.GetRootGameObjects())if(!shared.Contains(root.name))UnityEngine.Object.DestroyImmediate(root);
                    var presentationRoot=host.GetRootGameObjects().Single(r=>r.name=="WindwardOriginalPresentation");
                    foreach(Transform child in presentationRoot.transform.Cast<Transform>().ToArray())
                        if(child.GetComponent<SpriteRenderer>()==null&&child.GetComponent<AudioSource>()==null)UnityEngine.Object.DestroyImmediate(child.gameObject);
                    foreach(var exit in Components<WindwardExit>(host))exit.enabled=false;
                    var scope=Components<GameSceneScope>(host).Single(); var presentation=scope.GetComponent<WindwardRoomPresentation>();
                    using(var so=new SerializedObject(presentation)){so.FindProperty("_rooms").arraySize=0;so.ApplyModifiedPropertiesWithoutUndo();}
                    var chapter=scope.gameObject.AddComponent<WindwardRoomChapterParticipant>(); Set(chapter,"_presentation",presentation);Set(chapter,"_life",Components<WindwardLife>(host).Single());
                    using(var so=new SerializedObject(scope))
                    {var list=so.FindProperty("_participants");var before=Enumerable.Range(0,list.arraySize).Select(i=>list.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();list.arraySize=before.Length+1;list.GetArrayElementAtIndex(0).objectReferenceValue=chapter;for(int i=0;i<before.Length;i++)list.GetArrayElementAtIndex(i+1).objectReferenceValue=before[i];so.ApplyModifiedPropertiesWithoutUndo();}
                    EditorSceneManager.SaveScene(host);
                }
                finally{EditorSceneManager.CloseScene(host,true);}
                for(int index=0;index<4;index++)foreach(bool neighbors in new[]{false,true})foreach(int state in new[]{0,1,2})
                {
                    string label=((char)('A'+index))+(neighbors?"_Adjacent":"_Single")+new[]{"_Locked","_Ready","_Spent"}[state];
                    var trial=ScriptableObject.CreateInstance<WindwardRoomTrial>();trial.graph=graph;trial.startRoom=ids[index];
                    trial.startPort=new[]{"Right/1","Right/0","Right/1","Left/2"}[index];trial.includeNeighbors=neighbors;trial.waveUnlocked=state!=0;trial.waveUses=state==1?1:0;trial.initialHealth=original.PlayerConfig.Scheme.Life.Initial;
                    AssetDatabase.CreateAsset(trial,Root+"/"+label+"_Trial.asset");
                    var config=UnityEngine.Object.Instantiate(original.PlayerConfig);Text(config,"_scene","PrologueChapterHost");config.Configure(config.Graph,rooms[index].Port(trial.startPort).spawn);AssetDatabase.CreateAsset(config,Root+"/"+label+"_Config.asset");
                    var level=UnityEngine.Object.Instantiate(original);level.name="序章覆盖 "+label;Text(level,"_levelId","windward-room-coverage-"+label.ToLowerInvariant());Text(level,"_scenePath",hostPath);Set(level,"_playerConfig",config);Set(level,"_roomTrial",trial);Set(level,"_next",null);AssetDatabase.CreateAsset(level,Root+"/"+label+"_Level.asset");
                }
                File.WriteAllText("docs/implementation/evidence/stage2-room-coverage-20261028/prologue-candidate-mapping.json",Newtonsoft.Json.JsonConvert.SerializeObject(mapping,Newtonsoft.Json.Formatting.Indented));
                return Root;
            }
            finally{EditorSceneManager.CloseScene(source,true);}
        }
    }
}
