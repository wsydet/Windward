using System;
using System.Collections.Generic;
using System.Linq;
using Game.Entity;
using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>项目允许集合。空数组是明确的空集合；缺少此资源表示尚未迁移。</summary>
    [CreateAssetMenu(menuName = "Windward/Ability Profile")]
    public sealed class WindwardAbilityProfile : ScriptableObject
    {
        public int schemaVersion = 1;
        [Tooltip("基础控制v1：移动、地面跳跃；可选能力全部由下面的真实绑定控制。")]
        public int baseControlsVersion = 1;
        public EntityAbilityDefinition[] abilities = Array.Empty<EntityAbilityDefinition>();
        public EntitySkillDefinition[] skills = Array.Empty<EntitySkillDefinition>();
        public bool allowFlagWave;
        public bool allowGlide;

        public WindwardAbilityPlan Describe()
        {
            if (schemaVersion != 1 || baseControlsVersion != 1 || abilities == null || skills == null ||
                abilities.Any(a => a == null) || skills.Any(s => s == null))
                throw new InvalidOperationException(name + "：能力版本、基础控制或真实绑定缺失。");
            return new WindwardAbilityPlan(abilities.Select(a => "ability/" + a.Id)
                .Concat(skills.Select(s => "skill/" + s.Id))
                .Concat(allowGlide ? new[] { WindwardAbilityPlan.Glide } : Array.Empty<string>())
                .Concat(allowFlagWave ? new[] { WindwardAbilityPlan.FlagWave } : Array.Empty<string>()));
        }

        public WindwardAbilityPlan Capture(PlayerPowerConfig config)
        {
            if (schemaVersion != 1 || baseControlsVersion != 1 || abilities == null || skills == null)
                throw new InvalidOperationException(name + "：能力配置版本或基础控制未定义。");
            if (abilities.Any(a => a == null) || skills.Any(s => s == null))
                throw new InvalidOperationException(name + "：能力引用缺失。");
            if (config == null) throw new InvalidOperationException("能力限制需要明确的玩家Powers装配。");
            using var validation = PlayerPowerSession.CreateNewGame(config);
            foreach (var ability in abilities)
                if (!config.AbilitySlots.Any(s => s.Enabled && s.Definition == ability))
                    throw new InvalidOperationException("允许Ability未实际启用/绑定：" + ability.Id);
            foreach (var skill in skills)
                if (!config.SkillSlots.Any(s => s.Enabled && s.Definition == skill))
                    throw new InvalidOperationException("允许Skill未实际启用/绑定：" + skill.Id);
            return new WindwardAbilityPlan(abilities.Select(a => "ability/" + a.Id)
                .Concat(skills.Select(s => "skill/" + s.Id))
                .Concat(allowGlide ? new[] { WindwardAbilityPlan.Glide } : Array.Empty<string>())
                .Concat(allowFlagWave ? new[] { WindwardAbilityPlan.FlagWave } : Array.Empty<string>()),
                config.AbilitySlots.Select(s => "ability/" + s.Definition.Id)
                    .Concat(config.SkillSlots.Select(s => "skill/" + s.Definition.Id)));
        }
    }

    /// <summary>只保存稳定身份；冻结后不再读取Profile或Definition源资产。</summary>
    public sealed class WindwardAbilityPlan
    {
        public const string Glide = "windward/glide";
        public bool GlideAllowed => _allowed.Contains(Glide);
        public const string FlagWave = "windward/flag-wave";
        private readonly HashSet<string> _allowed;
        private readonly string[] _managed;
        public string[] AllowedIds => _allowed.OrderBy(id => id, StringComparer.Ordinal).ToArray();
        public bool WaveAllowed => _allowed.Contains(FlagWave);
        public WindwardAbilityPlan(IEnumerable<string> allowed, IEnumerable<string> managed = null)
        {
            if (allowed == null) throw new ArgumentNullException(nameof(allowed));
            _allowed = new HashSet<string>(StringComparer.Ordinal);
            foreach (string id in allowed)
                if (string.IsNullOrWhiteSpace(id) || id.Length > 256 || id.Any(char.IsWhiteSpace) || id.Any(char.IsControl) || !_allowed.Add(id) ||
                    id != Glide && id != FlagWave && !id.StartsWith("ability/", StringComparison.Ordinal) && !id.StartsWith("skill/", StringComparison.Ordinal))
                    throw new InvalidOperationException("能力身份未知、为空或重复：" + id);
                else if (id is "ability/" or "skill/") throw new InvalidOperationException("能力稳定ID不能为空。");
            _managed = (managed ?? _allowed).ToArray();
        }
        public bool SameAs(WindwardAbilityPlan other) => other != null && _allowed.SetEquals(other._allowed);
        public bool IsSubsetOf(IEnumerable<string> owned) => _allowed.IsSubsetOf(owned);
        public WindwardAbilityPlan Intersect(IEnumerable<string> owned)
        {
            var set = new HashSet<string>(owned, StringComparer.Ordinal);
            return new WindwardAbilityPlan(_allowed.Where(set.Contains), _managed);
        }
        public EntityPowerSnapshot Restrict(EntityPowerSnapshot source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            var abilities = Enumerable.Range(0, source.AbilityCount).Select(source.GetAbility)
                .Select(r => new EntityPowerRecord(r.Id, _allowed.Contains("ability/" + r.Id), r.RemainingUses, r.RemainingCooldown)).ToArray();
            var skills = Enumerable.Range(0, source.SkillCount).Select(source.GetSkill)
                .Select(r => new EntityPowerRecord(r.Id, _allowed.Contains("skill/" + r.Id), r.RemainingUses, r.RemainingCooldown)).ToArray();
            foreach (string id in _allowed)
                if (id != Glide && id != FlagWave && !(id.StartsWith("ability/", StringComparison.Ordinal)
                    ? abilities.Any(r => "ability/" + r.Id == id) : skills.Any(r => "skill/" + r.Id == id)))
                    throw new InvalidOperationException("冻结能力不在玩家快照中：" + id);
            return new EntityPowerSnapshot(abilities, skills);
        }
        public void Apply(EntityAbilitySet abilities, EntitySkillSet skills)
        {
            var writes = new List<(EntityPowerRuntime runtime, bool open)>();
            foreach (string id in _managed.Where(id => id != Glide && id != FlagWave))
            {
                EntityPowerRuntime runtime;
                bool found = id.StartsWith("ability/", StringComparison.Ordinal)
                    ? abilities.TryGet(id.Substring(8), out runtime) : skills.TryGet(id.Substring(6), out runtime);
                if (!found) throw new InvalidOperationException("冻结能力装配已变化：" + id);
                writes.Add((runtime, _allowed.Contains(id)));
            }
            foreach (var write in writes) write.runtime.SetOpen(write.open);
        }
    }
}
