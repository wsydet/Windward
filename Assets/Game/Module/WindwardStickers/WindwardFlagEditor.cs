using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.UI;
using Game.Input;
using Game.Player;
using Game.UI;
using Game.WindwardFlow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WindwardStickers
{
    /// <summary>安全区内的角色级编辑会话；只拥有自己的输入请求、交互锁和预览。</summary>
    public sealed class WindwardFlagEditor : MonoBehaviour
    {
        private WindwardLife _life;
        private PlayerController _player;
        private GameInputService _input;
        private InputActionAsset _actions;
        private GameInputChannel _channel;
        private GameInputButton _edit, _confirm, _cancel;
        private GameInputRequest _gameplayGate;
        private PlayerExternalMotionLease _lock;
        private EUIPage _page;
        private int _epoch;
        private float _navigateAt;
        private int _selection;
        public WindwardFlagLayout Layout { get; private set; }
        public WindwardFlagTransaction Pending { get; private set; }
        public bool Opened { get; private set; }
        public int OpenAttempts { get; private set; }
        public bool CanEdit => Eligible;
        public EUIWindwardFlagPage Presentation => _page?.Logic as EUIWindwardFlagPage;
        public bool PageReady => Opened && _page != null && _page.IsOpened;
        public WindwardFlagPresentation Motion { get; private set; }
        public WindwardFlagEditPhase Phase { get; private set; }
        public float PhaseElapsed { get; private set; }
        public bool ContentReady => PageReady && Phase == WindwardFlagEditPhase.Editing;
        private SpriteRenderer _sprite;
        private Sprite _beforeSprite, _lastSprite;
        private float _closeFromY, _closeFromAlpha;
        public float FlagY => Phase == WindwardFlagEditPhase.PickingUp
            ? Mathf.Lerp(_closeFromY, -1116, Motion.flagOut.Evaluate(PhaseElapsed) / -1116)
            : Motion.flagIn.Evaluate(PhaseElapsed);
        public float BackgroundAlpha => Phase == WindwardFlagEditPhase.PickingUp
            ? _closeFromAlpha * Motion.backOut.Evaluate(PhaseElapsed) : Motion.backIn.Evaluate(PhaseElapsed);
        public bool BagVisible => (Phase == WindwardFlagEditPhase.Opening || Phase == WindwardFlagEditPhase.Editing) && PhaseElapsed >= WindwardFlagPresentation.BagAt;
        public bool CursorVisible => Phase == WindwardFlagEditPhase.Editing;
        public bool Saving { get; private set; }
        public bool SavePending { get; private set; }
        public string LastError { get; private set; }
        public long ViewVersion { get; private set; }
        public int Selected => _selection;
        public WindwardProgress Progress => _life.Flow.ReadProgressSnapshot().Progress;
        private bool Eligible => _life != null && !_life.SessionReleased && _life.Flow != null && _life.Flow.FrameworkReady &&
            _life.Flow.Active == _life && !_life.Flow.IsTransitioning && !_life.Flow.UserPaused &&
            _life.Flow.Clock.Phase == WindwardRunPhase.Playing && _life.Flow.Clock.Region == WindwardRegionKind.Safe &&
            !_life.IsDying && !_life.IsRebirthing && !_life.IsWorldRecovery && _player.IsRunning &&
            _player.Context.Health.Current > 0;
        private void OnEnable()
        {
            _life = GetComponent<WindwardLife>(); _player = GetComponent<PlayerController>();
            _sprite = GetComponentInChildren<PlayerAnimationView>().Sprite;
            Motion = Resources.Load<WindwardFlagPresentation>("Config/WindwardStickers/FlagPresentation");
            if (Motion == null) throw new InvalidOperationException("Flag presentation is missing.");
            Layout = Resources.Load<WindwardFlagLayout>("Config/WindwardStickers/FlagLayout");
            var config = Resources.Load<GameInputConfig>("Config/WindwardStickers/FlagInput");
            if (Layout == null || config == null) throw new InvalidOperationException("Flag editor resources are missing.");
            _actions = Instantiate(config.Actions); _input = new GameInputService(config, _actions);
            _channel = _input.GetChannel("flag-editor");
            _edit = new GameInputButton(_channel, "Edit");
            ResetButtons();
        }
        private void ResetButtons()
        {
            _confirm?.Dispose(); _cancel?.Dispose();
            _confirm = new GameInputButton(_channel, "Confirm");
            _cancel = new GameInputButton(_channel, "Cancel");
        }
        private void Update()
        {
            bool edit = _edit.ConsumePress();
            if (Opened && (!Eligible || _lock?.IsActive != true)) { Close(); return; }
            if (Opened) AdvancePresentation();
            if (edit) { if (Opened) RequestClose(); else TryOpen(); return; }
            if (!ContentReady) { _confirm.ClearPending(); if (_cancel.ConsumePress()) RequestClose(); return; }
            if (_cancel.ConsumePress()) { if (Pending != null) CancelPending(); else RequestClose(); return; }
            var direction = _channel.ReadContinuous<Vector2>("Navigate");
            if (Pending != null) Pending.Move(Pending.Position + Vector2.Scale(direction, new Vector2(500 / Layout.CanvasSize.x, 500 / Layout.CanvasSize.y)) * Time.unscaledDeltaTime);
            else if (direction.sqrMagnitude > .25f && Time.unscaledTime >= _navigateAt)
            {
                var items = Progress.bag;
                if (items.Length > 0) { int step = direction.x != 0 ? (direction.x > 0 ? 1 : -1) : (direction.y > 0 ? -7 : 7);
                    _selection = ((_selection + step) % items.Length + items.Length) % items.Length; ViewVersion++; }
                _navigateAt = Time.unscaledTime + .18f;
            }
            else if (direction.sqrMagnitude < .25f) _navigateAt = 0;
            if (_confirm.ConsumePress())
            {
                if (Pending != null) Confirm();
                else if (SavePending) SaveCommittedAsync().Forget();
                else { var items = Progress.bag; if (items.Length > 0) Select(items[Mathf.Clamp(_selection, 0, items.Length - 1)].instanceId); }
            }
        }
        public bool TryOpen()
        {
            OpenAttempts++;
            if (Opened || !Eligible || !_player.Context.JumpWindow.HasGroundSupport)
            { LastError = "编辑入口未就绪：region=" + _life?.Flow?.Clock.Region + "; phase=" + _life?.Flow?.Clock.Phase +
                "; eligible=" + Eligible + "; ground=" + _player.Context.JumpWindow.HasGroundSupport; return false; }
            try
            {
                _lock = _player.Context.ExternalMotion.Register(this, new PlayerExternalMotionRequest("windward-flag-editor", PlayerExternalMotionMode.InteractionLock, Vector2.zero));
                _gameplayGate = GameInputModule.Instance.Service.Request(this, 100,
                    new GameInputRule("gameplay", GameInputPermission.Deny));
                Opened = true; LastError = null; _selection = 0; ResetButtons(); ViewVersion++;
                ++_epoch; _beforeSprite = _sprite.sprite; _lastSprite = null;
                Phase = WindwardFlagEditPhase.PuttingDown; PhaseElapsed = 0;
                return true;
            }
            catch (Exception error) { LastError = error.Message; Close(); return false; }
        }
        private void AdvancePresentation()
        {
            if (Phase == WindwardFlagEditPhase.Opening && !PageReady) return;
            PhaseElapsed += Time.deltaTime;
            if (Phase == WindwardFlagEditPhase.PuttingDown && PhaseElapsed >= WindwardFlagPresentation.ActorSeconds)
            {
                Phase = WindwardFlagEditPhase.Opening; PhaseElapsed = 0;
                int epoch = _epoch;
                EUIManager.Instance.ShowOverlay(GamePages.WindwardFlag, this, page =>
                {
                    if (!this || !Opened || epoch != _epoch) { EUIManager.Instance.ClosePage(page); return; }
                    _page = page;
                });
            }
            else if (Phase == WindwardFlagEditPhase.Opening && PhaseElapsed >= WindwardFlagPresentation.CursorAt)
            { Phase = WindwardFlagEditPhase.Editing; ResetButtons(); }
            else if (Phase == WindwardFlagEditPhase.PickingUp && PhaseElapsed >= WindwardFlagPresentation.ActorSeconds) Close();
        }
        // The standard interaction lease freezes the actor. Sample source sprites only while this owner holds it;
        // do not replace the signed Animator, controller, scheme, transform, collider or any motion parameter.
        private void LateUpdate()
        {
            if (!Opened) return;
            if (!Eligible || _lock?.IsActive != true) { Close(); return; }
            _lastSprite = Motion.ActorFrame(Phase == WindwardFlagEditPhase.PickingUp,
                Phase == WindwardFlagEditPhase.PuttingDown || Phase == WindwardFlagEditPhase.PickingUp ? PhaseElapsed : WindwardFlagPresentation.ActorSeconds);
            _sprite.sprite = _lastSprite;
        }
        public bool RequestClose()
        {
            if (!Opened || Phase == WindwardFlagEditPhase.PuttingDown || Phase == WindwardFlagEditPhase.PickingUp ||
                Phase == WindwardFlagEditPhase.Opening && PhaseElapsed < WindwardFlagPresentation.CloseEnabledAt) return false;
            _closeFromY = FlagY; _closeFromAlpha = BackgroundAlpha;
            CancelPending(); Phase = WindwardFlagEditPhase.PickingUp; PhaseElapsed = 0; ResetButtons(); return true;
        }
        public bool Select(string instanceId)
        {
            if (!ContentReady || !Eligible || Pending != null || Saving || SavePending) return false;
            try { Pending = new WindwardFlagTransaction(_life.Flow, Layout, instanceId); ViewVersion++; LastError = null; return true; }
            catch (ArgumentException error) { LastError = error.Message; return false; }
        }
        public bool Confirm()
        {
            if (!ContentReady || !Eligible || Pending == null || Saving) return false;
            if (!Pending.TryCommit(out var error)) { LastError = error; if (Pending.Finished) CancelPending(); return false; }
            Pending = null; SavePending = true; ViewVersion++; _selection = 0;
            SaveCommittedAsync().Forget(); return true;
        }
        public async UniTask<bool> SaveCommittedAsync()
        {
            if (Saving || !SavePending || _life?.Flow == null) return false;
            Saving = true;
            var flow = _life.Flow;
            try
            {
                bool saved = await flow.SaveAsync();
                SavePending = !saved; LastError = saved ? null : flow.LastSaveFailure ?? "Save failed; retry with Enter.";
                return saved;
            }
            finally { Saving = false; ViewVersion++; }
        }
        public void CancelPending() { Pending?.Dispose(); Pending = null; ViewVersion++; }
        public void Close()
        {
            Opened = false; Phase = WindwardFlagEditPhase.Closed; PhaseElapsed = 0; _epoch++; CancelPending();
            if (_sprite != null && _lastSprite != null && _sprite.sprite == _lastSprite) _sprite.sprite = _beforeSprite;
            _lastSprite = null; _beforeSprite = null;
            var page = _page; _page = null;
            _gameplayGate?.Dispose(); _gameplayGate = null;
            _lock?.Dispose(); _lock = null;
            _confirm?.ClearPending(); _cancel?.ClearPending();
            if (page != null && EUIManager.IsValid) EUIManager.Instance.ClosePage(page);
        }
        public void PageClosed() { _page = null; if (Opened) Close(); }
        private void OnDisable() { Close(); ReleaseInput(); }
        private void OnDestroy() { Close(); ReleaseInput(); }
        private void ReleaseInput()
        {
            _edit?.Dispose(); _confirm?.Dispose(); _cancel?.Dispose(); _input?.Dispose();
            _edit = _confirm = _cancel = null;
            _input = null; _channel = null;
            if (_actions != null) Destroy(_actions);
            _actions = null;
        }
    }
}
