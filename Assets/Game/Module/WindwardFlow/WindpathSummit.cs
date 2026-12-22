using Game.Entity;
using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardFlow
{
    [DefaultExecutionOrder(-600)]
    public sealed partial class WindpathSummit : MonoBehaviour
    {
        public string room;
        public BoxCollider2D low, runway, landing, rightFace, leftFace;
        public EntityTranslationSupport2D firstCloud, secondCloud;
        public GameObject gate;
        public Rect returnEntry = new Rect(34, 0, 8, 24);
        public bool keyboardAssist = true;
        public bool Mid { get; private set; }
        public Vector2 Direction { get; private set; }
        private WindwardRoomContent _content;
        private WindwardCheckpoint _midCheckpoint;
        private bool _supportedLastStep;
        private WindpathGlider _glider;
        private WindwardFlagSession _flag;
        private EntityPowerRuntime _power;
        private bool _inside, _dash, _ride, _jump, _kick, _assist, _ready;
        private float _time;
        private bool _dockPending;
        private enum First { None, Flag, Dash }
        private First _first;
        private bool _keyboardDash;
        private WindpathDeviceListener _devices;

        private static readonly Vector2 StraightMark = new(13, 6);
        private static readonly Vector2 UpMark = new(27, 10);
        private SpriteRenderer[] straightArrow, upArrow;

        // World-space arrows share the pass checks' centres. The dark rim keeps them
        // readable against both snow and sky without relying on a font glyph.
        private SpriteRenderer[] MakeArrow(Vector2 centre, float angle)
        {
            var root = new GameObject("Dash guide").transform;
            root.SetParent(transform, false);
            root.localPosition = centre;
            root.localRotation = Quaternion.Euler(0, 0, angle);
            var source = runway.GetComponent<SpriteRenderer>();
            var ink = new SpriteRenderer[3];
            void Stroke(int i, Vector2 offset, float rotation, float length)
            {
                for (int layer = 0; layer < 2; layer++)
                {
                    var line = new GameObject(layer == 0 ? "Outline" : "Arrow").AddComponent<SpriteRenderer>();
                    line.transform.SetParent(root, false);
                    line.transform.localPosition = offset;
                    line.transform.localRotation = Quaternion.Euler(0, 0, rotation);
                    line.sprite = source.sprite;
                    line.sharedMaterial = source.sharedMaterial;
                    line.sortingLayerID = source.sortingLayerID;
                    line.sortingOrder = source.sortingOrder + 1 + layer;
                    line.transform.localScale = new Vector3(length + (layer == 0 ? .24f : 0), layer == 0 ? .5f : .26f, 1);
                    if (layer == 0) line.color = new Color(.04f, .13f, .22f);
                    else ink[i] = line;
                }
            }
            Stroke(0, Vector2.zero, 0, 2.4f);
            Stroke(1, new Vector2(.78f, .37f), -45, 1.25f);
            Stroke(2, new Vector2(.78f, -.37f), 45, 1.25f);
            return ink;
        }

        private static WindpathSummit activeWallRoute;
        public static bool ShowingWallRoute => activeWallRoute != null;
        public static event System.Action WallRouteChanged;

        private static readonly Vector2 S2Mark = new(12, 6);
        private static readonly Color SkyBlue = new(.22f,.69f,1);
        private static readonly Color Gold = new(1,.78f,.16f);
        private Transform retryArrow, exitArrow, rightKick, leftKick;
        private SpriteRenderer blueShelf, goldShelf;
        private bool backtrack;
        private string wallHint;

        private Transform Guide(Vector2 point, float angle, Color color)
        {
            var parts = MakeArrow(point, angle);
            foreach (var part in parts) part.color = color;
            return parts[0].transform.parent;
        }

        private Transform WallGuide(Vector2 wall, int away, Color color)
        {
            var rise = Guide(wall + new Vector2(away * .9f, -2.4f), 90, color);
            var kick = Guide(wall + new Vector2(away * 1.35f, 0), away > 0 ? 36 : 144, color);
            rise.SetParent(kick, true);
            // Three contact stripes on the wall, clear of the player's path.
            for (int i = -1; i <= 1; i++)
            {
                var stripe = new GameObject("Kick").AddComponent<SpriteRenderer>();
                stripe.transform.SetParent(transform, false);
                stripe.transform.localPosition = wall + new Vector2(-away * .5f, i * .58f);
                stripe.transform.localRotation = Quaternion.Euler(0,0,away * 25);
                stripe.transform.localScale = new Vector3(.88f,.29f,1);
                stripe.sprite = blueShelf.sprite;
                stripe.sharedMaterial = blueShelf.sharedMaterial;
                stripe.sortingLayerID = blueShelf.sortingLayerID;
                stripe.sortingOrder = blueShelf.sortingOrder + 3;
                stripe.color = color;
                stripe.transform.SetParent(kick, true);
            }
            return kick;
        }

        private void BuildWallRoute()
        {
            foreach (var trail in GetComponentsInChildren<TextMesh>())
                if (trail.name == "Trail") trail.GetComponent<MeshRenderer>().enabled = false;
            blueShelf = runway.GetComponent<SpriteRenderer>();
            goldShelf = landing.GetComponent<SpriteRenderer>();
            straightArrow = MakeArrow(S2Mark, 0);
            retryArrow = Guide(new(17, 5), 180, Gold);
            rightKick = WallGuide(new(25, 7), -1, SkyBlue);
            leftKick = WallGuide(new(13, 14), 1, Gold);
            exitArrow = Guide(new(28.5f, 17.5f), -40, Gold);
            Guide(new(39, 5), 0, Gold).SetParent(exitArrow, true);
            UpdateWallRoute(new(4,2), true);
        }

        private void UpdateWallRoute(Vector2 p, bool grounded)
        {
            // Keep the return cue until there's room to jump and dash to the right.
            backtrack = !low.enabled && (p.x >= S2Mark.x + 1.4f || backtrack && p.x > 7);
            bool inRange = !grounded && _ready && p.x >= 7 && p.x < 13.4f && Mathf.Abs(p.y - S2Mark.y) < 2.2f;
            foreach (var part in straightArrow) part.color = inRange && !backtrack ? Gold : Color.cyan;
            straightArrow[0].transform.parent.gameObject.SetActive(!low.enabled && !backtrack);
            retryArrow.gameObject.SetActive(backtrack);
            rightKick.gameObject.SetActive(low.enabled && !Mid);
            leftKick.gameObject.SetActive(Mid && gate.activeSelf);
            exitArrow.gameObject.SetActive(!gate.activeSelf);

            bool toBlue = runway.enabled && !Mid && p.y > 7;
            bool toGold = landing.enabled && gate.activeSelf && p.y > 14;
            blueShelf.color = runway.enabled ? SkyBlue : new Color(.22f,.69f,1,low.enabled ? .65f : .22f);
            goldShelf.color = landing.enabled ? Gold : new Color(1,.78f,.16f,Mid ? .65f : .22f);
            wallHint = !gate.activeSelf ? "4/4    金台已到达    ·    向右下方走，前往 S3" :
                toGold ? "3/4    向右落稳金台，开启出口" :
                Mid ? "3/4    贴左墙直跳    ·    松开再按空格，向右蹬上金台" :
                toBlue ? "2/4    向左落稳蓝台，存点后再出发" :
                low.enabled ? "2/4    贴右墙直跳    ·    松开再按空格，向左蹬上蓝台" :
                backtrack ? "1/4    错过冲刺点    ·    向左回到起点，再向右跳" :
                inRange ? "1/4    现在按 D + 左 Shift / RB 向右水平冲刺" :
                "1/4    向右起跳    ·    D + 左 Shift / RB 水平冲过青色箭头";
        }

        private void Awake()
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
                if ((_content = root.GetComponentInChildren<WindwardRoomContent>(true))) break;
            if (IsCrest) { BuildCrest(); return; }
            if (IsRidge)
            {
                BuildRidge();
                return;
            }
            // 中台属于单向平台。保留检查点身份和恢复坐标，存点由实际支撑提交。
            _midCheckpoint = runway.GetComponentInChildren<WindwardCheckpoint>(true);
            _midCheckpoint.GetComponent<BoxCollider2D>().enabled = false;
            if (room == "S1")
            {
                straightArrow = MakeArrow(StraightMark, 0);
                upArrow = MakeArrow(UpMark, 45);
            }
            if (room == "S2") BuildWallRoute();
            ResetAttempt(false, false);
        }

        private void OnEnable()
        {
            InputSystem.onEvent += Observe;
        }
        private void OnDisable()
        {
            InputSystem.onEvent -= Observe;
            _devices = null;
            Leave();
        }

        private void Leave()
        {
            if (IsCrest) LeaveCrest();
            if (_inside && room == "S3")
            {
                var cloud = Mid ? secondCloud : firstCloud;
                if (cloud && cloud.IsAvailable) cloud.SetVelocity(Vector2.zero);
            }
            if (_glider && _glider.Summit == this)
            {
                _glider.Summit = null;
                _flag.StaticRefillOnly = false;
            }
            if (activeWallRoute == this)
            {
                activeWallRoute = null;
                WallRouteChanged?.Invoke();
            }
            _inside = false;
            _first = First.None;
        }

        // 观察原生按下沿的次序，实际动作仍只由玩家 FSM 消费。
        private void Observe(InputEventPtr e, InputDevice device)
        {
            if (!_inside || e.handled || !(e.IsA<StateEvent>() || e.IsA<DeltaStateEvent>())) return;
            bool Press(ButtonControl button) => !button.isPressed &&
                button.ReadValueFromEvent(e, out float value) && value >= button.pressPointOrDefault;
            if (device is Keyboard keys && Press(keys.f7Key)) keyboardAssist = !keyboardAssist;
            if (IsCrest && device is Keyboard key && Press(key.rKey)) retryCrest = true;
            if (_first != First.None) return;
            if (device is Keyboard k)
            {
                if (Press(k.leftShiftKey)) { _first = First.Dash; _keyboardDash = true; }
                else if (Press(k.jKey)) _first = First.Flag;
            }
            else if (device is Gamepad pad)
            {
                if (Press(pad.rightShoulder)) { _first = First.Dash; _keyboardDash = false; }
                else if (Press(pad.buttonWest)) _first = First.Flag;
            }
        }

        private static void Deploy(BoxCollider2D shelf, bool open)
        {
            if (!shelf) return;
            shelf.enabled = open;
            shelf.GetComponent<SpriteRenderer>().color = open ? new Color(.45f,.87f,.76f) : new Color(.55f,.85f,1,.22f);
        }

        private void ResetAttempt(bool mid, bool returning)
        {
            backtrack = false;
            Mid = mid || returning;
            _supportedLastStep = false;
            _dash = _jump = _ride = _kick = false;
            Deploy(low, Mid);
            Deploy(runway, Mid);
            Deploy(landing, returning);
            if (gate) gate.SetActive(!returning);
            ResetCloud();
        }

        private void ResetCloud()
        {
            if (room != "S3") return;
            // 邻房 Awake 早于平移支撑的 OnEnable。仅记录班次，首个可用物理步再靠岸。
            firstCloud.gameObject.SetActive(_inside && !Mid);
            secondCloud.gameObject.SetActive(_inside && Mid);
            _time = 0;
            _ride = _jump = false;
            _dockPending = true;
        }

        private void FixedUpdate()
        {
            var owner = _content ? _content.owner : null;
            var player = PlayerModule.IsValid ? PlayerModule.Instance.Controller : null;
            var ctx = player ? player.Context : null;
            if (!owner || owner.CurrentRoom != _content.roomId || ctx == null || ctx.Health?.Current <= 0)
            {
                if (_inside) Leave();
                return;
            }
            var flag = player.GetComponent<WindwardFlagActor>()?.Session;
            if (flag == null || !ctx.Skills.TryGet("air-dash", out var power)) return;
            Vector2 p = transform.InverseTransformPoint(player.transform.position);
            if (!_inside || flag != _flag)
            {
                _glider = player.GetComponent<WindpathGlider>();
                if (!_glider) return;
                _devices = _glider.Devices;
                _inside = true;
                if ((room == "S2" || IsRidge || IsCrest) && activeWallRoute != this)
                {
                    activeWallRoute = this;
                    WallRouteChanged?.Invoke();
                }
                _power = power;
                _flag = flag;
                flag.StaticRefillOnly = true;
                _glider.Summit = this;
                if (IsCrest) ResetCrest(owner.ActiveCheckpoint, returnEntry.Contains(p));
                else if (IsRidge) ResetRidge(owner.ActiveCheckpoint, returnEntry.Contains(p));
                else ResetAttempt(owner.ActiveCheckpoint == "windpath." + room.ToLowerInvariant() + ".mid", returnEntry.Contains(p));
            }
            if (ctx.JumpWindow.HasGroundSupport && ctx.Sensors.Ground && !ctx.Sensors.Ground.attachedRigidbody)
                power.RefillUses();
            _ready = power.Query() == EntityUseStatus.Available;
            if (flag.InAction || _first == First.Flag && flag.CanWave) ctx.Input.ConsumeDash();
            if (ctx.Dash.IsActive || _first == First.Dash && !ctx.JumpWindow.HasGroundSupport &&
                _ready && !flag.InAction && ctx.Wall.ProtectionRemaining <= 0)
                flag.ApplyRoomEligibility(true);
            _assist = keyboardAssist && (_first == First.Dash ? _keyboardDash : _devices?.IsKeyboard == true);
            _first = First.None;
            if (room == "S3")
            {
                var cloud = Mid ? secondCloud : firstCloud;
                if (!cloud.IsAvailable)
                {
                    _dockPending = true;
                    return;
                }
                if (_dockPending)
                {
                    cloud.Body.position = transform.TransformPoint(Mid ? new Vector2(26,8.8f) : new Vector2(10,5.8f));
                    cloud.SetVelocity(Vector2.zero);
                    _time = 0;
                    _dockPending = false;
                    return;
                }
                _time = (_time + Time.fixedDeltaTime) % 7;
                float t = Mathf.Clamp01(1 - Mathf.Abs(_time - 4) / 2.5f);
                Vector2 point = Mid ? Vector2.Lerp(new(26,8.8f), new(31,12.8f), t)
                    : Vector2.Lerp(new(10,5.8f), new(17,8.8f), t);
                cloud.SetVelocity(((Vector2)transform.TransformPoint(point) - cloud.Body.position) / Time.fixedDeltaTime);
            }
        }

        private void OnGUI()
        {
            if (!_inside || !_glider) return;
            if (room == "S10" && DrawAscent()) return;
#if UNITY_EDITOR
            string hint = !_power.IsOpen ? "靠近青翼，解锁八向空冲" :
                room == "S2" || IsRidge || IsCrest ? wallHint :
                landing.enabled && (room != "S1" || transform.InverseTransformPoint(_glider.transform.position).x > 29) ? "落到金台" :
                room == "S3" ? (_jump ? "向右按住空格滑翔" : _ride ? "随云升高后向右跳离" :
                    (_time < 1.5f || _time > 6.5f ? "云已靠岸，向右跳上云" : "等云返回")) :
                Mid && _devices != null && !_devices.IsKeyboard ? "蓝台起跳，摇杆右上 + RB 斜冲" :
                Mid ? (keyboardAssist ? "蓝台向右跳，箭头变黄时按 D + 左 Shift 斜冲，F7 关闭辅助" :
                    "W + D + 左 Shift 斜冲，F7 开启辅助") : "向右起跳，左 Shift / RB 水平空冲";
            var style = new GUIStyle(GUI.skin.label) { font = UnityEditor.EditorStyles.label.font,
                alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Clamp(Screen.width / 64, 12, 44) };
            if (room == "S2") style.fontSize = Mathf.Clamp(Screen.width / 52, 12, 48);
            style.normal.textColor = Color.white;
            bool atHatch = room == "S8" && Bank == 4 && transform.InverseTransformPoint(_glider.transform.position).y >= 40;
            var banner = new Rect(0,atHatch ? Screen.height*.6f : 0,Screen.width,style.fontSize*2);
            GUI.Box(banner, GUIContent.none);
            GUI.Label(banner, hint, style);
            var cam = Camera.main;
            if (!cam) return;
            var p = cam.WorldToScreenPoint(_glider.transform.position);
            style.richText = true;
            string wing = !_power.IsOpen ? "" : _power.RemainingUses > 0 ? "◆" : "◇";
            string flag = _flag.RemainingUses > 0 ? "◆" : "◇";
            GUI.Label(new Rect(p.x-55,Screen.height-p.y-style.fontSize*4,110,style.fontSize*2),
                $"<color=#ff8070>{flag}</color> <color=#54f0ff>{wing}</color>", style);
#endif
        }

        // 由同一玩家的滑翔组件在 FSM 结算后、物理模拟前调用。
        internal void AfterMotion(PlayerController player)
        {
            var ctx = player.Context;
            if (ctx == null || ctx.Health?.Current <= 0) return;
            var body = ctx.Motor.Body;
            Vector2 p = transform.InverseTransformPoint(body.position);
            if (!IsCrest && !IsRidge && !Mid && _inside)
            {
                bool supported = runway.isActiveAndEnabled && ctx.Sensors.Ground == runway &&
                    ctx.JumpWindow.HasGroundSupport && Mathf.Abs(body.linearVelocityY) < .5f;
                if (supported && _supportedLastStep)
                {
                    var life = player.GetComponent<WindwardLife>();
                    if (life && life.CanActivateCheckpoint)
                    {
                        life.ActivateCheckpoint(_midCheckpoint);
                        Mid = true;
                        ResetCloud();
                    }
                }
                _supportedLastStep = supported;
            }
            // Reaching the marker opens the bank, but a missed landing still needs assist.
            bool assistUp = _assist && room == "S1" && Mid &&
                p.x >= runway.bounds.center.x - transform.position.x - 1 && p.x <= UpMark.x + 1.4f &&
                p.y >= 4.5f && p.y <= UpMark.y + 2.2f;
            if (room == "S1")
            {
                var cyan = new Color(.28f, .96f, 1);
                var dim = new Color(.52f, .65f, .72f);
                foreach (var part in straightArrow) part.color = Mid ? dim : cyan;
                foreach (var part in upArrow) part.color = !Mid ? dim : assistUp && _ready && !ctx.JumpWindow.HasGroundSupport ? Color.yellow : cyan;
            }
            if (ctx.Dash.IsActive && !_dash)
            {
                var d = new Vector2(System.Math.Sign(ctx.Input.Horizontal), System.Math.Sign(ctx.Input.Vertical));
                bool explicitRight = d == Vector2.right;
                if (d == Vector2.zero) d.x = ctx.Dash.Direction;
                if (assistUp && explicitRight) d.y = 1;
                if (_assist && CrestAssist(p) && ctx.Input.Horizontal < 0 && ctx.Input.Vertical == 0) d.y = 1;
                Direction = d.normalized;
            }
            if ((_dash || ctx.Dash.IsActive) && Direction.x > 0)
            {
                bool Near(float x, float y) => Mathf.Abs(p.x-x) < 1.4f && Mathf.Abs(p.y-y) < 2.2f;
                if (room == "S1" && !Mid && Direction.y == 0 && Near(StraightMark.x, StraightMark.y)) Deploy(runway, true);
                if (room == "S1" && Mid && Direction.y > 0 && Near(UpMark.x, UpMark.y)) Deploy(landing, true);
                if (room == "S2" && Direction.y == 0 && Near(S2Mark.x,S2Mark.y)) Deploy(low, true);
            }
            if (room == "S8" && Bank == 1 && ctx.Dash.IsActive && !_dash && Direction.x < 0)
                Chain = Chain == 0 && Direction.y > 0 ? 1 : Chain == 2 && Direction.y == 0 ? 3 : Chain;
            if (IsRidge) StepRidge(player, p, ctx.Dash.IsActive && !_dash);
            _dash = ctx.Dash.IsActive;
            if (_dash) body.linearVelocity = Direction * 25;
            bool kick = player.CurrentStateId == "wall-jump";
            if (room == "S8" && kick && !_kick && Chain == 3 && ctx.Sensors.LeftWall == leftFace && ctx.ContactWall == -1) Deploy(secondBank, true);
            if (room == "S2" && kick && !_kick)
            {
                if (!Mid && low.enabled && ctx.Sensors.RightWall == rightFace && ctx.ContactWall == 1) Deploy(runway, true);
                if (Mid && ctx.Sensors.LeftWall == leftFace && ctx.ContactWall == -1) Deploy(landing, true);
            }
            _kick = kick;
            if (room == "S3")
            {
                if (_ride && player.CurrentStateId == "jump" && body.linearVelocityY > 4) _jump = true;
                _ride = ctx.Support.Source == (Mid ? secondCloud : firstCloud);
                if (ctx.JumpWindow.HasGroundSupport && player.CurrentStateId != "jump") _jump = false;
                if (_jump && _glider.Flying) Deploy(Mid ? landing : runway, true);
            }
            if (!IsCrest && gate && landing.enabled && ctx.Sensors.Ground == landing) gate.SetActive(false);
            if (room == "S2") UpdateWallRoute(p, ctx.JumpWindow.HasGroundSupport);
        }
    }
}
