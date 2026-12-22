using Game.Player;
using Game.WindwardPlayer;
namespace Game.WindwardFlow
{
    using Game.Entity;
    using Game.WindwardWind;
    using UnityEngine;

    [DefaultExecutionOrder(-1000)]
    [RequireComponent(typeof(EntityTranslationSupport2D))]
    [RequireComponent(typeof(WindpathFerryLimit))]
    public sealed class WindpathSkiff : MonoBehaviour, IWindwardCarrierWindPolicy
    {
        public BoxCollider2D deck;
        public BoxCollider2D[] guards;
        public SpriteRenderer[] rails;
        public float distance;
        public EntityTranslationSupport2D Support { get; private set; }
        public float WindTarget { get; private set; }
        public bool CancelsPlayerWind => isActiveAndEnabled;

        float protection;

        void Awake()
        {
            Support = GetComponent<EntityTranslationSupport2D>();
            Support.ConfigureMotion(true,1,.025f);
        }

        void FixedUpdate()
        {
            if (!Support.IsAvailable) return;
            // 乘客挥旗时展开护栏，覆盖反冲腾空阶段。风向、是否靠岸均不影响保护。
            var player = PlayerModule.IsValid ? PlayerModule.Instance.Controller : null;
            bool waving = player && player.Context?.Support.Source == Support &&
                player.GetComponent<WindwardFlagActor>()?.Session?.InAction == true;
            protection = waving ? .55f : Mathf.Max(0,protection-Time.fixedDeltaTime);
            foreach (var guard in guards) guard.enabled = protection > 0;
            foreach (var rail in rails) rail.enabled = protection > 0;

            // 踏面上沿接收风场，左右对吹取推力差，不叠加同向风。
            var area = deck.bounds;
            float left = 0, right = 0;
            foreach (var hit in Physics2D.OverlapBoxAll(new Vector2(area.center.x,area.max.y),
                         new Vector2(area.size.x,.05f),0))
            {
                var field = hit.GetComponentInParent<WindwardWindField>();
                if (!field || !field.IsAlive || !field.isActiveAndEnabled) continue;
                float speed = field.Strong ? 7 : 6;
                if (field.Direction < 0) left = Mathf.Max(left,speed);
                else right = Mathf.Max(right,speed);
            }
            WindTarget = right-left;
            float acceleration = WindTarget == 0 ? 14 : 60;
            float speedX = Mathf.MoveTowards(Support.Velocity.x,WindTarget,acceleration*Time.fixedDeltaTime);
            Support.SetVelocity(Vector2.right*speedX);
        }
    }
}
