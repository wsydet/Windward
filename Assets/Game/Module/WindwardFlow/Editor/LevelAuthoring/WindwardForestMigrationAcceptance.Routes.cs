using System;
using System.Linq;
using Game.Player;
using UnityEngine;
using K = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    public static partial class WindwardForestMigrationAcceptance
    {
        private static int _routeStep;
        private static float _routeY;
        private static float _settledAt = -1;
        private static float _pulseUntil, _restUntil;
        private static int _pulseDirection;
        private static void WalkTo(float target)
        {
            float error = target - _player.Context.Motor.Position.x;
            if (Time.time >= _restUntil && Mathf.Abs(error) > .3f)
            { _pulseDirection = Math.Sign(error); _pulseUntil = Time.time + Mathf.Clamp(Mathf.Abs(error) / 30, .025f, .08f); _restUntil = _pulseUntil + .45f; }
            Press(Time.time < _pulseUntil ? _pulseDirection < 0 ? new[] { K.A } : new[] { K.D } : Array.Empty<K>());
        }
        // 仅规划真实按键。制动提前量覆盖输入消费延迟；不写运动器、坐标或动作状态。
        private static void MoveTo(float target, bool jump = false)
        {
            float error = target - _player.Context.Motor.Position.x, vx = _player.Context.Motor.Velocity.x;
            float margin = Mathf.Abs(vx) * Mathf.Max(Time.deltaTime, .02f) * 2 + vx * vx / 160f;
            int direction = Mathf.Abs(error) < .14f && Mathf.Abs(vx) < .4f ? 0 : Math.Sign(error);
            if (vx * error > 0 && Mathf.Abs(error) < margin) direction = 0;
            Press(direction < 0 ? jump ? new[] { K.A, K.Space } : new[] { K.A } : direction > 0 ? jump ? new[] { K.D, K.Space } : new[] { K.D } : jump ? new[] { K.Space } : Array.Empty<K>());
        }
        private static bool Settled(bool ground)
        {
            if (!ground || Mathf.Abs(_player.Context.Motor.Velocity.x) >= .35f) { _settledAt = -1; return false; }
            if (_settledAt < 0) _settledAt = Time.time;
            return Time.time - _settledAt > .2f;
        }
        private static bool Faces(bool right) => _player.Context.Facing.FacesRight == right && _player.Context.Input.Horizontal * (right ? 1 : -1) > .5f;
        private static void GroundJump(string next, Vector2 p)
        { _routeY = p.y; _waveMark = _flag.GeneratedCount; Phase(next); Press(K.Space); }

        private static bool ContinuationChain(double t, Vector2 p, bool ground)
        {
            if (!_phase.StartsWith("r3-", StringComparison.Ordinal)) return false;
            var flow = WindwardFlowModule.Instance;
            if (_chapter.CurrentRoom == RoomId("FirstStep") && _sawEarlyF)
            {
                bool passed = _chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }) && _chapter.HasCompletedGrant(Grant) &&
                    flow.ReadRoomAbilityProgress().Owned.Contains("ability/wall-jump") && flow.ReadRoomAbilityProgress().Owned.Contains("ability/wall-slide");
                Milestone("T06", passed, "同一Bottom F真实接触解锁会话：MushroomForest往返后Jump→Broken→First实体通行；当地F、owned W与事件保留。");
                Finish(passed, passed ? null : "返程实际能力/事件不符。"); return true;
            }
            if (_phase == "r3-bottom-approach")
            { Press(p.x < 32.5f ? t % .55 < .22 ? new[] { K.D, K.Space } : new[] { K.D } : Array.Empty<K>()); if (p.x >= 32.5f && ground && p.y > 26) Phase("r3-cap-settle"); }
            else if (_phase == "r3-cap-settle")
            { Press(); if (Settled(ground) && t > .3) { Phase("r3-cap-jump"); Press(K.D, K.Space); } }
            else if (_phase == "r3-cap-jump")
            {
                Press(t < .18 ? new[] { K.D, K.Space } : p.x < 35.4f ? new[] { K.D } : Array.Empty<K>());
                if (Launches.Any(x => x.Contains("/1215955169/"))) Phase("r3-mushroom-flight");
                else if (p.x >= 35.4f) Phase("r3-cap-wait");
            }
            else if (_phase == "r3-cap-wait")
            {
                Press();
                if (Launches.Any(x => x.Contains("/1215955169/"))) Phase("r3-mushroom-flight");
                else if (ground && p.y > 28) { Phase("r3-cap-ordinary-jump"); Press(K.D, K.Space); }
            }
            else if (_phase == "r3-mushroom-flight" || _phase == "r3-cap-ordinary-jump")
            {
                Press(_phase == "r3-mushroom-flight" ? new[] { K.D } : new[] { K.D, K.Space });
                if (p.x >= 37.5f && p.y > (_phase == "r3-mushroom-flight" ? 33 : 31.1f) && _flag.CanWave) { _waveMark = _flag.GeneratedCount; Phase("r3-pillar-aim"); Press(K.A, K.Space); }
            }
            else if (_phase == "r3-pillar-aim")
            { Press(K.A, K.Space); if (Faces(false)) { Phase("r3-pillar-wave"); Press(K.A, K.J, K.Space); } }
            else if (_phase == "r3-pillar-wave")
            { Press(K.A, K.J, K.Space); if (_flag.GeneratedCount > _waveMark) Phase("r3-pillar-flight"); }
            else if (_phase == "r3-pillar-flight")
            { MoveTo(51.6f, true); if (ground && p.x > 47 && p.y < 24) Phase("r3-sign-approach"); }
            else if (_phase == "r3-sign-approach")
            {
                Press(K.D);
                if (_chapter.HasCompletedGrant(Grant))
                {
                    _sawUnlock = true; Assert(_chapter.UnlockCommits == 1, "T06前序真实训练牌提交一次");
                    Write("actual-unlock-prefix.json", new { actualBottomToSign = true, frame = Snapshot() }); Phase("sign-repeat");
                }
            }
            else if (_phase == "r3-return-approach")
            {
                Press(K.A);
                if (ground && p.x < 51 && _player.Context.ContactWall < 0) { Phase("r3-return-settle"); Press(); }
            }
            else if (_phase == "r3-return-settle")
            { Press(); if (Settled(ground) && t > .25) { Phase("r3-return-step"); Press(K.A, K.Space); } }
            else if (_phase == "r3-return-step")
            { Press(K.A, K.Space); if (p.x < 49.5f) { Phase("r3-return-step-flight"); Press(K.Space); } }
            else if (_phase == "r3-return-step-flight")
            { Press(K.Space); if (ground && p.y > 23 && t > .2) { Phase("r3-step-settle"); Press(); } else if (ground && p.y < 23 && t > .7) { Phase("r3-return-settle"); Press(); } }
            else if (_phase == "r3-step-settle")
            {
                if (p.y >= 25) WalkTo(49.5f); else Press();
                if (ground && p.y < 23) { Phase("r3-return-settle"); Press(); }
                else if (Settled(ground) && p.y > 23 && p.y < 25 && p.x > 48.3f && p.x < 50.6f) { Phase("r3-step-aim"); Press(K.A); }
            }
            else if (_phase == "r3-step-aim")
            { Press(K.A); if (Faces(false)) GroundJump("r3-step-jump", p); }
            else if (_phase == "r3-step-jump")
            { Press(K.Space); if (!ground && p.y > _routeY + 2.2f && _flag.CanWave) { Phase("r3-step-fire"); Press(K.J, K.Space); } }
            else if (_phase == "r3-step-fire")
            { Press(K.J, K.Space); if (_flag.GeneratedCount > _waveMark) Phase("r3-step-flight"); }
            else if (_phase == "r3-step-flight")
            { MoveTo(51, true); if (ground && p.y > 27) { Phase("r3-high-settle"); Press(); } }
            else if (_phase == "r3-high-settle")
            {
                WalkTo(51);
                if (ground && p.y < 27) { Write("high-platform-retake.json", Snapshot()); Phase("r3-return-approach"); Press(); }
                else if (Settled(ground) && p.y > 27 && Mathf.Abs(p.x - 51) < .4f && t > .2) { Phase("r3-high-aim"); Press(K.D); }
            }
            else if (_phase == "r3-high-aim")
            { _routeY = p.y; _waveMark = _flag.GeneratedCount; Phase("r3-high-jump"); Press(K.A, K.Space); }
            else if (_phase == "r3-high-jump")
            { Press(K.A, K.Space); if (!ground && p.x < 48 && p.y > 30 && _flag.CanWave) { Phase("r3-high-turn"); Press(K.D, K.Space); } }
            else if (_phase == "r3-high-turn")
            { Press(K.D, K.Space); if (Faces(true)) { Phase("r3-high-fire"); Press(K.D, K.J, K.Space); } }
            else if (_phase == "r3-high-fire")
            { Press(K.D, K.J, K.Space); if (_flag.GeneratedCount > _waveMark) Phase("r3-high-flight"); }
            else if (_phase == "r3-high-flight")
            { Press(K.A, K.Space); if (p.x < 38.5f) Phase("r3-return-left"); }
            else if (_phase == "r3-return-left")
            { if (p.x > 25.3f) Press(K.A); else WalkTo(23.8f); if (ground && p.x < 24.3f && p.y < 24 && Settled(ground)) Phase("r3-bottom-drop"); }
            else if (_phase == "r3-bottom-drop")
            {
                Press(K.D);
                if (_chapter.CurrentRoom == RoomId("BrokenRoad"))
                {
                    _sawEarlyF = true; Milestone("T06-local", _chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }) && flow.ReadRoomAbilityProgress().Owned.Contains("ability/wall-jump"), "真实已获W会话回到BrokenRoad，实际当地F，W仍owned。"); Phase("r3-broken-edge");
                }
            }
            else if (_phase == "r3-broken-edge")
            { Press(K.D); if (p.x >= 36.7f) Phase("r3-broken-drop"); }
            else if (_phase == "r3-broken-drop")
            { MoveTo(35.2f); if (ground && p.y < 5 && p.x > 33.5f && p.x < 36.5f) Phase("r3-broken-settle"); }
            else if (_phase == "r3-broken-settle")
            { Press(); if (Settled(ground) && t > .2) { Phase("r3-broken-jump"); _waveMark = _flag.GeneratedCount; _routeY = p.y; Press(K.A, K.Space); } }
            else if (_phase == "r3-broken-jump")
            { Press(K.A, K.Space); if (p.x < 33 && p.y > _routeY + 2.2f) { Phase("r3-broken-aim"); Press(K.D, K.Space); } }
            else if (_phase == "r3-broken-aim")
            { Press(K.D, K.Space); if (Faces(true)) { Phase("r3-broken-fire"); Press(K.D, K.J, K.Space); } }
            else if (_phase == "r3-broken-fire")
            { Press(K.D, K.J, K.Space); if (_flag.GeneratedCount > _waveMark) Phase("r3-broken-flight"); }
            else if (_phase == "r3-broken-flight") Press(K.A, K.Space);
            return true;
        }

        private static void ContinuationLow(double t, Vector2 p, bool ground)
        {
            Assert(_chapter.ActualAllowedAbilities.SequenceEqual(new[] { WindwardAbilityPlan.FlagWave }), "T08原低点全过程实际F");
            if (_phase == "r3-low-settle")
            {
                Press();
                if (Settled(ground) && t > .25)
                {
                    if (_routeStep >= 3)
                    {
                        Phase("r3-low-end"); return;
                    }
                    Phase(_routeStep == 2 ? "r3-low-last-takeoff" : "r3-low-takeoff");
                }
            }
            else if (_phase == "r3-low-takeoff")
            {
                float takeoff = _routeStep == 0 ? -16.5f : -8.2f;
                WalkTo(takeoff);
                if (Settled(ground) && Mathf.Abs(p.x - takeoff) < .4 && _flag.CanWave) { Phase("r3-low-aim"); Press(K.A); }
            }
            else if (_phase == "r3-low-aim")
            { Press(K.A); if (Faces(false)) GroundJump("r3-low-jump", p); }
            else if (_phase == "r3-low-jump")
            { Press(K.Space); if (!ground && p.y > _routeY + 2.4f && _flag.CanWave) { Phase("r3-low-fire"); Press(K.J, K.Space); } }
            else if (_phase == "r3-low-fire")
            { Press(K.J, K.Space); if (_flag.GeneratedCount > _waveMark) Phase("r3-low-flight"); }
            else if (_phase == "r3-low-flight")
            {
                float target = _routeStep == 0 ? -9.1f : 1.5f;
                MoveTo(target, true);
                if (ground && (_routeStep == 0 ? p.x > -10 && p.y > -5.2f : p.x > .4f && p.y > .3f))
                { Write("low-landing-" + _routeStep + ".json", Snapshot()); _routeStep++; Phase("r3-low-settle"); Press(); }
                else if (_routeStep == 1 && ground && p.x > -2.1f && p.x < .1f && p.y < -3.5f)
                { Phase("r3-low-central-settle"); Press(); }
            }
            else if (_phase == "r3-low-central-settle")
            { Press(); if (Settled(ground) && t > .2 && _flag.CanWave) { Phase("r3-low-aim"); Press(K.A); } }
            else if (_phase == "r3-low-last-takeoff")
            { WalkTo(2.4f); if (Settled(ground) && Mathf.Abs(p.x - 2.4f) < .4 && _flag.CanWave) { _waveMark = _flag.GeneratedCount; _routeY = p.y; Phase("r3-low-last-jump"); Press(K.D, K.Space); } }
            else if (_phase == "r3-low-last-jump")
            { Press(K.D, K.Space); if (p.x > 3.8f && p.y > _routeY + 2.1f) { Phase("r3-low-last-aim"); Press(K.A, K.Space); } }
            else if (_phase == "r3-low-last-aim")
            { Press(K.A, K.Space); if (Faces(false)) { Phase("r3-low-last-fire"); Press(K.A, K.J, K.Space); } }
            else if (_phase == "r3-low-last-fire")
            { Press(K.A, K.J, K.Space); if (_flag.GeneratedCount > _waveMark) Phase("r3-low-last-flight"); }
            else if (_phase == "r3-low-last-flight")
            { MoveTo(14.8f, true); if (ground && p.x > 13.3f && p.y > 2) { Write("low-landing-2.json", Snapshot()); _routeStep++; Phase("r3-low-settle"); Press(); } }
            else if (_phase == "r3-low-end")
            {
                WalkTo(17.5f);
                if (Settled(ground) && p.x > 17.1f)
                { bool passed = !_sawDeath && WindwardFlowModule.Instance.Active.CompletedRecoveries == 0 && _initialX < -16 && _routeStep == 3; Milestone("T08-low", passed, "原低检查点真实F到达三个原落脚段及默认出口侧；无搬动、加能力或死亡拼接。"); Finish(passed, passed ? null : "低点完整路线条件不符。"); }
            }
        }
    }
}
