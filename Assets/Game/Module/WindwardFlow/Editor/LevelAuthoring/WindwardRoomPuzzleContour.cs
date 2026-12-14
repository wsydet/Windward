using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.WindwardFlow.Editor
{
    /// <summary>绘制、拾取、吸附影子与重叠检查共用同一凹凸多边形；不改世界几何。</summary>
    public static class WindwardRoomPuzzleContour
    {
        public const float Depth = 22.5f, Margin = 26.5f;
        public static float SlotWidth(WindwardRoomDefinition room, WindwardRoomSide side)
        { var size=WindwardRoomBoard.Size(room);return (side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? size.x : size.y)/room.SlotCount(side); }
        public static int Polarity(WindwardRoomDefinition room, WindwardRoomPort port, WindwardRoomGraph graph,
            IEnumerable<WindwardRoomConnection> connections = null)
        {
            if (!port.entrance) return 1;
            if (!port.exit) return -1;
            // 双向口的图形角色与通行方向分开。和单向口配合时采用互补形状，不改方向数据。
            var edge = (connections ?? graph?.connections ?? Array.Empty<WindwardRoomConnection>()).FirstOrDefault(c =>
                c.fromRoom == room.RoomId && c.fromPort == port.Key || c.toRoom == room.RoomId && c.toPort == port.Key);
            if (edge != null && graph != null)
            {
                bool from = edge.fromRoom == room.RoomId;
                string id=from?edge.toRoom:edge.fromRoom,key=from?edge.toPort:edge.fromPort;
                var peer=graph.nodes.FirstOrDefault(n=>n?.room!=null&&n.room.RoomId==id)?.room;
                // A draft/Undo may temporarily retain an old edge key. Keep the board editable;
                // graph validation still rejects the stale connection before assembly or Play.
                var other=peer?.ActiveEndpoints.FirstOrDefault(p=>p.Key==key);
                if (other!=null&&!other.entrance) return -1;
                if (other!=null&&!other.exit) return 1;
            }
            return port.side is WindwardRoomSide.Right or WindwardRoomSide.Bottom ? 1 : -1;
        }
        public static Vector2[] Build(WindwardRoomDefinition room, WindwardRoomGraph graph = null,
            IEnumerable<WindwardRoomConnection> connections = null)
        {
            var size = WindwardRoomBoard.Size(room); var points = new List<Vector2>();
            foreach (var side in new[] { WindwardRoomSide.Top, WindwardRoomSide.Right, WindwardRoomSide.Bottom, WindwardRoomSide.Left })
            {
                float length = side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? size.x : size.y;
                Vector2 Point(float t) => side switch {
                    WindwardRoomSide.Top => new(t,0), WindwardRoomSide.Right => new(size.x,t),
                    WindwardRoomSide.Bottom => new(size.x-t,size.y), _ => new(0,size.y-t) };
                var normal = side switch { WindwardRoomSide.Top => Vector2.down, WindwardRoomSide.Right => Vector2.right,
                    WindwardRoomSide.Bottom => Vector2.up, _ => Vector2.left };
                points.Add(Point(0));
                var ports = room.ActiveEndpoints.Where(p => p.side == side).Select(p =>
                    WindwardRoomConnection.DisplayPort(room, p, connections ?? graph?.connections)).Select(p => {
                    var at = WindwardRoomBoard.LocalAnchor(room,p);
                    float center = side switch { WindwardRoomSide.Top => at.x, WindwardRoomSide.Right => at.y,
                        WindwardRoomSide.Bottom => size.x-at.x, _ => size.y-at.y };
                    return (port:p, center);
                }).OrderBy(p => p.center);
                foreach (var entry in ports)
                {
                    float width = SlotWidth(room,side) * entry.port.CoveredSlotCount;
                    if (WindwardRoomPuzzleStandard.VersionFor(room,entry.port) >= 3)
                    {
                        var aperture=WindwardRoomPuzzleStandard.Aperture(room,entry.port);
                        width=WindwardRoomPuzzleStandard.VersionFor(room,entry.port) >= 4 ?
                            (side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? aperture.width*WindwardRoomBoard.ProjectionScaleFor(WindwardRoomPuzzleStandard.VersionFor(room,entry.port)).x : aperture.height*WindwardRoomBoard.ProjectionScaleFor(WindwardRoomPuzzleStandard.VersionFor(room,entry.port)).y) :
                            (side is WindwardRoomSide.Top or WindwardRoomSide.Bottom ? aperture.width/room.ConnectionBoundary.width*size.x : aperture.height/room.ConnectionBoundary.height*size.y);
                    }
                    // 固定的细描边余量避免端槽与外角共点；不改变槽中心、世界净宽或拼接匹配。
                    if(WindwardRoomPuzzleStandard.VersionFor(room,entry.port)>=4)width=Mathf.Max(1,width-1.5f);
                    float start = Mathf.Clamp(entry.center-width/2,0,length), end = Mathf.Clamp(entry.center+width/2,0,length);
                    var offset = normal * (Depth * Polarity(room,entry.port,graph,connections));
                    points.Add(Point(start)); points.Add(Point(start)+offset); points.Add(Point(end)+offset); points.Add(Point(end));
                }
                points.Add(Point(length));
            }
            return points.Where((p,i) => i==0 || p!=points[i-1]).ToArray();
        }
        private static float Cross(Vector2 a, Vector2 b) => a.x*b.y-a.y*b.x;
        private static bool OnEdge(Vector2 p, Vector2 a, Vector2 b)
        {
            var d=b-a;float t=d.sqrMagnitude<.00001f?0:Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude);
            return (p-(a+d*t)).sqrMagnitude<.0025f;
        }
        public static bool Contains(IReadOnlyList<Vector2> polygon, Vector2 point, bool includeBoundary = true)
        {
            bool inside=false;
            for(int i=0,j=polygon.Count-1;i<polygon.Count;j=i++)
            {
                var a=polygon[j];var b=polygon[i];if(OnEdge(point,a,b))return includeBoundary;
                if((a.y>point.y)!=(b.y>point.y) && point.x<(b.x-a.x)*(point.y-a.y)/(b.y-a.y)+a.x)inside=!inside;
            }
            return inside;
        }
        public static bool InteriorsOverlap(IReadOnlyList<Vector2> a, Vector2 aAt, IReadOnlyList<Vector2> b, Vector2 bAt)
        {
            var left=a.Select(p=>p+aAt).ToArray();var right=b.Select(p=>p+bAt).ToArray();
            if(left.Any(p=>Contains(right,p,false))||right.Any(p=>Contains(left,p,false)))return true;
            // Collinear edges can overlap without a strictly interior vertex (e.g. equal-height rooms).
            bool EdgeInside(Vector2[] outline, Vector2[] other)
            {
                for(int i=0;i<outline.Length;i++)
                {
                    var start=outline[i];var delta=outline[(i+1)%outline.Length]-start;
                    if(delta.sqrMagnitude<.00001f)continue;
                    var cuts=new List<float>{0,1};
                    foreach(var vertex in other)
                    {
                        float t=Vector2.Dot(vertex-start,delta)/delta.sqrMagnitude;
                        if(t>0&&t<1&&OnEdge(vertex,start,start+delta))cuts.Add(t);
                    }
                    cuts.Sort();
                    for(int j=1;j<cuts.Count;j++)
                        if(Contains(other,start+delta*((cuts[j-1]+cuts[j])*.5f),false))return true;
                }
                return false;
            }
            if(EdgeInside(left,right)||EdgeInside(right,left))return true;
            for(int i=0;i<left.Length;i++)for(int j=0;j<right.Length;j++)
            {
                var p=left[i];var q=right[j];var r=left[(i+1)%left.Length]-p;var s=right[(j+1)%right.Length]-q;
                float d=Cross(r,s);if(Mathf.Abs(d)<.00001f)continue;
                float t=Cross(q-p,s)/d,u=Cross(q-p,r)/d;
                if(t>.0001f&&t<.9999f&&u>.0001f&&u<.9999f)return true;
            }
            // Identical outlines have no strictly interior vertex or crossing edge.
            return left.Length==right.Length && left.All(p=>right.Any(q=>(p-q).sqrMagnitude<.0001f));
        }
    }

    public sealed class WindwardRoomPuzzleShape : VisualElement
    {
        private Vector2[] _polygon;
        private readonly WindwardRoomDefinition _room;
        private readonly WindwardRoomGraph _graph;
        private Color _fill, _stroke;
        private bool _selected;
        public IReadOnlyList<Vector2> Polygon => _polygon;
        public WindwardRoomPuzzleShape(WindwardRoomDefinition room, WindwardRoomGraph graph, Color fill, bool ghost = false)
        {
            _room=room;_graph=graph;_fill=fill;_stroke=new Color(.44f,.64f,.69f,ghost ? .85f : 1);
            pickingMode=ghost?PickingMode.Ignore:PickingMode.Position;AddToClassList("ww-puzzle-shape");
            var size=WindwardRoomBoard.Size(room);style.position=Position.Absolute;
            style.left=style.top=-WindwardRoomPuzzleContour.Margin;
            style.width=size.x+2*WindwardRoomPuzzleContour.Margin;style.height=size.y+2*WindwardRoomPuzzleContour.Margin;
            Refresh();generateVisualContent+=Draw;
        }
        public void Refresh(IEnumerable<WindwardRoomConnection> edges = null)
        { _polygon=WindwardRoomPuzzleContour.Build(_room,_graph,edges);MarkDirtyRepaint(); }
        public void SetSelected(bool selected) { _selected=selected;MarkDirtyRepaint(); }
        public void SetValidity(bool valid)
        { _stroke=valid?new Color(.36f,1,.78f):new Color(1,.56f,.3f);_fill=new Color(_stroke.r,_stroke.g,_stroke.b,.25f);MarkDirtyRepaint(); }
        public bool ContainsNodePoint(Vector2 p) => WindwardRoomPuzzleContour.Contains(_polygon,p);
        public override bool ContainsPoint(Vector2 localPoint) => ContainsNodePoint(localPoint-Vector2.one*WindwardRoomPuzzleContour.Margin);
        private void Draw(MeshGenerationContext context)
        {
            if(_polygon==null||_polygon.Length<3)return;
            var painter=context.painter2D;var offset=Vector2.one*WindwardRoomPuzzleContour.Margin;
            painter.BeginPath();painter.MoveTo(_polygon[0]+offset);
            for(int i=1;i<_polygon.Length;i++)painter.LineTo(_polygon[i]+offset);
            painter.ClosePath();painter.fillColor=_fill;painter.Fill();
            painter.strokeColor=_selected?new Color(.4f,1,.82f):_stroke;painter.lineWidth=_selected?3:2;painter.Stroke();
        }
    }
}
