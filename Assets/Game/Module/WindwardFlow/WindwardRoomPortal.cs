using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class WindwardRoomPortal : MonoBehaviour
    {
        public WindwardRoomContent content;
        public string portKey;
        public WindwardRoomSide side;
        public Vector2 anchor;
        public bool constrainAperture;
        public bool requireWholeBodyCrossing;
        public float apertureMin, apertureMax;
        private float _landingRise;

        // Only the well exits onto a raised one-way hatch. Keep the actual seam
        // and ability gate at the anchor, and observe the last half of the jump.
        internal void RequireRaisedLanding(float rise)
        {
            _landingRise = rise;
            GetComponent<BoxCollider2D>().offset = Vector2.up * rise;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (player?.Context == null || content == null || content.owner == null) return;
            var p = player.Context.Motor.Position;
            if (constrainAperture)
            {
                var bounds = player.Context.Sensors.Shape.bounds;
                bool vertical = side is WindwardRoomSide.Left or WindwardRoomSide.Right;
                if ((vertical ? bounds.min.y : bounds.min.x) < apertureMin - .01f ||
                    (vertical ? bounds.max.y : bounds.max.x) > apertureMax + .01f) return;
            }
            bool crossed = side switch { WindwardRoomSide.Right => p.x > anchor.x + .02f,
                WindwardRoomSide.Left => p.x < anchor.x - .02f, WindwardRoomSide.Top => p.y > anchor.y + .02f,
                _ => p.y < anchor.y - .02f };
            if (requireWholeBodyCrossing)
            {
                var body = player.Context.Sensors.Shape.bounds;
                crossed = side switch { WindwardRoomSide.Right => body.min.x > anchor.x + .02f,
                    WindwardRoomSide.Left => body.max.x < anchor.x - .02f, WindwardRoomSide.Top => body.min.y > anchor.y + .02f,
                    _ => body.max.y < anchor.y - .02f };
            }
            if (crossed && _landingRise > 0 && player.Context.Sensors.Shape.bounds.min.y < anchor.y + _landingRise)
                return;
            if (crossed) content.owner.Cross(content, portKey, player);
        }
    }
}
