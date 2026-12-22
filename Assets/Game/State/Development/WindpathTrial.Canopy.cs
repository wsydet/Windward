#if UNITY_EDITOR
using System.Reflection;
using Game.Entity;
using System.Collections.Generic;
using Game.WindwardWind;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;

internal sealed partial class WindpathTrial
{
    private EntityEffectDefinition extraWave;
    private EntityEffectHandle waveHandle;
    private Rigidbody2D scaledBody;
    private float unscaledGravity;
    private bool HasWave => waveHandle?.IsActive == true;

    private void LoadRingEffects(RoomSpec spec)
    {
        extraWave = AssetDatabase.LoadAssetAtPath<EntityEffectDefinition>(spec.extraWave);
        if (!extraWave || extraWave.Lifetime != EntityEffectLifetime.Owned || extraWave.Kind != EntityEffectKind.Buff)
            throw new System.IO.InvalidDataException("续旗需要 Owned 增益。");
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
        waveHandle = null;
    }

    private void TickRingEffects(WindwardFlagSession session)
    {
        var ctx = controller.Context;
        // 上一挥尚未收尾时 InAction 仍为真。下一次 Begin 才重新置位。
        if (grounded || session == null || ctx.Health?.Current <= 0 ||
            (session.InAction && (bool)Spent.GetValue(session)))
            ClearRingEffects();

    }
    private float ringRadius;
    private WindwardWindField ambient;
    private Rect windArea;
    private int windSign;
    private List<SpriteRenderer> leaves => outlet.Leaves;
    private List<float> anchors => outlet.Anchors;
    private static readonly Color Dormant = new(.48f, .61f, .68f, .58f);
    private bool hasRelay;
    private Vector2 wheel;
    private int intakeSign, chargedAt;
    private readonly List<SpriteRenderer> circuit = new();
    private readonly List<SpriteRenderer> blades = new();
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

    private AudioSource pickupSound;


    private void StartWind()
    {
        var source = new GameObject("Relay outlet");
        source.transform.SetParent(root, false);
        source.transform.localPosition = windArea.center;
        var shape = source.AddComponent<BoxCollider2D>();
        shape.isTrigger = true;
        shape.size = windArea.size;
        ambient = source.AddComponent<WindwardWindField>();
        outlet.Field = ambient;
        outlet.Area = windArea;
        ambient.Initialize(windSign, 1.5f);
    }

    private void DrawSource(Rect area, int dir)
    {
        windArea = area;
        windSign = dir;
        Box(area.center.x, area.center.y, area.width, area.height, new Color(.16f,.72f,.96f,.11f), -24);
        foreach (float edge in new[] { area.xMin, area.xMax })
            Box(edge, area.center.y, .04f, area.height, new Color(.58f,.9f,1f,.48f), -21);
        // 边界双折标固定指向原始风向；内部叶片另按局部合成结果漂移。
        float start = dir > 0 ? area.xMin : area.xMax;
        for (float y = area.yMin + .8f; y < area.yMax; y += 2f)
            RelayChevron(new Vector2(start + dir * .4f, y), dir, Stream);
        for (float y = area.yMin + .42f; y < area.yMax; y += .83f)
        for (float x = area.xMin + .3f + Mathf.Repeat(y, 1.1f); x < area.xMax; x += 1.5f)
        {
            var leaf = Box(x, y, .32f, .085f, Stream, -20);
            leaf.enabled = !hasRelay;
            leaves.Add(leaf);
            anchors.Add(x);
        }
    }

    private void RelayChevron(Vector2 p, int dir, Color color)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            var strip = Box(p.x, p.y + side * .12f, .45f, .09f, color, 13);
            strip.transform.localRotation = Quaternion.Euler(0, 0, -side * dir * 34f);
            if (hasRelay) circuit.Add(strip);
        }
    }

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
    }

    private int relayStart;
    private void DeployRelay(int generated)
    {
        relayStart = generated;
        foreach (var point in points)
        {
            point.Core.enabled = false;
            foreach (var part in point.Rim) part.enabled = false;
            foreach (var spark in point.Sparks) spark.enabled = false;
        }
        points.Clear();
        Relay(wheel, -1, windArea, 1);
    }

    private void Relay(Vector2 center, int dir, Rect output, int outputDir)
    {
        hasRelay = true;
        wheel = center;
        intakeSign = dir;
        DrawSource(output, outputDir);
        float nozzle = outputDir > 0 ? output.xMin : output.xMax;
        circuit.Add(Box((center.x + nozzle) / 2, center.y, Mathf.Abs(nozzle - center.x), .07f, Dormant, -15));
        circuit.Add(Box(nozzle, output.center.y, .14f, output.height, Dormant, 11));
        RelayChevron(center - Vector2.right * (dir * 1.45f), dir, Dormant);
        for (int i = 0; i < 3; i++)
        {
            var vane = Box(center.x, center.y, 1.95f, .19f, Dormant, 14);
            vane.transform.localRotation = Quaternion.Euler(0, 0, i * 60);
            blades.Add(vane);
            circuit.Add(vane);
        }
        Box(center.x, center.y, .4f, .4f, Quiet, 15);
        foreach (var part in circuit) part.color = Dormant;
    }

    private void TickRing(WindwardFlagSession session, bool strong)
    {
        var body = controller.Context.Sensors.Shape;
        bool reset = grounded && ringSpent && runway && controller.Context.Sensors.Ground == runway;
        if (room == 13 && grounded && ringSpent && !landing.enabled) reset = true;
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

    private void TickCanopy(WindwardFlagSession session, WindwardWindField field, bool valid, bool strong)
    {
        if (points.Count > 0 && player) TickRing(session, strong);
        if (points.Count > 0 && player) TickRingEffects(session);
        if (room == 14 && ringSpent) ExtendBlue();
        if (room == 13 && ringSpent && session != null && session.GeneratedCount > chargedAt && !grounded)
            SetLanding(true);
        if (hasRelay)
        {
            Rect intake = SpanAt(wheel.y);
            bool on = feet.y >= checkpoint.Value.y - .2f && valid && session.GeneratedCount != relayStart && field.Direction == intakeSign &&
                      intake.width > 0 && wheel.x >= intake.xMin && wheel.x <= intake.xMax;
            if (ambient && (!on || (strong && !ambient.Strong)))
            {
                ambient.Expire();
                ambient = null;
            }
            if (on && !ambient) { StartWind(); SetLanding(true); }
            if (on && !strong && ambient.Strong) ambient.Weaken();
            foreach (var part in circuit) part.color = !on ? Dormant : strong ? Quiet : Stream;
            foreach (var leaf in leaves) leaf.enabled = on;
            if (on)
                foreach (var blade in blades) blade.transform.Rotate(0, 0, intakeSign * (strong ? 200f : 125f) * Time.fixedDeltaTime);
        }
        if (!ambient) return;
        Drift(outlet, valid && field.Direction != windSign, strong);
    }

    private readonly Current outlet = new();
    private void ClearCanopy()
    {
        if (ambient) ambient.Expire();
        ambient = null;
        leaves.Clear();
        anchors.Clear();
        blades.Clear();
        circuit.Clear();
        hasRelay = false;
        points.Clear();
        flying = false;
        if (hanging) Destroy(hanging);
        ClearRingEffects();

        collectedRings = chargedAt = 0;

        pickupSound = null;
    }
    Vector2 pendingRing;
    SpriteRenderer blueBar;
    void ExtendBlue() => runway.enabled = blueBar.enabled = true;

    bool flying;
    bool Flag => actor.Session?.RemainingUses > 0;
    static readonly Color Dim = new Color32(92,108,132,255);
    readonly SpriteRenderer[] badges = new SpriteRenderer[2];
    readonly SpriteRenderer[] silk = new SpriteRenderer[21];

    void SetupGlide()
    {
        pose = player.GetComponentInChildren<SpriteRenderer>();
        var sheet = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/GameResource/Player/Windward/Sheets/jump6.png");
        hanging = Sprite.Create(sheet,new Rect(224,0,21,26),new Vector2(16f/21,.5f),10);
        previousPose = null;
        for (int i=0;i<silk.Length;i++) silk[i]=Box(0,0,.1f,.1f,Color.red,80);
        for (int i=0;i<badges.Length;i++) badges[i]=Box(0,0,.1f,.1f,Dim,90+i);
    }

    void Glide(Rigidbody2D body,bool held)
    {
        if (room is 27 or 28 && CrestLift(body,held)) return;
        flying = (!Summit || !dashing) && held && !grounded && actor.Session is { InAction: false } && body.linearVelocityY <= 0;
        if (!flying) return;
        if (room == 13) ExtendBlue();
        scaledBody = body;
        unscaledGravity = body.gravityScale;
        body.gravityScale = 0;
        body.linearVelocityY = -2.5f;
    }

    SpriteRenderer pose;
    Sprite hanging, previousPose;
    void DrawGlider()
    {
        if (flying)
        {
            if (pose.sprite != hanging) previousPose = pose.sprite;
            pose.sprite = hanging;
        }
        else if (pose.sprite == hanging) pose.sprite = previousPose;
        foreach (var panel in silk) panel.enabled = flying;
        if (!flying) return;
        float bob = .07f*Mathf.Sin(Time.time*7);
        void Piece(int index,float x,float y,float w,float h,float angle,Color tint)
        {
            var part = silk[index];
            part.transform.position = player.position + new Vector3(x,y);
            part.transform.localScale = new Vector3(w,h,1);
            part.transform.rotation = Quaternion.Euler(0,0,angle);
            part.color = tint;
        }
        for (int i=-9;i<=9;i++)
        {
            float x = i*.18f;
            float y = 2.12f+bob-.22f*x*x+.05f*Mathf.Sin(Time.time*9+x*3);
            Piece(i+9,x,y,.23f,.56f-i*i*.003f,0,i%5==0 ? new Color(1,.46f,.25f) : new Color(.96f,.12f,.16f));
        }
        for (int i=0;i<2;i++)
        {
            int side = i*2-1;
            Piece(19+i,side*.83f,.99f+bob*.5f,.065f,1.83f+bob,-side*43,TrialGold);
        }
    }

    void LateUpdate()
    {
        if (!ready || !(InCanopy || Summit)) return;
        DrawGlider();
        if (Summit) DrawWing();
        void Mark(int i,float x,float y,float w,float h,float angle,Color c)
        {
            var mark = badges[i];
            mark.transform.position = player.position + new Vector3(x,y+(flying && i<4 ? 1.65f : 0));
            mark.transform.rotation = Quaternion.Euler(0,0,angle);
            mark.transform.localScale = new Vector3(w,h,1);
            mark.color = c;
        }
        Color red = Summit && Time.time < flagFlash ? Color.white : !Flag ? Dim : new Color(1,.25f,.24f);
        Mark(0,-.2f,1.45f,.08f,.82f,0,red);
        Mark(1,Flag ? -.62f : -.33f,1.6f,Flag ? .84f : .23f,.5f,0,red);
        if (flying)
        {
            Mark(0,-.42f,1.45f,.62f,.62f,45,Dim);
            Mark(1,-.42f,1.45f,.43f,.43f,45,Summit && Time.time < flagFlash ? Color.white : Flag ? TrialGold : Color.black);
        }
    }
}
#endif
