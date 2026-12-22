using Cysharp.Threading.Tasks;
using Game.Player;
using System.Linq;
using Game.WindwardWind;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardFlowModule
    {
        // The pilot keeps a playable checkpoint after the ascent. Only history is frozen.
        internal WindwardCompletionRecord Ascent => _progress.lastCompleted?.runId == RunId ? _progress.lastCompleted : null;
        private string pendingAscent, failedAscent;
        internal bool AscentPending => pendingAscent != null && pendingAscent == RunId;
        internal bool AscentFailed => failedAscent != null && failedAscent == RunId;

        internal async UniTask SaveAscent()
        {
            if (!WindpathPilot.Active || !CanEditProgress || AscentPending || Ascent != null && !AscentFailed) return;
            if (Ascent == null)
            {
                var frozen = WindwardCompletion.Prepare(RunId, ReadProgressSnapshot().Progress);
                frozen.lastCompleted.stickerTypes = frozen.collectedPickupIds.Select(id =>
                {
                    var instance = "pickup:" + id;
                    return frozen.bag.FirstOrDefault(item => item.instanceId == instance)?.typeId ??
                        frozen.flag.FirstOrDefault(item => item.instanceId == instance)?.typeId ?? 0;
                }).Where(type => type > 0).ToArray();
                _progress.lastCompleted = frozen.lastCompleted;
                _progressRevision++;
            }
            var run = pendingAscent = RunId;
            try
            {
                bool saved = await SaveAsync();
                if (RunId == run) failedAscent = saved ? null : run;
            }
            finally
            {
                if (pendingAscent == run) pendingAscent = null;
            }
        }
    }

    public sealed partial class WindpathSummit
    {
        public BoxCollider2D shoulder;
        public GameObject roof, jet;
        public SpriteRenderer wheel;
        private bool IsCrest => room is "S7" or "S8" or "S9" or "S10";
        private BoxCollider2D[] tiers;
        private WindwardCheckpoint[] rests;
        private WindwardWindField outlet;
        private static readonly Rect JetArea = new(8,4,19,10);
        private float coast;
        private bool downHeld, touching;
        private bool retryCrest, armed, launched;
        private string failure;
        private float retryUntil;

        private void BuildCrest()
        {
            if (room == "S8")
            {
                foreach (var root in gameObject.scene.GetRootGameObjects())
                foreach (var portal in root.GetComponentsInChildren<WindwardRoomPortal>(true))
                    if (portal.content == _content && portal.side == WindwardRoomSide.Top && portal.requireWholeBodyCrossing)
                        portal.RequireRaisedLanding(WindwardRoomPuzzleStandard.ProtectionBottom);
                tiers = new[] {runway,secondBank,shoulder,landing};
                rests = System.Array.ConvertAll(tiers, BindBank);
                AddRing(22,16);
                upSpring.Launched += target =>
                {
                    if (_inside && Bank == 3 && target.GetComponent<WindpathGlider>() == _glider) launched = true;
                };
            }
            // Keep feet above the solid lip at either end of the one-way hatch.
            // The 0.015 clearance fits inside the checkpoint's 0.035 spawn gap.
            if (room == "S9") runway.offset = Vector2.up * .015f;
            ResetCrest(null,false);
            straightArrow = MakeArrow(new(5,6),0);
            if (room == "S7")
            {
                Guide(new(14,11),0,Gold);
                Guide(new(23.7f,8),45,SkyBlue);
            }
            if (room == "S10") Guide(new(39,4),0,Gold);
        }

        private void LeaveCrest()
        {
            if (outlet) outlet.Expire();
            if (room == "S9" && runway) runway.enabled = true;
            if (room == "S8" && gate) gate.SetActive(false);
        }

        private void ResetCrest(string checkpoint, bool back)
        {
            LeaveCrest();
            Bank = Chain = 0;
            coast = 0;

            supported = null;
            downHeld = true;
            touching = false;
            retryCrest = _dash = _kick = armed = launched = hasPrevious = false;
            returning = back && (room == "S7" || room == "S8");
            if (returnPath) returnPath.SetActive(returning);
            if (room != "S8") return;
            Bank = back ? 4 : System.Array.FindIndex(rests,r => r.CheckpointId == checkpoint) + 1;
            Deploy(runway,Bank >= 1);
            Deploy(secondBank,Bank >= 2);
            rings[0].spent = Bank >= 2;
            rings[0].flash = 0;
            rings[0].inside = false;
            Paint(rings[0]);
            UpdateWell();
        }

        private void UpdateWell()
        {
            if (outlet) outlet.Expire();
            jet.SetActive(false);
            wheel.color = Bank == 0 ? Gold : Color.gray;
            roof.SetActive(Bank < 3);
            upSpring.gameObject.SetActive(Bank == 3);
            if (gate) gate.SetActive(_inside && !returning && Bank < 4);
            for (int i=0;i<4;i++)
                if (tiers[i].enabled) tiers[i].GetComponent<SpriteRenderer>().color = i < Bank ? Gold : SkyBlue;
        }

        private bool CrestAssist(Vector2 p) => room == "S8" && Bank == 1 && Chain == 0 &&
            p.x >= 25 && p.x <= 33 && p.y > 11 && p.y < 17;

        private void Cue(Vector2 point, float angle, string hint, bool ready = false)
        {
            var arrow = straightArrow[0].transform.parent;
            arrow.localPosition = point;
            arrow.localRotation = Quaternion.Euler(0,0,angle);
            foreach (var part in straightArrow) part.color = ready ? Gold : Color.cyan;
            wallHint = Time.time < retryUntil ? failure : hint;
        }

        private void Fall(PlayerController player, string reason)
        {
            if (!player.RequestEnvironmentalDeath()) return;
            failure = reason;
            retryUntil = Time.time + 4;
        }

        private void StepCrest(PlayerController player)
        {
            var ctx = player.Context;
            if (!_inside || ctx == null || ctx.Health?.Current <= 0 || !player.IsRunning) return;
            var body = ctx.Motor.Body;
            Vector2 p = (Vector2)transform.InverseTransformPoint(body.position) - Vector2.up*.875f;
            bool ground = ctx.JumpWindow.HasGroundSupport;
            if (retryCrest)
            {
                retryCrest = false;
                Fall(player,"从最近的旗台再试");
                return;
            }
            if (returning)
            {
                if (room == "S8" && p.y >= 43) DrawHatch(p);
                else Cue(new(7,6),180,"沿回程台向左返回");
                return;
            }
            if (room == "S7")
            {
                if (p.x >= 11 && p.x <= 33)
                {
                    if (Mathf.Abs(p.x-22.5f)<2.78f && p.y+1.65f >= 15.5f)
                        Fall(player,"碰到顶刺    ·    到白线就松开跳跃");
                    else if (p.y < 4 || Mathf.Abs(p.x-16)<1.28f && p.y<8 || Mathf.Abs(p.x-30)<1.28f && p.y<9)
                        Fall(player,"高度不足    ·    按住跳跃升高，刺下见蓝箭头就再展开");
                    else Lift(player);
                }
                Cue(p.x<14.5f ? new(11,8) : p.x<21.3f ? new(19,11) : p.x<29 ? new(26,10) : new(37,11),
                    p.x<14.5f ? 45 : p.x<21.3f ? 0 : p.x<29 ? 45 : -30,
                    p.x<14.5f ? "1/3    向右长跳，按住跳跃升高，到白线松开" :
                    p.x<21.3f ? "2/3    松开跳跃，向右滑到刺下蓝箭头再展伞" :
                    p.x<33 ? "3/3    现在按住跳跃，越过雪脊" : "落稳后向右进入峰井",p.x>=14.5f);
            }
            else if (room == "S8") Well(player,p,ground);
            else if (room == "S9")
            {
                if (Mathf.Abs(p.x-21)>2.5f) armed = true;
                bool down = ctx.Input.Vertical < 0;
                if (armed && ground && ctx.Sensors.Ground == runway && down && !downHeld)
                    runway.enabled = false;
                downHeld = down;
                Cue(armed ? new(21,5) : new(29,7),armed ? -90 : 0,
                    armed ? "向右走向峰旗    ·    回中央木台按下方向键返回" : "沿晴坡向右走，或跳起滑翔");
            }
            else SummitFlag(p);
        }

        // Cancel only this step's gravity. Coasting after release adds roughly one metre.
        private void Lift(PlayerController player)
        {
            var ctx = player.Context;
            var body = ctx.Motor.Body;
            if (ctx.JumpWindow.HasGroundSupport || ctx.Dash.IsActive || _flag.InAction)
            {
                coast = 0;
                return;
            }
            float gravity = Physics2D.gravity.y * body.gravityScale * Time.fixedDeltaTime;
            if (ctx.Input.JumpHeld || coast>0)
            {
                coast = ctx.Input.JumpHeld ? 9 : Mathf.Max(0,coast-36*Time.fixedDeltaTime);
                body.linearVelocityY = coast-gravity;
            }
            else if (body.linearVelocityY <= 0)
                body.linearVelocityY = Mathf.Max(-12,body.linearVelocityY + gravity*.6f)-gravity;
        }

        private void Blow(Vector2 p, PlayerContext ctx)
        {
            var field = _flag.SelfField;
            if (!runway.enabled && field && field.IsAlive && field.Direction == -1 &&
                field.GetComponent<BoxCollider2D>().OverlapPoint(wheel.transform.position))
            {
                Deploy(runway,true);
                jet.SetActive(true);
                var source = new GameObject("Well jet");
                source.transform.SetParent(transform,false);
                source.transform.localPosition = JetArea.center;
                var shape = source.AddComponent<BoxCollider2D>();
                shape.isTrigger = true;
                shape.size = JetArea.size;
                outlet = source.AddComponent<WindwardWindField>();
                outlet.Initialize(1,1.5f);
            }
            if (!runway.enabled) return;
            wheel.transform.Rotate(0,0,-200*Time.fixedDeltaTime);
            if (JetArea.Contains(p) && !ctx.Dash.IsActive && p.y < 12)
                ctx.Motor.Body.linearVelocityY = Mathf.Max(6,ctx.Motor.Body.linearVelocityY);
        }

        private void Well(PlayerController player, Vector2 p, bool ground)
        {
            var ctx = player.Context;
            var body = ctx.Motor.Body;
            if (Bank == 0) Blow(p,ctx);
            if (Bank == 1)
            {
                if (ground && ctx.Sensors.Ground == runway && !secondBank.enabled)
                {
                    Chain = 0;
                    hasPrevious = false;
                    rings[0].spent = false;
                }
                if (Chain == 1 && !rings[0].spent && _power.RemainingUses == 0)
                {
                    Sweep(p + Vector2.up*.875f);
                    if (rings[0].spent) Chain = 2;
                }
                else Paint(rings[0]);
            }
            if (Bank == 2 && p.x>=24 && p.x<=33 && p.y>=18) Lift(player);
            else coast = 0;

            if (Bank < 4)
            {
                var target = tiers[Bank];
                bool stable = ground && ctx.Sensors.Ground == target && target.enabled &&
                    Mathf.Abs(body.linearVelocityY)<.5f && (Bank!=3 || launched);
                var life = player.GetComponent<WindwardLife>();
                if (stable && supported == target && life.CanActivateCheckpoint)
                {
                    life.ActivateCheckpoint(rests[Bank]);
                    Bank++;
                    UpdateWell();
                }
                supported = stable ? target : null;
            }
            float floor = Bank == 0 ? 2 : tiers[Bank-1].bounds.max.y-transform.position.y;
            if (Bank == 2 && (p.y>35 || p.x>23.72f && p.x<33.28f && p.y+1.65f>=35))
                Fall(player,"碰到顶刺    ·    白线前收伞，转向左侧井肩");
            else if (p.y < floor-.45f || Bank==0 && (p.x>18 && !runway.enabled || p.y>15) ||
                Bank==1 && p.y>26 || Bank==3 && !launched && p.y>40)
                Fall(player,Bank == 1 ? "左上冲穿环补翼，再左冲贴墙，别等下滑就右跳" : "回到最近旗台    ·    看箭头再起跳");
            DrawWell(p);
        }

        private void DrawWell(Vector2 p)
        {
            if (Bank == 0)
                Cue(runway.enabled ? new(30,13) : new(6,7),runway.enabled ? 0 : 180,
                    runway.enabled ? "1/4    转右乘喷流，落蓝台存点" : "1/4    原地跳，朝左挥旗 J / X 吹动叶轮，再向右",runway.enabled);
            else if (Bank == 1)
            {
                bool ready = CrestAssist(p+Vector2.up*.875f) && _ready;
                string dash = !_devices.IsKeyboard ? "摇杆左上 + RB" : keyboardAssist ? "箭头变黄按 A + 左 Shift" : "W + A + 左 Shift";
                if (secondBank.enabled) Cue(new(20,21),-90,"向右落稳中台存点",true);
                else if (Chain == 3) Cue(new(14,18),35,"松开跳跃，碰墙立刻向右按跳跃蹬出",true);
                else if (Chain == 2) Cue(new(17,16),180,"已补翼    ·    左冲后滑翔，碰墙前松跳，贴墙立即右跳",true);
                else if (Chain == 1) Cue(new(25,16),180,"按住跳跃向左滑入亮环补翼，漏环按 R 重试");
                else Cue(new(28,14),135,"2/4    向左长跳，"+dash+" 斜冲入环",ready);
            }
            else if (Bank == 2) Cue(new(22,32),180,"3/4    右跳入风井，按住跳跃升高，白线前松开向左",p.y>29);
            else if (Bank == 3) Cue(new(26,36),90,"4/4    右跳踩菇，弹起后向左落顶台",launched);
            else DrawHatch(p);
        }

        private void DrawHatch(Vector2 p)
        {
            bool centered = Mathf.Abs(p.x-21) < .65f;
            if (p.y < 43.25f)
                Cue(new(21,44.8f),60,"顶台已保存    ·    向右跳上短阶，走到正中",true);
            else if (!centered)
                Cue(new(21,45),p.x < 21 ? 0 : 180,"对准金踏板中央，松开方向键再长跳");
            else if (p.y < 46)
                Cue(new(18.5f,45.8f),60,"居中按住跳跃上金踏板    ·    落稳后松开",true);
            else
                Cue(new(18.5f,45.8f),60,returning ? "向左返回    ·    或居中长按跳跃回到晴坡" :
                    "金踏板上松开方向键    ·    落稳再长按跳跃到晴坡",true);
        }

        private void SummitFlag(Vector2 p)
        {
            var flow = WindwardFlowModule.Instance;
            bool touched = Mathf.Abs(p.x-24)<.5f && p.y<=12 || p.x>=39;
            if (touched && (flow.Ascent == null || flow.AscentFailed && !touching)) flow.SaveAscent().Forget();
            touching = touched;
            Cue(new(24,14),-90,"触碰峰旗登顶    ·    右端另有出口",flow.Ascent != null);
        }

        // A passive panel in the upper sky. No input capture or change to the run clock.
        private bool DrawAscent()
        {
            var flow = WindwardFlowModule.Instance;
            var record = flow.Ascent;
            if (record == null || !_content || !_content.owner || _content.owner.CurrentRoom != _content.roomId) return false;
            if (Event.current.type != EventType.Repaint) return true;

            float unit = Mathf.Min(Screen.width / 30f, Screen.height / 32f);
            float width = 27 * unit;
            float left = (Screen.width-width)*.5f;
            float top = Screen.height*.055f;
            bool pending = flow.AscentPending;
            bool failed = !pending && flow.AscentFailed;
            bool saved = !pending && !failed;
            Color accent = failed ? new Color(1,.53f,.39f) : Gold;
            var style = new GUIStyle(GUI.skin.label) {alignment=TextAnchor.MiddleCenter, padding=new RectOffset()};
#if UNITY_EDITOR
            style.font = UnityEditor.EditorStyles.label.font;
#endif
            void Fill(float x, float y, float w, float h, Color tint)
            {
                var old = GUI.color;
                GUI.color = tint;
                GUI.DrawTexture(new Rect(left+x*unit,top+y*unit,w*unit,h*unit),Texture2D.whiteTexture);
                GUI.color = old;
            }
            void Row(float y, float scale, string text, Color tint)
            {
                style.normal.textColor = tint;
                style.fontSize = Mathf.Max(1,Mathf.RoundToInt(scale*unit));
                float measured = style.CalcSize(new GUIContent(text)).x;
                if (measured > width-2*unit)
                    style.fontSize = Mathf.Max(1,Mathf.FloorToInt(style.fontSize*(width-2*unit)/measured));
                GUI.Label(new Rect(left,top+y*unit,width,unit*1.9f),text,style);
            }
            Fill(0,0,27,saved ? 9 : 4.6f,new Color(.025f,.085f,.16f,.94f));
            Fill(0,0,27,.12f,accent);
            Row(.42f,1.28f,pending ? "正在保存成绩" : failed ? "成绩未保存" : "峰旗    ·    首次登顶",accent);
            if (!saved)
            {
                Row(2.3f,.91f,pending ? "可继续移动" : "再次触旗或走到右端重试",Color.white);
                return true;
            }

            long time = (long)record.challengeSeconds;
            Row(2.25f,.94f,$"用时  {time/3600:00}:{time/60%60:00}:{time%60:00}      死亡  {record.deaths} 次",Color.white);
            Fill(2,4,23,.04f,new Color(.55f,.81f,.92f,.6f));
            Row(4.05f,.96f,$"贴纸    {record.collectedPickupIds.Length} / 11",Color.cyan);
            Row(5.45f,.93f,record.stickerTypes.Length == 0 ? "尚未收集" :
                string.Join("   ·   ",record.stickerTypes),Color.white);
            Row(6.98f,.85f,"向左回访    ·    首登成绩保留",new Color(.71f,.86f,.96f));
            return true;
        }
    }
}
