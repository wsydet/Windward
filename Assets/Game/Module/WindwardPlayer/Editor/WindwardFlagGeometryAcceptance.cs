using System;
using Cysharp.Threading.Tasks;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game.WindwardPlayer.Editor
{
    public static partial class WindwardFlagAcceptance
    {
        private static BoxCollider2D Obstacle(PlayerController player, string name, Vector2 position, Vector2 size)
        {
            var obj = new GameObject(name);
            SceneManager.MoveGameObjectToScene(obj, player.gameObject.scene);
            obj.transform.position = position;
            var collider = obj.AddComponent<BoxCollider2D>(); collider.size = size;
            // 同当前正式白盒地面层，避免依赖旧 Mountain 的 Layer 数字。
            foreach (var root in player.gameObject.scene.GetRootGameObjects())
                if (root.name == "WhiteboxSurface0") obj.layer = root.layer;
            return collider;
        }

        private static async UniTask HoldKeys(float seconds, params Key[] keys)
        { Keys(keys); await UniTask.Delay(TimeSpan.FromSeconds(seconds)); Keys(); await UniTask.Yield(); }

        private static async UniTask VerifyGeometryAndRates()
        {
            int originalRate = Application.targetFrameRate, originalVSync = QualitySettings.vSyncCount;
            float fixedStep = Time.fixedDeltaTime;
            try
            {
                QualitySettings.vSyncCount = 0;
                if (SessionState.GetBool("Windward.S2.RouteOnly", false))
                {
                    SessionState.EraseBool("Windward.S2.RouteOnly");
                    foreach (int rate in new[] { 30, 60, 120 })
                    {
                        Application.targetFrameRate = rate;
                        await VerifyOriginalFlagRoute();
                    }
                    return;
                }
                if (SessionState.GetBool("Windward.S2.GeometryExtra", false))
                {
                    SessionState.EraseBool("Windward.S2.GeometryExtra");
                    await VerifyAirCorners();
                    Application.targetFrameRate = 60;
                    await VerifyOriginalFlagRoute();
                    return;
                }
                foreach (int rate in new[] { 30, 60, 120 })
                {
                    Application.targetFrameRate = rate;
                    foreach (int direction in new[] { 1, -1 })
                    foreach (bool jump in new[] { false, true })
                    {
                        string label = "target=" + rate + " facing=" + direction + " flagJump=" + jump;
                        var player = await Enter();
                        await Press(direction > 0 ? Key.D : Key.A);
                        await UniTask.Delay(100);
                        var shape = player.Context.Sensors.Shape;
                        var box = shape.bounds;
                        // 面向与反冲方向相反：把墙放在反冲侧，同时留 0.20 单位顶隙。
                        float wallEdge = direction > 0 ? box.min.x - .05f : box.max.x + .05f;
                        var wall = Obstacle(player, "S2-RecoilWall", new Vector2(wallEdge - direction * .5f, box.center.y + 2), new Vector2(1, 8));
                        float roofBottom = box.max.y + .20f;
                        var roof = Obstacle(player, "S2-LowCeiling", new Vector2(box.center.x, roofBottom + .5f), new Vector2(6, 1));
                        Physics2D.SyncTransforms();
                        var session = player.GetComponent<WindwardFlagActor>().Session;
                        await Press(Key.J); await Wait(() => session.InAction, "corner wave entry " + label);
                        if (jump)
                        {
                            await Wait(() => session.ActionElapsed >= .12f, "flag jump timing " + label);
                            Keys(Key.Space);
                        }
                        float maxTop = float.MinValue, worstWall = 0, sumDt = 0, minDt = float.MaxValue, maxDt = 0;
                        int frames = 0;
                        double end = Time.realtimeSinceStartupAsDouble + 1.0;
                        while (Time.realtimeSinceStartupAsDouble < end)
                        {
                            await UniTask.Yield();
                            var bounds = shape.bounds;
                            maxTop = Mathf.Max(maxTop, bounds.max.y);
                            worstWall = Mathf.Max(worstWall, direction > 0 ? wallEdge - bounds.min.x : bounds.max.x - wallEdge);
                            float dt = Time.unscaledDeltaTime;
                            sumDt += dt; frames++; minDt = Mathf.Min(minDt, dt); maxDt = Mathf.Max(maxDt, dt);
                        }
                        Keys();
                        Check(maxTop <= roofBottom + .04f, "no ceiling penetration " + label);
                        Check(worstWall <= .04f, "no recoil wall penetration " + label);
                        Check(session.GeneratedCount == 1 && session.SoundCount == 1, "one wind and sound " + label);
                        Check(session.FlagJumpCount == (jump ? 1 : 0), "flag jump window result " + label);
                        Check(!session.InAction && !session.CurrentAction.IsActive, "action releases after blocked motion " + label);
                        Check(Time.fixedDeltaTime == fixedStep, "physics step unchanged " + label);
                        Evidence.Add(FormattableString.Invariant($"OBS {label} measuredFPS={frames/sumDt:F2} frameMs=[{minDt*1000:F2},{maxDt*1000:F2}] fixed={fixedStep} topMargin={roofBottom-maxTop:F4} wallPenetration={worstWall:F4}"));
                        wall.gameObject.SetActive(false); roof.gameObject.SetActive(false);
                        await HoldKeys(.2f, direction > 0 ? Key.D : Key.A);
                        Check(player.Context.Motor.Velocity.x * direction > 0, "input works after corner action " + label);
                        await Leave(player, session.SelfField);
                    }
                }
                Application.targetFrameRate = 60;
                await VerifyOriginalFlagRoute();
            }
            finally { Application.targetFrameRate = originalRate; QualitySettings.vSyncCount = originalVSync; }
        }

        private static async UniTask VerifyOriginalFlagRoute()
        {
            var player = await Enter("Assets/Game/Development/Windward/WindwardFlagRoute.unity",
                "Assets/Game/Development/Windward/WindwardFlagRouteConfig.asset");
            await HoldKeys(1.4f, Key.D);
            await HoldKeys(.6f, Key.D, Key.Space);
            await Wait(() => player.Context.JumpWindow.HasGroundSupport, "original first stair landing");
            Check(player.transform.position.x > -9 && player.Context.Sensors.Shape.bounds.min.y >= -5.3f, "S2 scheme preserves original first two-unit stair");
            await UniTask.Delay(200);
            await HoldKeys(.75f, Key.D, Key.Space);
            await Wait(() => player.Context.JumpWindow.HasGroundSupport, "original second stair landing");
            Check(player.transform.position.x > -5 && player.Context.Sensors.Shape.bounds.min.y >= -4.3f, "S2 scheme preserves original second stair");
            // 留出一帧接近量与挥旗反冲首步的支撑余量；不改变来源几何或角色参数。
            Keys(Key.D); await Wait(() => player.transform.position.x >= -1.7f, "original gap approach"); Keys();
            // 向左挥旗，以向右反冲跨原缺口；几何保持来源碰撞格，未扩大落点。
            await Press(Key.A); await Press(Key.J);
            var session = player.GetComponent<WindwardFlagActor>().Session;
            Evidence.Add("OBS route target=" + Application.targetFrameRate + " flag-takeoff-x=" + player.transform.position.x);
            Check(player.Context.JumpWindow.HasGroundSupport, "original gap starts with ground support");
            await Wait(() => session.ActionElapsed >= .12f, "original gap flag jump window");
            Evidence.Add("OBS jump queued elapsed=" + session.ActionElapsed + " x=" + player.transform.position.x + " grounded=" + player.Context.JumpWindow.HasGroundSupport + " frameDelta=" + Time.unscaledDeltaTime);
            Keys(Key.Space);
            await Wait(() => session.FlagJumpCount == 1, "original gap accepts flag jump");
            Keys(Key.D, Key.Space);
            await Wait(() => player.transform.position.x >= 3.2f, "hold right to safe original gap landing"); Keys();
            await Wait(() => player.Context.JumpWindow.HasGroundSupport, "original gap flag landing");
            Check(player.transform.position.x > 2.4f && player.Context.Sensors.Shape.bounds.min.y >= -3.3f, "flag jump crosses original prologue gap");
            Evidence.Add("OBS original-gap x=" + player.transform.position.x + " feet=" + player.Context.Sensors.Shape.bounds.min.y);
            if (!SessionState.GetBool("Windward.S2.NoCapture", false)) ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s2-original-flag-gap.png");
            Keys(Key.D); await Wait(() => player.transform.position.x >= 4.7f, "approach original wall jump launch"); Keys();
            await HoldKeys(.2f, Key.D, Key.Space);
            Keys(Key.D); await Wait(() => player.CurrentStateId == "wall-slide", "original three-unit wall contact after flag gap");
            Evidence.Add("OBS wall jump queued state=" + player.CurrentStateId + " grounded=" + player.Context.JumpWindow.HasGroundSupport + " position=" + player.transform.position);
            Keys(Key.D, Key.Space);
            await Wait(() => player.CurrentStateId == "wall-jump" && player.Context.Motor.Velocity.x < 0 && player.Context.Motor.Velocity.y > 0, "observe real wall jump entry after gap", 2);
            Check(true, "wall jump remains available after flag jump route");
            // 保持跳键到越过墙顶，避免固定短按在不同帧序下提前截断墙跳高度。
            await Wait(() => player.transform.position.x >= 6.5f && player.Context.Sensors.Shape.bounds.min.y >= -.3f,
                "hold wall jump until above original top landing", 4);
            Evidence.Add("OBS release wall jump position=" + player.transform.position + " feet=" + player.Context.Sensors.Shape.bounds.min.y);
            Keys();
            await Wait(() => player.Context.JumpWindow.HasGroundSupport, "original wall route landing after flag");
            Check(player.transform.position.x >= 6 && player.transform.position.x <= 8.5f && player.Context.Sensors.Shape.bounds.min.y >= -.3f,
                "flag gap to original three-unit wall top route completes");
            Evidence.Add("OBS original-wall x=" + player.transform.position.x + " feet=" + player.Context.Sensors.Shape.bounds.min.y);
            if (!SessionState.GetBool("Windward.S2.NoCapture", false)) ScreenCapture.CaptureScreenshot("docs/implementation/evidence/s2-original-wall-after-flag.png");
            await UniTask.Delay(100);
            await Leave(player, session.SelfField);
        }

        private static async UniTask VerifyAirCorners()
        {
            foreach (int rate in new[] { 30, 60, 120 })
            foreach (int direction in new[] { 1, -1 })
            {
                Application.targetFrameRate = rate;
                var player = await Enter();
                await Press(direction > 0 ? Key.D : Key.A); await UniTask.Delay(100);
                var shape = player.Context.Sensors.Shape; var box = shape.bounds;
                float edge = direction > 0 ? box.min.x - .05f : box.max.x + .05f;
                float bottom = box.max.y + .8f;
                var wall = Obstacle(player, "S2-AirRecoilWall", new Vector2(edge - direction * .5f, box.center.y + 2), new Vector2(1, 8));
                var roof = Obstacle(player, "S2-AirCeiling", new Vector2(box.center.x, bottom + .5f), new Vector2(6, 1));
                Physics2D.SyncTransforms();
                await Press(Key.Space);
                await Wait(() => !player.Context.JumpWindow.HasGroundSupport, "air corner leaves ground");
                await Press(Key.J);
                var session = player.GetComponent<WindwardFlagActor>().Session;
                await Wait(() => session.InAction, "air corner wave entry");
                string label = "air target=" + rate + " facing=" + direction;
                Check(player.CurrentStateId == "windward-flag-air", "real aerial leaf " + label);
                float top = float.MinValue, penetration = 0, dt = 0; int frames = 0;
                double end = Time.realtimeSinceStartupAsDouble + 1;
                while (Time.realtimeSinceStartupAsDouble < end)
                {
                    await UniTask.Yield(); top = Mathf.Max(top, shape.bounds.max.y);
                    penetration = Mathf.Max(penetration, direction > 0 ? edge - shape.bounds.min.x : shape.bounds.max.x - edge);
                    dt += Time.unscaledDeltaTime; frames++;
                }
                Check(top <= bottom + .04f && penetration <= .04f, "air wave cannot cross corner colliders " + label);
                Check(session.GeneratedCount == 1 && session.SoundCount == 1 && session.FlagJumpCount == 0, "air corner emits once without ground flag jump " + label);
                Check(!session.InAction && !session.CurrentAction.IsActive, "air corner releases action " + label);
                Check(player.Context.JumpWindow.HasGroundSupport, "air corner returns to stable ground " + label);
                Evidence.Add(FormattableString.Invariant($"OBS {label} measuredFPS={frames/dt:F2} topMargin={bottom-top:F4} wallPenetration={penetration:F4}"));
                wall.gameObject.SetActive(false); roof.gameObject.SetActive(false);
                await HoldKeys(.2f, direction > 0 ? Key.D : Key.A);
                Check(player.Context.Motor.Velocity.x * direction > 0, "air corner input restored " + label);
                await Leave(player, session.SelfField);
            }
        }

        public static void LaunchGeometry(bool extra = false)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardFlagGeometryAcceptance.LaunchGeometry");

            SessionState.SetBool("Windward.S2.GeometryExtra", extra);
            SessionState.SetBool("Windward.S2.GeometryExtraReport", extra);
            SessionState.SetBool("Windward.S2.Geometry", true);
            SessionState.SetBool("Windward.S2.GeometryReport", true);
            Launch();
        }
        public static void LaunchRouteRates()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardFlagGeometryAcceptance.LaunchRouteRates");

            SessionState.SetBool("Windward.S2.RouteOnly", true);
            SessionState.SetBool("Windward.S2.RouteOnlyReport", true);
            LaunchGeometry(true);
        }
    }
}
