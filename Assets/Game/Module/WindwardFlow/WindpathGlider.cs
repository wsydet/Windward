using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;

namespace Game.WindwardFlow
{
    [DefaultExecutionOrder(1000)]
    public sealed class WindpathGlider : MonoBehaviour
    {
        public bool Flying { get; private set; }
        internal WindpathSummit Summit;
        PlayerController player;
        WindwardFlagActor actor;

        void Awake()
        {
            player = GetComponent<PlayerController>();
            actor = GetComponent<WindwardFlagActor>();
        }

        // All preloaded summit rooms share the active player detector.
        internal WindpathDeviceListener Devices { get; private set; }

        void OnEnable()
        {
            Devices ??= new WindpathDeviceListener(transform);
            Devices.Enable();
        }

        void OnDisable()
        {
            Devices?.Disable();
            Flying = false;
        }

        void FixedUpdate()
        {
            if (Summit) Summit.AfterMotion(player);
            ApplyGlide();
            if (Summit) Summit.AfterGlide(player);
        }

        private void ApplyGlide()
        {
            Flying = false;
            var ctx = player.Context;
            if (ctx == null || ctx.Dash.IsActive || ctx.Health?.Current <= 0 || ctx.JumpWindow.HasGroundSupport ||
                !ctx.Input.JumpHeld || actor.Session is not { InAction: false }) return;
            var body = ctx.Motor.Body;
            if (!body.simulated || body.linearVelocityY > 0) return;
            Flying = true;
            // Cancel this physics step's gravity without changing the motor's gravity scale.
            body.linearVelocityY = -2.5f - Physics2D.gravity.y * body.gravityScale * Time.fixedDeltaTime;
        }
    }
}

