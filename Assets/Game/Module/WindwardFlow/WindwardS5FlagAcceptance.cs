#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Input;
using Game.Module;
using Game.Player;
using Game.WindwardStickers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private async UniTask FlagEditorAcceptance()
        {
            var flow = WindwardFlowModule.Instance;
            var level = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/prologueLevel.asset");
            bool tail = UnityEditor.SessionState.GetBool("WindwardS4.ResumeOnly", false);
            Check(tail ? await flow.ContinueAsync(level) : await flow.StartNewAsync(level), tail ? "continue copied failed-probe store for remaining flag delta" : "isolated formal prologue for flag transaction delta");
            var p = PlayerModule.Instance.Controller;
            var life = flow.Active;
            var editor = p.GetComponent<WindwardFlagEditor>();
            Check(editor != null, "formal session installs one local flag editor");
            await Wait(() => p.Context.JumpWindow.HasGroundSupport, "entry support for editor setup");
            Place(p, new Vector2(-18.25f, -6.3f));
            await Wait(() => p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.Context.Motor.Velocity.y) < .05f, "approved safe platform support");
            await UniTask.Delay(250, ignoreTimeScale: true);
            await Wait(() => p.Context.JumpWindow.HasGroundSupport && !p.Context.Landing.IsActive && !p.Context.Actions.IsActive &&
                !p.Context.DropThrough.IsActive &&
                p.Context.Motor.Velocity.sqrMagnitude < .01f, "stable interaction stance after checkpoint entry");
            life.RefreshRegion();
            if (!tail)
            {
            var seed = flow.ReadProgressSnapshot();
            seed.Progress.bag = new[] { new WindwardBagItem { instanceId = "s5-probe-a", typeId = 13 },
                new WindwardBagItem { instanceId = "s5-probe-b", typeId = 1 }, new WindwardBagItem { instanceId = "s5-probe-c", typeId = 4 } };
            Check(flow.TryCommitProgress(seed, out _) && await flow.SaveAsync(), "explicit test-only bag seeded through public progress API (not pickup evidence)");
            var initial = flow.ReadProgressSnapshot();
            using (var tx = new WindwardFlagTransaction(flow, editor.Layout, "s5-probe-a"))
            {
                tx.Move(new Vector2(float.NaN, .5f)); Check(!tx.TryCommit(out _), "non-finite placement rejected");
                tx.Move(new Vector2(.99f, .5f)); Check(!tx.TryCommit(out _), "whole sticker crossing original forbidden edge rejected");
                tx.Move(new Vector2(.5f, .5f)); Check(tx.IsValid, "source-sized sticker fits original flag interior");
            }
            Check(flow.ReadProgressSnapshot().Revision == initial.Revision && flow.ReadProgressSnapshot().Progress.bag.Length == 3,
                "preview and cancel do not publish or consume");
            using (var stale = new WindwardFlagTransaction(flow, editor.Layout, "s5-probe-a"))
            {
                Check(flow.TryCommitProgress(flow.ReadProgressSnapshot(), out _), "advance revision for concurrent edit probe");
                Check(!stale.TryCommit(out _) && stale.Finished && flow.ReadProgressSnapshot().Progress.bag.Length == 3,
                    "stale transaction cannot overwrite newer progress");
            }
            }
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var background = InputSystem.settings.backgroundBehavior;
            var editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            async UniTask Keys(params Key[] keys)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
                await UniTask.NextFrame(); await UniTask.NextFrame();
            }
            try
            {
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                await Keys(); await Keys(Key.E);
                Check(editor.Opened, "E open request: attempts=" + editor.OpenAttempts + "; error=" + editor.LastError +
                    "; region=" + flow.Clock.Region + "; position=" + p.Context.Motor.Position + "; landing=" + p.Context.Landing.IsActive);
                await Wait(() => editor.ContentReady, "generated EUI content and unfold animation ready");
                await Keys();
                Check(editor.Presentation != null && editor.Presentation.VisibleItemCount == 3 && editor.Presentation.AllItemsBound, "formal EUI page and three dynamic Item controls bound");
                if (!tail)
                {
                Check(p.Context.ExternalMotion.IsInteractionLocked && !GameInputModule.Instance.Service.GetChannel("gameplay").IsAvailable,
                    "edit owns interaction lock and denies only gameplay input channel");
                Vector2 pose = p.Context.Motor.Position; double seconds = flow.Clock.Seconds; float world = Time.time;
                await Keys(Key.D, Key.Space, Key.J);
                await UniTask.Delay(300, ignoreTimeScale: true);
                Check(Vector2.Distance(pose, p.Context.Motor.Position) < .03f && p.IsRunning && Time.time > world && Time.timeScale == 1 &&
                    flow.Clock.Seconds == seconds && !flow.UserPaused, "local lock blocks movement while world advances and safe timer remains stopped");
                await Keys();
                Check(editor.Select("s5-probe-a"), "select stable bag instance into preview");
                await Keys(Key.Escape);
                Check(editor.Opened && editor.Pending == null && flow.ReadProgressSnapshot().Progress.bag.Length == 3,
                    "Escape cancels preview without closing editor or consuming item");
                await Keys();
                }
                Check(editor.Select("s5-probe-a"), "prepare placement at failed save boundary");
                var drain = PlayerDataModule.Instance.BeginDrain();
                try
                {
                    await PlayerDataModule.Instance.DrainAsync(drain);
                    var tx = editor.Pending;
                    Check(editor.Confirm(), "atomic bag removal and flag addition");
                    await Wait(() => !editor.Saving, "observe failed placement save");
                    Check(!tx.TryCommit(out _) && editor.SavePending && flow.ReadProgressSnapshot().Progress.bag.Length == 2 &&
                        flow.ReadProgressSnapshot().Progress.flag.Single().instanceId == "s5-probe-a",
                        "duplicate confirm and failed save never double consume or roll back committed placement");
                }
                finally { Check(PlayerDataModule.Instance.ResumeRequests(drain), "release isolated disk fault"); }
                Check((await flow.ReadAsync()).Project.flag.Length == 0, "rejected save leaves prior disk record intact after requests resume");
                Check(await editor.SaveCommittedAsync(), "retry writes committed flag without another placement");
                Check(editor.Select("s5-probe-b"), "select second independent instance");
                editor.Pending.Move(new Vector2(.55f, .55f));
                Check(editor.Confirm(), "second placement commits above first");
                await Wait(() => !editor.Saving, "second placement save");
                var saved = (await flow.ReadAsync()).Project;
                Check(saved.bag.Length == 1 && saved.flag.Length == 2 && saved.flag[0].layer == 5 && saved.flag[1].layer == 6 &&
                    saved.flag[1].x == .55f && saved.flag[1].y == .55f, "disk preserves IDs, normalized coordinates and explicit layer order");
                await UniTask.NextFrame();
                Check(editor.Presentation.VisibleItemCount == 3 && editor.Presentation.AllItemsBound, "EUI redraw retains two placements and one bag item");
                ScreenCapture.CaptureScreenshot(System.IO.Path.ChangeExtension(_report, ".png"));
                await UniTask.NextFrame();
                using var outside = new WindwardFlagTransaction(flow, editor.Layout, "s5-probe-c");
                Check(editor.Select("s5-probe-c"), "pending edit before region invalidation");
                Place(p, new Vector2(-12, -6)); life.RefreshRegion();
                await Wait(() => !editor.Opened, "leaving safe geometry closes editor");
                Check(editor.Pending == null && !p.Context.ExternalMotion.IsInteractionLocked &&
                    GameInputModule.Instance.Service.GetChannel("gameplay").IsAvailable && !editor.TryOpen(),
                    "invalid region cancels preview, releases owned lock and rejects reopen");
                Check(!outside.TryCommit(out _), "public placement transaction rejects commit after leaving safe region");
                Place(p, new Vector2(-18.25f, -6.3f));
                await Wait(() => p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.Context.Motor.Velocity.y) < .05f, "return to safe support");
                life.RefreshRegion(); Check(editor.TryOpen(), "safe editor can reopen after invalidation");
                await Wait(() => editor.ContentReady, "reopened EUI content and unfold animation ready"); Check(editor.Select("s5-probe-c"), "pending edit before death");
                var trap = Find<EntityContactTrap>(p.gameObject.scene); var original = trap.transform.position;
                try
                {
                    trap.transform.position = p.Context.Motor.Position; Physics2D.SyncTransforms();
                    await Wait(() => life.IsDying, "death while editing");
                    trap.transform.position = original; Physics2D.SyncTransforms();
                    await Wait(() => !editor.Opened, "death releases editor");
                    Check(editor.Pending == null && !p.Context.ExternalMotion.IsInteractionLocked, "death cancels preview and releases interaction lock before recovery");
                    await Wait(() => !life.IsDying && !life.IsRebirthing && !life.IsWorldRecovery, "affected death recovery");
                }
                finally { if (trap != null) trap.transform.position = original; }
                Check(flow.ReadProgressSnapshot().Progress.bag.Single().instanceId == "s5-probe-c" && flow.ReadProgressSnapshot().Progress.flag.Length == 2,
                    "death preserves committed placements and unconsumed pending bag item");
                Check(await flow.SaveAndReturnAsync() && flow.Active == null, "exit releases editor ownership");
                Check(await flow.ContinueAsync(level), "continue restores new bag and flag data through single slot");
                p = PlayerModule.Instance.Controller;
                await Wait(() => p.Context.JumpWindow.HasGroundSupport, "continued checkpoint support");
                var restored = flow.ReadProgressSnapshot().Progress;
                Check(restored.bag.Single().instanceId == "s5-probe-c" && restored.flag.Length == 2 && restored.flag[1].layer == 6 && restored.flag[1].x == .55f,
                    "checkpoint continue restores both nonempty bag and ordered flag");
                Check(await flow.SaveAndReturnAsync(), "delta verification releases scene");
                Check(_errors.Count == 0, "no flag edit runtime errors");
            }
            finally
            {
                if (editor != null) editor.Close();
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
            }
        }
    }
}
#endif
