using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>Loading lease is installed before native scene activation. Content's -32000 Awake
    /// runs before carrier origins, world reset snapshots and presentation caches are captured.</summary>
    public static class WindwardRoomContentPlacement
    {
        private sealed class Lease : IDisposable
        {
            internal string Path, Id;
            internal WindwardRoomPlacement Placement;
            internal WindwardRoomGraph Graph;
            public void Dispose() { if (Pending.TryGetValue(Path, out var value) && ReferenceEquals(value, this)) Pending.Remove(Path); }
        }
        private static readonly Dictionary<string, Lease> Pending = new(StringComparer.Ordinal);
        public static IDisposable Expect(string path, string id, WindwardRoomPlacement placement, WindwardRoomGraph graph)
        {
            var lease = new Lease { Path = path, Id = id, Placement = placement, Graph = graph };
            Pending.Add(path, lease); return lease;
        }
        public static Vector3 SourcePoint(Component component, Vector3 placed)
        {
            if (Pending.TryGetValue(component.gameObject.scene.path, out var lease)) return placed - (Vector3)lease.Placement.Delta;
            var content = component.gameObject.scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<WindwardRoomContent>(true)).SingleOrDefault();
            return content != null && content.PlacementApplied ? placed - (Vector3)content.Placement.Delta : placed;
        }
        internal static void Initialize(WindwardRoomContent content)
        {
            if (!Pending.TryGetValue(content.gameObject.scene.path, out var lease)) return; // standalone source preview
            if (content.PlacementApplied || content.roomId != lease.Id) throw new InvalidOperationException("重复安置或内容身份不一致。");
            var roots = content.gameObject.scene.GetRootGameObjects();
            if (roots.SelectMany(r => r.GetComponentsInChildren<WindwardRoomContent>(true)).Count() != 1)
                throw new InvalidOperationException("每个内容副本必须只有一个安置入口。");
            var delta = lease.Placement.Delta;
            // Keep every root, including inactive objects and separate cameras, in the same space.
            foreach (var root in roots) root.transform.position += (Vector3)delta;
            foreach (var root in roots)
            {
                foreach (var body in root.GetComponentsInChildren<Rigidbody2D>(true)) body.position = body.transform.position;
                foreach (var checkpoint in root.GetComponentsInChildren<WindwardCheckpoint>(true)) checkpoint.ApplyPlacement(delta);
                foreach (var wall in root.GetComponentsInChildren<WindwardTransparentSafetyWall>(true)) wall.ApplyPlacement(delta);
                foreach (var portal in root.GetComponentsInChildren<WindwardRoomPortal>(true))
                {
                    portal.anchor += delta;
                    float tangent = portal.side is WindwardRoomSide.Left or WindwardRoomSide.Right ? delta.y : delta.x;
                    portal.apertureMin += tangent; portal.apertureMax += tangent;
                }
                foreach (var piece in root.GetComponentsInChildren<WindwardRoomProtectionPiece>(true))
                    piece.BindPlacement(lease.Graph, lease.Placement);
            }
            content.Placement = lease.Placement; content.PlacementApplied = true;
            Physics2D.SyncTransforms();
        }
    }
}
