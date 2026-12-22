using Game.Player;
using Game.WindwardPlayer;
using Game.WindwardWind;
using UnityEngine;

namespace Game.WindwardFlow
{
    [DefaultExecutionOrder(1100)]
    public sealed class WindpathCanopy : MonoBehaviour
    {
        public Transform ring, wheel, safety;
        public float radius;
        public GameObject runway, landing;
        public BoxCollider2D outlet;
        public bool Charged { get; private set; }
        public bool Blowing => jet && jet.IsAlive;

        WindwardRoomContent room;
        WindwardWindField jet;
        bool inside, saved;
        int generated;

        void Awake()
        {
            room = GetComponentInParent<WindwardRoomContent>();
            runway.SetActive(false);
            landing.SetActive(false);
        }

        void OnDisable() => StopWind();

        void StopWind()
        {
            if (jet) jet.Expire();
            jet = null;
        }

        void FixedUpdate()
        {
            var player = PlayerModule.IsValid ? PlayerModule.Instance.Controller : null;
            if (!room || !room.owner || room.owner.CurrentRoom != room.roomId || !player ||
                player.Context == null || player.Context.Health?.Current <= 0)
            {
                StopWind();
                inside = Charged = saved = false;
                return;
            }
            var session = player.GetComponent<WindwardFlagActor>()?.Session;
            var glide = player.GetComponent<WindpathGlider>();
            if (session == null || !glide || !glide.enabled) return;
            var ctx = player.Context;
            bool grounded = ctx.JumpWindow.HasGroundSupport;
            bool checkpoint = room.owner.ActiveCheckpoint == (wheel ? "windpath.f9" : "windpath.f8");
            if (checkpoint && !saved)
            {
                saved = true;
                runway.SetActive(true);
                if (wheel) generated = session.GeneratedCount;
            }
            if (!wheel && glide.Flying) runway.SetActive(true);
            if (grounded && !landing.activeSelf && (!wheel || !saved)) Charged = false;
            bool visible = wheel ? !saved : saved;
            ring.gameObject.SetActive(visible && !Charged);
            var shape = ctx.Sensors.Shape;
            Vector2 center = ring.position;
            bool hit = (shape.ClosestPoint(center) - center).sqrMagnitude <= radius * radius;
            if (visible && hit && !inside && !Charged && session.TryRechargeFromStrongWind())
            {
                generated = session.GeneratedCount;
                Charged = true;
                ring.gameObject.SetActive(false);
                if (wheel) runway.SetActive(true);
            }
            inside = hit;
            if (!wheel)
            {
                if (Charged && !grounded && session.GeneratedCount > generated) landing.SetActive(true);
                return;
            }

            var field = session.SelfField;
            if (!saved || shape.bounds.min.y < safety.position.y - .2f || !field || !field.IsAlive ||
                !field.isActiveAndEnabled || session.GeneratedCount <= generated || field.Direction != -1 ||
                !field.GetComponent<BoxCollider2D>().OverlapPoint(wheel.position))
            {
                StopWind();
                return;
            }
            if (!jet || !jet.IsAlive || field.Strong && !jet.Strong)
            {
                StopWind();
                var source = new GameObject("Relay outlet");
                source.transform.SetParent(transform, true);
                source.transform.position = outlet.transform.TransformPoint(outlet.offset);
                var box = source.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = Vector2.Scale(outlet.size, outlet.transform.lossyScale);
                jet = source.AddComponent<WindwardWindField>();
                jet.Initialize(1, 1.5f);
                landing.SetActive(true);
            }
            if (!field.Strong) jet.Weaken();
            wheel.Rotate(0, 0, -(field.Strong ? 200f : 125f) * Time.fixedDeltaTime);
        }
    }
}
