using System.Collections.Generic;
using System.Linq;
using Game.Entity;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    public static class WindwardRoomPlacement
    {
        /// <summary>编辑留空区向关内延伸；与触发器/出生点分开，无运行时对象。</summary>
        public static Rect ReservedSpace(WindwardRoomDefinition room, WindwardRoomPort port)
        {
            var at = room.Anchor(port);
            bool horizontal = port.side is WindwardRoomSide.Top or WindwardRoomSide.Bottom;
            float length = horizontal ? port.triggerSize.x : port.triggerSize.y;
            float depth = Mathf.Max(1, (horizontal ? room.AuthoringFootprint.y : room.AuthoringFootprint.x) + .5f);
            return port.side switch {
                WindwardRoomSide.Left => new Rect(at.x, at.y - length / 2, depth, length),
                WindwardRoomSide.Right => new Rect(at.x - depth, at.y - length / 2, depth, length),
                WindwardRoomSide.Top => new Rect(at.x - length / 2, at.y - depth, length, depth),
                _ => new Rect(at.x - length / 2, at.y, length, depth) };
        }
        public static Collider2D[] ReservationObstacles(IEnumerable<Scene> scenes, WindwardRoomDefinition room, WindwardRoomPort port)
        {
            var set = scenes.ToHashSet(); var rect = ReservedSpace(room, port); var hits = new List<Collider2D>();
            Physics2D.SyncTransforms();
            Physics2D.OverlapBox(rect.center, rect.size * .98f, 0, new ContactFilter2D { useTriggers = true }, hits);
            // 接缝外仅接触的邻房薄踏板不能算进入本房预留区；保留所有实际相交实体与危险。
            var exactQuery=new Rect(rect.center-rect.size*.49f,rect.size*.98f);
            return hits.Where(c => c != null && c.enabled && c.gameObject.activeInHierarchy && set.Contains(c.gameObject.scene) &&
                new Rect(c.bounds.min,c.bounds.size).Overlaps(exactQuery) &&
                (!c.isTrigger || c.GetComponentInParent<EntityContactTrap>() is { isActiveAndEnabled: true } trap && trap.Shape == c)&&!WindwardRoomProtectionBuilder.IsPermittedLanding(c,room,port)).Distinct().ToArray();
        }
        public sealed class PointCheck
        {
            public Collider2D[] blocked, hazards;
            public bool supported;
            public bool Safe=>blocked.Length==0&&hazards.Length==0&&supported;
            public string Message=>blocked.Length>0?"与实体重叠":hazards.Length>0?"位于危险区":!supported?"脚下缺少支撑":"静态检查通过";
        }
        public static PointCheck CheckPoint(IEnumerable<Scene> scenes,Vector2 point,Vector2 size,Vector2 offset)
        {
            var set=scenes.ToHashSet();var hits=new List<Collider2D>();
            var filter=new ContactFilter2D{useTriggers=true,useLayerMask=false,useDepth=false};
            Physics2D.SyncTransforms();Physics2D.OverlapBox(point+offset,size*.98f,0,filter,hits);
            var local=hits.Where(c=>c!=null&&c.enabled&&c.gameObject.activeInHierarchy&&set.Contains(c.gameObject.scene)).ToArray();
            return new PointCheck{
                blocked=local.Where(c=>!c.isTrigger).ToArray(),
                hazards=local.Where(c=>c.GetComponentInParent<EntityContactTrap>() is {isActiveAndEnabled:true} trap&&trap.Shape==c).ToArray(),
                supported=new[]{-.45f,0,.45f}.Any(x=>Physics2D.RaycastAll(point+offset+new Vector2(size.x*x,-size.y/2+.02f),Vector2.down,.25f)
                    .Any(h=>h.collider!=null&&!h.collider.isTrigger&&h.collider.enabled&&h.collider.gameObject.activeInHierarchy&&
                        h.normal.y>.3f&&set.Contains(h.collider.gameObject.scene)))};
        }
        public static Collider2D[] OpeningObstacles(IEnumerable<Scene> scenes,WindwardRoomDefinition room,WindwardRoomOpening opening,Vector2 size,WindwardRoomGraph graph=null)
        {
            var set=scenes.ToHashSet();var found=new HashSet<Collider2D>();var hits=new List<Collider2D>();
            var ownPort=room.Port(opening.id);
            WindwardRoomDefinition peer=null;WindwardRoomPort peerPort=null;
            if(opening.dedicated&&graph!=null)
            {
                peer=graph.nodes.SingleOrDefault(n=>n.room!=null&&n.room.RoomId==opening.pairedRoomId)?.room;
                peerPort=peer?.ActiveEndpoints.SingleOrDefault(p=>p.Key==opening.pairedPort);
                if(peerPort==null||WindwardRoomGraph.OpeningProblem(room,ownPort,peer,peerPort,graph.layoutMode == WindwardRoomLayoutMode.Blueprint)!=null)
                {peer=null;peerPort=null;}
            }
            bool Permitted(Collider2D shape)=>WindwardRoomProtectionBuilder.IsPermittedLanding(shape,room,ownPort)||
                peer!=null&&set.Contains(shape.gameObject.scene)&&shape.gameObject.scene.path==peer.ContentScenePath&&
                WindwardRoomProtectionBuilder.IsPermittedLanding(shape,peer,peerPort);
            var filter=new ContactFilter2D{useTriggers=true,useLayerMask=false,useDepth=false};bool vertical=opening.side is WindwardRoomSide.Left or WindwardRoomSide.Right;
            float half=(vertical?size.y:size.x)/2;float start=opening.min+half+.1f,end=opening.max-half-.1f;
            if(end<start)return System.Array.Empty<Collider2D>();
            var anchor=room.Anchor(room.Port(opening.id));Physics2D.SyncTransforms();
            int steps=Mathf.Max(1,Mathf.CeilToInt((end-start)/.25f));
            for(int step=0;step<=steps;step++)
                foreach(float normal in new[]{-.5f,0,.5f})
                {
                    float axis=Mathf.Lerp(start,end,step/(float)steps);
                    var at=vertical?new Vector2(anchor.x+normal,axis):new Vector2(axis,anchor.y+normal);hits.Clear();
                    Physics2D.OverlapBox(at,size*.98f,0,filter,hits);
                    foreach(var hit in hits.Where(c=>c!=null&&c.enabled&&c.gameObject.activeInHierarchy&&set.Contains(c.gameObject.scene)))
                        if((!hit.isTrigger||hit.GetComponentInParent<EntityContactTrap>() is {isActiveAndEnabled:true} trap&&trap.Shape==hit)&&!Permitted(hit))found.Add(hit);
                }
            return found.ToArray();
        }
    }
}
