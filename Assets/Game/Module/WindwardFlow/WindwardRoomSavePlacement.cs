using System;
using System.Linq;
using Game.Entity;
using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    public static class WindwardRoomSavePlacement
    {
        public static CheckpointProgress<WindwardProgress> Restore(CheckpointProgress<WindwardProgress> saved, WindwardRoomTrial trial, string entryCheckpoint)
        {
            trial.graph.Validate(); var layout = WindwardRoomLayout.Solve(trial.graph);
            string id = saved.Checkpoint.CheckpointId;
            var owners = trial.graph.nodes.Where(n => n.room.CheckpointIds.Contains(id) ||
                n.room.HasDefaultSpawn && id == n.room.RoomId + ".default" ||
                n.room.ActiveEndpoints.Any(p => p.entrance && id == n.room.TrialEntryCheckpointId(p.Key)) ||
                n.room.RoomId == trial.startRoom && (id == entryCheckpoint || id == n.room.LegacyLevelId + "/entry")).ToArray();
            if (owners.Length != 1) throw new InvalidOperationException("旧档检查点不能唯一映射到房间；保留原档：" + id);
            string owner = owners[0].room.RoomId;
            if (saved.Project.schemaVersion == 4 && saved.Project.checkpointRoomId != owner)
                throw new InvalidOperationException("布局存档房间与检查点身份不一致；保留原档。");
            // v1-v3 room saves used the preserved source scene coordinates. v4 records that space explicitly.
            var source = saved.Project.schemaVersion == 4 ? saved.Project.checkpointSourcePosition : saved.Checkpoint.Player.Position;
            var player = saved.Checkpoint.Player;
            var effects = Enumerable.Range(0, player.EffectCount).Select(player.GetEffect).ToArray();
            var mapped = new PlatformerSnapshot(player.Scene, layout[owner].Place(source), player.Velocity, player.FacesRight,
                player.Powers, player.EffectsInstalled, effects, player.Life);
            return new CheckpointProgress<WindwardProgress>(saved.RunId, saved.LevelId,
                new PlayerCheckpointRecord(id, mapped, saved.Checkpoint.CopyWorld()), saved.Project);
        }
    }
}
