using System;
using System.Collections.Generic;

namespace Game.WindwardPlayer
{
    /// <summary>八条表现序列的稳定身份；与配置资产字段一一对应。</summary>
    public enum WindwardEffectSequenceId
    {
        JumpStill = 0,
        JumpMoving = 1,
        JumpWall = 2,
        JumpWallVertical = 3,
        LandStill = 4,
        LandMoving = 5,
        Slide = 6,
        Turn = 7,
        Wind = 8,
    }

    /// <summary>触发定义：哪个状态、哪一帧或哪个间隔会生成哪条序列。运行时与工作台共用本表。</summary>
    public readonly struct WindwardEffectTrigger
    {
        public WindwardEffectTrigger(WindwardEffectSequenceId sequence, string[] states, int frame, int intervalFrames, string note)
        {
            Sequence = sequence; States = states ?? Array.Empty<string>(); Frame = frame;
            IntervalFrames = intervalFrames; Note = note ?? string.Empty;
        }
        public WindwardEffectSequenceId Sequence { get; }
        public IReadOnlyList<string> States { get; }
        /// <summary>固定触发帧；-1 表示变向当帧，没有固定帧位。</summary>
        public int Frame { get; }
        /// <summary>重复间隔帧；0 表示单次。</summary>
        public int IntervalFrames { get; }
        public string Note { get; }
        public bool IsAnyFrame => Frame < 0;
        public bool IsRepeating => IntervalFrames > 0;

        public bool ContainsState(string stateId)
        {
            if (string.IsNullOrEmpty(stateId) || States == null) return false;
            for (int i = 0; i < States.Count; i++)
                if (string.Equals(States[i], stateId, StringComparison.Ordinal)) return true;
            return false;
        }

        /// <summary>把状态已播放帧数折算为本次触发的名义帧；重复间隔向下取整。</summary>
        public int ResolveFrame(int elapsedFrames)
        {
            if (elapsedFrames < 0) elapsedFrames = 0;
            if (IsAnyFrame) return elapsedFrames;
            if (IntervalFrames > 0) return elapsedFrames / IntervalFrames * IntervalFrames;
            return Frame;
        }

        public bool TriggersAtFrame(int frame)
        {
            if (frame < 0) return false;
            if (IsAnyFrame) return true;
            if (IntervalFrames > 0) return frame % IntervalFrames == 0;
            return frame == Frame;
        }
    }

    public static class WindwardEffectTriggers
    {
        #region 内部参数
        private static readonly WindwardEffectTrigger[] Table =
        {
            new(WindwardEffectSequenceId.JumpStill, new[] { "jump" }, 0, 0, "新接受的起跳（原地）"),
            new(WindwardEffectSequenceId.JumpMoving, new[] { "jump" }, 0, 0, "新接受的起跳（移动）"),
            new(WindwardEffectSequenceId.JumpWall, new[] { "wall-jump" }, 0, 0, "墙面起跳"),
            new(WindwardEffectSequenceId.JumpWallVertical, new[] { "wall-jump" }, 0, 0, "垂直墙面起跳"),
            new(WindwardEffectSequenceId.LandStill, new[] { "land", "hard-land" }, 0, 0, "真实落地首帧（原地）"),
            new(WindwardEffectSequenceId.LandMoving, new[] { "land", "hard-land" }, 0, 0, "真实落地首帧（移动）"),
            new(WindwardEffectSequenceId.Slide, new[] { "wall-slide" }, 10, 10, "滑墙持续生成（每 10 帧）"),
            new(WindwardEffectSequenceId.Turn, new[] { "move" }, -1, 0, "现有转向生成的变向当帧"),
        };
        #endregion
        #region 外部方法
        public static IReadOnlyList<WindwardEffectTrigger> All => Table;

        public static bool TryFind(WindwardEffectSequenceId sequence, out WindwardEffectTrigger trigger)
        {
            for (int i = 0; i < Table.Length; i++)
                if (Table[i].Sequence == sequence) { trigger = Table[i]; return true; }
            trigger = default;
            return false;
        }

        /// <summary>运行时与工作台共用的帧位解析；未知序列按已播放帧数原样返回。</summary>
        public static int ResolveFrame(WindwardEffectSequenceId sequence, string stateId, int elapsedFrames)
        {
            if (!TryFind(sequence, out var trigger) || !trigger.ContainsState(stateId)) return elapsedFrames < 0 ? 0 : elapsedFrames;
            return trigger.ResolveFrame(elapsedFrames);
        }

        public static bool TriggersAtFrame(WindwardEffectSequenceId sequence, int frame)
            => TryFind(sequence, out var trigger) && trigger.TriggersAtFrame(frame);
        #endregion
    }
}
