#if UNITY_EDITOR
using System.Reflection;
using Game.Entity;
using System.Collections.Generic;
using Game.WindwardWind;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;

internal sealed partial class WindpathIntegrationLab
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
            throw new System.IO.InvalidDataException("续旗需要独立的额外挥旗 Owned 和轻盈 Timed 增益。");
    }

    // 仅在候选房适配正式挥旗会话，次数由 Begin 消耗。
    private const BindingFlags SessionFields = BindingFlags.NonPublic | BindingFlags.Instance;
    private static readonly FieldInfo Spent = typeof(WindwardFlagSession).GetField("_spent", SessionFields);
    private static readonly FieldInfo Uses = typeof(WindwardFlagSession).GetField("_arrivalUses", SessionFields);

    private void GrantRingEffects(WindwardFlagSession session)
    {
        var effects = controller.Context.Effects;
        if (!HasWave)
        {
            waveHandle = effects.ApplyIndependent(extraWave, "windpath/trial/ring");
            Spent.SetValue(session, false);
            Uses.SetValue(session, 1);
        }
        lightHandle?.Dispose();
        lightHandle = effects.ApplyIndependent(lightness, "windpath/trial/ring");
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
    private float ringRadius;
    private static readonly Color Dormant = new(.48f, .61f, .68f, .58f);
    static Color Quiet => Gold;
    static Color Stream => Cyan;
    int chargedAt;
    private sealed class ChargePoint
    {
        public Vector2 Center;
        public float Radius, Pulse;
        public bool Inside, Taken;
        public SpriteRenderer Core;
        public readonly SpriteRenderer[] Rim = new SpriteRenderer[20];
        public readonly SpriteRenderer[] Sparks = new SpriteRenderer[10];
    }
    private readonly List<ChargePoint> points = new();
    private int collectedRings;
    private bool ringSpent => collectedRings > 0;
    private SpriteRenderer readyMark;
    private AudioSource pickupSound;
    private readonly SpriteRenderer[] updraft = new SpriteRenderer[5];
    private void Recharge(Vector2 center)
    {
        var point = new ChargePoint { Center = center, Radius = ringRadius };
        points.Add(point);
        for (int i = 0; i < point.Rim.Length; i++)
        {
            float angle = i * 18f;
            var rotation = Quaternion.Euler(0, 0, angle);
            Vector2 p = center + (Vector2)(rotation * Vector3.right) * ringRadius;
            point.Rim[i] = Box(p.x, p.y, .075f, .18f, Quiet, 15);
            point.Rim[i].transform.localRotation = rotation;
        }
        point.Core = Box(center.x, center.y, .43f, .43f, Quiet, 16);
        point.Core.transform.localRotation = Quaternion.Euler(0, 0, 45);
        for (int i = 0; i < point.Sparks.Length; i++)
        {
            var spark = Box(center.x, center.y, .22f, .075f, Quiet, 17);
            spark.sortingLayerName = "WW_WorldHints";
            spark.transform.localRotation = Quaternion.Euler(0, 0, 360f * i / point.Sparks.Length);
            spark.enabled = false;
            point.Sparks[i] = spark;
        }

        pickupSound = root.gameObject.AddComponent<AudioSource>();
        pickupSound.playOnAwake = false;
        pickupSound.spatialBlend = 0;
        pickupSound.clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/GameResource/Windward/Stickers/World/se_maoudamashii_system48.mp3");
        readyMark = Box(center.x, center.y, .25f, .25f, Quiet, 16);
        readyMark.sortingLayerName = "WW_WorldHints";
        readyMark.transform.localRotation = point.Core.transform.localRotation;
        readyMark.enabled = false;
        for (int i = 0; i < updraft.Length; i++)
        {
            var streak = Box(0, 0, .055f, .36f, Stream, 17);
            streak.sortingLayerName = "WW_WorldHints";
            streak.enabled = false;
            updraft[i] = streak;
        }
    }
    private void TickRing(WindwardFlagSession session, bool strong)
    {
        var body = controller.Context.Sensors.Shape;
        bool reset = grounded && ringSpent && runway && controller.Context.Sensors.Ground == runway;
        if (reset) collectedRings = chargedAt = 0;
        foreach (var point in points)
        {
            if (reset)
            {
                point.Taken = false;
                point.Core.enabled = true;
                foreach (var part in point.Rim) part.color = Quiet;
            }
            bool inside = body != null && (body.ClosestPoint(point.Center) - point.Center).sqrMagnitude
                <= point.Radius * point.Radius;
            // 第二次起手已消耗次数，但旧风在生成前仍存在。每次实际生成只补一次。
            if (!grounded && inside && !point.Inside && !point.Taken && strong && session.WaveUnlocked &&
                session.GeneratedCount != chargedAt && (bool)Spent.GetValue(session))
            {
                GrantRingEffects(session);
                chargedAt = session.GeneratedCount;
                collectedRings++;
                point.Taken = true;
                point.Core.enabled = false;
                foreach (var part in point.Rim) part.color = Dormant;
                point.Pulse = 1f;
                pickupSound.pitch = 1f + .12f * (collectedRings - 1);
                if (pickupSound.clip) pickupSound.PlayOneShot(pickupSound.clip, .5f);
                Trace.Add($"Recharge {point.Center} wave={chargedAt} total={collectedRings}");
            }
            point.Inside = inside;
            if (point.Pulse <= 0) continue;
            point.Pulse = reset ? 0 : Mathf.Max(0, point.Pulse - Time.fixedDeltaTime / .34f);
            foreach (var spark in point.Sparks)
            {
                spark.enabled = point.Pulse > 0;
                spark.color = new Color(1, .93f, .6f, point.Pulse);
                spark.transform.localPosition = (Vector3)point.Center + spark.transform.right *
                    (point.Radius + 1.2f * (1 - point.Pulse * point.Pulse));
            }
        }
    }

    private void ClearCanopy()
    {
        points.Clear();
        ClearRingEffects();
        System.Array.Clear(updraft, 0, updraft.Length);
        collectedRings = chargedAt = 0;
        readyMark = null;
        pickupSound = null;
    }
}
#endif

