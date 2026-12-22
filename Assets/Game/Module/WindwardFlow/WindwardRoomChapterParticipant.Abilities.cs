using System;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardRoomChapterParticipant
    {
        internal string ActiveCheckpoint => _life?.Recovery?.Checkpoint?.CheckpointId;
        private WindwardAbilityRun _abilityRun;
        private readonly List<AbilityGate> _abilityGates = new();
        internal bool OwnsAbilitySession(WindwardLife life, WindwardAbilityRun run)
            => _started && !_closing && _life == life && run != null && ReferenceEquals(_abilityRun, run);
        private sealed class AbilityGate
        { internal string Room, Port, Target, TargetPort; internal bool CanLeave; internal BoxCollider2D Shape; }
        internal WindwardRoomAbilityRoute ActiveAbilityRoute => _started && !_closing && _plan?.Routes != null
            ? _plan.Routes[CurrentRoom] : null;
        public string LastAbilityDenial { get; private set; }
        public int UnlockCommits { get; private set; }
        public string[] ExpectedAllowedAbilities => ActiveAbilityRoute?.Effective(_abilityRun).AllowedIds ?? Array.Empty<string>();
        public string[] ActualAllowedAbilities
        {
            get
            {
                var player = PlayerModule.IsValid ? PlayerModule.Instance.Controller : null;
                if (!_started || player?.Context == null || player.gameObject.scene != gameObject.scene) return Array.Empty<string>();
                var snapshot = player.Context.CapturePowerSnapshot(); var result = new List<string>();
                for (int i = 0; i < snapshot.AbilityCount; i++)
                {
                    var record = snapshot.GetAbility(i);
                    if (record.IsOpen && player.Context.Abilities.TryGet(record.Id, out var runtime) && runtime.IsEnabled) result.Add("ability/" + record.Id);
                }
                for (int i = 0; i < snapshot.SkillCount; i++)
                {
                    var record = snapshot.GetSkill(i);
                    if (record.IsOpen && player.Context.Skills.TryGet(record.Id, out var runtime) && runtime.IsEnabled) result.Add("skill/" + record.Id);
                }
                if (player.GetComponent<WindwardFlagActor>()?.Session?.WaveUnlocked == true) result.Add(WindwardAbilityPlan.FlagWave);
                if (player.GetComponent<WindpathGlider>()?.enabled == true) result.Add(WindwardAbilityPlan.Glide);
                return result.OrderBy(id => id, StringComparer.Ordinal).ToArray();
            }
        }
        public bool HasCompletedGrant(string id) => _abilityRun?.HasEvent(id) == true;
        public bool TryUnlock(WindwardRoomContent source, string eventId, PlayerController player)
        {
            if (!_started || _closing || _abilityRun == null || source == null || source.owner != this ||
                source.roomId != CurrentRoom || player != PlayerModule.Instance.Controller || _life.IsDying)
                return false;
            if (!WindwardFlowModule.Instance.TryCommitRoomUnlock(this, eventId, out bool changed, out string error))
            { LastAbilityDenial = error; return false; }
            if (changed)
            {
                UnlockCommits++;
                try { ApplyCurrentAbilityPolicy(player); RefreshAbilityGates(); }
                catch (Exception failure) { Fail(failure); return false; }
                if (WindpathPilot.Active) WindwardFlowModule.Instance.SaveAsync().Forget();
            }
            LastAbilityDenial = null; return true;
        }
        private void ApplyCurrentAbilityPolicy(PlayerController player)
        {
            if (_abilityRun == null || _plan?.Routes == null) return;
            var policy = _plan.Routes[CurrentRoom].Effective(_abilityRun);
            policy.Apply(player.Context.Abilities, player.Context.Skills);
            var flag = player.GetComponent<WindwardFlagActor>()?.Session;
            if (flag == null) throw new InvalidOperationException("冻结能力需要唯一的正式挥旗Session。");
            flag.ApplyRoomEligibility(policy.WaveAllowed);
            var glider = player.GetComponent<WindpathGlider>();
            if (!glider && policy.GlideAllowed) glider = player.gameObject.AddComponent<WindpathGlider>();
            if (glider) glider.enabled = policy.GlideAllowed;
        }
        private bool Qualified(string room, string port, string target, string targetPort)
            => _plan.Routes == null || _abilityRun != null && _plan.Routes[room].CanUsePort(port, _abilityRun)
                && _plan.Routes[target].CanUsePort(targetPort, _abilityRun);
        private void CreateAbilityGates(string id, Loaded item)
        {
            foreach (var portal in Components<WindwardRoomPortal>(item.Scene))
            {
                var edge = _plan.Graph.connections.SingleOrDefault(c => c.fromRoom == id && c.fromPort == portal.portKey ||
                    c.toRoom == id && c.toPort == portal.portKey);
                if (edge == null || _abilityGates.Any(g => g.Room == id && g.Port == portal.portKey)) continue;
                var terrain = Components<Collider2D>(item.Scene).FirstOrDefault(c => c.enabled && c.gameObject.activeInHierarchy && !c.isTrigger &&
                    (c.attachedRigidbody == null || c.attachedRigidbody.bodyType == RigidbodyType2D.Static) &&
                    !Physics2D.GetIgnoreLayerCollision(PlayerModule.Instance.Controller.Context.Sensors.Shape.gameObject.layer, c.gameObject.layer));
                if (terrain == null) throw new InvalidOperationException("能力出口缺少可验证的实体碰撞层，拒绝无实体门禁运行。");
                var go = new GameObject("__RuntimeAbilityGate_" + portal.portKey.Replace('/', '_')) { layer = terrain.gameObject.layer };
                SceneManager.MoveGameObjectToScene(go, item.Scene); go.transform.SetParent(item.Content.transform, true); go.transform.position = portal.anchor;
                var shape = go.AddComponent<BoxCollider2D>(); shape.isTrigger = false; shape.size = portal.GetComponent<BoxCollider2D>().size;
                _abilityGates.Add(new AbilityGate { Room = id, Port = portal.portKey,
                    Target = edge.fromRoom == id ? edge.toRoom : edge.fromRoom,
                    TargetPort = edge.fromRoom == id ? edge.toPort : edge.fromPort, CanLeave=edge.fromRoom==id||edge.bidirectional, Shape = shape });
            }
            RefreshAbilityGates();
        }
        private void RefreshAbilityGates()
        {
            foreach (var gate in _abilityGates.Where(g => g.Shape != null))
                gate.Shape.enabled = gate.Room==CurrentRoom && (!gate.CanLeave || !_plan.IncludeNeighbors || !_loaded.TryGetValue(gate.Target, out var target) || target.Content == null || !target.Ready || target.Dormant || target.Unloading ||
                    !Qualified(gate.Room, gate.Port, gate.Target, gate.TargetPort));
        }
    }
}
