using System.Collections.Generic;
using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed partial class WindpathSummit
    {
        public GameObject returnPath;
        public WindwardMushroom sideSpring, upSpring;
        public BoxCollider2D secondBank;
        public int Chain { get; private set; }
        public int Bank { get; private set; }

        private bool IsRidge => room is "S4" or "S5" or "S6";
        private sealed class Ring
        {
            public Vector2 center;
            public bool spent, inside;
            public float flash;
            public readonly SpriteRenderer[] rim = new SpriteRenderer[24];
        }

        private readonly List<Ring> rings = new();
        private readonly List<SpriteRenderer[]> cues = new();
        private Transform turn;
        private WindwardCheckpoint secondCheckpoint;
        private BoxCollider2D supported;
        private bool returning, high, hasPrevious;
        private Vector2 previous;

        private void AddRing(float x, float y)
        {
            var ring = new Ring {center = new(x,y)};
            rings.Add(ring);
            var source = runway.GetComponent<SpriteRenderer>();
            for (int i = 0; i < ring.rim.Length; i++)
            {
                var stroke = new GameObject("Refill").AddComponent<SpriteRenderer>();
                stroke.transform.SetParent(transform, false);
                var rotation = Quaternion.Euler(0,0,i*15);
                stroke.transform.localRotation = rotation;
                stroke.transform.localPosition = (Vector3)ring.center + rotation * Vector3.right * 2;
                stroke.transform.localScale = new(.18f,.45f,1);
                stroke.sprite = source.sprite;
                stroke.sharedMaterial = source.sharedMaterial;
                stroke.sortingLayerID = source.sortingLayerID;
                stroke.sortingOrder = source.sortingOrder + 3;
                ring.rim[i] = stroke;
            }
        }

        private static WindwardCheckpoint BindBank(BoxCollider2D bank)
        {
            var checkpoint = bank.GetComponentInChildren<WindwardCheckpoint>(true);
            checkpoint.GetComponent<BoxCollider2D>().enabled = false;
            return checkpoint;
        }

        private void BuildRidge()
        {
            turn = Guide(new(8,12),180,Gold);
            if (room == "S4")
            {
                AddRing(18,13);
                AddRing(29,12);
                for (int i = 0; i < 3; i++) cues.Add(MakeArrow(new(10+11*i,14),0));
            }
            else if (room == "S5")
            {
                _midCheckpoint = BindBank(runway);
                sideSpring.Launched += target =>
                {
                    if (_inside && !Mid && target.GetComponent<WindpathGlider>() == _glider) Deploy(runway,true);
                };
                upSpring.Launched += target =>
                {
                    if (_inside && Mid && target.GetComponent<WindpathGlider>() == _glider) Deploy(landing,true);
                };
                cues.Add(MakeArrow(new(12,5.5f),45));
                cues.Add(MakeArrow(new(26,8),90));
                cues.Add(MakeArrow(new(30,13),0));
            }
            else
            {
                _midCheckpoint = BindBank(runway);
                secondCheckpoint = BindBank(secondBank);
                Guide(new(2.6f,12),-90,SkyBlue);
                for (int i = 0; i < 3; i++)
                {
                    AddRing(21+22*i,9);
                    AddRing(24+18*i,19-3*i);
                    cues.Add(MakeArrow(new(11+22*i,8),0));
                    cues.Add(MakeArrow(new(15+18*i,19-3*i),0));
                    cues.Add(MakeArrow(new(24+22*i,8),0));
                }
                cues.Add(MakeArrow(new(65,12),0));
            }
            ResetRidge(null,false);
        }

        private void ResetRidge(string checkpoint, bool back)
        {
            Bank = checkpoint == "windpath.s6.second" && room == "S6" ? 2 :
                checkpoint == "windpath." + room.ToLowerInvariant() + ".mid" ? 1 : 0;
            Mid = Bank > 0 || back;
            Chain = 0;
            supported = null;
            high = hasPrevious = _dash = false;
            foreach (var ring in rings)
            {
                ring.spent = ring.inside = false;
                ring.flash = 0;
                Paint(ring);
            }
            Deploy(runway, room != "S5" || Mid);
            Deploy(landing, room == "S6" || back);
            SetReturn(back);
        }

        private void SetReturn(bool open)
        {
            returning = open;
            if (gate) gate.SetActive(!open);
            if (returnPath) returnPath.SetActive(open);
            turn.gameObject.SetActive(false);
        }

        private static void Paint(Ring ring)
        {
            var tint = ring.flash > Time.time ? Color.white : ring.spent ? new Color(.31f,.43f,.51f) : Color.cyan;
            foreach (var part in ring.rim) part.color = tint;
        }

        private void Sweep(Vector2 chest)
        {
            if (!hasPrevious) previous = chest;
            var delta = chest - previous;
            for (int i = 0; i < rings.Count; i++)
            {
                var ring = rings[i];
                var offset = ring.center - previous;
                float t = Mathf.Clamp01(Vector2.Dot(offset,delta)/Mathf.Max(.00001f,delta.sqrMagnitude));
                if (!ring.inside && !ring.spent && (offset-t*delta).sqrMagnitude <= 4)
                {
                    bool wing = _power.RemainingUses == 0;
                    if (wing)
                    {
                        _power.RefillUses();
                        if (room == "S4" && Chain == 1+2*i) Chain++;
                    }
                    ring.spent = _flag.TryRefillFromRing() || wing;
                    if (ring.spent) ring.flash = Time.time + .24f;
                }
                ring.inside = (ring.center-chest).sqrMagnitude <= 4;
                Paint(ring);
            }
            previous = chest;
            hasPrevious = true;
        }

        private void StepRidge(PlayerController player, Vector2 chest, bool started)
        {
            var ctx = player.Context;
            Vector2 feet = (Vector2)transform.InverseTransformPoint(player.Context.Motor.Body.position) - Vector2.up * .875f;
            bool ground = ctx.JumpWindow.HasGroundSupport;
            if (ground && ctx.Sensors.Ground == landing && landing.enabled && !returning) SetReturn(true);
            if (!returning)
            {
                if (room == "S4" && ground && ctx.Sensors.Ground == runway && Chain > 0) ResetRidge(null,false);
                if (room == "S4" && started && Direction == Vector2.right && Chain < 5 &&
                    Chain % 2 == 0 && _power.RemainingUses == 0 && !ground)
                {
                    Chain++;
                    if (Chain == 5) Deploy(landing,true);
                }
                Sweep(chest);
                BoxCollider2D bank = ground && Mathf.Abs(ctx.Motor.Body.linearVelocityY) < .5f ?
                    secondBank && ctx.Sensors.Ground == secondBank && Bank < 2 ? secondBank :
                    _midCheckpoint && ctx.Sensors.Ground == runway && Bank == 0 ? runway : null : null;
                if (bank && bank == supported)
                {
                    var life = player.GetComponent<WindwardLife>();
                    if (life && life.CanActivateCheckpoint)
                    {
                        life.ActivateCheckpoint(bank == runway ? _midCheckpoint : secondCheckpoint);
                        Bank = bank == runway ? 1 : 2;
                        Mid = true;
                    }
                }
                supported = bank;

            }
            DrawRidgeHints(feet,ground);
        }

        internal void AfterGlide(PlayerController player)
        {
            if (IsCrest) { StepCrest(player); return; }
            if (room != "S6" || returning || !_inside || player.Context == null || player.Context.Health?.Current <= 0) return;
            Vector2 feet = (Vector2)transform.InverseTransformPoint(player.Context.Motor.Body.position) - Vector2.up * .875f;
            var ctx = player.Context;
            var body = ctx.Motor.Body;
            if (feet.y > 13) high = true;
            if (ctx.JumpWindow.HasGroundSupport) high = false;
            if (ctx.Dash.IsActive || ctx.JumpWindow.HasGroundSupport) return;
            // Apply the draft after glide has cancelled gravity for this step.
            if (feet.x >= 48 && feet.x < 56 && feet.y < 11.6f && body.linearVelocityY < 0)
                body.linearVelocityY = Mathf.Min(-12,body.linearVelocityY);
            if (feet.y >= 9.5f) return;
            for (int i = 0; i < 3; i++)
            {
                float distance = (i == 2 ? 72 : 26+22*i)-feet.x;
                if (distance <= 0 || distance >= (i == 2 ? 16 : 14)) continue;
                if (high && body.linearVelocityY < 0)
                {
                    if (i == 2 && feet.y >= 8.8f) continue;
                    body.linearVelocityX = i == 2 ? -16 : 14;
                    body.linearVelocityY = i == 2 ? -2 : -3;
                }
                else if (_glider.Flying) body.linearVelocityY = -6.5f;
            }
        }

        private void DrawRidgeHints(Vector2 p, bool ground)
        {
            bool wing = _power.RemainingUses > 0;
            bool missed = !returning && room == "S4" && (Chain < 2 && p.x > 20 || Chain < 4 && p.x > 31);
            turn.gameObject.SetActive(missed || returning);
            turn.localPosition = new Vector2(Mathf.Max(3,p.x-3),Mathf.Min(21,p.y+3));
            for (int i = 0; i < cues.Count; i++)
            {
                bool next = room == "S4" ? Chain == 2*i : room == "S5" ?
                    i == (!Mid ? 0 : landing.enabled ? 2 : 1) : wing;
                foreach (var part in cues[i]) part.color = returning || !next ? new Color(.36f,.53f,.64f,.55f) :
                    ground ? Color.cyan : Gold;
            }
            if (landing.enabled) landing.GetComponent<SpriteRenderer>().color = Gold;
            string dash = _devices.IsKeyboard ? "D + 左 Shift" : "摇杆向右 + RB";
            wallHint = returning ? room == "S6" ? "越岭完成    ·    向右进入云背，向左沿回程台返回" : "金台已到达    ·    向右进下一关，向左返回" :
                missed ? "漏环    ·    回到起台，先水平冲再滑入亮环" :
                room == "S4" ? Chain == 5 ? "5/5    松开跳跃，落到金台" :
                    $"双环三冲 {Chain}/5    ·    " + (Chain % 2 == 0 ?
                    (ground ? "向右长跳，" : "青翼已亮，") + dash + " 水平冲" : "按住跳跃滑入亮环，补翼后再冲") :
                room == "S5" ? !Mid ? runway.enabled ? "松方向收速，落稳蓝台存点" : "走下左岸，踩斜菇向右上弹起" :
                    landing.enabled ? "向右转，" + dash + " 水平冲后按住跳跃滑翔" : "走下蓝台右缘，松方向踩竖菇" :
                p.x >= 71 ? "收伞落金台" :
                p.y > 11 ? "上路三环四冲    ·    " + (ground ? "向右长跳，向左落下走下路" : wing ? dash + " 水平冲，失手松伞转下路" : "按住跳跃滑入下一环补翼") :
                $"下路蓝台 {Bank}/2    ·    " + (ground ? "岸边向右长跳，再水平冲" : wing ? dash + " 水平冲" : "滑入亮环补翼，再冲落岸");
        }
    }
}
