#if UNITY_EDITOR
using System.Collections.Generic;
using Game.WindwardPlayer;
using Game.WindwardWind;
using UnityEngine;

internal sealed partial class WindpathLab : MonoBehaviour
{
    // 六房每房至多一个环境风源。机关与固定风共用接触、撤销和表现。
    private WindwardWindField ambient;
    internal bool suppressOutlet;
    private WindwardWindField clippedSource;
    private readonly List<Rect> spans = new();
    private readonly List<WindwardWindField> extraBands = new();
    private Rect windArea;
    private int windSign;
    private readonly List<SpriteRenderer> leaves = new();
    private readonly List<float> anchors = new();
    private static readonly Color Stream = new(.38f, .94f, 1f, .85f);
    private static readonly Color Quiet = new(1f, .92f, .56f, .95f);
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
    private SpriteRenderer readyMark;
    private AudioSource pickupSound;
    private readonly SpriteRenderer[] updraft = new SpriteRenderer[5];

    private void Wind(Rect area, int dir)
    {
        DrawSource(area, dir);
        StartWind();
    }

    private void StartWind()
    {
        var source = new GameObject(hasRelay ? "Relay outlet" : "Natural current");
        source.transform.SetParent(root, false);
        source.transform.localPosition = windArea.center;
        var shape = source.AddComponent<BoxCollider2D>();
        shape.isTrigger = true;
        shape.size = windArea.size;
        ambient = source.AddComponent<WindwardWindField>();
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
            Chevron(new Vector2(start + dir * .4f, y), dir, Stream);
        for (float y = area.yMin + .42f; y < area.yMax; y += .83f)
        for (float x = area.xMin + .3f + Mathf.Repeat(y, 1.1f); x < area.xMax; x += 1.5f)
        {
            var leaf = Box(x, y, .32f, .085f, Stream, -20);
            leaf.enabled = !hasRelay;
            leaves.Add(leaf);
            anchors.Add(x);
        }
    }

    private void Chevron(Vector2 p, int dir, Color color)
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
        if (readyMark) return;
        pickupSound = root.gameObject.AddComponent<AudioSource>();
        pickupSound.playOnAwake = false;
        pickupSound.spatialBlend = 0;
        pickupSound.clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/GameResource/Windward/Stickers/World/se_maoudamashii_system48.mp3");
        readyMark = Box(center.x, center.y, .25f, .25f, Quiet, 16);
        readyMark.sortingLayerName = "WW_WorldHints";
        readyMark.transform.localRotation = point.Core.transform.localRotation;
        readyMark.enabled = false;
        if (room == 5)
            for (int i = 0; i < updraft.Length; i++)
            {
                var streak = Box(0, 0, .055f, .36f, Stream, 17);
                streak.sortingLayerName = "WW_WorldHints";
                streak.enabled = false;
                updraft[i] = streak;
            }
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
        Chevron(center - Vector2.right * (dir * 1.45f), dir, Dormant);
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

    // 只在生成当步裁切实验场的个人风。水平投影从角色中心算起，
    // 避免近身墙完全落在角色与风框的起始间隙中而被跳过。
    private void ClipPersonalWind(WindwardFlagSession session, WindwardWindField source)
    {
        clippedSource = source;
        spans.Clear();
        extraBands.Clear();
        var shape = source.GetComponent<BoxCollider2D>();
        var center = (Vector2)source.transform.position + shape.offset;
        var area = new Rect(center - shape.size * .5f, shape.size);
        int dir = source.Direction;
        float origin = center.x - dir * session.Tuning.Offset.x;
        var blockers = new List<Rect>();
        foreach (Transform child in root)
        {
            if (child == player || !child.TryGetComponent<BoxCollider2D>(out var obstacle) ||
                !obstacle.enabled || obstacle.isTrigger || obstacle.usedByEffector) continue;
            blockers.Add(new Rect((Vector2)child.position + obstacle.offset - obstacle.size * .5f, obstacle.size));
        }
        SplitWind(area, origin, dir, blockers, spans);
        if (spans.Count == 0)
        {
            // 保留会话持有的资源及后坐、回弹，只移除不可达的触发与表现。
            shape.enabled = false;
            source.GetComponent<SpriteRenderer>().enabled = false;
            source.GetComponent<WindwardFieldPresentation>().enabled = false;
            return;
        }
        for (int i = 0; i < spans.Count; i++)
        {
            var band = source;
            if (i > 0)
            {
                // 子片随原风同步失效，沿用同一动画和合成规则。
                band = Instantiate(session.Tuning.Field, source.transform);
                band.Initialize(dir, session.Tuning.WeakLifetime);
                extraBands.Add(band);
            }
            band.transform.position = spans[i].center;
            var box = band.GetComponent<BoxCollider2D>();
            box.offset = Vector2.zero;
            box.size = spans[i].size;
            band.GetComponent<SpriteRenderer>().size = box.size;
        }
    }

    internal static void SplitWind(Rect area, float origin, int dir, List<Rect> blockers, List<Rect> result)
    {
        var cuts = new List<float> { area.yMin, area.yMax };
        foreach (var b in blockers)
        {
            if (b.yMin > area.yMin && b.yMin < area.yMax) cuts.Add(b.yMin);
            if (b.yMax > area.yMin && b.yMax < area.yMax) cuts.Add(b.yMax);
        }
        cuts.Sort();
        for (int i = 1; i < cuts.Count; i++)
        {
            float low = cuts[i-1], high = cuts[i];
            if (high - low < .001f) continue;
            float left = area.xMin, right = area.xMax;
            foreach (var b in blockers)
            {
                if (b.yMin >= high || b.yMax <= low) continue;
                if (dir > 0 && b.xMax > origin) right = Mathf.Min(right, b.xMin);
                if (dir < 0 && b.xMin < origin) left = Mathf.Max(left, b.xMax);
            }
            if (right - left < .001f) continue;
            int last = result.Count - 1;
            if (last >= 0 && result[last].xMin == left && Mathf.Approximately(result[last].xMax, right)
                && Mathf.Approximately(result[last].yMax, low))
                result[last] = Rect.MinMaxRect(left, result[last].yMin, right, high);
            else result.Add(Rect.MinMaxRect(left, low, right, high));
        }
    }

    private Rect SpanAt(float y)
    {
        foreach (var span in spans)
            if (y >= span.yMin && y <= span.yMax) return span;
        return default;
    }

    private void TickWind()
    {
        var session = player ? player.GetComponent<WindwardFlagActor>()?.Session : null;
        var field = session?.SelfField;
        bool valid = field && field.IsAlive && field.isActiveAndEnabled;
        bool strong = valid && field.Strong;
        if (valid && clippedSource != field) ClipPersonalWind(session, field);
        if (valid && !strong)
            foreach (var band in extraBands)
                if (band && band.Strong) band.Weaken();
        if (points.Count > 0 && player) TickRing(session, strong);
        if (room == 5 && player) TickRingEffects(session);
        if (hasRelay)
        {
            Rect intake = SpanAt(wheel.y);
            bool on = !suppressOutlet && valid && field.Direction == intakeSign &&
                      intake.width > 0 && wheel.x >= intake.xMin && wheel.x <= intake.xMax;
            if (ambient && (!on || (strong && !ambient.Strong)))
            {
                ambient.Expire();
                ambient = null;
            }
            if (on && !ambient) StartWind();
            if (on && !strong && ambient.Strong) ambient.Weaken();
            foreach (var part in circuit) part.color = !on ? Dormant : strong ? Quiet : Stream;
            foreach (var leaf in leaves) leaf.enabled = on;
            if (on)
                foreach (var blade in blades) blade.transform.Rotate(0, 0, intakeSign * (strong ? 200f : 125f) * Time.fixedDeltaTime);
        }
        if (!ambient) return;
        // 固定分段内循环，避免抵消时叶片全挤到重叠区边界。
        for (int i = 0; i < leaves.Count; i++)
        {
            var leaf = leaves[i];
            Vector3 p = leaf.transform.localPosition;
            float anchor = anchors[i];
            float left = Mathf.Max(windArea.xMin, anchor - .75f);
            float right = Mathf.Min(windArea.xMax, anchor + .75f);
            Rect span = SpanAt(p.y);
            bool opposingRow = valid && field.Direction != windSign && span.width > 0;
            bool opposite = opposingRow && anchor >= span.xMin && anchor <= span.xMax;
            if (opposingRow)
            {
                if (anchor < span.xMin) right = Mathf.Min(right, span.xMin);
                else if (anchor > span.xMax) left = Mathf.Max(left, span.xMax);
                else
                {
                    left = Mathf.Max(left, span.xMin);
                    right = Mathf.Min(right, span.xMax);
                }
            }
            float ratio = (ambient.Strong ? 1f : 5f/8f) - (opposite ? (strong ? 1f : 5f/8f) : 0);
            float step = ratio * windSign * Time.fixedDeltaTime * 2.6f;
            p.x = ratio == 0 || right - left < .01f ? anchor : left + Mathf.Repeat(p.x - left + step, right - left);
            leaf.transform.localPosition = p;
            leaf.color = ratio == 0 ? Quiet : Stream;
            leaf.transform.localRotation = Quaternion.Euler(0, 0, ratio == 0 ? 90f : windSign * 15f);
        }
    }

    private void ClearWind()
    {
        if (ambient) ambient.Expire();
        ambient = null;
        clippedSource = null;
        spans.Clear();
        extraBands.Clear();
        leaves.Clear();
        anchors.Clear();
        blades.Clear();
        circuit.Clear();
        hasRelay = false;
        points.Clear();
        ClearRingEffects();
        System.Array.Clear(updraft, 0, updraft.Length);
        collectedRings = chargedAt = 0;
        readyMark = null;
        pickupSound = null;
    }
}
#endif


