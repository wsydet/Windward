#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.UI;
using Game.Entity;
using Game.Input;
using Game.Player;
using Game.WindwardStickers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        // Review-only delta: original first platform, opening readiness, public curtain phases.
        private async UniTask ReviewDelta()
        {
            var flow = WindwardFlowModule.Instance;
            var level = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/prologueLevel.asset");
            Check(await flow.StartNewAsync(level), "review delta formal prologue in isolated store");
            var p = PlayerModule.Instance.Controller;
            var life = flow.Active;
            var editor = p.GetComponent<WindwardFlagEditor>();
            var actions = GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            // devices is a view over mutable storage; snapshot before assigning a new filter.
            var deviceView = actions.devices;
            UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? oldDevices = deviceView.HasValue
                ? new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(deviceView.Value.ToArray()) : null;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var background = InputSystem.settings.backgroundBehavior;
            var editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            int target = Application.targetFrameRate, vsync = QualitySettings.vSyncCount;
            float captureDelta = Time.captureDeltaTime;
            async UniTask Keys(params Key[] keys)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
                await UniTask.NextFrame(); await UniTask.NextFrame();
            }
            try
            {
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                actions.devices = new InputDevice[] { keyboard };
                QualitySettings.vSyncCount = 0;
                foreach (int fps in UnityEditor.SessionState.GetBool("Windward.ReviewPresentationOnly", false) ? Array.Empty<int>() : new[] { 120, 30 })
                {
                    Application.targetFrameRate = fps;
                    // Bound simulated travel despite Editor frame stalls; this is not measured FPS evidence.
                    Time.captureDeltaTime = 1f / fps;
                    await Keys();
                    Place(p, new Vector2(-8.5f, -4.36f));
                    await Wait(() => p.Context.JumpWindow.HasGroundSupport && !p.Context.Landing.IsActive, "original first platform contact");
                    await UniTask.Delay(350, ignoreTimeScale: true);
                    await Keys(Key.D);
                    await UniTask.Delay(90, ignoreTimeScale: true);
                    Check(p.Context.Input.Horizontal > .5f && p.Context.Motor.Velocity.x > .1f,
                        "bound keyboard moves with controlled simulation rate " + fps + "; input=" + p.Context.Input.Horizontal +
                        "; velocity=" + p.Context.Motor.Velocity.ToString("R") + "; position=" + p.Context.Motor.Position.ToString("R") +
                        "; state=" + p.CurrentStateId + "; devices=" + (actions.devices.HasValue ? string.Join(",", actions.devices.Value.Select(d => d == null ? "null" : d.deviceId.ToString())) : "all"));
                    Check(p.Context.JumpWindow.HasGroundSupport && p.Context.JumpWindow.CanJump,
                        "first platform preserves support at controlled simulation rate " + fps + "; vy=" + p.Context.Motor.Velocity.y.ToString("R") + "; reason=" + p.Context.JumpWindow.SupportReason);
                    ulong press = p.Context.Input.JumpPressVersion;
                    await Keys(Key.D, Key.Space);
                    await Wait(() => p.Context.Motor.Velocity.y > 1, "moving jump rises at target " + fps);
                    Check(p.Context.Input.JumpPressVersion == press + 1 && !p.Context.JumpWindow.HasGroundSupport,
                        "one press launches and consumes support at controlled simulation rate " + fps);
                    await Keys();
                    await Wait(() => p.Context.Motor.Velocity.y <= 0, "jump clears ascent before next placement");
                }
                Time.captureDeltaTime = captureDelta;
                Application.targetFrameRate = 120;
                Place(p, new Vector2(-18.25f, -6.3f));
                await Wait(() => p.Context.JumpWindow.HasGroundSupport && !p.Context.Landing.IsActive && p.Context.Motor.Velocity.sqrMagnitude < .01f, "safe stance");
                life.RefreshRegion();
                var seed = flow.ReadProgressSnapshot();
                seed.Progress.bag = new[] { new WindwardBagItem { instanceId = "review-ready", typeId = 13 } };
                Check(flow.TryCommitProgress(seed, out _), "isolated readiness fixture via public progress API");
                for (int opening = 0; opening < 2; opening++)
                {
                    Check(editor.TryOpen(), "open readiness fixture " + opening + "; error=" + editor.LastError);
                    await Wait(() => editor.PageReady, "page opens");
                    Check(!editor.ContentReady && !editor.Select("review-ready"), "page alone cannot select during unfolding");
                    await Wait(() => editor.ContentReady, "content unfolds");
                    Check(editor.Select("review-ready"), "content ready permits selection " + opening);
                    editor.CancelPending();
                    Check(editor.RequestClose(), "close via presentation workflow");
                    await Wait(() => !editor.Opened, "pickup animation releases editor");
                    await Wait(() => !p.Context.Motor.IsFrozen && p.Context.JumpWindow.HasGroundSupport &&
                        !p.Context.Landing.IsActive && !p.Context.ExternalMotion.IsInteractionLocked,
                        "restored physics and stable support before reopening");
                }
                var trap = Find<EntityContactTrap>(p.gameObject.scene);
                Vector3 trapOrigin = trap.transform.position;
                try
                {
                    trap.transform.position = p.Context.Motor.Position; Physics2D.SyncTransforms();
                    await Wait(() => life.IsDying, "delta death");
                    trap.transform.position = trapOrigin; Physics2D.SyncTransforms();
                    await Wait(() => life.DeathCurtain != null, "public curtain created");
                    Check(life.DeathCurtain.State == EUICurtainState.Covering, "replacement closing assertion");
                    await Wait(() => life.IsRebirthing, "delta checkpoint placement");
                    Check(life.DeathCurtain.State == EUICurtainState.Covered, "replacement covered assertion");
                    await Wait(() => life.RebirthElapsed >= .65f, "delta reveal sampling");
                    Check(life.DeathCurtain.State == EUICurtainState.Revealing, "replacement opening assertion");
                    await Wait(() => life.CompletedRecoveries == 1, "delta recovery finishes");
                }
                finally { if (trap != null) trap.transform.position = trapOrigin; }
                Check(_errors.Count == 0, "no review delta runtime errors");
            }
            catch (Exception error)
            {
                _log.Add("Review delta primary failure: " + error);
                throw;
            }
            finally
            {
                // Cleanup must not mask the primary failure or skip restoring editor settings.
                try { editor.Close(); } catch (Exception error) { _errors.Add("review editor cleanup: " + error); }
                try { actions.devices = oldDevices; } catch (Exception error) { _errors.Add("review device restore: " + error); }
                try { InputSystem.RemoveDevice(keyboard); } catch (Exception error) { _errors.Add("review device cleanup: " + error); }
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
                Time.captureDeltaTime = captureDelta;
                Application.targetFrameRate = target;
                QualitySettings.vSyncCount = vsync;
            }
            Check(_errors.Count == 0, "review cleanup restores all owned test settings");
        }
    }
}
#endif
