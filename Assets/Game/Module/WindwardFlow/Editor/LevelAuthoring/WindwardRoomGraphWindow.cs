using System;
using System.Linq;
using Ember.LevelAuthoring.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using ObjectField = UnityEditor.UIElements.ObjectField;

namespace Game.WindwardFlow.Editor
{
    public sealed class WindwardRoomGraphWindow : EditorWindow
    {
        [SerializeField] private WindwardRoomGraph _graph;
        [SerializeField] private string _selectedRoom;
        [SerializeField] private string _selectedPort;
        private WindwardRoomBoard _board;
        private WindwardLevel _trial;
        private WindwardLevel[] _trials;
        private WindwardRoomDefinition _addRoom;
        private ObjectField _graphPicker;
        private string _checkpointId;
        private bool _trialFocus;
        private int _startKind=1;
        private WindwardLevel _interfaceReviewLevel;
        private Vector2 _interfaceReviewPoint;
        private const string Levels = "Assets/Game/Levels/Windward";
        private ScrollView _library;
        private ToolbarSearchField _search;
        private Toggle _unused;
        private WindwardRoomDefinition[] _catalog;
        private Label _status;
        private IMGUIContainer _inspector;
        private WindwardRoomInterfaceDraft _interfaceDraft;
        private string _interfaceRoom;
        private bool _interfaceConfirmed;
        private bool _editInterfaces;
        public WindwardRoomBoard Board => _board;
        public WindwardRoomGraph Graph => _graph;
        public string SelectedRoomId => _selectedRoom;
        [MenuItem("Windward/Level Authoring/二维小关编排")]
        public static void Open() => GetWindow<WindwardRoomGraphWindow>("Windward 小关编排").Show();
        private void OnEnable()
        {
            minSize = new Vector2(850, 530);
            _graph ??= Selection.activeObject as WindwardRoomGraph ?? Chapter("Prologue") ?? AssetDatabase.FindAssets("t:WindwardRoomGraph")
                .Select(AssetDatabase.GUIDToAssetPath).OrderByDescending(p=>p.Contains("RoomCoverage"))
                .Select(AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>).FirstOrDefault();
            Undo.undoRedoPerformed += OnUndo;
            EditorApplication.playModeStateChanged += OnPlayMode;
        }
        private void OnDisable() { Undo.undoRedoPerformed -= OnUndo; EditorApplication.playModeStateChanged -= OnPlayMode; }
        private void OnUndo() { _interfaceDraft = null; _interfaceConfirmed = false; RefreshBoard(); }
        private void OnPlayMode(PlayModeStateChange change) { _board?.SetEnabled(!EditorApplication.isPlayingOrWillChangePlaymode); _inspector?.MarkDirtyRepaint(); }
        public void CreateGUI()
        {
            rootVisualElement.Clear(); rootVisualElement.AddToClassList("ww-workspace");
            var style = AssetDatabase.LoadAssetAtPath<StyleSheet>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardRoomBoard.StylePath)); if(style!=null)rootVisualElement.styleSheets.Add(style);
            var toolbar = new Toolbar(); toolbar.AddToClassList("ww-toolbar"); rootVisualElement.Add(toolbar);
            var brand = new Label("WINDWARD  /  小关编排"); brand.AddToClassList("ww-brand"); toolbar.Add(brand);
            var picker = new ObjectField { objectType=typeof(WindwardRoomGraph),value=_graph,allowSceneObjects=false }; picker.style.width=235;toolbar.Add(picker);
            _graphPicker = picker;
            picker.RegisterValueChangedCallback(evt=>SelectGraph(evt.newValue as WindwardRoomGraph));
            toolbar.Add(new ToolbarButton(ArrangeBoard){text="对接排版"});
            toolbar.Add(new ToolbarButton(() => {
                try { ValidatePlayable(_graph); Report("整图校验通过，实际通行仍需试玩。"); }
                catch (Exception error) { Report(error.Message, true); }
            }){text="检查连接"});
            toolbar.Add(new ToolbarButton(()=>{try{if(_graph==null)return;int states=_graph.ValidateAbilityEntrances();Report("正式入口能力状态分析通过："+states+"个状态；实际事件和通行另行试玩。");}catch(Exception error){Report(error.Message,true);}}){text="检查解锁路线"});
            toolbar.Add(new ToolbarButton(()=>{Selection.activeObject=_graph;Report("在 Inspector 配置布局模式和空间根；修改后重新启动会话。布局拖动只排版，连接约束决定世界中心。");}){text="空间配置"});
            toolbar.Add(new ToolbarButton(Save){text="保存"});
            toolbar.Add(new ToolbarButton(()=>WindwardRoomCreationWindow.Open(_graph)){text="新建小关"});
            var chapters=new ToolbarMenu{text="主题"};
            foreach(string chapter in new[]{"Prologue","Forest","Summit"})
            {
                string selected=chapter;
                chapters.menu.AppendAction(chapter=="Prologue"?"序章":chapter=="Forest"?"森林":"山顶",_=>
                {
                    var graph = Chapter(selected);
                    if (graph == null) { Report("未找到正式章节蓝图。", true); return; }
                    SelectGraph(graph);
                    Report($"{graph.name} · {graph.nodes.Length} 个房间");
                });
            }
            toolbar.Add(chapters);
            toolbar.Add(new ToolbarButton(()=>
            {
                string root=_graph==null?null:System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(AssetDatabase.GetAssetPath(_graph))).Replace('\\','/');
                var route=string.IsNullOrEmpty(root)?null:AssetDatabase.LoadAssetAtPath<WindwardChapterRoute>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(root+"/Chapters/ThreeThemeRoute.asset"));
                if(route==null){Report("此候选尚未配置章节路线。",true);return;}Selection.activeObject=route;EditorGUIUtility.PingObject(route);
            }){text="章节路线"});
            var mode = new ToolbarToggle { text="双向连接",value=true };mode.RegisterValueChangedCallback(e=>_board.Bidirectional=e.newValue);toolbar.Add(mode);
            var guides=new ToolbarToggle{text="Scene预留提示",value=WindwardRoomSceneGuides.Enabled};guides.RegisterValueChangedCallback(e=>WindwardRoomSceneGuides.Enabled=e.newValue);toolbar.Add(guides);
            var viewbar = new Toolbar(); rootVisualElement.Add(viewbar);
            var zoomLabel = new Label("100%"); zoomLabel.style.minWidth = 48;
            viewbar.Add(new ToolbarButton(()=>_board.SetZoom(_board.scale / 1.2f, _board.layout.size * .5f)){text="−"});
            viewbar.Add(zoomLabel);
            viewbar.Add(new ToolbarButton(()=>_board.SetZoom(_board.scale * 1.2f, _board.layout.size * .5f)){text="+"});
            viewbar.Add(new ToolbarButton(()=>_board.ResetZoom()){text="100%复位"});
            viewbar.Add(new ToolbarButton(()=>_board.FrameRooms()){text="定位选中"});
            viewbar.Add(new ToolbarButton(()=>_board.FitRooms()){text="适应全部"});
            var group = new ToolbarToggle { text = "整组移动", value = true, tooltip = "关闭后单块拖出会断开它的旧连接" };
            group.RegisterValueChangedCallback(e => _board.MoveGroup = e.newValue);
            viewbar.Add(group);
            var puzzle = new ToolbarToggle { text = "拼图（关闭为连线布局）", value = true };
            puzzle.RegisterValueChangedCallback(e => { _board.PuzzleMode = e.newValue; Report(e.newValue ? "拖近标准接口预览拼接；松手提交，Esc取消。" : "布局模式只改图位置，不改连接或内容场景。"); }); viewbar.Add(puzzle);
            var unused = new ToolbarToggle { text = "显示未用槽", value = false };
            unused.RegisterValueChangedCallback(e => { _board.ShowUnusedSlots = e.newValue; RefreshBoard(); }); viewbar.Add(unused);
            var hint = new Label("拖入积木 · 关闭整组可拆单块 · 插入时先断开旧线再拼两侧 · Esc 取消 · 中键平移"); hint.AddToClassList("ww-hint");rootVisualElement.Add(hint);
            var split=new TwoPaneSplitView(1,320,TwoPaneSplitViewOrientation.Horizontal);split.style.flexGrow=1;rootVisualElement.Add(split);
            var frame=new VisualElement();frame.style.flexGrow=1;frame.style.minWidth=420;split.Add(frame);
            _board=new WindwardRoomBoard(this); _board.ZoomChanged += zoom => zoomLabel.text = $"{zoom * 100:0}%"; frame.Add(_board);
            var sidebar=new ScrollView();sidebar.AddToClassList("ww-sidebar");sidebar.style.minWidth=290;split.Add(sidebar);
            var library = new Foldout { text = "关卡积木库", value = true };
            sidebar.Add(library);
            _search = new ToolbarSearchField();
            _search.RegisterValueChangedCallback(_ => RefreshLibrary());
            library.Add(_search);
            _unused = new Toggle("仅显示当前图未使用") { value = true };
            _unused.RegisterValueChangedCallback(_ => RefreshLibrary());
            library.Add(_unused);
            _library = new ScrollView { style = { height = 160 } };
            library.Add(_library);
            library.Add(new Button(() => { _catalog = null; RefreshLibrary(); }) { text = "刷新积木库" });
            RefreshLibrary();
            var heading=new Label("小关信息 / 试玩");heading.AddToClassList("ww-sidebar-heading");sidebar.Add(heading);
            _inspector=new IMGUIContainer(DrawInspector);sidebar.Add(_inspector);
            _status=new Label("画布5%—200% / 截图等比；实际锚点与标准接口需独立校验，静态匹配不代表实际通行通过。");_status.AddToClassList("ww-status");rootVisualElement.Add(_status);
            _board.Load(_graph,_selectedRoom);_board.SetEnabled(!EditorApplication.isPlayingOrWillChangePlaymode);
            _board.schedule.Execute(_board.FrameRooms).ExecuteLater(60);
        }
        public void SelectGraph(WindwardRoomGraph graph)
        { _graph=graph;_graphPicker?.SetValueWithoutNotify(graph);_selectedRoom=null;_selectedPort=null;_trial=null;_trials=null;RefreshBoard();_board?.schedule.Execute(_board.FrameRooms).ExecuteLater(60); }
        public void SelectRoom(string id) { if(_selectedRoom!=id){_selectedRoom=id;_selectedPort=null;_trial=null;_trials=null;_trialFocus=false;_startKind=_graph?.Room(id).HasDefaultSpawn==true?0:1;} _inspector?.MarkDirtyRepaint(); }
        public void SelectPort(string id,string key)
        { SelectRoom(id);_trialFocus=false;_selectedPort=key;Selection.activeObject=_graph.Room(id);Report("已选接口 "+key+"。可独立设入口、出口或双向；配置后须同步实际内容触发区并验证。");_inspector?.MarkDirtyRepaint(); }
        public void RefreshBoard() { RefreshLibrary(); _trials=null;_board?.Load(_graph,_selectedRoom);_inspector?.MarkDirtyRepaint(); }
        public void FocusTrial() { _trialFocus=true;Report("在右侧选择到达状态和测试范围，再正式启动。"); _inspector?.MarkDirtyRepaint(); }
        public void Report(string message, bool error=false)
        { if(_status==null)return;_status.text=message;_status.EnableInClassList("ww-error",error); }
        private static WindwardRoomGraph Chapter(string name) =>
            AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>($"{Levels}/{name}/{name}_Graph.asset");

        private static void ValidatePlayable(WindwardRoomGraph graph)
        {
            if (graph == null || graph.nodes.Length == 0) throw new InvalidOperationException("请先加入房间。");
            graph.Validate();
            if (graph != Chapter("Prologue") && graph != Chapter("Forest") && graph != Chapter("Summit")) return;
            var route = AssetDatabase.LoadAssetAtPath<WindwardChapterRoute>(Levels + "/Chapters/ThreeThemeRoute.asset");
            if (route == null) throw new InvalidOperationException("正式章节路线缺失。");
            route.Validate();
            foreach (var link in route.links.Where(l => l.source.RoomTrial.graph == graph))
            {
                var trial = link.source.RoomTrial;
                if (!graph.nodes.Any(n => n.room.RoomId == trial.startRoom))
                    throw new InvalidOperationException("正式章节起点已移除，请恢复起点或更新章节预设。");
                _ = trial.StartSpawn;
            }
        }

        public void ArrangeBoard()
        {
            if (_graph == null || EditorApplication.isPlayingOrWillChangePlaymode) return;
            try
            {
                bool draft = false;
                try { _graph.Validate(); }
                catch (InvalidOperationException) { draft = true; }
                WindwardRoomBoard.Arrange(_graph, draft);
                RefreshBoard();
                _board.schedule.Execute(_board.FitRooms).ExecuteLater(60);
                Report(draft ? "已按连接分组排版，草稿仍需检查连接。" : "已对接排版，源场景保持原位。");
            }
            catch (Exception error) { Report(error.Message, true); }
        }

        private void RefreshLibrary()
        {
            if (_library == null) return;
            _library.Clear();
            _catalog ??= AssetDatabase.FindAssets("t:WindwardRoomDefinition", new[] { Levels })
                .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p)
                .Select(AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>).Where(r => r != null).ToArray();
            foreach (var room in _catalog)
            {
                if (room == null) continue;
                bool used = _graph != null && _graph.nodes.Any(n => n.room != null && n.room.RoomId == room.RoomId);
                if (used && _unused.value) continue;
                var chapter = AssetDatabase.GetAssetPath(room).Substring(Levels.Length + 1).Split('/')[0];
                var title = chapter switch { "Prologue" => "序章", "Forest" => "森林", "Summit" => "山顶", _ => chapter };
                var label = $"{title}  /  {room.AuthoringTitle}";
                if ((label + room.name).IndexOf(_search.value ?? "", StringComparison.OrdinalIgnoreCase) < 0) continue;
                var row = new VisualElement { style = { flexDirection = FlexDirection.Row } };
                var handle = new Label(label) { tooltip = room.name + " · 拖到画布或点击右侧按钮", style = { flexGrow = 1, flexShrink = 1, overflow = Overflow.Hidden } };
                Vector2? origin = null;
                handle.RegisterCallback<MouseDownEvent>(e => {
                    if (e.button != 0 || used || EditorApplication.isPlayingOrWillChangePlaymode) return;
                    origin = e.mousePosition;
                    e.StopPropagation();
                });
                handle.RegisterCallback<MouseUpEvent>(_ => origin = null);
                handle.RegisterCallback<MouseMoveEvent>(e => {
                    if (!origin.HasValue || (e.pressedButtons & 1) == 0 || Vector2.Distance(origin.Value, e.mousePosition) < 3) return;
                    origin = null;
                    DragAndDrop.PrepareStartDrag();
                    DragAndDrop.objectReferences = new UnityEngine.Object[] { room };
                    DragAndDrop.StartDrag(label);
                    e.StopPropagation();
                });
                row.Add(handle);
                row.Add(new Button(() => AddRoom(room)) { text = used ? "定位" : "加入" });
                _library.Add(row);
            }
            if (_library.contentContainer.childCount == 0) _library.Add(new Label("没有匹配的积木"));
        }

        private void Save()
        {
            if(_graph==null)return;
            AssetDatabase.SaveAssetIfDirty(_graph);
            foreach(var node in _graph.nodes)if(node.room!=null)AssetDatabase.SaveAssetIfDirty(node.room);
            try { ValidatePlayable(_graph); Report("已保存，整图校验通过。"); }
            catch (Exception error) { Report("已保存未完成的编排，试玩前需修复：" + error.Message, true); }
        }
        public void OpenContent(WindwardRoomDefinition room)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode){Report("请先停止试玩再打开内容。",true);return;}
            if(!room.HasContentScene){Report("此小关仍是接口方案，请先按方案生成内容场景。",true);return;}
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(room.ContentScenePath);
        }
        private void DrawInspector()
        {
            var room=_graph?.nodes.FirstOrDefault(n=>n.room!=null&&n.room.RoomId==_selectedRoom)?.room;
            if(room!=null&&_trialFocus)
            {
                if(GUILayout.Button("← 返回小关信息"))_trialFocus=false;
                DrawTrial(room);return;
            }
            using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if(room==null)EditorGUILayout.HelpBox("选择一个小关方块，维护信息、截图与占屏尺寸。",MessageType.Info);
                else
                {
                    EditorGUILayout.LabelField(room.AuthoringTitle,EditorStyles.boldLabel);
                    EditorGUILayout.SelectableLabel(room.RoomId,EditorStyles.miniLabel,GUILayout.Height(30));
                    if(!room.HasContentScene)
                    {
                        EditorGUILayout.HelpBox("接口方案：先定义默认出生点、连续通道口及实际边界，再生成空内容场景。未铺地形时出生支撑待验证。",MessageType.Info);
                        if(GUILayout.Button("② 生成内容场景与白盒保护边"))
                        {try{WindwardRoomCreator.GenerateContent(room);RefreshBoard();Report("空内容已生成；打开Scene按预留提示制作地形，出生/净空尚待验证。");}catch(Exception error){Report(error.Message,true);}}
                    }
                    var so=new SerializedObject(room);so.Update();
                    EditorGUI.BeginChangeCheck();
                    EditorGUILayout.PropertyField(so.FindProperty("_authoringTitle"),new GUIContent("显示名称"));
                    using(new EditorGUI.DisabledScope(room.UsesScreenPerimeter))
                        EditorGUILayout.PropertyField(so.FindProperty(room.UsesScreenPerimeter?"_portGridSize":"_authoringSize"),new GUIContent("占屏 · 宽 × 高"));
                    EditorGUILayout.HelpBox(room.UsesScreenPerimeter?
                        $"{room.PortGridSize.x}×{room.PortGridSize.y}：{room.ExpectedPortCount}个外围槽；每屏顶底5槽、左右3槽；v3扣除左/右/上1、底2保护边，内部边不设接口。版型变更需在候选中迁移连接和内容触发区。":
                        "旧候选保留十二槽兼容布局；1×1=12，1×2/2×1=18，1×3=24。修改显示版型不会自动迁移正式接口。",MessageType.None);
                    EditorGUILayout.PropertyField(so.FindProperty("_authoringScreenshot"),new GUIContent("截图"));
                    EditorGUILayout.PropertyField(so.FindProperty("_abilityProfile"),new GUIContent("能力允许集合"));
                    EditorGUILayout.PropertyField(so.FindProperty("unlockAfterProfile"),new GUIContent("解锁后集合（普通关留空）"));
                    EditorGUILayout.PropertyField(so.FindProperty("grantProfile"),new GUIContent("解锁授予差集"));
                    EditorGUILayout.PropertyField(so.FindProperty("grantEventId"),new GUIContent("解锁事件ID"));
                    EditorGUILayout.PropertyField(so.FindProperty("afterAbilityPorts"),new GUIContent("解锁后端口ID"),true);
                    if(EditorGUI.EndChangeCheck())
                    {
                        var size=so.FindProperty("_authoringSize").vector2IntValue;so.FindProperty("_authoringSize").vector2IntValue=new Vector2Int(Mathf.Max(1,size.x),Mathf.Max(1,size.y));
                        so.ApplyModifiedProperties();_board.schedule.Execute(RefreshBoard);
                    }
                    using(new EditorGUI.DisabledScope(!room.HasContentScene))if(GUILayout.Button("捕获小关与共享背景"))
                    {
                        try { WindwardRoomThumbnail.Capture(room,_graph);_board.schedule.Execute(RefreshBoard);Report("已更新含共享背景的小关静态预览。"); }
                        catch(Exception error){Report("截图失败："+error.Message,true);}
                    }
                    EditorGUILayout.LabelField("小关默认出生点",EditorStyles.boldLabel);
                    bool hadDefault=room.HasDefaultSpawn;EditorGUI.BeginChangeCheck();
                    EditorGUILayout.PropertyField(so.FindProperty("_hasDefaultSpawn"),new GUIContent("定义默认出生点"));
                    if(so.FindProperty("_hasDefaultSpawn").boolValue)EditorGUILayout.PropertyField(so.FindProperty("_defaultSpawn"),new GUIContent("玩家出生坐标"));
                    if(EditorGUI.EndChangeCheck())
                    {
                        if(!hadDefault&&so.FindProperty("_hasDefaultSpawn").boolValue)so.FindProperty("_defaultSpawn").vector2Value=room.ActiveEndpoints.FirstOrDefault(p=>p.entrance)?.spawn??room.ConnectionBoundary.center;
                        so.ApplyModifiedProperties();SceneView.RepaintAll();
                    }
                    EditorGUILayout.HelpBox("默认出生点、入口到达点、检查点恢复点分别维护。Scene标记显示玩家净空与支撑状态；正式试玩前仍检查实际碰撞和危险区。",MessageType.None);
                    if(GUILayout.Button("在Scene拖动默认出生点"))FocusPoint(room,"default",false);
                    if(GUILayout.Button("在Scene单击放置默认出生点"))FocusPoint(room,"default",true);
                    EditorGUILayout.LabelField("挑战与能力",EditorStyles.boldLabel);
                    EditorGUI.BeginChangeCheck();
                    EditorGUILayout.PropertyField(so.FindProperty("_challengeEvidence"),new GUIContent("挑战依据"));
                    EditorGUILayout.PropertyField(so.FindProperty("_requiredAbilities"),new GUIContent("所需能力"),true);
                    EditorGUILayout.PropertyField(so.FindProperty("_validationStatus"),new GUIContent("验收记录"));
                    if(EditorGUI.EndChangeCheck()){so.ApplyModifiedProperties();_board.schedule.Execute(RefreshBoard);}
                    EditorGUILayout.LabelField("评级",room.Grade+" · 刻度待确认");
                    EditorGUILayout.Space(8);
                    _editInterfaces = EditorGUILayout.Foldout(_editInterfaces, "标准尺寸与出入口编辑", true);
                    if (_editInterfaces)
                    {
                        if (_interfaceDraft == null || _interfaceRoom != room.RoomId) { _interfaceDraft = WindwardRoomInterfaceDraft.Capture(room); _interfaceRoom = room.RoomId; _interfaceConfirmed = false; }
                        WindwardRoomInterfacePanel.Edit(room, _graph, _interfaceDraft, ref _interfaceConfirmed, (message, error) => { Report(message, error); _board.schedule.Execute(RefreshBoard); });
                        if (GUILayout.Button("取消暂存修改 / 重新读取")) { _interfaceDraft = WindwardRoomInterfaceDraft.Capture(room); _interfaceConfirmed = false; }
                    }
                    EditorGUILayout.LabelField("实际接口",EditorStyles.boldLabel);
                    EditorGUILayout.HelpBox("四边均可用；同一边可以同时布置入口和出口，也可以有多个双向口。开启“显示未用槽”后可见尚未配置的槽；启用和修改前须检查实际通道、合法出生及内容触发区。",MessageType.None);
                    if(!string.IsNullOrEmpty(_selectedPort))EditorGUILayout.LabelField("已选接口",_selectedPort);
                    EditorGUI.BeginChangeCheck();
                    EditorGUILayout.PropertyField(so.FindProperty("_openings"),new GUIContent("连续通道口（多槽）"),true);
                    if(EditorGUI.EndChangeCheck()){so.ApplyModifiedProperties();_board.schedule.Execute(RefreshBoard);}
                    if(room.Openings.Length>0)EditorGUILayout.HelpBox("接口带包住的圆点属于同一个通道口；从任一点拖线均整体连接，中心方点是整组连线位置。实际开口范围与合法出生点分别配置，修改后须同步场景并验证。",MessageType.None);
                    if(GUILayout.Button("将接口配置同步到实际内容"))
                    {
                        try{WindwardRoomAuthoring.SyncEndpoints(room);Report("已同步实际触发区；已打开的内容场景保留未保存状态，可撤销并检查，正式试玩前仍须预检。");}
                        catch(Exception error){Report(error.Message,true);}
                    }
                    EditorGUI.BeginChangeCheck();
                    EditorGUILayout.PropertyField(so.FindProperty("_edgeSpans"),new GUIContent("固定对接区段"),true);
                    if(EditorGUI.EndChangeCheck()){so.ApplyModifiedProperties();_board.schedule.Execute(RefreshBoard);}
                    if(room.EdgeSpans.Length>0)EditorGUILayout.HelpBox(room.UsesScreenPerimeter?
                        "区段按外围屏幕单元登记：横边从左到右，竖边从上到下，unit从0开始。每段3槽；修改需同步实际触发区并重新验证。":
                        "旧布局每边区段等分为3槽。修改区段会改变真实锚点，需同步内容触发区并重新验证。",MessageType.None);
                    bool interfacesValid=true;try{room.Validate();}catch(Exception error){interfacesValid=false;EditorGUILayout.HelpBox(error.Message,MessageType.Error);}
                    foreach(var port in interfacesValid?room.ActiveEndpoints:Enumerable.Empty<WindwardRoomPort>())
                    {
                        EditorGUILayout.LabelField(port.Key+" · "+(port.entrance&&port.exit?"双向":port.entrance?"入口":"出口"),EditorStyles.miniBoldLabel);
                        EditorGUILayout.LabelField("锚点 "+room.Anchor(port)+" / 出生 "+port.spawn,EditorStyles.wordWrappedMiniLabel);
                        if(port.entrance&&GUILayout.Button("在Scene编辑此入口到达点"))FocusPoint(room,port.Key,false);
                        if(port.IsOpening){var opening=room.Openings.Single(o=>o.id==port.Key);EditorGUILayout.LabelField($"{port.CoveredSlotCount}槽 · 实际范围 {opening.min:0.###}—{opening.max:0.###}",EditorStyles.wordWrappedMiniLabel);}
                    }
                    if(GUILayout.Button("在Inspector维护外围接口与连接边界"))Selection.activeObject=room;
                    if(GUILayout.Button("打开独立内容场景"))OpenContent(room);
                }
                if(_graph!=null)
                {
                    EditorGUILayout.Space(12);EditorGUILayout.LabelField("加入已有小关",EditorStyles.boldLabel);
                    _addRoom=(WindwardRoomDefinition)EditorGUILayout.ObjectField(_addRoom,typeof(WindwardRoomDefinition),false);
                    using(new EditorGUI.DisabledScope(_addRoom==null))if(GUILayout.Button("加入编排"))AddRoom(_addRoom);
                    if (room != null)
                    {
                        foreach (var edge in _graph.connections.Where(c => c.fromRoom == room.RoomId || c.toRoom == room.RoomId).ToArray())
                        {
                            var other = _graph.Room(edge.fromRoom == room.RoomId ? edge.toRoom : edge.fromRoom);
                            if (!GUILayout.Button($"断开与 {other.AuthoringTitle} 的连接 · {edge.fromPort} → {edge.toPort}")) continue;
                            Undo.RecordObject(_graph, "拆开房间连接");
                            _graph.connections = _graph.connections.Where(c => c != edge).ToArray();
                            EditorUtility.SetDirty(_graph);
                            RefreshBoard();
                            Report("已拆开，可整组拖开腾出位置，再插入积木。");
                        }
                    }
                    if(room!=null&&GUILayout.Button("从编排移除此小关"))
                    {
                        Undo.RecordObject(_graph,"从编排移除小关");_graph.nodes=_graph.nodes.Where(n=>n.room!=room).ToArray();
                        _graph.connections=_graph.connections.Where(c=>c.fromRoom!=room.RoomId&&c.toRoom!=room.RoomId).ToArray();
                        _graph.layoutRoots = _graph.layoutRoots.Where(r => r.roomId != room.RoomId).ToArray();
                        if (_graph.layoutMode == WindwardRoomLayoutMode.Blueprint && _graph.layoutRoots.Length == 0 && _graph.nodes.Length > 0)
                        {
                            var anchor = _graph.nodes[0].room;
                            _graph.layoutRoots = new[] { new WindwardRoomLayoutRoot { roomId = anchor.RoomId, center = anchor.ConnectionBoundary.center } };
                        }
                        EditorUtility.SetDirty(_graph);_selectedRoom=null;RefreshBoard();Report("已移除编排引用与关联连线，内容资产保持；可撤销。");
                    }
                }
            }
            if(room!=null)DrawTrial(room);
        }
        public void AddRoom(WindwardRoomDefinition room, Vector2? position = null)
        {
            if (_graph == null || room == null || EditorApplication.isPlayingOrWillChangePlaymode) { Report("请先选择可编辑的编排。", true); return; }
            var duplicate = _graph.nodes.FirstOrDefault(n=>n.room==room||n.room?.RoomId==room.RoomId||n.room?.ContentScenePath==room.ContentScenePath);
            if (duplicate != null) { SelectRoom(duplicate.room.RoomId); RefreshBoard(); _board.schedule.Execute(_board.FrameRooms); Report("此身份或内容已在编排中，已定位原小关；未复制。"); return; }
            try{room.Validate();}catch(Exception error){Report(error.Message,true);return;}
            bool dropped = position.HasValue;
            if (!position.HasValue && _graph.nodes.Length > 0)
                position = new Vector2(_graph.nodes.Max(n => n.graphPosition.x + WindwardRoomBoard.Size(n.room).x) + 80, 60);
            Undo.RecordObject(_graph,"加入已有小关");_graph.nodes=_graph.nodes.Append(new WindwardRoomNode{room=room,graphPosition=position ?? new Vector2(60,60),authoredWorldOrigin=room.ConnectionBoundary.min}).ToArray();
            if (_graph.layoutMode == WindwardRoomLayoutMode.Blueprint && _graph.layoutRoots.Length == 0)
                _graph.layoutRoots = new[] { new WindwardRoomLayoutRoot { roomId = room.RoomId, center = room.ConnectionBoundary.center } };
            EditorUtility.SetDirty(_graph);
            string reason = null;
            bool snapped = dropped && _board.SnapNewRoom(_graph, room.RoomId, position.Value, out reason);
            SelectRoom(room.RoomId);
            _addRoom=null;
            RefreshBoard();
            if (!dropped) _board.schedule.Execute(_board.FrameRooms).ExecuteLater(60);
            if (reason != null) { Report("已加入但未连接。" + reason, true); return; }
            Report(snapped ? "已加入并拼接积木。" : "已加入积木，拖近兼容接口即可拼接。");
        }
        private void DrawTrial(WindwardRoomDefinition room)
        {
            EditorGUILayout.Space(12);EditorGUILayout.LabelField("正式小关测试",EditorStyles.boldLabel);
            _trials??=WindwardLevelAuthoringAdapter.Instance.Discover().Select(d=>d.configuration as WindwardLevel)
.Where(l=>l?.RoomTrial?.graph==_graph&&l.RoomTrial.startRoom==room.RoomId)
                .OrderByDescending(l=>l.RoomTrial.authoringReview).ThenBy(l=>l.RoomTrial.includeNeighbors&&l.RoomTrial.waveUnlocked&&l.RoomTrial.waveUses>0&&string.IsNullOrEmpty(l.RoomTrial.startPort)?0:1).ToArray();
            if(_trials.Length==0)
            {
                EditorGUILayout.HelpBox("此小关尚无正式试玩配置。",MessageType.Info);
                using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode||!room.HasContentScene||room.AuthoringGameplayTemplate==null))
                    if(GUILayout.Button("③ 生成默认点的Profile试玩预设"))
                    {try{WindwardRoomCreator.CreateDefaultTrials(room,_graph);_trials=null;Report("默认点试玩预设已生成；缺少支撑或净空不合法时仍会被正式预检拦截。");}catch(Exception error){Report(error.Message,true);}}
                return;
            }
            if(!_trials.Contains(_trial))_trial=_trials[0];
            using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active))
            {
                _trial=_trials[EditorGUILayout.Popup("到达状态与范围",Array.IndexOf(_trials,_trial),_trials.Select(TrialLabel).ToArray())];
                EditorGUILayout.LabelField(_trial.RoomTrial.worldConditions,EditorStyles.wordWrappedMiniLabel);
                EditorGUILayout.LabelField("能力模式", _trial.RoomTrial.abilityMode.ToString());
                if (_trial.RoomTrial.authoringReview)
                {
                    bool allow = EditorGUILayout.Toggle("接口待修排查", _trial.RoomTrial.allowIncompleteInterfaceReview);
                    if (allow != _trial.RoomTrial.allowIncompleteInterfaceReview)
                    {
                        Undo.RecordObject(_trial.RoomTrial, "切换接口待修排查");
                        _trial.RoomTrial.allowIncompleteInterfaceReview = allow;
                        EditorUtility.SetDirty(_trial.RoomTrial);
                    }
                    if (allow)
                    {
                        if (_interfaceReviewLevel != _trial)
                        {
                            try { _interfaceReviewPoint = _trial.RoomTrial.StartSpawn; _interfaceReviewLevel = _trial; }
                            catch (Exception error) { EditorGUILayout.HelpBox(error.Message, MessageType.Warning); return; }
                        }
                        EditorGUILayout.HelpBox("接口和既有落点待修项保留为提示；本次测试点仍严格检查净空、危险与地面支撑。保留真实能力和解锁门禁。", MessageType.Warning);
                        _interfaceReviewPoint = EditorGUILayout.Vector2Field("安全测试点（世界）", _interfaceReviewPoint);
                        if (GUILayout.Button("▶ 从安全测试点查看待修接口"))
                        { try { StartInterfaceReview(_trial, _interfaceReviewPoint); } catch (Exception error) { Report(error.Message,true); } }
                    }
                }
                try
                {
                    var abilityPlan = _trial.RoomTrial.CaptureAbilities(_trial.PlayerConfig.Powers);
                    EditorGUILayout.HelpBox(abilityPlan == null ? "历史诊断：不属于Profile能力验收。" :
                        "预期资格：" + string.Join(", ", abilityPlan.AllowedIds) + "；基础移动/地面跳跃保留。", MessageType.Info);
                }
                catch (Exception error) { EditorGUILayout.HelpBox(error.Message, MessageType.Error); }
                bool frozenProfile = _trial.RoomTrial.abilityMode != WindwardAbilityTrialMode.LegacyDiagnostic;
                if (frozenProfile)
                    _startKind = EditorGUILayout.Popup("试玩起点", _startKind == 2 ? 1 : 0, new[]{"预设冻结起点", "内容检查点诊断"}) == 1 ? 2 : 0;
                else _startKind=EditorGUILayout.Popup("试玩起点",_startKind,new[]{"小关默认出生点","所选入口到达点","内容检查点"});
                bool validStart=_startKind!=0||room.HasDefaultSpawn||frozenProfile&&!string.IsNullOrEmpty(_trial.RoomTrial.startPort);
                if(!validStart)EditorGUILayout.HelpBox("请先定义小关默认出生点，或改用所选入口。",MessageType.Warning);
                string arrivalPort=null;
                if(_startKind==1)
                {
                    var entries=room.ActiveEndpoints.Where(p=>p.entrance).ToArray();
                    if(entries.Length==0){validStart=false;EditorGUILayout.HelpBox("本小关尚无已启用的入口。",MessageType.Info);}
                    else
                    {
                        string preferred=entries.Any(p=>p.Key==_selectedPort)?_selectedPort:entries.Any(p=>p.Key==_trial.RoomTrial.startPort)?_trial.RoomTrial.startPort:entries[0].Key;
                        int chosen=EditorGUILayout.Popup("到达入口",Array.FindIndex(entries,p=>p.Key==preferred),entries.Select(p=>p.Key).ToArray());
                        arrivalPort=_selectedPort=entries[chosen].Key;
                    }
                }
                if(_startKind==2)
                {
                    _checkpointId=EditorGUILayout.TextField("检查点ID",_checkpointId);
                    if(GUILayout.Button("使用当前选中内容检查点"))
                    {var checkpoint=Selection.activeGameObject?.GetComponent<WindwardCheckpoint>();if(checkpoint!=null)_checkpointId=checkpoint.CheckpointId;else Report("请在独立内容场景选择检查点对象。",true);}
                    if(string.IsNullOrWhiteSpace(_checkpointId)){validStart=false;EditorGUILayout.HelpBox("请选择本小关内容中的检查点。",MessageType.Info);}
                }
                using(new EditorGUI.DisabledScope(!validStart||_trial.RoomTrial.allowIncompleteInterfaceReview))if(GUILayout.Button("▶ 正式启动所选测试",GUILayout.Height(28)))
                {try{Start(_trial,_startKind==2?_checkpointId:null,!frozenProfile&&_startKind==0,arrivalPort);}catch(Exception error){Report(error.Message,true);}}
            }
            EditorGUILayout.LabelField(EmberLevelTrialSession.Status,EditorStyles.wordWrappedMiniLabel);
            if(EmberLevelTrialSession.Active&&GUILayout.Button("停止并恢复编辑现场"))EmberLevelTrialSession.Stop();
        }
        private void FocusPoint(WindwardRoomDefinition room,string key,bool place)
        {
            if(room.HasContentScene&&UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=room.ContentScenePath)
            {OpenContent(room);if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=room.ContentScenePath)return;}
            WindwardRoomSceneGuides.Focus(room,key,place);
        }
        public static void StartInterfaceReview(WindwardLevel level,Vector2 point)
        {
            if(level?.RoomTrial==null||!level.RoomTrial.authoringReview||!level.RoomTrial.allowIncompleteInterfaceReview)
                throw new InvalidOperationException("请明确启用效果查看预设的接口待修排查。");
            var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.configuration==level);
            EmberLevelTrialSession.Start(descriptor,EmberLevelStartMode.Position,point);
        }
        public static void Start(WindwardLevel level,string checkpointId=null,bool useRoomDefault=false,string arrivalPort=null)
        {
            var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.configuration==level);
            var preset=level.RoomTrial;
            ValidatePlayable(preset.graph);
            if (preset.abilityMode != WindwardAbilityTrialMode.LegacyDiagnostic &&
                (useRoomDefault && !string.IsNullOrEmpty(preset.startPort) ||
                 !string.IsNullOrEmpty(arrivalPort) && arrivalPort != preset.startPort))
                throw new InvalidOperationException("此Profile预设已冻结起点与端口阶段，请选择匹配预设；检查点诊断另选明确ID。");
            var room=preset.graph.Room(preset.startRoom);if(useRoomDefault&&!room.HasDefaultSpawn)throw new InvalidOperationException("尚未定义小关默认出生点。");
            EmberLevelTrialSession.Start(descriptor,string.IsNullOrEmpty(checkpointId)?EmberLevelStartMode.Position:EmberLevelStartMode.Checkpoint,
                useRoomDefault?room.DefaultSpawn:!string.IsNullOrEmpty(arrivalPort)?room.Port(arrivalPort).spawn:preset.StartSpawn,checkpointId);
        }
        private static string TrialLabel(WindwardLevel level)
        {
            var t=level.RoomTrial;
            return (t.authoringReview?"效果查看 · ":"")+(string.IsNullOrEmpty(t.startPort)?"默认出生点":t.startPort)+" · "+(t.includeNeighbors?"相邻组合":"单关")+" · "+
                (!t.waveUnlocked?"挥旗锁定":t.waveUses>0?"挥旗可用":"挥旗耗尽") +
                (t.abilityMode==WindwardAbilityTrialMode.AfterUnlockDiagnostic?" · 解锁后诊断":"");
        }
    }
}
