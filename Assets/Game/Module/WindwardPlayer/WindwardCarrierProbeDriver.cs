#if UNITY_EDITOR
using Game.Entity;
using UnityEngine;

namespace Game.WindwardPlayer.Editor
{
    // Temporary Play-mode fixture only. Not a production Mantis driver.
    [DefaultExecutionOrder(-1000)]
    public sealed class WindwardCarrierProbeDriver : MonoBehaviour
    {
        public EntityTranslationSupport2D Support;
        public TranslationSupportLaunchTarget2D Launch;
        public EntityMotor2D Sweep;
        public Vector2 Desired;
        public bool Drive, Alternate, DuringLaunch;
        public int Steps;
        public float SubmittedAt;
        public Vector2 Submitted;
        public System.Action BeforeSubmit;

        private void FixedUpdate()
        {
            if (!Drive) return;
            Steps++;
            BeforeSubmit?.Invoke();
            SubmittedAt = Time.fixedTime;
            if (DuringLaunch)
            {
                // The launch target owns Y. Never restore the original request's Y here.
                if (Launch.AllowsHorizontalControl)
                    Launch.TrySetHorizontalVelocity(Desired.x);
            }
            else
                Support.SetVelocity(Alternate ? new Vector2(Steps % 2 == 0 ? 2 : -2, 0) : Desired);
            if (Sweep != null)
            {
                Sweep.BeginStep();
                Sweep.SetSweptDisplacement(Support.Velocity * Time.fixedDeltaTime,
                    Time.fixedDeltaTime, 1 << gameObject.layer, .02f, out _);
                Sweep.ExecuteStep();
            }
            Submitted = Support.Velocity;
        }
    }
}

#endif
