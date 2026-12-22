#if UNITY_EDITOR
using System.Reflection;
using Game.Entity;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;

internal sealed partial class WindpathLab
{
    private EntityEffectDefinition extraWave;
    private WindpathLightness lightness;
    private EntityEffectHandle waveHandle, lightHandle;
    private float gravityRatio = 1;
    private Rigidbody2D scaledBody;
    private float unscaledGravity;
    private bool HasWave => waveHandle?.IsActive == true;
    private bool IsLight => lightHandle?.IsActive == true;

    private void LoadRingEffects(RoomSpec spec)
    {
        extraWave = AssetDatabase.LoadAssetAtPath<EntityEffectDefinition>(spec.extraWave);
        lightness = AssetDatabase.LoadAssetAtPath<WindpathLightness>(spec.lightness);
        if (!extraWave || !lightness || extraWave.Lifetime != EntityEffectLifetime.Owned ||
            lightness.Lifetime != EntityEffectLifetime.Timed || lightness.Duration <= 0 ||
            extraWave.Kind != EntityEffectKind.Buff || lightness.Kind != EntityEffectKind.Buff)
            throw new System.IO.InvalidDataException("05 需要独立的额外挥旗 Owned 和轻盈 Timed 增益。");
    }

    // 仅在实验场适配正式挥旗会话，次数由 Begin 消耗。
    private const BindingFlags SessionFields = BindingFlags.NonPublic | BindingFlags.Instance;
    private static readonly FieldInfo Spent = typeof(WindwardFlagSession).GetField("_spent", SessionFields);
    private static readonly FieldInfo Uses = typeof(WindwardFlagSession).GetField("_arrivalUses", SessionFields);

    private void GrantRingEffects(WindwardFlagSession session)
    {
        var effects = controller.Context.Effects;
        if (!HasWave)
        {
            waveHandle = effects.ApplyIndependent(extraWave, "windpath/05/ring");
            Spent.SetValue(session, false);
            Uses.SetValue(session, 1);
        }
        lightHandle?.Dispose();
        lightHandle = effects.ApplyIndependent(lightness, "windpath/05/ring");
    }

    private void RestoreRingGravity()
    {
        if (scaledBody) scaledBody.gravityScale = unscaledGravity;
        scaledBody = null;
    }

    private void ClearRingEffects()
    {
        RestoreRingGravity();
        waveHandle?.Dispose();
        lightHandle?.Dispose();
        waveHandle = lightHandle = null;
        gravityRatio = 1;
    }

    private void TickRingEffects(WindwardFlagSession session)
    {
        var ctx = controller.Context;
        // 上一挥尚未收尾时 InAction 仍为真。下一次 Begin 才重新置位。
        if (grounded || session == null || ctx.Health?.Current <= 0 ||
            (session.InAction && (bool)Spent.GetValue(session)))
            ClearRingEffects();

        gravityRatio = 1;
        float elapsed = 0;
        if (IsLight && ctx.Effects.TryGet(lightHandle.ApplicationId, out var view))
        {
            elapsed = (float)view.ElapsedSeconds;
            var body = ctx.Motor.Body;
            // 角色已提交含限速的重力，只缩放本步下落加速度，不改变已有速度。
            if (body.linearVelocityY < 0 && body.gravityScale > 0)
            {
                gravityRatio = Mathf.Clamp01(lightness.gravity.Evaluate(elapsed));
                scaledBody = body;
                unscaledGravity = body.gravityScale;
                body.gravityScale *= gravityRatio;
            }
        }
        readyMark.enabled = HasWave;
        if (readyMark.enabled) readyMark.transform.position = feet + Vector2.up * 2.2f;
        for (int i = 0; i < updraft.Length; i++)
        {
            var streak = updraft[i];
            streak.enabled = IsLight;
            if (!streak.enabled) continue;
            float phase = Mathf.Repeat(elapsed * 4 + i * .37f, 1);
            streak.transform.position = feet + new Vector2((i - 2) * .32f, phase - 1);
            streak.color = new Color(Stream.r, Stream.g, Stream.b, (1 - phase) * (1 - elapsed / lightness.Duration));
        }
    }
}
#endif
