using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Edge = UnityEditor.Experimental.GraphView.Edge;

namespace Game.WindwardFlow.Editor
{
    /// <summary>只编辑编排资产；四边端口的图坐标不参与运行时放置。</summary>
    public sealed class WindwardRoomBoard : GraphView
    {
        public const float CellSize = 270;
        public static readonly Vector2 ScreenSize = new(480,270);
        public const float MinimumZoom = .05f, MaximumZoom = 2f;
        public const string StylePath = "Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.uss";
        private readonly WindwardRoomGraphWindow _window;
        private readonly Dictionary<string, RoomNode> _nodes = new();
        private WindwardRoomGraph _graph;
        private bool _rebuilding;
        private bool _edgeRefreshScheduled;
        public event Action<float> ZoomChanged;
        public bool Bidirectional { get; set; } = true;
        private bool _puzzleMode = true;
        public bool SnapNewRoom(WindwardRoomGraph graph, string id, Vector2 position, out string reason)
        {
            reason = null;
            if (!PuzzleMode) return false;
            var preview = WindwardRoomPuzzleAssembly.Calculate(graph, id, position, scale, Bidirectional, true);
            reason = preview.problem;
            return preview.added.Length > 0 && WindwardRoomPuzzleAssembly.Commit(graph, preview, out reason);
        }
        public bool MoveGroup { get; set; } = true;
        public bool PuzzleMode { get => _puzzleMode; set { _puzzleMode=value; ApplyPresentationMode(); } }
        private void ApplyPresentationMode()
        {
            EnableInClassList("ww-puzzle-mode", _puzzleMode);
            foreach (var edge in edges) edge.style.display = _puzzleMode ? DisplayStyle.None : DisplayStyle.Flex;
            foreach (var port in ports) port.style.visibility = _puzzleMode ? Visibility.Hidden : Visibility.Visible;
        }
        public bool ShowUnusedSlots { get; set; }
        private RoomNode _dragNode;
        private Vector2 _grabOffset;
        private WindwardRoomPuzzleAssembly.Preview _preview;
        private VisualElement _shadow;
        private Label _shadowLabel;
        private WindwardRoomPuzzleShape _shadowShape;
        public WindwardRoomBoard(WindwardRoomGraphWindow window)
        {
            _window = window; name = "room-board"; this.StretchToParentSize();
            SetupZoom(MinimumZoom, MaximumZoom);
            viewTransformChanged = view =>
            {
                ZoomChanged?.Invoke(view.scale);
                // Port样式位移使用局部坐标；视图缩放后重新核对可见中心和线端。
                schedule.Execute(() => { foreach (var node in _nodes.Values) node.PositionSlots(); RefreshEdgeGeometry(); });
            };
            this.AddManipulator(new ContentDragger()); this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            var grid = new GridBackground(); Insert(0, grid); grid.StretchToParentSize();
            var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(StylePath));
            if (styleSheet != null) styleSheets.Add(styleSheet);
            graphViewChanged = Changed;
            RegisterCallback<MouseDownEvent>(BeginPuzzleDrag, TrickleDown.TrickleDown);
            RegisterCallback<MouseMoveEvent>(PreviewPuzzleDrag, TrickleDown.TrickleDown);
            RegisterCallback<MouseUpEvent>(EndPuzzleDrag, TrickleDown.TrickleDown);
            RegisterCallback<KeyDownEvent>(evt => { if (evt.keyCode == KeyCode.Escape && _dragNode != null) { _dragNode = null; ClearPreview(); schedule.Execute(() => _window.RefreshBoard()); } }, TrickleDown.TrickleDown);
            RegisterCallback<DragUpdatedEvent>(evt => {
                if (!DragAndDrop.objectReferences.OfType<WindwardRoomDefinition>().Any()) return;
                DragAndDrop.visualMode = _graph == null ? DragAndDropVisualMode.Rejected : DragAndDropVisualMode.Link;
                evt.StopPropagation();
            });
            RegisterCallback<DragPerformEvent>(evt => {
                var rooms = DragAndDrop.objectReferences.OfType<WindwardRoomDefinition>().Distinct().ToArray();
                if (rooms.Length == 0) return;
                if (rooms.Length != 1) { _window.Report("请逐个拖入小关，以确认身份和放置位置。", true); return; }
                DragAndDrop.AcceptDrag(); _window.AddRoom(rooms[0], contentViewContainer.WorldToLocal(evt.mousePosition)); evt.StopPropagation();
            });
        }
        private void BeginPuzzleDrag(MouseDownEvent evt)
        {
            if (!PuzzleMode || _graph == null || evt.button != 0 || evt.altKey) return;
            var target = evt.target as VisualElement;
            if (target == null || target is Button || target.GetFirstAncestorOfType<Button>() != null ||
                target.GetFirstAncestorOfType<TextField>() != null || target is TextField ||
                target.GetFirstAncestorOfType<Port>() != null || target is Port) return;
            var node = target as RoomNode ?? target.GetFirstAncestorOfType<RoomNode>();
            if (node == null) return;
            ClearSelection(); AddToSelection(node);
            _dragNode = node; _grabOffset = contentViewContainer.WorldToLocal(evt.mousePosition) - node.Data.graphPosition;
        }
        private void PreviewPuzzleDrag(MouseMoveEvent evt)
        {
            if (_dragNode == null || !PuzzleMode) return;
            var proposed = contentViewContainer.WorldToLocal(evt.mousePosition) - _grabOffset;
            if (_preview == null && Vector2.Distance(proposed, _dragNode.Data.graphPosition) * scale < 4f) return;
            _preview = WindwardRoomPuzzleAssembly.Calculate(_graph, _dragNode.Data.room.RoomId, proposed, scale, Bidirectional, MoveGroup);
            var delta = _preview.position - _dragNode.Data.graphPosition;
            foreach (var item in _nodes.Values.Where(n => n != _dragNode && _preview.members.Contains(n.Data.room.RoomId)))
                item.SetPosition(new Rect(item.Data.graphPosition + delta, Size(item.Data.room)));
            if (_shadow == null)
            {
                _shadow = new VisualElement { pickingMode = PickingMode.Ignore }; _shadow.AddToClassList("ww-puzzle-shadow");
                _shadowShape = new WindwardRoomPuzzleShape(_dragNode.Data.room,_graph,new Color(.3f,1,.75f,.25f),true);
                _shadow.Add(_shadowShape);
                _shadowLabel = new Label { pickingMode = PickingMode.Ignore }; _shadow.Add(_shadowLabel); contentViewContainer.Add(_shadow);
            }
            _shadow.style.left = _preview.position.x; _shadow.style.top = _preview.position.y;
            var size = Size(_dragNode.Data.room); _shadow.style.width = size.x; _shadow.style.height = size.y;
            _shadow.EnableInClassList("ww-invalid", !_preview.Valid);
            var effective = _graph.connections.Except(_preview.removed).Concat(_preview.added).ToArray();
            foreach (var node in _nodes.Values) node.RefreshContour(effective);
            _shadowShape.Refresh(effective); _shadowShape.SetValidity(_preview.Valid);
            string pairs = string.Join(" / ", _preview.added.Select(c => c.fromPort + (c.bidirectional ? " ↔ " : " → ") + c.toPort));
            string removed = string.Join(" / ", _preview.removed.Select(c => c.fromRoom + "/" + c.fromPort + " → " + c.toRoom + "/" + c.toPort));
            _shadowLabel.text = _preview.Message + "\n" + pairs + (string.IsNullOrEmpty(removed) ? "" : "\n将断开：" + removed);
            _window.Report(_preview.Message + (string.IsNullOrEmpty(pairs) ? "" : " · " + pairs), !_preview.Valid);
        }
        private void EndPuzzleDrag(MouseUpEvent evt)
        {
            if (_dragNode == null || evt.button != 0) return;
            var preview = _preview; _dragNode = null; ClearPreview();
            if (preview == null)
            {
                var selected = _window.SelectedRoomId;
                schedule.Execute(() => {
                    if (selected != null && _nodes.TryGetValue(selected, out var n))
                        n.SetPosition(new Rect(n.Data.graphPosition, Size(n.Data.room)));
                });
                return;
            }
            // SelectionDragger随后结束；延后到其graphViewChanged完成再提交，避免写入中间位置。
            schedule.Execute(() => {
                if (WindwardRoomPuzzleAssembly.Commit(_graph, preview, out var problem)) _window.Report("已移动并更新连接，可撤销。");
                else _window.Report(problem ?? "未形成合法拼接，本次移动已取消。", true);
                _window.RefreshBoard();
            });
        }
        private void ClearPreview()
        {
            _shadow?.RemoveFromHierarchy(); _shadow=null; _shadowShape=null; _shadowLabel=null; _preview=null;
            foreach (var node in _nodes.Values) node.RefreshContour();
        }
        public void Load(WindwardRoomGraph graph, string select = null)
        {
            _rebuilding = true;
            try
            {
                _dragNode = null; ClearPreview(); ClearSelection(); foreach (var edge in edges.ToList()) { edge.input?.Disconnect(edge); edge.output?.Disconnect(edge); RemoveElement(edge); }
                foreach (var node in nodes.ToList()) RemoveElement(node);
                _nodes.Clear(); _graph = graph;
                if (graph == null) return;
                foreach (var data in graph.nodes.Where(n => n.room != null))
                {
                    var node = new RoomNode(this, data); _nodes.Add(data.room.RoomId, node); AddElement(node);
                }
                foreach (var connection in graph.connections)
                {
                    if (!_nodes.TryGetValue(connection.fromRoom, out var a) || !_nodes.TryGetValue(connection.toRoom, out var b)) continue;
                    var output = a.FindPort(connection.fromPort, Direction.Output); var input = b.FindPort(connection.toPort, Direction.Input);
                    if (output == null || input == null) continue;
                    var edge = output.ConnectTo(input); edge.userData = connection;
                    edge.tooltip = connection.bidirectional ? "双向通行 · " + connection.fromPort + " ↔ " + connection.toPort : "单向通行";
                    AddElement(edge);
                }
                if (select != null && _nodes.TryGetValue(select, out var selected)) AddToSelection(selected);
            }
            finally { _rebuilding = false; ApplyPresentationMode(); }
        }
        public void FrameRooms()
        {
            if (_graph == null || _graph.nodes.Length == 0 || layout.width <= 0 || layout.height <= 0) return;
            var valid = _graph.nodes.Where(n => n.room != null).ToArray(); if (valid.Length == 0) return;
            if (string.IsNullOrEmpty(_window.SelectedRoomId)) { FitRooms(); return; }
            var target = valid.FirstOrDefault(n => n.room.RoomId == _window.SelectedRoomId) ?? valid[0];
            UpdateViewTransform(new Vector2(layout.width, layout.height) * .5f -
                (target.graphPosition + Size(target.room) * .5f) * scale, Vector3.one * scale);
        }
        public void FitRooms()
        {
            var valid = _graph?.nodes.Where(n => n.room != null).ToArray();
            if (valid == null || valid.Length == 0 || layout.width <= 80 || layout.height <= 80) return;
            var min = new Vector2(valid.Min(n => n.graphPosition.x), valid.Min(n => n.graphPosition.y));
            var max = new Vector2(valid.Max(n => n.graphPosition.x + Size(n.room).x), valid.Max(n => n.graphPosition.y + Size(n.room).y));
            var extent = max - min;
            float zoom = Mathf.Clamp(Mathf.Min((layout.width - 80) / extent.x, (layout.height - 80) / extent.y), MinimumZoom, 1);
            UpdateViewTransform(new Vector2(layout.width, layout.height) * .5f - (min + max) * (.5f * zoom), Vector3.one * zoom);
        }
        /// <summary>pivot为画布局部坐标；焦点处内容保持不动，绝不写图/场景。</summary>
        public void SetZoom(float zoom, Vector2 pivot)
        {
            if (!float.IsFinite(zoom) || zoom <= 0) return;
            zoom = Mathf.Clamp(zoom, MinimumZoom, MaximumZoom);
            var translation = contentViewContainer.resolvedStyle.translate;
            var position = new Vector2(translation.x, translation.y);
            UpdateViewTransform(pivot - (pivot - position) * (zoom / scale), Vector3.one * zoom);
        }
        public void ResetZoom() => SetZoom(1, new Vector2(layout.width, layout.height) * .5f);
        public static Vector2 Size(WindwardRoomDefinition room) => Vector2.Scale(room.AuthoringSize,ScreenSize);
        // 外框仍16w:9h；v4接口以固定世界刻度居中投影，避免按整房缩放造成同宽口无法咬合。
        public static Vector2 ProjectionScale => new(ScreenSize.x / WindwardRoomPuzzleStandard.CoreWidth, ScreenSize.y / WindwardRoomPuzzleStandard.CoreHeight);
        public static Vector2 ProjectionScaleFor(int version) => version >= 6 ? new(ScreenSize.x / WindwardRoomPuzzleStandard.BlockWidth, ScreenSize.y / WindwardRoomPuzzleStandard.BlockHeight) : version >= 5
            ? new(ScreenSize.x / WindwardRoomPuzzleStandard.ViewWidth, ScreenSize.y / WindwardRoomPuzzleStandard.ViewHeight) : ProjectionScale;
        public static Vector2 ProjectPoint(Rect boundary, Vector2Int modules, Vector2 world, int version=4) => version >= 5
            ? Vector2.Scale(new Vector2(world.x-boundary.xMin,boundary.yMax-world.y),ProjectionScaleFor(version)) :
            Vector2.Scale(modules, ScreenSize) * .5f + Vector2.Scale(new Vector2(world.x-WindwardRoomPuzzleStandard.InnerBoundary(boundary).center.x,
                WindwardRoomPuzzleStandard.InnerBoundary(boundary).center.y-world.y),ProjectionScale);
        public static Vector2 LocalAnchor(WindwardRoomDefinition room, WindwardRoomPort port)
        {
            var size = Size(room);
            if (WindwardRoomPuzzleStandard.VersionFor(room,port) >= 4)
            {
                var projected = ProjectPoint(room.ConnectionBoundary, room.PortGridSize, WindwardRoomPuzzleStandard.Aperture(room,port).center,WindwardRoomPuzzleStandard.VersionFor(room,port));
                return port.side switch { WindwardRoomSide.Top => new(projected.x,0), WindwardRoomSide.Bottom => new(projected.x,size.y),
                    WindwardRoomSide.Left => new(0,projected.y), _ => new(size.x,projected.y) };
            }
            if (WindwardRoomPuzzleStandard.VersionFor(room,port) >= 3)
            {
                var world = WindwardRoomPuzzleStandard.Aperture(room,port).center; var frame = room.ConnectionBoundary;
                return new Vector2((world.x-frame.xMin)/frame.width*size.x,(frame.yMax-world.y)/frame.height*size.y);
            }
            float t=(port.slot+port.CoveredSlotCount*.5f)/room.SlotCount(port.side);
            // The authoring diagram uses a stable perimeter lattice. Gameplay anchors stay in room.Anchor().
            return port.side switch {
                WindwardRoomSide.Top => new(size.x*t,0), WindwardRoomSide.Bottom => new(size.x*t,size.y),
                WindwardRoomSide.Left => new(0,size.y*t), _ => new(size.x,size.y*t) };
        }
        private void RefreshEdgeGeometry()
        {
            if(_edgeRefreshScheduled)return;_edgeRefreshScheduled=true;
            schedule.Execute(()=>{_edgeRefreshScheduled=false;foreach(var edge in edges){edge.UpdateEdgeControl();edge.MarkDirtyRepaint();}});
        }
        private static Vector2 Normal(WindwardRoomSide side) => side switch {
            WindwardRoomSide.Left => Vector2.left, WindwardRoomSide.Right => Vector2.right,
            WindwardRoomSide.Top => Vector2.down, _ => Vector2.up };
        /// <summary>按端口在图上对接，回环不强行改变已有节点；不写世界原点。</summary>
        public static void Arrange(WindwardRoomGraph graph, bool draft = false)
        {
            if (!draft && graph.layoutMode == WindwardRoomLayoutMode.Blueprint)
            {
                graph.Validate(); var layout = WindwardRoomLayout.Solve(graph);
                Undo.RecordObject(graph, "按蓝图空间排版");
                foreach (var n in graph.nodes)
                {
                    var p = layout[n.room.RoomId].Center - n.room.ConnectionBoundary.size * .5f;
                    n.graphPosition = Vector2.Scale(new Vector2(p.x, -p.y - n.room.ConnectionBoundary.height), ProjectionScaleFor(n.room.PuzzleGeometryVersion));
                }
                EditorUtility.SetDirty(graph); return;
            }
            Undo.RecordObject(graph, "按端口对接排版"); var visited = new HashSet<string>(); float componentX = 60;
            foreach (var seed in graph.nodes.Where(n => n.room != null))
            {
                if (!visited.Add(seed.room.RoomId)) continue;
                seed.graphPosition = new Vector2(componentX, 100); var queue = new Queue<WindwardRoomNode>(); queue.Enqueue(seed);
                while (queue.Count > 0)
                {
                    var source = queue.Dequeue();
                    foreach (var connection in graph.connections.Where(c => c.fromRoom == source.room.RoomId || c.toRoom == source.room.RoomId))
                    {
                        bool forward = connection.fromRoom == source.room.RoomId;
                        var target = graph.nodes.FirstOrDefault(n => n.room != null && n.room.RoomId == (forward ? connection.toRoom : connection.fromRoom));
                        if (target == null || visited.Contains(target.room.RoomId)) continue;
                        var a = connection.Endpoint(source.room);
                        var b = connection.Endpoint(target.room);
                        target.graphPosition = source.graphPosition + LocalAnchor(source.room, a) - LocalAnchor(target.room, b);
                        visited.Add(target.room.RoomId); queue.Enqueue(target);
                    }
                }
                componentX = graph.nodes.Where(n => n.room != null && visited.Contains(n.room.RoomId)).Max(n => n.graphPosition.x + Size(n.room).x) + 120;
            }
            if (graph.nodes.Length > 0)
            {
                var offset = new Vector2(60 - graph.nodes.Min(n => n.graphPosition.x), 70 - graph.nodes.Min(n => n.graphPosition.y));
                foreach (var node in graph.nodes) node.graphPosition += offset;
            }
            EditorUtility.SetDirty(graph);
        }
        private bool Occupied(string room, string key) => _graph.connections.Any(c =>
            c.fromRoom == room && c.fromPort == key || c.toRoom == room && c.toPort == key);
        public string ConnectionProblem(string fromRoom, string fromPort, string toRoom, string toPort, bool bidirectional)
        {
            try
            {
                if (_graph == null) return "请先选择编排。";
                if (fromRoom == toRoom) return "不能将小关连接到自身；回环请连接不同小关。";
                var a = _graph.Room(fromRoom); var b = _graph.Room(toRoom); var ap = a.Port(fromPort); var bp = b.Port(toPort);
                (ap, bp) = (WindwardRoomConnection.Match(a, ap, bp), WindwardRoomConnection.Match(b, bp, ap));
                if (!ap.exit || !bp.entrance || bidirectional && (!bp.exit || !ap.entrance)) return "入口/出口方向与连线模式不符。";
                if (Normal(ap.side) != -Normal(bp.side)) return "请选择相对的边：左↔右或上↔下。";
                string openingProblem=WindwardRoomGraph.OpeningProblem(a,ap,b,bp,_graph.layoutMode == WindwardRoomLayoutMode.Blueprint);if(openingProblem!=null)return openingProblem;
                if (_graph.HasAbilityRules)
                {
                    var before = new WindwardRoomAbilityRoute(a); var after = new WindwardRoomAbilityRoute(b);
                    if (!before.AtPort(fromPort).SameAs(after.AtPort(toPort))) return "能力集合不同；请经过授予正确差集的解锁房间及对应阶段端口。";
                }
                if (Occupied(fromRoom, fromPort) || Occupied(toRoom, toPort)) return "此槽位已有连接，请先选中旧连线删除；不会自动替换。";
                float distance = Vector2.Distance(a.Anchor(ap), b.Anchor(bp));
                if (_graph.layoutMode == WindwardRoomLayoutMode.AuthoredWorld && distance > .01f) return $"实际锚点相差 {distance:0.###}，请先调整内容接口；图上排版不会移动地图。";
                if (_graph.layoutMode == WindwardRoomLayoutMode.Blueprint)
                {
                    WindwardRoomPuzzleAssembly.ValidateJoin(_graph, _graph.connections.Append(WindwardRoomConnection.Create(a, ap, b, bp, bidirectional)).ToArray(), fromRoom);
                }
                return null;
            }
            catch (Exception error) { return error.Message; }
        }
        public bool TryConnect(string fromRoom, string fromPort, string toRoom, string toPort, bool bidirectional, out string error)
        {
            error = ConnectionProblem(fromRoom, fromPort, toRoom, toPort, bidirectional); if (error != null) return false;
            var a = _graph.Room(fromRoom); var b = _graph.Room(toRoom);
            var ap = a.Port(fromPort); var bp = b.Port(toPort);
            var connection = WindwardRoomConnection.Create(a, WindwardRoomConnection.Match(a, ap, bp),
                b, WindwardRoomConnection.Match(b, bp, ap), bidirectional);
            Undo.RecordObject(_graph, "连接小关端口"); var old = _graph.connections;
            _graph.connections = old.Append(connection).ToArray();
            try { WindwardRoomPuzzleAssembly.ValidateJoin(_graph, _graph.connections, fromRoom); }
            catch (Exception exception) { _graph.connections = old; error = exception.Message; return false; }
            EditorUtility.SetDirty(_graph); return true;
        }
        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter adapter)
        {
            if (startPort.userData is not Endpoint start) return new List<Port>();
            var compatible=ports.Where(port => port != startPort && port.direction != startPort.direction && port.userData is Endpoint end &&
                (startPort.direction == Direction.Output ? ConnectionProblem(start.Room, start.Key, end.Room, end.Key, Bidirectional) :
                    ConnectionProblem(end.Room, end.Key, start.Room, start.Key, Bidirectional)) == null).ToList();
            // A bidirectional slot shares one visible center; the compatible direction owns its drop target while dragging.
            foreach(var port in compatible)port.BringToFront();
            return compatible;
        }
        private GraphViewChange Changed(GraphViewChange change)
        {
            if (_rebuilding || _graph == null) return change;
            if (!PuzzleMode && change.movedElements?.OfType<RoomNode>().Any() == true)
            {
                Undo.RecordObject(_graph, "移动小关图块");
                foreach (var node in change.movedElements.OfType<RoomNode>()) node.Data.graphPosition = node.GetPosition().position;
                EditorUtility.SetDirty(_graph);
            }
            if (change.elementsToRemove != null)
            {
                // 删除线只改拓扑。节点由侧栏显式移除，防止误删内容资产。
                change.elementsToRemove = change.elementsToRemove.Where(e => e is Edge).ToList();
                var removed = change.elementsToRemove.OfType<Edge>().Select(e => e.userData).OfType<WindwardRoomConnection>().ToArray();
                if (removed.Length > 0)
                {
                    Undo.RecordObject(_graph, "删除小关连接"); _graph.connections = _graph.connections.Except(removed).ToArray(); EditorUtility.SetDirty(_graph);
                    _window.Report("连接已删除；小关内容和端口保持。");
                }
            }
            return change;
        }
        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            base.BuildContextualMenu(evt);
            evt.menu.AppendAction("定位选中小关", _ => FrameRooms());
            evt.menu.AppendAction("适应全部", _ => FitRooms());
            evt.menu.AppendAction("100%复位", _ => ResetZoom());
            if (_graph != null) evt.menu.AppendAction("按端口对接排版", _ => _window.ArrangeBoard());
        }
        private sealed class Endpoint
        {
            internal string Room, Key, SlotKey;
            internal bool Hub;
        }
        private sealed class Connector : IEdgeConnectorListener
        {
            private readonly WindwardRoomBoard _board;
            internal Connector(WindwardRoomBoard board) => _board = board;
            public void OnDropOutsidePort(Edge edge, Vector2 position) => _board._window.Report("拖到另一小关的亮色兼容接口；已占用或实际锚点不齐的接口不可连接。");
            public void OnDrop(GraphView graphView, Edge edge)
            {
                if (edge.output?.userData is not Endpoint from || edge.input?.userData is not Endpoint to) return;
                if (!_board.TryConnect(from.Room, from.Key, to.Room, to.Key, _board.Bidirectional, out var error))
                { edge.RemoveFromHierarchy(); _board._window.Report(error, true); return; }
                _board._window.Report(_board.Bidirectional ? "双向连接已建立。" : "单向连接已建立。");
                _board.schedule.Execute(() => _board._window.RefreshBoard());
            }
        }
        private sealed class RoomPort : Port
        {
            internal void SetHubGlyph()
            {
                AddToClassList("ww-opening-hub");
                m_ConnectorBox.style.borderTopLeftRadius=m_ConnectorBox.style.borderTopRightRadius=
                    m_ConnectorBox.style.borderBottomLeftRadius=m_ConnectorBox.style.borderBottomRightRadius=1;
                m_ConnectorBoxCap.style.borderTopLeftRadius=m_ConnectorBoxCap.style.borderTopRightRadius=
                    m_ConnectorBoxCap.style.borderBottomLeftRadius=m_ConnectorBoxCap.style.borderBottomRightRadius=1;
            }
            public override bool ContainsPoint(Vector2 localPoint)=>new Rect(0,0,layout.width,layout.height).Contains(localPoint);
            internal void AlignGlyph()
            {
                // Center the painted cap as well as the GraphView hit/edge anchor after DPI rounding.
                var parent = m_ConnectorBoxCap.parent;
                Vector2 delta = parent.WorldToLocal(GetGlobalCenter()) - parent.WorldToLocal(m_ConnectorBoxCap.worldBound.center);
                var previous=m_ConnectorBoxCap.resolvedStyle.translate;
                m_ConnectorBoxCap.style.translate=new Translate(previous.x+delta.x,previous.y+delta.y,0);
            }
            internal RoomPort(WindwardRoomBoard board, WindwardRoomSide side, Direction direction)
                : base(side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? Orientation.Vertical : Orientation.Horizontal,
                    direction, Capacity.Single, typeof(WindwardRoomPort))
            {
                m_EdgeConnector = new EdgeConnector<Edge>(new Connector(board)); this.AddManipulator(m_EdgeConnector);
                portName = ""; AddToClassList("ww-port");
                m_ConnectorBox.style.width=16;m_ConnectorBox.style.height=16;m_ConnectorBox.style.flexGrow=0;
                m_ConnectorBox.style.position=Position.Absolute;m_ConnectorBox.style.left=m_ConnectorBox.style.top=0;
                m_ConnectorBox.style.marginLeft=m_ConnectorBox.style.marginTop=m_ConnectorBox.style.marginRight=m_ConnectorBox.style.marginBottom=0;
                m_ConnectorBox.style.paddingLeft=m_ConnectorBox.style.paddingTop=m_ConnectorBox.style.paddingRight=m_ConnectorBox.style.paddingBottom=0;
                m_ConnectorBox.style.alignItems=Align.Center;m_ConnectorBox.style.justifyContent=Justify.Center;
                m_ConnectorBoxCap.style.width=10;m_ConnectorBoxCap.style.height=10;m_ConnectorBoxCap.style.flexGrow=0;m_ConnectorBoxCap.style.flexShrink=0;
                m_ConnectorBoxCap.style.position=Position.Relative;m_ConnectorBoxCap.style.left=0;m_ConnectorBoxCap.style.top=0;
                m_ConnectorBoxCap.style.marginLeft=m_ConnectorBoxCap.style.marginTop=m_ConnectorBoxCap.style.marginRight=m_ConnectorBoxCap.style.marginBottom=0;
                portColor = direction == Direction.Output ? new Color(.25f,.86f,.73f) : new Color(.44f,.69f,1);
            }
        }
        private sealed class RoomNode : Node
        {
            internal readonly WindwardRoomNode Data;
            private readonly WindwardRoomPuzzleShape _surface;
            private VisualElement _core, _body, _preview, _actions;
            private void LayoutPreview()
            {
                if(_body==null||_preview==null||_actions==null)return;
                var available=_body.contentRect.size;
                if(available.x<=0||available.y<=0)return;
                const float gap=12,buttons=88;
                var frame=Size(Data.room);
                // 预览比例跟随房块基础外框，不含凹凸装饰的包围范围。
                float aspect=frame.x/frame.y;
                float width=Mathf.Min(Mathf.Max(0,available.x-buttons-gap),available.y*aspect);
                float height=width/aspect,top=available.y-height;
                _preview.style.left=0;_preview.style.top=top;_preview.style.width=width;_preview.style.height=height;
                _actions.style.left=width+gap;_actions.style.top=0;
                _actions.style.width=Mathf.Max(0,available.x-width-gap);_actions.style.height=available.y;
            }
            internal void RefreshContour(IEnumerable<WindwardRoomConnection> connections = null)
            {
                _surface?.Refresh(connections);if(_core==null)return;
                var room=Data.room;float Inset(WindwardRoomSide side)=>room.ActiveEndpoints.Any(p=>p.side==side&&WindwardRoomPuzzleContour.Polarity(room,p,_board._graph,connections)<0)?WindwardRoomPuzzleContour.Depth+10:12;
                float left=Inset(WindwardRoomSide.Left),right=Inset(WindwardRoomSide.Right),top=Inset(WindwardRoomSide.Top),bottom=Inset(WindwardRoomSide.Bottom);
                _core.style.left=left;_core.style.right=right;_core.style.top=top;_core.style.bottom=bottom;

            }
            public override bool ContainsPoint(Vector2 localPoint) => _surface?.ContainsNodePoint(localPoint) ?? base.ContainsPoint(localPoint);
            public override void OnUnselected() { base.OnUnselected(); _surface?.SetSelected(false); }
            private readonly List<Port> _ports = new();
            private readonly List<(WindwardRoomPort data,VisualElement view,RoomPort port)> _slots=new();
            internal Port FindPort(string key, Direction direction) => _ports.Where(p => p.direction == direction && ((Endpoint)p.userData).Key == key)
                .OrderByDescending(p=>((Endpoint)p.userData).Hub).FirstOrDefault();
            public override void OnSelected() { base.OnSelected(); _surface?.SetSelected(true); _board._window.SelectRoom(Data.room.RoomId); }
            private readonly WindwardRoomBoard _board;
            internal RoomNode(WindwardRoomBoard board, WindwardRoomNode data)
            {
                _board = board; Data = data; var room = data.room; var size = Size(room);
                title = room.AuthoringTitle; viewDataKey = room.RoomId; AddToClassList("ww-room");
                capabilities &= ~(Capabilities.Deletable | Capabilities.Collapsible | Capabilities.Resizable);
                style.width = size.x; style.height = size.y;
                style.paddingLeft=style.paddingTop=style.paddingRight=style.paddingBottom=0;
                mainContainer.style.position=Position.Absolute;mainContainer.style.left=mainContainer.style.top=0;
                  mainContainer.style.overflow=Overflow.Visible;
                mainContainer.style.width=size.x;mainContainer.style.height=size.y;
                mainContainer.style.marginLeft=mainContainer.style.marginTop=mainContainer.style.marginRight=mainContainer.style.marginBottom=0;
                var theme = room.AuthoringTheme ?? "";
                var tint = theme.IndexOf("Forest", StringComparison.OrdinalIgnoreCase) >= 0 ? new Color(.13f,.22f,.19f) :
                    theme.IndexOf("Summit", StringComparison.OrdinalIgnoreCase) >= 0 ? new Color(.22f,.20f,.29f) : new Color(.15f,.20f,.25f);
                style.backgroundColor=Color.clear;mainContainer.style.backgroundColor=Color.clear;
                mainContainer.pickingMode=PickingMode.Ignore;
                _surface=new WindwardRoomPuzzleShape(room,board._graph,tint);mainContainer.Insert(0,_surface);
                SetPosition(new Rect(data.graphPosition, size));
                inputContainer.style.display = outputContainer.style.display = DisplayStyle.None;
                var body = _body = new VisualElement { name = "room-card" }; body.AddToClassList("ww-card"); mainContainer.Add(body);
                body.RegisterCallback<GeometryChangedEvent>(_=>LayoutPreview());
                _core=new VisualElement{name="room-core",pickingMode=PickingMode.Ignore};_core.AddToClassList("ww-core");
                mainContainer.Add(_core);_core.Add(titleContainer);_core.Add(body);RefreshContour();
                var nameField = new TextField { value = room.AuthoringTitle, tooltip = "小关显示名称；不改变roomId或场景身份" }; nameField.AddToClassList("ww-title-edit"); titleContainer.Add(nameField);
                titleContainer.Add(new Label($"{room.AuthoringSize.x} × {room.AuthoringSize.y} 屏"){name="room-size",pickingMode=PickingMode.Ignore});
                nameField.RegisterValueChangedCallback(evt => { var so = new SerializedObject(room); Undo.RecordObject(room,"编辑小关名称");so.FindProperty("_authoringTitle").stringValue=evt.newValue;so.ApplyModifiedProperties();title=room.AuthoringTitle; });
                var preview = _preview = new VisualElement {name="room-preview"}; preview.AddToClassList("ww-preview"); body.Add(preview);
                if (room.AuthoringScreenshot != null) preview.Add(new Image { image = room.AuthoringScreenshot, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore });
                else { var label = new Label("尚无截图\n选中后可捕获静态内容，或拖入图片"); label.AddToClassList("ww-empty-preview"); preview.Add(label); }
                preview.RegisterCallback<DragUpdatedEvent>(evt => { if(DragAndDrop.objectReferences.OfType<Texture2D>().Any()){DragAndDrop.visualMode=DragAndDropVisualMode.Link;evt.StopPropagation();} });
                preview.RegisterCallback<DragPerformEvent>(evt => { var texture=DragAndDrop.objectReferences.OfType<Texture2D>().FirstOrDefault();if(texture==null)return;DragAndDrop.AcceptDrag();var so=new SerializedObject(room);Undo.RecordObject(room,"设置小关截图");so.FindProperty("_authoringScreenshot").objectReferenceValue=texture;so.ApplyModifiedProperties();board.schedule.Execute(()=>board._window.RefreshBoard());evt.StopPropagation(); });
                var actions=_actions=new VisualElement{name="room-actions"};actions.AddToClassList("ww-actions");actions.Add(new Button(()=>board._window.OpenContent(room)){text="打开内容"});actions.Add(new Button(()=>{board._window.SelectRoom(room.RoomId);board._window.FocusTrial();}){text="单关试玩 →"});body.Add(actions);
                tooltip=room.RoomId+"\n所需："+(room.RequiredAbilities.Length==0?"未指定":string.Join(" / ",room.RequiredAbilities))+"\n"+room.ValidationStatus;
                var validGroups=room.Openings.Where(o=>o!=null&&!string.IsNullOrWhiteSpace(o.id)&&o.firstSlot>=0&&o.slotCount>0&&o.firstSlot+o.slotCount<=room.SlotCount(o.side))
                    .GroupBy(o=>o.id).Where(g=>g.Count()==1).Select(g=>g.First()).ToArray();
                foreach (var port in room.Ports)
                {
                    var opening=validGroups.FirstOrDefault(o=>o.Contains(port));
                    if(opening!=null)
                    {
                        var endpoint=room.Port(opening.id);
                        continue;
                    }
                    if(!port.enabled)
                    {
                        if (!board.ShowUnusedSlots) continue;
                        var slot=new Button(()=>board._window.SelectPort(room.RoomId,port.Key)){tooltip=port.Key+" · 可配置为入口、出口或双向；当前未启用"};
                        slot.AddToClassList("ww-slot");slot.style.left=slot.style.top=0;
                        mainContainer.Add(slot);_slots.Add((port,slot,null));continue;
                    }
                    if(port.entrance)AddPort(Direction.Input);
                    if(port.exit)AddPort(Direction.Output);
                    void AddPort(Direction direction)
                    {
                        var view=new RoomPort(board,port.side,direction){userData=new Endpoint{Room=room.RoomId,Key=port.Key,SlotKey=port.Key}};
                        view.style.left=view.style.top=0;
                        view.tooltip=$"{room.AuthoringTitle} · {port.Key} · {(direction==Direction.Input?"入口 / 蓝":"出口 / 绿")}\n实际锚点 {room.Anchor(port)} · 出生 {port.spawn}";
                        mainContainer.Add(view);_ports.Add(view);_slots.Add((port,view,view));
                    }
                }
                foreach(var opening in validGroups)
                {
                    var endpoint=WindwardRoomConnection.DisplayPort(room, room.Port(opening.id), board._graph.connections);
                    var members=room.Ports.Where(p => opening.Contains(p) && (endpoint.IsOpening || p.slot == endpoint.slot)).OrderBy(p=>p.slot).ToArray();
                    var first=LocalAnchor(room,members.First());var last=LocalAnchor(room,members.Last());
                    if(opening.dedicated)
                    {
                        var aperture=WindwardRoomPuzzleStandard.Aperture(room,endpoint);
                        first=ProjectPoint(room.ConnectionBoundary,room.PortGridSize,new Vector2(aperture.x,aperture.yMax),room.PuzzleGeometryVersion);
                        last=ProjectPoint(room.ConnectionBoundary,room.PortGridSize,new Vector2(aperture.x,aperture.yMin),room.PuzzleGeometryVersion);
                    }
                    var band=new VisualElement{pickingMode=PickingMode.Ignore};band.AddToClassList("ww-opening-band");
                    band.style.left=Mathf.Min(first.x,last.x)-4;band.style.top=Mathf.Min(first.y,last.y)-4;
                    band.style.width=Mathf.Abs(last.x-first.x)+8;band.style.height=Mathf.Abs(last.y-first.y)+8;mainContainer.Add(band);
                    var at=LocalAnchor(room,endpoint);var label=new Label(opening.dedicated?"专用7格":opening.allowMiddleOnly?(endpoint.IsOpening?"可变·双槽":"可变·中槽"):opening.slotCount+"槽"){pickingMode=PickingMode.Ignore};label.AddToClassList("ww-opening-count");
                    label.style.left=at.x+(opening.side==WindwardRoomSide.Left?-38:12);label.style.top=Mathf.Min(first.y,last.y)-26;mainContainer.Add(label);
                    if(endpoint.entrance)AddOpeningPort(endpoint,endpoint,Direction.Input,true);
                    if(endpoint.exit)AddOpeningPort(endpoint,endpoint,Direction.Output,true);
                }
                void AddOpeningPort(WindwardRoomPort slot,WindwardRoomPort endpoint,Direction direction,bool hub)
                {
                    var view=new RoomPort(board,endpoint.side,direction){userData=new Endpoint{Room=room.RoomId,Key=endpoint.Key,SlotKey=hub?null:slot.Key,Hub=hub}};
                    view.style.left=view.style.top=0;if(hub)view.SetHubGlyph();
                    var opening=room.Openings.Single(o=>o.id==endpoint.Key);
                    view.tooltip=opening.dedicated?
                        $"{room.AuthoringTitle} · 专用位置7格口\n仅配对 {opening.pairedRoomId} / {opening.pairedPort}\n实际开口 {room.Anchor(endpoint)} / 出生 {endpoint.spawn}":
                        $"{room.AuthoringTitle} · {endpoint.CoveredSlotCount}槽连续口\n拖动任一成员或中心方点，整体连接\n实际开口 {room.Anchor(endpoint)} / 出生 {endpoint.spawn}";
                    view.RegisterCallback<MouseDownEvent>(evt=>{if(evt.button==0)board._window.SelectPort(room.RoomId,endpoint.Key);});
                    mainContainer.Add(view);_ports.Add(view);_slots.Add((slot,view,view));
                }
                RefreshExpandedState();RefreshPorts();
                mainContainer.RegisterCallback<GeometryChangedEvent>(_=>PositionSlots());
                RegisterCallback<GeometryChangedEvent>(_=>PositionSlots());schedule.Execute(PositionSlots);
            }
            internal void PositionSlots()
            {
                if(panel==null||mainContainer.layout.width<=0||mainContainer.layout.height<=0)return;
                var frame=mainContainer.worldBound;var nominal=Size(Data.room);
                foreach(var slot in _slots)
                {
                    var p=LocalAnchor(Data.room,slot.data);
                    var target=frame.min+new Vector2(p.x/nominal.x*frame.width,p.y/nominal.y*frame.height);
                    Vector2 center=slot.port!=null?(Vector2)slot.port.GetGlobalCenter():slot.view.worldBound.center;
                    var parent=slot.view.parent;
                    var delta=parent.WorldToLocal(target)-parent.WorldToLocal(center);
                    var previous=slot.view.resolvedStyle.translate;
                    slot.view.style.translate=new Translate(previous.x+delta.x,previous.y+delta.y,0);
                    slot.port?.AlignGlyph();
                }
                _board.RefreshEdgeGeometry();
            }
        }
    }
}
