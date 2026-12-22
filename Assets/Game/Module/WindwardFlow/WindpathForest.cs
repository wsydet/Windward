using Game.Player;
using Game.WindwardPlayer;
using Game.WindwardWind;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>森林房局部机关。只在玩家所在房间干预墙跳，预载邻房不参与。</summary>
    [DefaultExecutionOrder(-500)]
    public sealed class WindpathForest : MonoBehaviour
    {
        public string room;
        public BoxCollider2D lower, upper, landing, prize;
        public GameObject gate;
        public BoxCollider2D[] bark = new BoxCollider2D[0];
        private readonly float[] _remaining = new float[2];
        private bool _bounced, _flower, _kicked, _wasKick, _rightKick, _quiet;
        private bool _insideBranch, _inReturnLane;
        private WindwardDandelion[] _flowers;
        private WindwardDandelion _plant;
        private WindwardMushroom _spring;

        private void Awake()
        {
            _flowers = GetComponentsInChildren<WindwardDandelion>();
            _spring = GetComponentInChildren<WindwardMushroom>();
            _plant = GetComponentInChildren<WindwardDandelion>();
            if (_spring) _spring.Launched += _ => _bounced = true;
            if (_plant) _plant.Launched += _ => _flower = _bounced;
            ResetAttempt();
        }

        public void ResetAttempt()
        {
            _bounced = _flower = _kicked = _wasKick = _rightKick = _quiet = false;
            for (int i = 0; i < bark.Length; ++i)
            {
                _remaining[i] = 0;
                bark[i].gameObject.SetActive(true);
            }
            Deploy(false);
        }

        private void Deploy(bool open)
        {
            if (gate) gate.SetActive(!open);
            if (!landing) return;
            landing.enabled = open;
            landing.GetComponent<SpriteRenderer>().color = open
                ? new Color(.45f,.87f,.76f) : new Color(.55f,.85f,1,.22f);
        }

        private void OnDisable() => _insideBranch = false;

        private void FixedUpdate()
        {
            var player = PlayerModule.Instance.Controller;
            var ctx = player ? player.Context : null;
            if (ctx == null) { _insideBranch = false; return; }
            Vector3 local = transform.InverseTransformPoint(player.transform.position);
            if (local.x < 0 || local.x >= 42 || local.y < 0 || local.y >= 24)
            {
                _insideBranch = false;
                return;
            }
            // 预载支房可反复进入。落入下层回廊时只复位挑战，不改变玩家运动。
            if (room is "FA" or "FB" or "FC" or "FD")
            {
                bool returning = room != "FC" && local.y < (room == "FB" ? 4f : 4.4f);
                if (!_insideBranch || returning && !_inReturnLane) ResetAttempt();
                _insideBranch = true;
                _inReturnLane = returning;
            }
            foreach (var flower in _flowers)
            {
                var color = flower.LaunchEnabled ? new Color(.45f,.87f,.76f) : Color.gray;
                flower.GetComponent<SpriteRenderer>().color = color;
                flower.transform.GetChild(0).GetComponent<SpriteRenderer>().color = flower.LaunchEnabled ? Color.white : Color.gray;
            }

            var sensors = ctx.Sensors;
            for (int i = 0; i < bark.Length; ++i)
            {
                if (!bark[i].isActiveAndEnabled) continue;
                if (_remaining[i] == 0 && sensors.Ground == bark[i]) _remaining[i] = .65f;
                if (_remaining[i] > 0 && (_remaining[i] -= Time.fixedDeltaTime) <= 0)
                    bark[i].gameObject.SetActive(false);
            }

            bool kick = player.CurrentStateId == "wall-jump";
            bool started = kick && !_wasKick;
            _wasKick = kick;
            if (room == "FD" && started && _flower) _kicked = true;
            if (prize)
            {
                var pickup = prize.GetComponent<Game.WindwardStickers.WindwardStickerPickup>();
                prize.enabled = pickup.Ready && !pickup.Collected && sensors.IsGrounded &&
                    (room == "FB" ? _bounced : _kicked);
            }

            bool allow = room == "FD" && local.y > 5;
            if (room == "F2")
            {
                allow = local.x > 11.45f && local.x < 16.1f;
                if (local.x > 17) Deploy(true);
                if (sensors.IsGrounded && local.y > 10 && local.y < 12) _rightKick = true;
                // 连续蹬墙时状态可以保持 wall-jump，按起跳位置和离墙方向识别每次蹬墙。
                if (kick && ctx.Motor.Body.linearVelocityY > 0)
                {
                    if (local.x > 14 && ctx.Motor.Body.linearVelocityX < 0) _rightKick = true;
                    if (_rightKick && local.x < 13.5f && ctx.Motor.Body.linearVelocityX > 0) Deploy(true);
                }
            }
            else if (room == "F3")
            {
                if (local.x > 28.8f || started && _quiet) Deploy(true);
                else if (landing.enabled && sensors.IsGrounded && local.y < 9 && local.x < 28)
                    Deploy(false);
                sensors.Sample();
                var receiver = player.GetComponent<WindwardWindReceiver>();
                var session = player.GetComponent<WindwardFlagActor>()?.Session;
                var field = session?.SelfField;
                bool atWall = ctx.ContactWall == 1 && sensors.RightWall == upper;
                _quiet = atWall && field && field.IsAlive && field.Strong && field.Direction == 1 &&
                    receiver && receiver.ContactCount >= 2 && receiver.Velocity == 0 &&
                    field.GetComponent<BoxCollider2D>().IsTouching(sensors.Shape);
                allow = _quiet || ctx.ContactWall == 1 && sensors.RightWall == lower;
                if (atWall && !_quiet && receiver && receiver.Velocity <= -8 &&
                    !sensors.IsGrounded && session is { InAction: false })
                    ctx.Motor.Body.linearVelocityX = Mathf.Min(-8, ctx.Motor.Body.linearVelocityX);
            }
            if (ctx.Abilities.TryGet("wall-slide", out var slide)) slide.SetOpen(allow);
            if (ctx.Abilities.TryGet("wall-jump", out var jump)) jump.SetOpen(allow);
        }
    }
}
