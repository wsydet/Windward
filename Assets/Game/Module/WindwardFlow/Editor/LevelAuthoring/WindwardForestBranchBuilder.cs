using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Player;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>在新目录续接森林四节点，保留入口样板；显式保留根Grid内容和跟随镜头外置限位。</summary>
    public static class WindwardForestBranchBuilder
    {
        public const string Root = "Assets/Game/Development/Windward/LevelAuthoring/ForestBranch20261029";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-branch-20261029";
        private static readonly string[] Names = { "FirstStep", "BrokenRoad", "JumpMushroom", "MushroomForest" };
        private static readonly string[] Ids = { "wwr-forest-0af5b60b7abb823f", "wwr-forest-c91a320f94ea770a", "wwr-forest-ddcf6fc698203d14", "wwr-forest-9ce2e49aa8757c03" };
        private static readonly string[] Blocks = { "forest/6271823672192556911/", "forest/518576824/", "forest/75565365/", "forest/7665112017050687200/" };
        private static readonly string[] JumpExtras = {
            "forest/tilemap-167552292", "forest/tilemap-199283987", "forest/tilemap-1083743546", "forest/tilemap-1911171163", "forest/tilemap-1927766106", "forest/tilemap-1992773471", "forest/secret-wall-1397888986",
            "forest/1215955169/directional-mushroom-7376168520802427316", "forest/172335416/checkpoint-9025530827235013759", "forest/1486690034/checkpoint-9025530827235013759",
            "forest/519045362/danger-9159914072777334422", "forest/1803962457/danger-9159914072777334422", "forest-sticker-10" };
        private static readonly string[] FollowExtras = { "forest/tilemap-881790068", "forest/tilemap-987481413", "forest/315962002/checkpoint-9025530827235013759",
            "forest/56593674/directional-mushroom-7376168520802427316", "forest/334431509/directional-mushroom-7376168520802427316", "forest/812767135/directional-mushroom-7376168520802427316", "forest/1951360969/directional-mushroom-7376168520802427316",
            "forest/526585501/danger-9159914072777334422", "forest/1879551495/danger-9159914072777334422", "forest-sticker-5" };
        private static IEnumerable<T> Components<T>(Scene scene) where T : Component => WindwardLevelAuthoringAdapter.Components<T>(scene);
        private static void Text(UnityEngine.Object target, string field, string value)
        { using var so = new SerializedObject(target); so.FindProperty(field).stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
        { using var so = new SerializedObject(target); so.FindProperty(field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
        private static bool Belongs(string name, int index) => name.StartsWith(Blocks[index], StringComparison.Ordinal) ||
            (index == 2 ? JumpExtras.Contains(name) || name.StartsWith("forest/tilemap-199283987/spawn-", StringComparison.Ordinal) : FollowExtras.Contains(name));
        public static string Create()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardForestBranchBuilder.Create");

            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorUtility.scriptCompilationFailed)
                throw new InvalidOperationException("需要已编译的空闲编辑模式。");
            for (int i = 0; i < SceneManager.sceneCount; i++) if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("保留未保存场景。");
            var block = Ember.Core.Editor.EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-level-add-mechanism");
            if (!string.IsNullOrEmpty(block)) throw new InvalidOperationException(block);
            if (AssetDatabase.IsValidFolder(Root)) throw new InvalidOperationException("候选已存在，拒绝覆盖。");
            var original = AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/Game/Levels/Windward/forestLevel.asset"));
            var active = SceneManager.GetActiveScene(); var source = SceneManager.GetSceneByPath(original.ScenePath);
            bool opened = !source.IsValid() || !source.isLoaded; if (opened) source = EditorSceneManager.OpenScene(original.ScenePath, OpenSceneMode.Additive);
            try
            {
                var sourceNames = source.GetRootGameObjects().Select(r => r.name).ToArray();
                foreach (var key in JumpExtras.Concat(FollowExtras)) if (sourceNames.Count(n => n == key) != 1) throw new InvalidOperationException("源根不唯一或缺失：" + key);
                if (sourceNames.Any(n => Belongs(n, 2) && Belongs(n, 3))) throw new InvalidOperationException("新内容归属重复。");
                AssetDatabase.CreateFolder(Path.GetDirectoryName(Root).Replace('\\','/'), Path.GetFileName(Root));
                var rooms = new List<WindwardRoomDefinition>(); var mapping = new List<object>(); var checkpointMoves = new List<object>();
                for (int index = 0; index < 4; index++)
                {
                    string path = Root + "/" + Names[index] + "_Content.unity";
                    string from = index < 2 ? WindwardForestEntranceBuilder.Root + "/" + Names[index] + "_Content.unity" : original.ScenePath;
                    if (!AssetDatabase.CopyAsset(from, path)) throw new IOException("内容复制失败。");
                    var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                    try
                    {
                        SceneManager.SetActiveScene(scene);
                        if (index >= 2) foreach (var root in scene.GetRootGameObjects()) if (!Belongs(root.name, index)) UnityEngine.Object.DestroyImmediate(root);
                        var room = index < 2 ? UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestEntranceBuilder.Root + "/" + Names[index] + ".asset"))) : ScriptableObject.CreateInstance<WindwardRoomDefinition>();
                        room.name = Names[index];
                        var sourceTrigger = Components<WindwardRoomCameraTrigger>(source).Single(t => t.SourceId.StartsWith(Blocks[index], StringComparison.Ordinal) && t.isActiveAndEnabled);
                        var content = Components<WindwardRoomContent>(scene).SingleOrDefault();
                        if (content == null)
                        {
                            content = new GameObject("WindwardRoomContent").AddComponent<WindwardRoomContent>(); content.roomId = Ids[index];
                            var camera = UnityEngine.Object.Instantiate(sourceTrigger.Registration.gameObject); camera.name = sourceTrigger.Registration.name;
                            SceneManager.MoveGameObjectToScene(camera, scene); camera.transform.SetParent(content.transform, true);
                            var trigger = UnityEngine.Object.Instantiate(sourceTrigger.gameObject); trigger.name = sourceTrigger.name;
                            SceneManager.MoveGameObjectToScene(trigger, scene); trigger.transform.SetParent(content.transform, true);
                            content.cameraTrigger = trigger.GetComponent<WindwardRoomCameraTrigger>(); Set(content.cameraTrigger, "_owner", null);
                            Set(content.cameraTrigger, "_registration", camera.GetComponent<Ember.Camera.EmberCameraRegistration>());
                            var confiner = camera.GetComponent<CinemachineConfiner2D>();
                            if (confiner != null)
                            {
                                var oldShape = confiner.BoundingShape2D;
                                if (oldShape == null) throw new InvalidOperationException("原跟随镜头限位形状缺失。");
                                if (!oldShape.transform.IsChildOf(camera.transform))
                                {
                                    var shape = UnityEngine.Object.Instantiate(oldShape.gameObject); shape.name = oldShape.name;
                                    SceneManager.MoveGameObjectToScene(shape, scene); shape.transform.SetParent(content.transform, true);
                                    confiner.BoundingShape2D = shape.GetComponents<Collider2D>().Single();
                                }
                            }
                        }
                        var boundary = index switch { 0 => room.ConnectionBoundary, 1 => new Rect(20,-.85f,40,21.6f), 2 => new Rect(20,20.75f,40,22), _ => new Rect(60,7.4166665f,40,34) };
                        var ports = Enum.GetValues(typeof(WindwardRoomSide)).Cast<WindwardRoomSide>().SelectMany(side => Enumerable.Range(0,3).Select(slot => new WindwardRoomPort { side=side,slot=slot })).ToArray();
                        void Enable(WindwardRoomSide side, int slot, Vector2 spawn, Vector2 size)
                        { var p=ports.Single(p=>p.side==side&&p.slot==slot);p.enabled=true;p.spawn=spawn;p.triggerSize=size; }
                        if(index==0)Enable(WindwardRoomSide.Right,1,new Vector2(18.75f,2.66f),new Vector2(1,4));
                        if(index==1){Enable(WindwardRoomSide.Left,2,new Vector2(25,2.66f),new Vector2(1,4));Enable(WindwardRoomSide.Top,0,new Vector2(26,12.66f),new Vector2(6,1));}
                        if(index==2){Enable(WindwardRoomSide.Bottom,0,new Vector2(25.5f,23.66f),new Vector2(6,1));Enable(WindwardRoomSide.Right,2,new Vector2(58.25f,22.66f),new Vector2(1,6));}
                        if(index==3)Enable(WindwardRoomSide.Left,1,new Vector2(64.5f,19.66f),new Vector2(1,6));
                        var cameraBox=content.cameraTrigger.GetComponent<BoxCollider2D>(); var oldCenter=cameraBox.bounds.center; var oldSize=cameraBox.size;
                        cameraBox.offset=Vector2.zero;
                        if(index==1){cameraBox.transform.position=new Vector3(40,9.875f,0);cameraBox.size=new Vector2(40,21.75f);}
                        if(index==2){cameraBox.transform.position=new Vector3(40,31.375f,0);cameraBox.size=new Vector2(40,21.25f);}
                        if(index==3){cameraBox.transform.position=new Vector3(80,25.625f,0);cameraBox.size=new Vector2(40,28.75f);}
                        foreach(var old in Components<WindwardRoomPortal>(scene).ToArray())UnityEngine.Object.DestroyImmediate(old.gameObject);
                        foreach(var p in ports.Where(p=>p.enabled))
                        {
                            var portal=new GameObject("Port_"+p.Key.Replace('/','_')).AddComponent<WindwardRoomPortal>();portal.transform.SetParent(content.transform,false);portal.transform.position=p.Anchor(boundary);
                            portal.content=content;portal.portKey=p.Key;portal.side=p.side;portal.anchor=p.Anchor(boundary);portal.GetComponent<BoxCollider2D>().isTrigger=true;portal.GetComponent<BoxCollider2D>().size=p.triggerSize;
                        }
                        if(index>=2)foreach(var cp in Components<WindwardCheckpoint>(scene))
                        {
                            var before=cp.RecoveryPosition; float y=index==2?(cp.CheckpointId.StartsWith(Blocks[2],StringComparison.Ordinal)?23.66f:cp.CheckpointId.StartsWith("forest/172335416/",StringComparison.Ordinal)?22.66f:28.66f):cp.CheckpointId.StartsWith("forest/315962002/",StringComparison.Ordinal)?33.66f:14.66f;
                            using(var so=new SerializedObject(cp)){so.FindProperty("_recoveryPosition").vector2Value=new Vector2(before.x,y);so.ApplyModifiedPropertiesWithoutUndo();}
                            checkpointMoves.Add(new{cp.CheckpointId,before=new[]{before.x,before.y},after=new[]{before.x,y},triggerMoved=false});
                        }
                        Text(room,"_roomId",Ids[index]);Text(room,"_contentScenePath",path);Text(room,"_contentSceneGuid",AssetDatabase.AssetPathToGUID(path));Set(room,"_contentScene",AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)));
                        Text(room,"_sourceSceneGuid",AssetDatabase.AssetPathToGUID(original.ScenePath));Text(room,"_sourceCameraKey",sourceTrigger.Registration.CameraKey);Text(room,"_legacyLevelId","forest");
                        Text(room,"_authoringTitle",new[]{"森林入口 · First Step","断路 · Broken Road","蘑菇教学 · Jump using Mushroom","蘑菇森林 · Mushroom Forest"}[index]);
                        Text(room,"_validationStatus","四节点接续候选；新增接口/跟随/机关待本轮运行，未评级");
                        if(index>=2)Text(room,"_challengeEvidence",index==2?"保留未按房间命名的有效根Grid、1原蘑菇、2完整危险区、3检查点及原贴纸；旧停用地图也保留，不以旧机关白盒替代本内容。":"同一跟随镜头段，不按跟随位移拆关；保留完整原限位、4蘑菇、2危险区、2检查点和原贴纸。34单位限位高度超过单屏，制作版型占1×2，未评级。");
                        Text(room,"_normalization",index==0?"上一轮FirstStep内部/接口保持；仅内容引用指向新候选。":index==1?"保持左下(20,2.75)及出生(25,2.66)；连接框y[-.85,20.75]，新增上左槽(26.666667,20.75)、6×1覆盖原竖向口，关内合法出生(26,12.66)。只规范镜头检测上边，未改地图。":index==2?"下左对接BrokenRoad上左；实际竖口在槽位6×1包络内，出生(25.5,23.66)。右下槽(60,24.416667)、1×6覆盖原y22.66通道，出生(58.25,22.66)。原根Grid及真实碰撞/危险区完整保留；三个保存点落地修正。":"左中槽(60,24.416667)、1×6覆盖原21.75地面通道，出生内移至(64.5,19.66)原台阶。连接框固定，不随镜头移动；相机限位原形状/世界坐标保持并移入本内容归属。检查点172335416触发区跨界，显式依赖JumpMushroom。");
                        using(var so=new SerializedObject(room))
                        {
                            so.FindProperty("_connectionBoundary").rectValue=boundary;
                            so.FindProperty("_authoringSize").vector2IntValue=index==3?new Vector2Int(1,2):Vector2Int.one;
                            var list=so.FindProperty("_ports");list.arraySize=12;
                            for(int i=0;i<12;i++){var p=list.GetArrayElementAtIndex(i);var v=ports[i];p.FindPropertyRelative("side").enumValueIndex=(int)v.side;p.FindPropertyRelative("slot").intValue=v.slot;p.FindPropertyRelative("enabled").boolValue=v.enabled;p.FindPropertyRelative("entrance").boolValue=p.FindPropertyRelative("exit").boolValue=true;p.FindPropertyRelative("spawn").vector2Value=v.spawn;p.FindPropertyRelative("triggerSize").vector2Value=v.triggerSize;}
                            var cps=Components<WindwardCheckpoint>(scene).Select(c=>c.CheckpointId).ToArray();list=so.FindProperty("_checkpointIds");list.arraySize=cps.Length;for(int i=0;i<cps.Length;i++)list.GetArrayElementAtIndex(i).stringValue=cps[i];
                            list=so.FindProperty("_requiredRoomIds");list.arraySize=index==1||index==3?1:0;if(list.arraySize==1)list.GetArrayElementAtIndex(0).stringValue=Ids[index==1?0:2];so.ApplyModifiedPropertiesWithoutUndo();
                        }
                        room.Validate();AssetDatabase.CreateAsset(room,Root+"/"+Names[index]+".asset");rooms.Add(room);EditorSceneManager.SaveScene(scene);
                        mapping.Add(new{room.RoomId,source=from,path,boundary=new[]{boundary.x,boundary.y,boundary.width,boundary.height},sourceRoots=scene.GetRootGameObjects().Where(r=>r.GetComponent<WindwardRoomContent>()==null).Select(r=>r.name).ToArray(),ports=ports.Where(p=>p.enabled).Select(p=>new{p.Key,anchor=new[]{p.Anchor(boundary).x,p.Anchor(boundary).y},spawn=new[]{p.spawn.x,p.spawn.y},size=new[]{p.triggerSize.x,p.triggerSize.y}}).ToArray(),cameraTrigger=new{beforeCenter=new[]{oldCenter.x,oldCenter.y},beforeSize=new[]{oldSize.x,oldSize.y},afterCenter=new[]{cameraBox.transform.position.x,cameraBox.transform.position.y},afterSize=new[]{cameraBox.size.x,cameraBox.size.y}},dependencies=room.RequiredRoomIds});
                    }
                    finally{EditorSceneManager.CloseScene(scene,true);}
                }
                var graph=ScriptableObject.CreateInstance<WindwardRoomGraph>();graph.nodes=rooms.Select(r=>new WindwardRoomNode{room=r,authoredWorldOrigin=Vector2.zero}).ToArray();
                graph.connections=new[]{new WindwardRoomConnection{fromRoom=Ids[0],fromPort="Right/1",toRoom=Ids[1],toPort="Left/2"},new WindwardRoomConnection{fromRoom=Ids[1],fromPort="Top/0",toRoom=Ids[2],toPort="Bottom/0"},new WindwardRoomConnection{fromRoom=Ids[2],fromPort="Right/2",toRoom=Ids[3],toPort="Left/1"}};
                graph.Validate();AssetDatabase.CreateAsset(graph,Root+"/ForestBranch_Graph.asset");WindwardRoomBoard.Arrange(graph);AssetDatabase.SaveAssetIfDirty(graph);
                string hostPath=Root+"/ForestBranchHost.unity";if(!AssetDatabase.CopyAsset(WindwardForestEntranceBuilder.Root+"/ForestEntranceHost.unity",hostPath))throw new IOException("宿主复制失败。");
                for(int index=0;index<4;index++)foreach(var port in rooms[index].Ports.Where(p=>p.enabled))foreach(bool neighbors in new[]{false,true})foreach(int state in new[]{0,1,2})
                {
                    string alternate=index==1&&port.side==WindwardRoomSide.Top?"_Top":index==2&&port.side==WindwardRoomSide.Bottom?"_Bottom":"";
                    string label=Names[index]+alternate+(neighbors?"_Adjacent":"_Single")+new[]{"_Locked","_Ready","_Spent"}[state];
                    var trial=ScriptableObject.CreateInstance<WindwardRoomTrial>();trial.graph=graph;trial.startRoom=Ids[index];trial.startPort=port.Key;trial.includeNeighbors=neighbors;trial.waveUnlocked=state!=0;trial.waveUses=state==1?1:0;trial.initialHealth=original.PlayerConfig.Scheme.Life.Initial;AssetDatabase.CreateAsset(trial,Root+"/"+label+"_Trial.asset");
                    var config=UnityEngine.Object.Instantiate(original.PlayerConfig);Text(config,"_scene","ForestBranchHost");config.Configure(config.Graph,port.spawn);AssetDatabase.CreateAsset(config,Root+"/"+label+"_Config.asset");
                    var level=UnityEngine.Object.Instantiate(original);level.name="森林接续 "+label;Text(level,"_levelId","windward-forest-branch-"+label.ToLowerInvariant());Text(level,"_scenePath",hostPath);Set(level,"_playerConfig",config);Set(level,"_roomTrial",trial);Set(level,"_next",null);AssetDatabase.CreateAsset(level,Root+"/"+label+"_Level.asset");
                }
                File.WriteAllText(Evidence+"/candidate-mapping.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{rooms=mapping,checkpointMoves},Newtonsoft.Json.Formatting.Indented));return Root;
            }
            finally{if(opened)EditorSceneManager.CloseScene(source,true);if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);}
        }
    }
}
