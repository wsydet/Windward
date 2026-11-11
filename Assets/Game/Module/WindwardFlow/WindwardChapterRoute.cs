using System;
using System.Linq;
using UnityEngine;

namespace Game.WindwardFlow
{
    [Serializable]
    public sealed class WindwardChapterLink
    {
        public string id, sourceRoom;
        public WindwardLevel source, destination;
        public WindwardLevel[] localTestSources = Array.Empty<WindwardLevel>();
        public bool ending;
        public bool Accepts(WindwardLevel level) => level != null && (source == level || localTestSources.Contains(level));
    }

    /// <summary>章节事务与同坐标小关邻接分别建模；复用产品已有Enter/Ending事务。</summary>
    [CreateAssetMenu(menuName = "Windward/Chapter Route")]
    public sealed class WindwardChapterRoute : ScriptableObject
    {
        public WindwardLevel first;
        [Tooltip("正式新轮的显式初始能力；只由路线起点装配，不从房间白名单或章节入口推导解锁。")]
        public WindwardAbilityProfile startingProfile;
        public WindwardChapterLink[] links = Array.Empty<WindwardChapterLink>();
        public WindwardChapterLink Find(WindwardLevel level, string room)
            => links.SingleOrDefault(link => link.sourceRoom == room && link.Accepts(level));
        public void Validate()
        {
            if (first == null || links.Length == 0 || links.Any(l => l == null || l.source == null || string.IsNullOrWhiteSpace(l.id)) ||
                links.Select(l => l.id).Distinct().Count() != links.Length)
                throw new InvalidOperationException("章节路线入口/连接身份缺失或重复。");
            var owners = links.SelectMany(l => new[] { l.source }.Concat(l.localTestSources)).ToArray();
            if (owners.Any(l => l == null) || owners.Distinct().Count() != owners.Length)
                throw new InvalidOperationException("章节来源不唯一。");
            foreach (var link in links)
            {
                if (link.ending ? link.destination != null : link.destination == null)
                    throw new InvalidOperationException("章节目标必须明确为下一章或结尾。");
                foreach (var source in new[] { link.source }.Concat(link.localTestSources))
                {
                    if (source.Next != link.destination || source.RoomTrial == null ||
                        !source.RoomTrial.graph.nodes.Any(n => n.room.RoomId == link.sourceRoom))
                        throw new InvalidOperationException("章节Next/来源小关与路线声明不符。");
                }
            }
            var current = first; var visited = new System.Collections.Generic.HashSet<WindwardLevel>();
            while (current != null)
            {
                if (!visited.Add(current)) throw new InvalidOperationException("章节主路线重复；小关回环应在小关图中表达。");
                var link = links.SingleOrDefault(l => l.source == current) ?? throw new InvalidOperationException("章节主路线断开。");
                current = link.destination;
            }
        }
    }
}
