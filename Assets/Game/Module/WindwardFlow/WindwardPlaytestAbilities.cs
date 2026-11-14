using System;
using System.Linq;
using Game.Player;

namespace Game.WindwardFlow
{
    /// <summary>当前人工试玩安排：全部已装配能力开放，二段跳除外；不改写制作Profile或解锁事件。</summary>
    public static class WindwardPlaytestAbilities
    {
        // 2026-11-13 用户要求先开放能力测试；恢复渐进解锁时关闭此开关。
        public static bool Enabled => true;

        public static WindwardAbilityPlan Capture(PlayerPowerConfig powers)
        {
            if (powers == null) throw new ArgumentNullException(nameof(powers));
            var abilities = powers.AbilitySlots.Select(s => "ability/" + s.Definition.Id);
            var skills = powers.SkillSlots.Select(s => "skill/" + s.Definition.Id);
            if (powers.AbilitySlots.Any(s => s.Enabled != (s.Definition.Id != "air-jump")) ||
                powers.SkillSlots.Any(s => !s.Enabled))
                throw new InvalidOperationException("全能力试玩需要启用所有已装配能力与技能，仅禁用二段跳。");
            return new WindwardAbilityPlan(abilities.Where(id => id != "ability/air-jump")
                .Concat(skills).Append(WindwardAbilityPlan.FlagWave), abilities.Concat(skills));
        }
    }
}
