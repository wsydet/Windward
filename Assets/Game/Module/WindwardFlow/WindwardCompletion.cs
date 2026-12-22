using System;

namespace Game.WindwardFlow
{
    /// <summary>独立历史值，不持有玩家、背包或下一轮；与当前进度一起原子写入唯一槽位。</summary>
    [Serializable]
    public sealed class WindwardCompletionRecord
    {
        public string runId;
        public int[] stickerTypes = Array.Empty<int>();
        public string[] collectedPickupIds = Array.Empty<string>();
        public double challengeSeconds;
        public int deaths;
        public WindwardFlagPlacement[] flag = Array.Empty<WindwardFlagPlacement>();

        public WindwardCompletionRecord Copy()
        {
            if (string.IsNullOrWhiteSpace(runId) || runId.Length > 256)
                throw new ArgumentException("完成记录需要有效轮次。");
            // Reuse product validation without recursively embedding completion history.
            var data = new WindwardProgress { collectedPickupIds = collectedPickupIds ?? Array.Empty<string>(), challengeSeconds = challengeSeconds, deaths = deaths, flag = flag }.Copy();
            return new WindwardCompletionRecord { runId = runId, challengeSeconds = data.challengeSeconds,
                stickerTypes = (int[])(stickerTypes ?? Array.Empty<int>()).Clone(),
                collectedPickupIds = data.collectedPickupIds, deaths = data.deaths, flag = data.flag };
        }
    }

    /// <summary>结尾事务的数据准备。只构造副本；保存成功前调用者不得发布候选或宣称完成。</summary>
    public static class WindwardCompletion
    {
        public static WindwardProgress Prepare(string runId, WindwardProgress frozen)
        {
            if (string.IsNullOrWhiteSpace(runId)) throw new ArgumentException("轮次缺失。", nameof(runId));
            var next = frozen.Copy();
            if (!string.IsNullOrEmpty(next.completedRunId))
            {
                if (next.completedRunId != runId) throw new InvalidOperationException("完成记录不属于当前轮次。");
                return next; // Retry/reopen must not turn the current flag into its own previous flag.
            }
            if (next.lastCompleted?.runId == runId) throw new InvalidOperationException("新轮次不能复用已完成轮次 ID。");
            next.endingPrevious = next.lastCompleted?.Copy();
            next.lastCompleted = new WindwardCompletionRecord { runId = runId,
                challengeSeconds = next.challengeSeconds, collectedPickupIds = next.collectedPickupIds, deaths = next.deaths, flag = next.flag }.Copy();
            next.completedRunId = runId;
            next.Validate();
            return next;
        }

        public static WindwardProgress NewRun(WindwardProgress previous)
        {
            previous?.Validate();
            return new WindwardProgress { lastCompleted = previous?.lastCompleted?.Copy() };
        }
    }
}
