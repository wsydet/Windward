using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.Camera;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow.Editor
{
    /// <summary>先保存接口方案，再从现有镜头版型生成空内容；不复制原关卡地形、机关或宿主。</summary>
    public static class WindwardRoomCreator
    {
        private static void RequireEdit()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating)
                throw new InvalidOperationException("请在编译完成的编辑模式制作小关。");
        }
        public static WindwardRoomDefinition CreatePlan(string folder,string title,Vector2Int size,Rect boundary,Vector2 spawn,WindwardRoomDefinition cameraTemplate,WindwardLevel gameplayTemplate,Action<WindwardRoomDefinition> configure=null)
        {
            RequireEdit();
            if(!folder.StartsWith(WindwardAuthoringAssets.Root+"/",StringComparison.Ordinal)||folder.Split('/').Any(p=>p is ".." or ".")||
               string.IsNullOrWhiteSpace(title)||size.x<1||size.y<1||cameraTemplate==null||gameplayTemplate?.RoomTrial?.graph==null)
                throw new ArgumentException("需有效的Windward候选目录、名称、尺寸和已有小关镜头/玩法版型。");
            if(AssetDatabase.IsValidFolder(folder)||Directory.Exists(folder))throw new InvalidOperationException("小关目录已存在，拒绝覆盖。");
            string id="wwr-authored-"+Guid.NewGuid().ToString("N");
            var room=ScriptableObject.CreateInstance<WindwardRoomDefinition>();room.name=Path.GetFileName(folder);
            try
            {
                var so=new SerializedObject(room);
                so.FindProperty("_roomId").stringValue=id;so.FindProperty("_contentScenePath").stringValue=folder+"/Content.unity";
                so.FindProperty("_sourceCameraKey").stringValue=id+".camera";so.FindProperty("_sourceSceneGuid").stringValue=cameraTemplate.ContentSceneGuid;
                so.FindProperty("_legacyLevelId").stringValue=cameraTemplate.LegacyLevelId;
                so.FindProperty("_wholeBodyVerticalCrossing").boolValue=true;
                so.FindProperty("_authoringTitle").stringValue=title;so.FindProperty("_authoringSize").vector2IntValue=size;
                so.FindProperty("_portLayout").enumValueIndex=(int)WindwardRoomPortLayout.ScreenPerimeter;so.FindProperty("_portGridSize").vector2IntValue=size;
                so.FindProperty("_connectionBoundary").rectValue=boundary;so.FindProperty("_hasDefaultSpawn").boolValue=true;so.FindProperty("_defaultSpawn").vector2Value=spawn;
                so.FindProperty("_authoringCameraTemplate").objectReferenceValue=cameraTemplate;so.FindProperty("_authoringGameplayTemplate").objectReferenceValue=gameplayTemplate;
                so.FindProperty("_authoringFootprint").vector2Value=cameraTemplate.AuthoringFootprint;
                so.FindProperty("_validationStatus").stringValue="接口方案；内容未生成，出生/接口净空待地形制作后验证";
                so.FindProperty("_puzzleGeometryVersion").intValue=WindwardRoomPuzzleStandard.Version;
                var ports=so.FindProperty("_ports");ports.arraySize=2*(WindwardRoomPuzzleStandard.SlotsPerUnit(WindwardRoomSide.Top)*size.x+3*size.y);int index=0;
                foreach(WindwardRoomSide side in Enum.GetValues(typeof(WindwardRoomSide)))
                    for(int slot=0;slot<WindwardRoomPuzzleStandard.SlotsPerUnit(side)*(side is WindwardRoomSide.Top or WindwardRoomSide.Bottom?size.x:size.y);slot++)
                    {var p=ports.GetArrayElementAtIndex(index++);p.FindPropertyRelative("side").enumValueIndex=(int)side;p.FindPropertyRelative("slot").intValue=slot;p.FindPropertyRelative("enabled").boolValue=false;p.FindPropertyRelative("entrance").boolValue=true;p.FindPropertyRelative("exit").boolValue=true;p.FindPropertyRelative("triggerSize").vector2Value=new Vector2(1,3);}
                so.ApplyModifiedPropertiesWithoutUndo();configure?.Invoke(room);room.Validate();
                WindwardAuthoringAssets.EnsureFolder(folder);AssetDatabase.CreateAsset(room,folder+"/Room.asset");AssetDatabase.SaveAssetIfDirty(room);
                WindwardRoomSceneGuides.Invalidate();return room;
            }
            catch{if(!EditorUtility.IsPersistent(room))UnityEngine.Object.DestroyImmediate(room);throw;}
        }
        public static void GenerateContent(WindwardRoomDefinition room)
        {
            RequireEdit();room.Validate();
            string path=room.ContentScenePath;
            if(!EditorUtility.IsPersistent(room)||!path.StartsWith(WindwardAuthoringAssets.Root+"/",StringComparison.Ordinal)||room.HasContentScene||File.Exists(path))
                throw new InvalidOperationException("仅为已保存且尚未生成的接口方案新建场景；拒绝覆盖既有内容。");
            var source=room.AuthoringCameraTemplate;
            if(source==null||!source.HasContentScene||source.AuthoringSize!=room.AuthoringSize)
                throw new InvalidOperationException("请选择同占屏尺寸的已实现镜头版型，保留其固定/跟随行为。");
            var active=SceneManager.GetActiveScene();var template=SceneManager.GetSceneByPath(source.ContentScenePath);
            bool opened=!template.IsValid()||!template.isLoaded;Scene scene=default;
            if(opened)template=EditorSceneManager.OpenScene(source.ContentScenePath,OpenSceneMode.Additive);
            try
            {
                var content=WindwardLevelAuthoringAdapter.Components<WindwardRoomContent>(template).Single();
                var trigger=content.cameraTrigger;var registration=trigger.Registration;
                var originalRoots=new[]{trigger.gameObject,registration.gameObject}.Distinct().ToArray();
                if(originalRoots.Any(a=>originalRoots.Any(b=>a!=b&&a.transform.IsChildOf(b.transform))))throw new InvalidOperationException("镜头版型层级嵌套，请先提供独立镜头版型。");
                foreach(var root in originalRoots)
                    if(root.GetComponentsInChildren<Game.Player.PlayerController>(true).Length>0||root.GetComponentsInChildren<Game.SceneFlow.GameSceneParticipant>(true).Length>0||root.GetComponentsInChildren<WindwardRoomContent>(true).Length>0)
                        throw new InvalidOperationException("镜头版型夹带玩家、宿主或内容根，停止复制。");
                scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
                var mapping=new Dictionary<UnityEngine.Object,UnityEngine.Object>();var clones=new List<GameObject>();
                Vector2 delta=room.ConnectionBoundary.center-source.ConnectionBoundary.center;
                foreach(var root in originalRoots)
                {
                    var copy=UnityEngine.Object.Instantiate(root);copy.name=root==trigger.gameObject?"RoomCameraBoundary":"RoomCamera";
                    SceneManager.MoveGameObjectToScene(copy,scene);copy.transform.position+=(Vector3)delta;clones.Add(copy);
                    var from=root.GetComponentsInChildren<Transform>(true);var to=copy.GetComponentsInChildren<Transform>(true);
                    for(int i=0;i<from.Length;i++)
                    {mapping[from[i].gameObject]=to[i].gameObject;var a=from[i].GetComponents<Component>();var b=to[i].GetComponents<Component>();for(int j=0;j<a.Length;j++)mapping[a[j]]=b[j];}
                }
                foreach(var component in clones.SelectMany(c=>c.GetComponentsInChildren<Component>(true)))
                {
                    using var so=new SerializedObject(component);var prop=so.GetIterator();
                    while(prop.Next(true))if(prop.propertyType==SerializedPropertyType.ObjectReference&&prop.objectReferenceValue!=null)
                    {
                        var value=prop.objectReferenceValue;
                        if(mapping.TryGetValue(value,out var replacement))prop.objectReferenceValue=replacement;
                        else if(!EditorUtility.IsPersistent(value)&&(value is GameObject go&&go.scene!=scene||value is Component c&&c.gameObject.scene!=scene))
                            throw new InvalidOperationException("镜头版型含未声明的外部场景引用："+component.name+" / "+prop.propertyPath);
                    }
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                var newTrigger=(WindwardRoomCameraTrigger)mapping[trigger];var newRegistration=(EmberCameraRegistration)mapping[registration];
                var regSo=new SerializedObject(newRegistration);regSo.FindProperty("_cameraKey").stringValue=room.RoomId+".camera";regSo.FindProperty("_activateOnAwake").boolValue=false;regSo.ApplyModifiedPropertiesWithoutUndo();
                var triggerSo=new SerializedObject(newTrigger);triggerSo.FindProperty("_sourceId").stringValue=room.RoomId+".camera-boundary";triggerSo.FindProperty("_owner").objectReferenceValue=null;triggerSo.ApplyModifiedPropertiesWithoutUndo();
                var box=newTrigger.GetComponent<BoxCollider2D>();var scale=newTrigger.transform.lossyScale;
                if(box==null||Mathf.Abs(scale.x)<.001f||Mathf.Abs(scale.y)<.001f)throw new InvalidOperationException("镜头版型缺少有效边界BoxCollider。");
                box.isTrigger=true;box.offset=Vector2.zero;box.size=new Vector2(room.ConnectionBoundary.width/Mathf.Abs(scale.x),room.ConnectionBoundary.height/Mathf.Abs(scale.y));newTrigger.transform.position=room.ConnectionBoundary.center;
                var holder=new GameObject("__WindwardRoomContent");SceneManager.MoveGameObjectToScene(holder,scene);
                var newContent=holder.AddComponent<WindwardRoomContent>();newContent.roomId=room.RoomId;newContent.cameraTrigger=newTrigger;newTrigger.transform.SetParent(holder.transform,true);
                var sourceMap=WindwardLevelAuthoringAdapter.Components<Tilemap>(template).FirstOrDefault();
                var sourceGrid=sourceMap?.GetComponentInParent<Grid>();
                if(sourceMap==null||sourceGrid==null)throw new InvalidOperationException("镜头版型缺少可复用的Grid/Tilemap规则。");
                var gridGo=new GameObject("Grid",typeof(Grid));SceneManager.MoveGameObjectToScene(gridGo,scene);var grid=gridGo.GetComponent<Grid>();EditorUtility.CopySerialized(sourceGrid,grid);gridGo.transform.position=room.ConnectionBoundary.min;
                gridGo.layer=sourceGrid.gameObject.layer;
                var mapGo=new GameObject("Terrain",typeof(Tilemap),typeof(TilemapRenderer),typeof(TilemapCollider2D));mapGo.transform.SetParent(gridGo.transform,false);mapGo.layer=sourceMap.gameObject.layer;
                var map=mapGo.GetComponent<Tilemap>();map.tileAnchor=sourceMap.tileAnchor;map.orientation=sourceMap.orientation;map.orientationMatrix=sourceMap.orientationMatrix;
                var renderer=mapGo.GetComponent<TilemapRenderer>();var sourceRenderer=sourceMap.GetComponent<TilemapRenderer>();
                renderer.sharedMaterials=sourceRenderer.sharedMaterials;renderer.sortingLayerID=sourceRenderer.sortingLayerID;renderer.sortingOrder=sourceRenderer.sortingOrder;
                if(!EditorSceneManager.SaveScene(scene,path))throw new IOException("新内容场景保存失败，方案仍保留。");
                var roomSo=new SerializedObject(room);roomSo.FindProperty("_contentSceneGuid").stringValue=AssetDatabase.AssetPathToGUID(path);roomSo.FindProperty("_contentScene").objectReferenceValue=AssetDatabase.LoadAssetAtPath<SceneAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
                roomSo.FindProperty("_validationStatus").stringValue="白盒保护边与接口已生成；核心内容制作及出生/运行验收待完成";roomSo.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.SaveAssetIfDirty(room);
                if(room.PuzzleGeometryVersion>=4)newTrigger.ConfigureRoom(room);
                WindwardRoomAuthoring.SyncEndpoints(room);WindwardRoomProtectionBuilder.Build(room,scene);EditorSceneManager.SaveScene(scene);WindwardRoomSceneGuides.Invalidate();
                if(!string.IsNullOrWhiteSpace(room.AuthoringTheme)) WindwardRoomProduction.WriteReceipt(room,null,"empty-content","");
            }
            finally
            {
                if(scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);
                if(opened)EditorSceneManager.CloseScene(template,true);
                if(active.IsValid()&&active.isLoaded)SceneManager.SetActiveScene(active);
            }
        }
        /// <summary>复用既有房间/宿主，制作独立目录的明确默认或端口Profile预设，不改旧预设。</summary>
        public static WindwardLevel CreateTrialPreset(string folder, WindwardRoomDefinition room, WindwardRoomGraph graph,
            WindwardLevel source, string startPort, bool adjacent, bool spent = false, bool afterUnlock = false, bool bindSharedGraph = true, bool authoringReview = false)
        {
            RequireEdit();
            if (string.IsNullOrEmpty(folder) || !folder.StartsWith(WindwardAuthoringAssets.Root + "/", StringComparison.Ordinal) ||
                folder.Split('/').Any(p => p is "." or "..") || room == null || !room.HasContentScene ||
                graph == null || !graph.nodes.Any(n => n.room == room) || source?.RoomTrial == null || room.AbilityProfile == null)
                throw new ArgumentException("需有效候选目录、真实Profile、原房间、所在图和玩法版型。");
            if (Directory.Exists(folder) || AssetDatabase.IsValidFolder(folder)) throw new InvalidOperationException("预设目录已存在，拒绝覆盖。");
            graph.Validate();
            if(bindSharedGraph)foreach(var node in graph.nodes)WindwardRoomProtectionBuilder.BindGraph(node.room,graph);
            var route = new WindwardRoomAbilityRoute(room, source.PlayerConfig.Powers);
            if (afterUnlock && !route.IsUnlock || route.IsAfterPort(startPort) && !afterUnlock)
                throw new InvalidOperationException("解锁后入口必须声明为真实解锁关的解锁后诊断。");
            var position = room.StartSpawn(startPort);
            string entryId = room.TrialEntryCheckpointId(startPort);
            var trial = UnityEngine.Object.Instantiate(source.RoomTrial);
            trial.authoringReview = authoringReview; trial.graph = graph; trial.startRoom = room.RoomId; trial.startPort = startPort ?? ""; trial.includeNeighbors = adjacent;
            trial.abilityMode = afterUnlock ? WindwardAbilityTrialMode.AfterUnlockDiagnostic : WindwardAbilityTrialMode.Profile;
            trial.waveUnlocked = true; trial.waveUses = spent ? 0 : 1;
            trial.worldConditions = "隔离允许集合：" + string.Join(", ", (afterUnlock ? route.After : route.AtPort(startPort)).AllowedIds) +
                (afterUnlock ? "；明确种入本关完成事件，不代替真实接触验收。" : "；不种入解锁完成事件，不代表正式前序路线。");
            trial.initialHealth = Mathf.Min(trial.initialHealth, source.PlayerConfig.Scheme.Life.Maximum);
            try { using (trial.Capture(source.PlayerConfig.Powers, entryId)) { } }
            catch { UnityEngine.Object.DestroyImmediate(trial); throw; }
            WindwardAuthoringAssets.EnsureFolder(folder);
            AssetDatabase.CreateAsset(trial, folder + "/Trial.asset");
            var config = UnityEngine.Object.Instantiate(source.PlayerConfig); config.Configure(config.Graph, position);
            AssetDatabase.CreateAsset(config, folder + "/Config.asset");
            var level = UnityEngine.Object.Instantiate(source);
            var so = new SerializedObject(level);
            so.FindProperty("_levelId").stringValue = "windward-migration-" + Guid.NewGuid().ToString("N");
            so.FindProperty("_entrySpawnId").stringValue = entryId;
            so.FindProperty("_playerConfig").objectReferenceValue = config; so.FindProperty("_roomTrial").objectReferenceValue = trial;
            so.FindProperty("_next").objectReferenceValue = null; so.FindProperty("_chapterRoute").objectReferenceValue = null;
            so.ApplyModifiedPropertiesWithoutUndo(); level.name = room.AuthoringTitle + " · " + Path.GetFileName(folder);
            AssetDatabase.CreateAsset(level, folder + "/Level.asset");
            AssetDatabase.SaveAssetIfDirty(trial); AssetDatabase.SaveAssetIfDirty(config); AssetDatabase.SaveAssetIfDirty(level);
            return level;
        }
        public static void CreateDefaultTrials(WindwardRoomDefinition room,WindwardRoomGraph graph)
        {
            RequireEdit();
            if(!room.HasContentScene||!room.HasDefaultSpawn||graph==null||!graph.nodes.Any(n=>n.room==room)||room.AuthoringGameplayTemplate?.RoomTrial==null)
                throw new InvalidOperationException("需已生成内容、默认出生点、所在编排和玩法版型。");
            if (room.AbilityProfile == null) throw new InvalidOperationException("先选择真实能力允许集合，再生成Profile试玩。");
            room.AbilityProfile.Capture(room.AuthoringGameplayTemplate.PlayerConfig.Powers);
            graph.Validate();var source=room.AuthoringGameplayTemplate;string folder=Path.GetDirectoryName(AssetDatabase.GetAssetPath(room)).Replace('\\','/')+"/DefaultTrials";
            if(AssetDatabase.IsValidFolder(folder)||Directory.Exists(folder))throw new InvalidOperationException("默认点预设目录已存在，保留已有预设。");
            WindwardAuthoringAssets.EnsureFolder(folder);
            foreach(bool adjacent in new[]{false,true})foreach(string state in new[]{"Ready","Spent"})
            {
                string prefix=folder+"/"+(adjacent?"Adjacent":"Single")+"_"+state;
                var trial=UnityEngine.Object.Instantiate(source.RoomTrial);trial.abilityMode=WindwardAbilityTrialMode.Profile;trial.graph=graph;trial.startRoom=room.RoomId;trial.startPort="";trial.includeNeighbors=adjacent;trial.waveUnlocked=state!="Locked";trial.waveUses=state=="Ready"?1:0;
                trial.initialHealth=Mathf.Min(source.RoomTrial.initialHealth,source.PlayerConfig.Scheme.Life.Maximum);AssetDatabase.CreateAsset(trial,prefix+"_Trial.asset");
                var config=UnityEngine.Object.Instantiate(source.PlayerConfig);config.Configure(config.Graph,room.DefaultSpawn);AssetDatabase.CreateAsset(config,prefix+"_Config.asset");
                var level=UnityEngine.Object.Instantiate(source);level.name=room.AuthoringTitle+" 默认点 "+state;
                var so=new SerializedObject(level);so.FindProperty("_levelId").stringValue="windward-authored-"+Guid.NewGuid().ToString("N");so.FindProperty("_entrySpawnId").stringValue=room.RoomId+".default";
                so.FindProperty("_playerConfig").objectReferenceValue=config;so.FindProperty("_roomTrial").objectReferenceValue=trial;so.FindProperty("_next").objectReferenceValue=null;so.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.CreateAsset(level,prefix+"_Level.asset");
                AssetDatabase.SaveAssetIfDirty(trial);AssetDatabase.SaveAssetIfDirty(config);AssetDatabase.SaveAssetIfDirty(level);
            }
            if(!string.IsNullOrWhiteSpace(room.AuthoringTheme)) WindwardRoomProduction.WriteReceipt(room,graph,"trial-presets","");
        }
    }

    public sealed class WindwardRoomCreationWindow:EditorWindow
    {
        private WindwardRoomGraph _graph;
        private string _folder=WindwardAuthoringAssets.Root+"/AuthoredRooms",_name="NewRoom",_title="新小关",_status;
        private Vector2Int _size=Vector2Int.one;private Vector2 _origin,_spawn=new(3,3);
        private WindwardRoomDefinition _camera;private WindwardLevel _gameplay;
        [SerializeField] private WindwardRoomProduction.Options _production = new();
        [SerializeField] private WindwardRoomInterfaceDraft _interfaces = new();
        private Vector2 _scroll;
        public static void Open(WindwardRoomGraph graph)
        {var window=GetWindow<WindwardRoomCreationWindow>("新建小关 · 接口先行");window._graph=graph;window.minSize=new Vector2(440,390);window.Show();}
        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUILayout.HelpBox("先保存尺寸、接口与出生方案，再生成空内容。生成后按Scene预留提示铺设地形；出生没有支撑时不能正式试玩。",MessageType.Info);
            using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                _folder=EditorGUILayout.TextField("候选父目录",_folder);_name=EditorGUILayout.TextField("新建目录名",_name);_title=EditorGUILayout.TextField("显示名称",_title);
                _size=EditorGUILayout.Vector2IntField("占屏宽 × 高",_size);_origin=EditorGUILayout.Vector2Field("实际世界左下角",_origin);
                _spawn=EditorGUILayout.Vector2Field("默认出生（相对左下角）",_spawn);
                _camera=(WindwardRoomDefinition)EditorGUILayout.ObjectField("同尺寸镜头版型",_camera,typeof(WindwardRoomDefinition),false);
                _gameplay=(WindwardLevel)EditorGUILayout.ObjectField("已有玩法试玩版型",_gameplay,typeof(WindwardLevel),false);
                using(var plan=new SerializedObject(this))
                {
                    plan.Update();
                    var options = plan.FindProperty("_production");
                    foreach (string key in new[] { "theme", "before", "after", "grants", "grantId", "afterPorts", "triggerObjectPlan" })
                        EditorGUILayout.PropertyField(options.FindPropertyRelative(key), true);
                    plan.ApplyModifiedProperties();
                }
                _interfaces.size = _size; _interfaces.origin = _origin; _interfaces.geometryVersion = WindwardRoomPuzzleStandard.Version;
                WindwardRoomInterfacePanel.Draw(_interfaces);
                EditorGUILayout.LabelField("外围槽",(10*_size.x+6*_size.y)+" · 顶底每屏5槽、左右每屏3槽");
                if(GUILayout.Button("① 保存接口方案并加入编排",GUILayout.Height(28)))
                {
                    try
                    {
                        if(string.IsNullOrWhiteSpace(_name)||_name.IndexOfAny(Path.GetInvalidFileNameChars())>=0||_name.Contains('/')||_name.Contains('\\'))throw new ArgumentException("目录名须是有效单段名称。");
                        if (_interfaces.entries.Count == 0) throw new ArgumentException("请先添加至少一个明确出入口；未配置可继续保留在此面板草稿。");
                        _production.interfaces = _interfaces;
                        var room=WindwardRoomProduction.CreatePlan(_folder+"/"+_name,_title,_size,WindwardRoomPuzzleStandard.Boundary(_origin,_size),_origin+_spawn,_camera,_gameplay,_production);
                        if(_graph!=null){Undo.RecordObject(_graph,"加入新小关接口方案");_graph.nodes=_graph.nodes.Append(new WindwardRoomNode{room=room,graphPosition=new Vector2(60,60),authoredWorldOrigin=_origin}).ToArray();EditorUtility.SetDirty(_graph);}
                        Selection.activeObject=room;var board=GetWindow<WindwardRoomGraphWindow>();board.SelectGraph(_graph);board.SelectRoom(room.RoomId);_status="方案已保存；在编排侧栏维护通道口，再生成内容场景。";
                    }
                    catch(Exception error){_status=error.Message;}
                }
            }
            if(!string.IsNullOrEmpty(_status))EditorGUILayout.HelpBox(_status,MessageType.Info);
            EditorGUILayout.EndScrollView();
        }
    }
}
