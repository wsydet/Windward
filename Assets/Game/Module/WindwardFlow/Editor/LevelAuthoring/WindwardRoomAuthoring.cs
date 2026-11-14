using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.LevelAuthoring.Editor;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    public static class WindwardRoomAuthoring
    {
        public static void SyncEndpoints(WindwardRoomDefinition room, bool keepOpen = false)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("请先停止正式试玩。");
            room.Validate();
            if(AssetDatabase.AssetPathToGUID(room.ContentScenePath)!=room.ContentSceneGuid)throw new InvalidOperationException("内容GUID与路径不符，停止同步。");
            var active=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(room.ContentScenePath);
            bool opened=!scene.IsValid()||!scene.isLoaded;
            if(opened)scene=EditorSceneManager.OpenScene(room.ContentScenePath,OpenSceneMode.Additive);
            try
            {
                var content=WindwardLevelAuthoringAdapter.Components<WindwardRoomContent>(scene).Single();
                var endpoints=room.ActiveEndpoints.ToArray();var portals=WindwardLevelAuthoringAdapter.Components<WindwardRoomPortal>(scene).ToArray();
                if(portals.GroupBy(p=>p.portKey).Any(g=>g.Count()>1))throw new InvalidOperationException("内容有重复接口身份，请先核对来源。");
                if(portals.Any(p=>!endpoints.Any(e=>e.Key==p.portKey)&&!p.name.StartsWith("__RoomPortal_")&&!p.name.StartsWith("__RoomOpening_")))
                    throw new InvalidOperationException("存在手工维护的旧出口，请先显式迁移其身份；不会自动删除。");
                if(portals.Any(p=>!endpoints.Any(e=>e.Key==p.portKey)&&(p.transform.childCount>0||p.GetComponents<Component>().Length!=3)))
                    throw new InvalidOperationException("旧生成出口附有额外内容，请先显式迁移；不会自动删除。");
                int undo=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("同步小关实际通道口");
                if (WindwardRoomPuzzleStandard.HasStandardEndpoints(room))
                {
                    var camera = content.cameraTrigger;
                    var bounds = camera == null ? null : camera.GetComponent<BoxCollider2D>();
                    if (bounds == null || Mathf.Abs(Mathf.DeltaAngle(camera.transform.eulerAngles.z, 0)) > .01f ||
                        Mathf.Abs(camera.transform.lossyScale.x) < .001f || Mathf.Abs(camera.transform.lossyScale.y) < .001f)
                        throw new InvalidOperationException("标准尺寸同步需要未旋转且缩放有效的镜头边界BoxCollider；不会猜测变换。");
                    Undo.RecordObjects(new UnityEngine.Object[] { camera.transform, bounds }, "同步标准房间边界");
                    if(room.PuzzleGeometryVersion>=4)
                    {
                        var vcam=camera.Camera;
                        Undo.RecordObject(vcam,"更新42格镜头");
                        var policy=vcam.GetComponent<WindwardRoomCameraPolicy>();
                        if(policy==null)policy=Undo.AddComponent<WindwardRoomCameraPolicy>(vcam.gameObject);else Undo.RecordObject(policy,"同步镜头边界");
                        camera.ConfigureRoom(room);
                        vcam.transform.position=new Vector3(room.ConnectionBoundary.center.x,
                            room.PortGridSize.y==1?room.ConnectionBoundary.yMax-WindwardRoomPuzzleStandard.ViewHeight*.5f:vcam.transform.position.y,vcam.transform.position.z);
                    }
                    camera.transform.position = room.ConnectionBoundary.center;
                    bounds.offset = Vector2.zero;
                    bounds.size = new Vector2(room.ConnectionBoundary.width / Mathf.Abs(camera.transform.lossyScale.x),
                        room.ConnectionBoundary.height / Mathf.Abs(camera.transform.lossyScale.y));
                }
                foreach(var old in portals.Where(p=>!endpoints.Any(e=>e.Key==p.portKey)))Undo.DestroyObjectImmediate(old.gameObject);
                foreach(var endpoint in endpoints)
                {
                    var portal=portals.FirstOrDefault(p=>p!=null&&p.portKey==endpoint.Key);
                    if(portal==null)
                    {
                        var go=new GameObject(endpoint.IsOpening?"__RoomOpening_"+endpoint.Key:"__RoomPortal_"+endpoint.Key.Replace('/','_'));
                        SceneManager.MoveGameObjectToScene(go,scene);Undo.RegisterCreatedObjectUndo(go,"新增实际通道口");portal=Undo.AddComponent<WindwardRoomPortal>(go);
                    }
                    Undo.RecordObjects(new UnityEngine.Object[]{portal,portal.transform,portal.GetComponent<BoxCollider2D>()},"同步实际通道口参数");
                    portal.content=content;portal.portKey=endpoint.Key;portal.side=endpoint.side;portal.anchor=room.Anchor(endpoint);portal.transform.position=portal.anchor;
                    bool standard=WindwardRoomPuzzleStandard.IsStandardVersion(WindwardRoomPuzzleStandard.VersionFor(room,endpoint));
                    portal.constrainAperture=endpoint.IsOpening||standard;
                    portal.requireWholeBodyCrossing=room.WholeBodyVerticalCrossing&&endpoint.side is (WindwardRoomSide.Top or WindwardRoomSide.Bottom);
                    if(standard)
                    {
                        var aperture=WindwardRoomPuzzleStandard.Aperture(room,endpoint);
                        bool horizontal=endpoint.side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
                        portal.apertureMin=horizontal?aperture.xMin:aperture.yMin;
                        portal.apertureMax=horizontal?aperture.xMax:aperture.yMax;
                    }
                    else if(endpoint.IsOpening){var opening=room.Openings.Single(o=>o.id==endpoint.Key);portal.apertureMin=opening.min;portal.apertureMax=opening.max;}
                    var shape=portal.GetComponent<BoxCollider2D>();shape.isTrigger=true;shape.offset=Vector2.zero;shape.size=endpoint.triggerSize;
                }
                // 只同步显式生成过的保护边，旧关手工地形必须走局部迁移。
                if (WindwardRoomProtectionBuilder.HasGeneratedBorder(room, scene))
                    WindwardRoomProtectionBuilder.Build(room, scene);
                Undo.CollapseUndoOperations(undo);EditorSceneManager.MarkSceneDirty(scene);
                if(opened && !keepOpen)EditorSceneManager.SaveScene(scene);
            }
            finally{if(opened && !keepOpen)EditorSceneManager.CloseScene(scene,true);SceneManager.SetActiveScene(active);}
        }
        public static IEnumerable<EmberLevelDiagnostic> Validate(WindwardLevel level, Scene host, EmberLevelTrialRequest trial)
        {
            var errors = new List<EmberLevelDiagnostic>(); var opened = new List<Scene>();
            void Error(string message, UnityEngine.Object target) => errors.Add(new("windward.room", message, EmberLevelSeverity.Error, target));
            try
            {
                var run = level.RoomTrial; run.graph.Validate();
                if (run.allowIncompleteInterfaceReview && !run.authoringReview)
                    Error("接口待修排查只允许效果查看预设。", run);
                bool interfaceReview = run.authoringReview && run.allowIncompleteInterfaceReview;
                void GeometryIssue(string message, UnityEngine.Object target)
                {
                    if (interfaceReview) errors.Add(new EmberLevelDiagnostic("windward.room.interface-review",
                        "待修接口/既有落点：" + message, EmberLevelSeverity.Warning, target));
                    else Error(message, target);
                }
                run.CaptureAbilities(level.PlayerConfig.Powers);
                if (run.abilityMode == WindwardAbilityTrialMode.LegacyDiagnostic)
                    errors.Add(new EmberLevelDiagnostic("windward.ability-legacy", "历史到达诊断：未施加房间能力Profile，不能计作能力规则验收。", EmberLevelSeverity.Warning, run));
                if (run.initialHealth <= 0 || run.initialHealth > level.PlayerConfig.Scheme.Life.Maximum)
                    Error("生命初态超出已有方案范围。", run);
                var ids = new HashSet<string> { run.startRoom };
                if (run.includeNeighbors) ids.UnionWith(run.graph.PhysicalNeighbors(run.startRoom));
                var queue = new Queue<string>(ids);
                while (queue.Count > 0)
                    foreach (var dependency in run.graph.Room(queue.Dequeue()).RequiredRoomIds)
                        if (ids.Add(dependency)) queue.Enqueue(dependency);
                var contentScenes = new List<Scene>();
                foreach (var id in ids)
                {
                    var room = run.graph.Room(id);
                    if(!room.HasContentScene){Error("接口方案尚未生成内容场景。",room);continue;}
                    if (AssetDatabase.AssetPathToGUID(room.ContentScenePath) != room.ContentSceneGuid)
                        Error("内容路径与稳定Scene GUID不一致。", room);
                    var scene = SceneManager.GetSceneByPath(room.ContentScenePath);
                    if (!scene.IsValid() || !scene.isLoaded) { scene = EditorSceneManager.OpenScene(room.ContentScenePath, OpenSceneMode.Additive); opened.Add(scene); }
                    contentScenes.Add(scene);
                    var actualCheckpoints = WindwardLevelAuthoringAdapter.Components<WindwardCheckpoint>(scene).Select(c => c.CheckpointId).OrderBy(x => x).ToArray();
                    if (room.CheckpointIds.Length > 0 && !room.CheckpointIds.OrderBy(x => x).SequenceEqual(actualCheckpoints))
                        Error("内容检查点清单与描述不一致。", room);
                    var content = WindwardLevelAuthoringAdapter.Components<WindwardRoomContent>(scene).ToArray();
                    if (run.abilityMode != WindwardAbilityTrialMode.LegacyDiagnostic)
                    {
                        var abilityRoute = new WindwardRoomAbilityRoute(room, level.PlayerConfig.Powers);
                        var zones = WindwardLevelAuthoringAdapter.Components<WindwardRoomUnlockZone>(scene).ToArray();
                        if (abilityRoute.IsUnlock)
                        {
                            if (zones.Length != 1 || zones[0].grantId != abilityRoute.GrantId || zones[0].content == null ||
                                zones[0].content.roomId != id || !zones[0].isActiveAndEnabled || !zones[0].GetComponent<BoxCollider2D>().isTrigger)
                                Error("解锁关需要唯一且启用的明确接触事件对象，事件ID/内容身份/Trigger必须匹配冻结方案。", room);
                        }
                        else if (zones.Length != 0) Error("普通关不能带未声明的能力解锁事件。", room);
                    }
                    if (content.Length != 1 || content[0].roomId != id || content[0].cameraTrigger == null ||
                        WindwardLevelAuthoringAdapter.Components<PlayerController>(scene).Any() ||
                        WindwardLevelAuthoringAdapter.Components<Game.SceneFlow.GameSceneParticipant>(scene).Any())
                        Error("内容身份、镜头或宿主唯一性不合法。", room);
                    foreach (var root in scene.GetRootGameObjects()) errors.AddRange(new WindwardObjectAdapter().Validate(root));
                    if(room.Openings.Length>0&&WindwardLevelAuthoringAdapter.Components<WindwardRoomPortal>(scene)
                        .Any(p=>!room.ActiveEndpoints.Any(e=>e.Key==p.portKey)))
                        Error("连续口内容仍有未迁移的额外出口触发器。",room);
                    foreach (var port in room.ActiveEndpoints)
                    {
                        var portals = WindwardLevelAuthoringAdapter.Components<WindwardRoomPortal>(scene).Where(p => p.portKey == port.Key).ToArray();
                        if (portals.Length != 1 || Vector2.Distance(portals[0].transform.position, room.Anchor(port)) > .001f ||
                            portals[0].GetComponent<BoxCollider2D>().size != port.triggerSize || portals[0].anchor != room.Anchor(port) || portals[0].side != port.side)
                            Error("实际出口触发区与端口数据不一致：" + port.Key, room);
                        if(portals.Length==1&&portals[0].requireWholeBodyCrossing!=(room.WholeBodyVerticalCrossing&&port.side is (WindwardRoomSide.Top or WindwardRoomSide.Bottom)))
                            Error("实际竖向交接判定与小关声明不一致："+port.Key,room);
                        if (port.IsOpening && portals.Length == 1)
                        {
                            var opening = room.Openings.Single(o => o.id == port.Key);
                            if (!portals[0].constrainAperture || Mathf.Abs(portals[0].apertureMin - opening.min) > .001f ||
                                Mathf.Abs(portals[0].apertureMax - opening.max) > .001f)
                                Error("实际连续通道口缺少完整玩家范围检查：" + port.Key, room);
                        }
                        if (content.Length == 1 && content[0].cameraTrigger != null)
                        {
                            var bounds = content[0].cameraTrigger.GetComponent<BoxCollider2D>().bounds;
                            var expected = room.PuzzleGeometryVersion>=4 ? WindwardRoomPuzzleStandard.PassageBoundary(room.ConnectionBoundary,room.PuzzleGeometryVersion) : new Rect(bounds.min,bounds.size);
                            if(room.PuzzleGeometryVersion>=4 && (Vector2.Distance(bounds.size,room.ConnectionBoundary.size)>.01f||Vector2.Distance(bounds.center,room.ConnectionBoundary.center)>.01f))
                                Error("镜头外框与小关外保护边范围不一致。",room);
                            float edge = port.side switch { WindwardRoomSide.Left => expected.xMin, WindwardRoomSide.Right => expected.xMax,
                                WindwardRoomSide.Top => expected.yMax, _ => expected.yMin };
                            var anchor = room.Anchor(port);
                            if (Mathf.Abs(edge - (port.side is WindwardRoomSide.Left or WindwardRoomSide.Right ? anchor.x : anchor.y)) > .001f)
                                Error("实际镜头触发边缘与标准接口不一致（检查Collider offset和Transform是否重复位移）。", room);
                        }
                    }
                }
                WindwardRoomProtectionPiece.RefreshSharedCoverage(contentScenes);
                foreach (var group in contentScenes.SelectMany(WindwardLevelAuthoringAdapter.Components<WindwardCheckpoint>)
                    .GroupBy(c => c.CheckpointId).Where(g => string.IsNullOrEmpty(g.Key) || g.Count() > 1))
                    Error("内容检查点ID重复或缺失。", group.First());
                var hostPlayer=WindwardLevelAuthoringAdapter.Components<PlayerController>(host).Single();
                var hostShape=hostPlayer.GetComponent<BoxCollider2D>();var scale=hostPlayer.transform.lossyScale;
                var bodySize=Vector2.Scale(hostShape.size,new Vector2(Mathf.Abs(scale.x),Mathf.Abs(scale.y)));var bodyOffset=Vector2.Scale(hostShape.offset,scale);
                void CheckStart(Vector2 point,string label,UnityEngine.Object target,bool diagnostic=false)
                {
                    var owner = target as WindwardRoomDefinition ?? run.graph.Room(run.startRoom);
                    var sourceScenes = contentScenes.Where(scene => scene.path == owner.ContentScenePath);
                    var check=WindwardRoomPlacement.CheckPoint(sourceScenes,point,bodySize,bodyOffset);
                    void Issue(string message,UnityEngine.Object obj) { if(diagnostic)GeometryIssue(message,obj);else Error(message,obj); }
                    foreach(var blocked in check.blocked)Issue(label+"与实际内容实体碰撞重叠。",blocked);
                    foreach(var hazard in check.hazards)Issue(label+"位于启用的危险区内。",hazard);
                    if(!check.supported)Issue(label+"缺少已验证的地面支撑。",target);
                }
                foreach(string id in ids)
                {
                    var room=run.graph.Room(id);if(!room.HasContentScene)continue;
                    if(room.HasDefaultSpawn)CheckStart(room.DefaultSpawn,"小关默认出生点",room,true);
                    if (WindwardRoomPuzzleStandard.HasStandardEndpoints(room))
                        foreach (var endpoint in room.ActiveEndpoints.Where(p => WindwardRoomPuzzleStandard.IsStandardVersion(WindwardRoomPuzzleStandard.VersionFor(room,p))))
                        {
                            foreach (var obstacle in WindwardRoomPlacement.ReservationObstacles(contentScenes.Where(s=>s.path==room.ContentScenePath), room, endpoint))
                                GeometryIssue("实际阻挡/危险区侵入白色接口留空区：" + endpoint.Key, obstacle);
                            if (endpoint.entrance) CheckStart(endpoint.spawn, "入口到达点 " + endpoint.Key, room,true);
                        }
                    foreach(var opening in room.Openings)
                    {
                        float minimum=opening.side is WindwardRoomSide.Left or WindwardRoomSide.Right?bodySize.y:bodySize.x;
                        if(opening.max-opening.min<minimum+.2f)GeometryIssue("连续通道口净空小于完整玩家形状。",room);
                        else foreach(var obstacle in WindwardRoomPlacement.OpeningObstacles(contentScenes.Where(s=>s.path==room.ContentScenePath),room,opening,bodySize,run.graph))GeometryIssue("实际地形或危险区侵入接口预留净空："+opening.id,obstacle);
                    }
                }
                if (trial != null)
                {
                    Vector2 point = trial.mode == EmberLevelStartMode.Entrance ? run.graph.Room(run.startRoom).StartSpawn(run.startPort) : WindwardRoomLayout.Solve(run.graph)[run.startRoom].Source(trial.position);
                    if (trial.mode == EmberLevelStartMode.Checkpoint)
                    {
                        var checkpoint = contentScenes.SelectMany(WindwardLevelAuthoringAdapter.Components<WindwardCheckpoint>)
                            .Single(c => c.CheckpointId == trial.checkpointId);
                        if (checkpoint.gameObject.scene.path != run.graph.Room(run.startRoom).ContentScenePath)
                            Error("检查点不属于所选小关，请选择对应节点的试玩预设。", checkpoint);
                        point = checkpoint.RecoveryPosition; trial.position = WindwardRoomLayout.Solve(run.graph)[run.startRoom].Place(point);
                    }
                    CheckStart(point,"试玩起点",run);
                }
            }
            catch (Exception error) { Error(error.ToString(), level); }
            finally { foreach (var scene in opened.AsEnumerable().Reverse()) EditorSceneManager.CloseScene(scene, true); }
            return errors;
        }
    }
}
