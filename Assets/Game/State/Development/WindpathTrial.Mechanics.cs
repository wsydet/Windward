#if UNITY_EDITOR
using System.Collections.Generic;
using Game.Player;
using Game.WindwardPlayer;
using Game.WindwardWind;
using UnityEngine;

internal sealed partial class WindpathTrial : MonoBehaviour
{
    private WindwardWindField clippedSource;
    private readonly List<Rect> spans = new();
    private readonly List<WindwardWindField> extraBands = new();

    private sealed class Current
    {
        public WindwardWindField Field;
        public Rect Area;
        public readonly List<SpriteRenderer> Leaves = new();
        public readonly List<float> Anchors = new();
    }
    private readonly List<Current> currents = new();
    private static readonly Color Stream = new(.38f, .94f, 1f, .85f);
    private static readonly Color Quiet = new(1f, .92f, .56f, .95f);

    private void Wind(Rect area, int dir)
    {
        var source = new GameObject("Natural current");
        source.transform.SetParent(root, false);
        source.transform.localPosition = area.center;
        var shape = source.AddComponent<BoxCollider2D>();
        shape.isTrigger = true;
        shape.size = area.size;
        var current = new Current { Field = source.AddComponent<WindwardWindField>(), Area = area };
        current.Field.Initialize(dir, 1.5f);
        currents.Add(current);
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
            current.Leaves.Add(leaf);
            current.Anchors.Add(x);
        }
    }

    private void Chevron(Vector2 p, int dir, Color color)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            var strip = Box(p.x, p.y + side * .12f, .45f, .09f, color, 13);
            strip.transform.localRotation = Quaternion.Euler(0, 0, -side * dir * 34f);
        }
    }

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

        if (InCanopy) TickCanopy(session, field, valid, strong);
        foreach (var current in currents)
            Drift(current, valid && field.Direction != current.Field.Direction, strong);
    }

    private void Drift(Current current, bool opposing, bool strong)
    {
        var windArea = current.Area;
        int windSign = current.Field.Direction;
        var leaves = current.Leaves;
        var anchors = current.Anchors;
        // 固定分段内循环，避免抵消时叶片全挤到重叠区边界。
        for (int i = 0; i < leaves.Count; i++)
        {
            var leaf = leaves[i];
            Vector3 p = leaf.transform.localPosition;
            float anchor = anchors[i];
            float left = Mathf.Max(windArea.xMin, anchor - .75f);
            float right = Mathf.Min(windArea.xMax, anchor + .75f);
            Rect span = SpanAt(p.y);
            bool opposingRow = opposing && span.width > 0;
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
            float ratio = (current == outlet && !ambient.Strong ? 5f/8f : 1f) - (opposite ? (strong ? 1f : 5f/8f) : 0);
            float step = ratio * windSign * Time.fixedDeltaTime * 2.6f;
            p.x = ratio == 0 || right - left < .01f ? anchor : left + Mathf.Repeat(p.x - left + step, right - left);
            leaf.transform.localPosition = p;
            leaf.color = ratio == 0 ? Quiet : Stream;
            leaf.transform.localRotation = Quaternion.Euler(0, 0, ratio == 0 ? 90f : windSign * 15f);
        }
    }


    private bool cancelledAtWall, canDeploy;
    private readonly List<SpriteRenderer> wallMarks = new();
    private AudioSource deployment;

    private bool OpposedAtBody(Collider2D body, int requiredDirection = 0)
    {
        bool Touches(WindwardWindField f) => f && f.isActiveAndEnabled && f.IsAlive && f.Strong &&
            f.GetComponent<BoxCollider2D>().IsTouching(body);

        var personal = actor.Session?.SelfField;
        if (!personal || personal != clippedSource || !personal.IsAlive || !personal.Strong ||
            receiver.ContactCount < 2 || receiver.Velocity != 0 ||
            (requiredDirection != 0 && personal.Direction != requiredDirection)) return false;
        foreach (var current in currents)
        {
            if (current.Field.Direction == personal.Direction || !Touches(current.Field)) continue;
            if (Touches(personal)) return true;
            foreach (var band in extraBands)
                if (Touches(band)) return true;
        }
        return false;
    }

    private int CheckWall(PlayerContext ctx)
    {
        if (room != 5) return 0;
        ctx.Sensors.Sample();
        int side = ctx.ContactWall;
        var wall = ctx.Sensors.RightWall;
        cancelledAtWall = side == 1 && wall == climbingWall && OpposedAtBody(ctx.Sensors.Shape, 1);
        canDeploy = cancelledAtWall && controller.CurrentStateId != "wall-jump";
        bool allowed = cancelledAtWall || (side == 1 && wall == lowerWall);
        if (ctx.Abilities.TryGet("wall-slide", out var slide)) slide.SetOpen(allowed);
        if (ctx.Abilities.TryGet("wall-jump", out var jump)) jump.SetOpen(allowed);
        return side == 1 && wall == climbingWall && receiver.Velocity <= -8f &&
               !ctx.Sensors.IsGrounded ? side : 0;
    }

    private void FinishWall(PlayerContext ctx)
    {
        if (room != 5) return;
        if (!deployment)
        {
            deployment = root.gameObject.AddComponent<AudioSource>();
            deployment.playOnAwake = false;
            deployment.clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(
                "Assets/GameResource/Windward/Stickers/World/se_maoudamashii_system48.mp3");
            foreach (var wall in new Collider2D[] { lowerWall, climbingWall })
            {
                var b = wall.bounds;
                for (float y = b.min.y + .25f; y < b.max.y; y += .46f)
                {
                    var mark = Box(b.min.x + .13f, y, .32f, .09f, Quiet, 12);
                    if (wall == climbingWall) wallMarks.Add(mark);
                }
            }
        }
        foreach (var mark in wallMarks)
        {
            mark.color = cancelledAtWall ? Quiet : Stream;
            mark.transform.localRotation = Quaternion.Euler(0, 0, cancelledAtWall ? 0 : 45);
        }
        if (canDeploy && controller.CurrentStateId == "wall-jump" && !landing.enabled)
        {
            SetLanding(true);
            if (deployment.clip) deployment.Play();
            Trace.Add("Deploy " + feet);
        }
        else if (landing.enabled && grounded && ctx.Sensors.Ground == runway && !won)
        {
            SetLanding(false);
            Trace.Add("Reset landing " + feet);
        }
    }

    private void ClearWind()
    {
        foreach (var current in currents)
            if (current.Field) current.Field.Expire();
        currents.Clear();
        clippedSource = null;
        spans.Clear();
        extraBands.Clear();
        wallMarks.Clear();
        cancelledAtWall = canDeploy = false;
        deployment = null;
    }
}
#endif
