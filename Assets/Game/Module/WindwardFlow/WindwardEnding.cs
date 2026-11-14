using System;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.UI;
using Game.Module;
using Game.Player;
using Game.PlayerData;
using Game.UI;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardFlowModule
    {
        private CheckpointProgress<WindwardProgress> _endingRecord;
        private PlayerPauseRequest _endingPause;
        private EUIPage _endingPage;
        private bool _endingBusy, _endingCommitted, _endingPageRequested;
        private int _endingEpoch;
        private WindwardRunPhase _beforeEnding;
        public bool EndingPending => _endingRecord != null;
        public bool EndingBusy => _endingBusy;
        public bool EndingCommitted => _endingCommitted;
        public bool EndingPageReady => _endingPage != null && _endingPage.IsOpened;
        public string EndingMessage { get; private set; }
        public WindwardProgress ReadEndingSnapshot() => _endingRecord?.Project.Copy();

        private void ShowEnding()
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return;
            var ui = EUIManager.Instance;
            if (_endingPage != null || _endingPageRequested) return;
            int epoch = ++_endingEpoch; _endingPageRequested = true;
            try
            {
                ui.ShowOverlay(GamePages.WindwardEnding, this, page =>
                {
                    if (!OwnsSession(lifetime)) return;
                if (epoch != _endingEpoch) { ui.ClosePage(page); return; }
                    _endingPageRequested = false; _endingPage = page;
                });
            }
            catch { _endingPageRequested = false; throw; }
        }
        private void CloseEnding()
        {
            _endingEpoch++; _endingPageRequested = false;
            var page = _endingPage; _endingPage = null;
            if (page != null && EUIManager.IsValid) EUIManager.Instance.ClosePage(page);
        }
        private void DisposeEnding()
        {
            CloseEnding(); _endingPause?.Dispose(); _endingPause = null;
            _endingRecord = null; _endingBusy = _endingCommitted = false;
        }
        public async UniTask<bool> CompleteRunAsync()
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (Active == null || !Active.CanActivateCheckpoint || _transitioning || EndingPending || ReturnPending ||
                _restarting || !IsEndingLevel(Level) || _writes == null) return false;
            Active.GetComponent<Game.WindwardStickers.WindwardFlagEditor>()?.Close();
            _beforeEnding = Clock.Phase;
            Clock.SetPhase(WindwardRunPhase.Finished, Now);
            var frozen = _progress.Copy(); frozen.challengeSeconds = Clock.Seconds; frozen.deaths = Clock.Deaths;
            try
            {
                var completed = WindwardCompletion.Prepare(RunId, frozen);
                _endingRecord = new CheckpointProgress<WindwardProgress>(RunId, Level.LevelId, Active.Recovery.Checkpoint, CaptureLayoutProgress(completed));
                _transitioning = true; _endingCommitted = false;
                _endingPause = PlayerModule.Instance.Pause();
            }
            catch (Exception e) { Clock.SetPhase(_beforeEnding, Now); LastError = e.ToString(); return false; }
            return await RetryEndingAsync();
        }
        public async UniTask<bool> RetryEndingAsync()
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (!EndingPending || _endingBusy || _endingCommitted || _writes == null) return false;
            _endingBusy = true; EndingMessage = "正在保存本次完成记录…";
            try
            {
                ShowEnding();
                var record = _endingRecord;
                var result = await _writes.Save(record.RunId, 0, record.LevelId, record.Checkpoint, record.Project,
                    new SaveSummary("风径 · 已完成"), lifetime.Cancellation).Completion;
                if (!OwnsSession(lifetime)) return false;
                LastSaveSucceeded = result.Succeeded;
                if (!result.Succeeded)
                {
                    _failedSaveRequests.Add(result.Context.RequestId);
                    throw new InvalidOperationException(result.Status + ": " + result.Error);
                }
                _progress = record.Project.Copy(); _progressRevision++;
                _endingCommitted = true; SuccessfulSaves++;
                PlayerDataModule.Instance.AcknowledgeResults(_failedSaveRequests.ToArray()); _failedSaveRequests.Clear();
                LastError = null; EndingMessage = "本次完成记录已保存。"; return true;
            }
            catch (Exception e)
            {
                if (!OwnsSession(lifetime)) return false;
                LastError = LastSaveFailure = e.ToString();
                EndingMessage = "完成记录尚未保存。可重试，或取消返回山顶继续游玩。";
                return false;
            }
            finally { if (OwnsSession(lifetime)) _endingBusy = false; }
        }
        public bool CancelEnding()
        {
            if (!EndingPending || _endingBusy || _endingCommitted || Active == null) return false;
            _endingRecord = null; _transitioning = false;
            Clock.SetPhase(_beforeEnding, Now);
            _endingPause?.Dispose(); _endingPause = null; CloseEnding(); return true;
        }
        public async UniTask<bool> LeaveEndingAsync()
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (!EndingPending || !_endingCommitted || _endingBusy) return false;
            _endingBusy = true;
            try
            {
                if (Active != null)
                {
                    var result = await PlayerModule.Instance.ExitToMenuAsync(GameLauncher.Instance.Fsm, null, lifetime.Cancellation);
                    if (!OwnsSession(lifetime)) return false;
                    if (result.Status != PlayerExitStatus.Completed) throw new InvalidOperationException(result.Status.ToString());
                }
                _transitioning = false; Clock.SetPhase(WindwardRunPhase.Menu, Now);
                DisposeEnding(); return true;
            }
            catch (Exception e) { if (!OwnsSession(lifetime)) return false; LastError = e.ToString(); EndingMessage = "记录已保存，但返回菜单未完成。请重试返回。"; return false; }
            finally { if (OwnsSession(lifetime)) _endingBusy = false; }
        }
        private static bool IsEndingLevel(WindwardLevel target)
        {
            target?.ChapterRoute?.Validate();
            return target != null && (target.LevelId == "summit" ||
                target.ChapterRoute != null && Array.Exists(target.ChapterRoute.links, link => link.ending && link.Accepts(target)));
        }
        private bool RestoreEnding(CheckpointProgress<WindwardProgress> saved, WindwardLevel target)
        {
            if (!IsEndingLevel(target) || saved.LevelId != target.LevelId || saved.Project.completedRunId != saved.RunId)
                throw new InvalidOperationException("完成记录的轮次或关卡不匹配。");
            Level = target;
            _progress = saved.Project.Copy(); _progressRevision++;
            Clock.Restore(_progress.challengeSeconds, _progress.deaths, Now);
            Clock.SetPhase(WindwardRunPhase.Finished, Now);
            _endingRecord = saved; _endingCommitted = true; _transitioning = true;
            EndingMessage = "本次完成记录已保存。";
            ShowEnding(); return true;
        }
    }
}
