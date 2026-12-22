using System;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Ember.UI;
using Game.Input;
using Game.Module;
using Game.Player;
using Game.PlayerData;
using Game.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardFlow
{
    /// <summary>产品级长按命令。松开、焦点丢失或入口失效均重新计时；一次按住至多提交一次。</summary>
    public sealed class WindwardReturnHold
    {
        private double _since = -1;
        private bool _latched;
        public bool Sample(bool pressed, bool eligible, double now)
        {
            if (!pressed) { _since = -1; _latched = false; return false; }
            if (!eligible) { _since = -1; _latched = true; return false; }
            if (_latched) return false;
            if (_since < 0) _since = now;
            if (now - _since < 1) return false;
            _latched = true; return true;
        }
    }

    public sealed partial class WindwardFlowModule
    {
        private GameInputService _commands;
        private InputActionAsset _commandActions;
        private GameInputChannel _commandChannel;
        private readonly WindwardReturnHold _returnHold = new();
        private PlayerPauseRequest _returnPause, _restartPause;
        private CheckpointProgress<WindwardProgress> _returnRecord;
        private WindwardRunPhase _returnPhase;
        private bool _returnBusy, _restarting;
        private bool _quitAfterReturn, _quitApproved;
        public bool QuitPending => _quitAfterReturn;
        private EUIPage _runDialog;
        private int _dialogEpoch;
        public bool ReturnPending => _returnRecord != null;
        public bool RunCommandBusy => _returnBusy || _restarting;
        public bool RestartConfirmationPending { get; private set; }
        public int AcceptedReturnCommands { get; private set; }
        public string RunCommandMessage { get; private set; }
        public bool RunDialogReady => _runDialog != null && _runDialog.IsOpened;

        private void UpdateRunCommands()
        {
            if (_commands == null)
            {
                var config = Resources.Load<GameInputConfig>("Config/WindwardFlow/RunInput");
                if (config == null) return;
                _commandActions = UnityEngine.Object.Instantiate(config.Actions);
                _commands = new GameInputService(config, _commandActions);
                _commandChannel = _commands.GetChannel("run-commands");
            }
            bool eligible = Application.isFocused && GameLauncher.Instance.Fsm.Is<GameplayState>() && Active != null && !UserPaused && !_transitioning && !_restarting &&
                (Clock.Phase == WindwardRunPhase.Playing || Clock.Phase == WindwardRunPhase.Dying);
            if (_returnHold.Sample(_commandChannel.ReadContinuous<float>("Return") > .5f, eligible, Now))
                RequestReturnAsync().Forget();
        }
        private void DisposeRunCommands()
        {
            _commands?.Dispose(); _commands = null; _commandChannel = null;
            if (_commandActions != null) UnityEngine.Object.Destroy(_commandActions);
            _commandActions = null; _returnPause?.Dispose(); _returnPause = null;
            _restartPause?.Dispose(); _restartPause = null; _returnRecord = null;
            _returnBusy = _restarting = RestartConfirmationPending = false;
            _quitAfterReturn = false;
            CloseRunDialog();
        }
        private void ShowRunDialog()
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return;
            var ui = EUIManager.Instance;
            if (_runDialog != null) return;
            int epoch = ++_dialogEpoch;
            ui.ShowOverlay(GamePages.WindwardRunDialog, this, page =>
            {
                if (!OwnsSession(lifetime)) return;
                if (epoch != _dialogEpoch) { ui.ClosePage(page); return; }
                _runDialog = page;
            });
        }
        private void CloseRunDialog()
        {
            _dialogEpoch++; var page = _runDialog; _runDialog = null;
            if (page != null && EUIManager.IsValid) EUIManager.Instance.ClosePage(page);
        }
        public async UniTask<bool> RequestReturnAsync(bool quitApplication = false)
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (Active == null || _transitioning || _restarting || ReturnPending || _writes == null || Level == null || !GameLauncher.Instance.Fsm.Is<GameplayState>()) return false;
            // Freeze the save record before taking ownership of the exit. A capture failure must leave gameplay usable.
            CheckpointProgress<WindwardProgress> record;
            try
            {
                Clock.Advance(Now);
                var product = _progress.Copy(); product.challengeSeconds = Clock.Seconds; product.deaths = Clock.Deaths;
                record = new CheckpointProgress<WindwardProgress>(RunId, Level.LevelId, Active.Recovery.Checkpoint, CaptureLayoutProgress(product));
            }
            catch (Exception error)
            {
                LastSaveSucceeded = false; LastError = LastSaveFailure = error.Message;
                RunCommandMessage = "无法准备退出存档，当前游戏已保留。\n" + error.Message;
                return false;
            }
            _quitAfterReturn = quitApplication;
            Active.GetComponent<Game.WindwardStickers.WindwardFlagEditor>()?.Close();
            _returnPhase = Clock.Phase;
            Clock.SetPhase(WindwardRunPhase.Exiting, Now);
            _returnRecord = record;
            _transitioning = true; _returnPause = PlayerModule.Instance.Pause(); AcceptedReturnCommands++;
            return await RetryReturnAsync();
        }
        public async UniTask<bool> RetryReturnAsync()
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (!ReturnPending || _returnBusy) return false;
            _returnBusy = true; RunCommandMessage = "正在保存检查点进度…";
            try
            {
                var record = _returnRecord;
                var result = await _writes.Save(record.RunId, 0, record.LevelId, record.Checkpoint,
                    record.Project, new SaveSummary(_quitAfterReturn ? "风径正常退出" : "风径保存回菜单"), lifetime.Cancellation).Completion;
                if (!OwnsSession(lifetime)) return false;
                LastSaveSucceeded = result.Succeeded;
                if (!result.Succeeded)
                {
                    _failedSaveRequests.Add(result.Context.RequestId);
                    throw new InvalidOperationException(result.Status + ": " + result.Error);
                }
                SuccessfulSaves++;
                PlayerDataModule.Instance.AcknowledgeResults(_failedSaveRequests.ToArray()); _failedSaveRequests.Clear();
                if (_quitAfterReturn)
                {
                    _quitApproved = true;
                    GameLauncher.Instance.Quit();
                    return true;
                }
                var exit = await PlayerModule.Instance.ExitToMenuAsync(GameLauncher.Instance.Fsm, null, lifetime.Cancellation);
                    if (!OwnsSession(lifetime)) return false;
                if (exit.Status != PlayerExitStatus.Completed) throw new InvalidOperationException("离场失败：" + exit.Status);
                _returnRecord = null; _transitioning = false;
                _returnPause?.Dispose(); _returnPause = null;
                Clock.SetPhase(WindwardRunPhase.Menu, Now); LastError = null; CloseRunDialog(); return true;
            }
            catch (Exception error)
            {
                if (!OwnsSession(lifetime)) return false;
                LastError = LastSaveFailure = error.Message;
                RunCommandMessage = _quitAfterReturn
                    ? "退出前保存未完成，游戏尚未退出。\n请重试保存，或取消退出继续游玩。"
                    : "保存或离场未完成，当前现场与已提交成果保留。\n可重试，或取消返回继续游玩。";
                ShowRunDialog(); return false;
            }
            finally { if (OwnsSession(lifetime)) _returnBusy = false; }
        }
        public bool CancelReturn()
        {
            if (!ReturnPending || _returnBusy) return false;
            _returnRecord = null; _transitioning = false; _quitAfterReturn = false;
            Clock.SetPhase(Active != null ? _returnPhase : WindwardRunPhase.Menu, Now);
            _returnPause?.Dispose(); _returnPause = null;
            CloseRunDialog(); return true;
        }
        public bool RequestRestartConfirmation()
        {
            if (Active != null || _transitioning || _restarting || ReturnPending || !GameLauncher.Instance.Fsm.Is<MainState>()) return false;
            RestartConfirmationPending = true;
            RunCommandMessage = "重新开始将从序章入口开启新一轮。\n本轮检查点、能力解锁、贴纸、旗面、计时和死亡次数将清空。\n设置和已完成的历史记录保留。";
            ShowRunDialog(); return true;
        }
        public bool CancelRestart()
        {
            if (!RestartConfirmationPending || _restarting) return false;
            RestartConfirmationPending = false; CloseRunDialog(); return true;
        }
        public async UniTask<bool> ConfirmRestartAsync()
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (!RestartConfirmationPending || Active != null || _transitioning || _restarting) return false;
            var catalog = Resources.Load<WindwardMenuCatalog>("Config/WindwardFlow/MenuCatalog");
            if (catalog == null || catalog.First == null) { LastError = "正式关卡目录缺失。"; return false; }
            return await RestartConfirmedAsync(catalog.First);
        }
        /// <summary>仅确认页提交后可调用。先准备真实入口，再原子替换槽；失败保留旧槽，不删除存档。</summary>
        public async UniTask<bool> RestartConfirmedAsync(WindwardLevel first)
        {
            var lifetime = _frameworkLifetime;
            if (!OwnsSession(lifetime)) return false;
            if (!RestartConfirmationPending || Active != null || _transitioning || _restarting || first == null) return false;
            if (PlayerDataModule.Instance.State != SaveServiceState.Ready)
            { LastError = "存档服务正在处理其他事务，不能接管排空票据。"; RunCommandMessage = LastError; return false; }
            WindpathPilot.CheckRoute(first, false);
            _restarting = true;
            var oldWrites = _writes; var oldProgress = _progress; var oldClock = Clock; var oldLevel = Level;
            var oldRoomAbilities = _roomAbilityRun;
            bool committed = false;
            RunCommandMessage = "正在准备新一轮…";
            try
            {
                var candidate = new CheckpointSaveSession<WindwardProgress>(PlayerDataModule.Instance, _codec,
                    oldWrites?.RunId ?? Guid.NewGuid().ToString("N"));
                await candidate.BeginRunAsync(Guid.NewGuid().ToString("N"), lifetime.Cancellation);
                if (!OwnsSession(lifetime)) return false;
                // Read the persisted history even after an application restart, before replacing slot 0.
                var prior = await PlayerDataModule.Instance.ReadAsync(0, _codec, lifetime.Cancellation).Completion;
                if (!OwnsSession(lifetime)) return false;
                if (!prior.Succeeded && prior.Status != ReadStatus.NotFound)
                    throw new InvalidOperationException("无法确认旧轮历史：" + prior.Status);
                var nextProgress = WindwardCompletion.NewRun(prior.Succeeded ? prior.Progress.Project : null);
                _writes = candidate; _progress = nextProgress; _roomAbilityRun = null; Clock = new WindwardRunClock(); _progressRevision++;
                bool entered = await EnterAsync(first);
                if (!OwnsSession(lifetime)) return false;
                if (!entered) throw new InvalidOperationException(LastError);
                var result = await candidate.Save(candidate.RunId, 0, first.LevelId, Active.Recovery.Checkpoint,
                    _progress, new SaveSummary("风径新一轮入口"), lifetime.Cancellation).Completion;
                if (!OwnsSession(lifetime)) return false;
                if (!result.Succeeded)
                {
                    _failedSaveRequests.Add(result.Context.RequestId);
                    // This rejected replacement must not obstruct cleanup of the uncommitted candidate.
                    PlayerDataModule.Instance.AcknowledgeResults(new[] { result.Context.RequestId });
                    throw new InvalidOperationException(result.Status + ": " + result.Error);
                }
                committed = true; LastSaveSucceeded = true; SuccessfulSaves++;
                PlayerDataModule.Instance.AcknowledgeResults(_failedSaveRequests.ToArray()); _failedSaveRequests.Clear();
                RestartConfirmationPending = false; LastError = null; CloseRunDialog();
                Clock.SetPhase(WindwardRunPhase.Playing, Now); return true;
            }
            catch (Exception error)
            {
                if (!OwnsSession(lifetime)) return false;
                LastError = error.Message;
                RunCommandMessage = "重新开始未完成，旧存档保留。\n请重试或取消；详细原因已记录。";
                if (Active != null)
                {
                    var exit = await PlayerModule.Instance.ExitToMenuAsync(GameLauncher.Instance.Fsm, null, lifetime.Cancellation);
                    if (!OwnsSession(lifetime)) return false;
                    if (exit.Status != PlayerExitStatus.Completed) RunCommandMessage += "\n候选离场失败：" + exit.Status;
                }
                ShowRunDialog(); return false;
            }
            finally
            {
                if (OwnsSession(lifetime))
                {
                if (!committed) { _writes = oldWrites; _progress = oldProgress; _roomAbilityRun = oldRoomAbilities; Clock = oldClock; Level = oldLevel; _progressRevision++; }
                _restartPause?.Dispose(); _restartPause = null; _restarting = false;
                }
            }
        }
    }
}
