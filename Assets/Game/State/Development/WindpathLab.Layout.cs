#if UNITY_EDITOR
using UnityEngine;

internal sealed partial class WindpathLab : MonoBehaviour
{
    // 与网页共读。仅在建房时读取，调距后重试即可生效。
    private float ringRadius;
#pragma warning disable CS0649 // JsonUtility 赋值
    [System.Serializable] private class LayoutFile { public int version; public RoomSpec[] rooms; }
    [System.Serializable] private class RoomSpec
    {
        public int id;
        public string hint;
        public string extraWave, lightness;
        public float[] bounds, spawn;
        public SurfaceSpec[] surfaces;
        public WindSpec[] winds;
        public RingSpec[] recharges;
        public RelaySpec[] relays;
    }
    [System.Serializable] private class SurfaceSpec { public string kind; public float[] rect; public bool goal, wallSkills; }
    [System.Serializable] private class WindSpec { public float[] rect; public int direction; }
    [System.Serializable] private class RingSpec { public float[] center; public float radius; }
    [System.Serializable] private class RelaySpec { public float[] center, output; public int direction, outputDirection; }
#pragma warning restore CS0649

    private void Layout()
    {
        static Rect Area(float[] a) => new Rect(a[0], a[1], a[2], a[3]);
        static Vector2 Point(float[] a) => new Vector2(a[0], a[1]);
        var path = System.IO.Path.Combine(Application.dataPath, "../docs/design/planning/windpath/lab-rooms.json");
        var file = JsonUtility.FromJson<LayoutFile>(System.IO.File.ReadAllText(path));
        var spec = System.Array.Find(file.rooms, r => r.id == room);
        if (file.version != 1 || spec == null || System.Array.FindAll(spec.surfaces, s => s.goal).Length != 1)
            throw new System.IO.InvalidDataException($"实验房 {room} 缺失、版本不支持或目标数量不唯一");
        bounds = Area(spec.bounds);
        spawn = Point(spec.spawn);
        hint = spec.hint;
        if (room == 5) LoadRingEffects(spec);
        climbingWall = null;
        foreach (var surface in spec.surfaces)
        {
            var rect = Area(surface.rect);
            switch (surface.kind)
            {
                case "wall": LabWall(rect, surface.wallSkills); break;
                case "solid": LabShelf(rect, surface.goal, false); break;
                case "oneWay": LabShelf(rect, surface.goal, true); break;
                default: throw new System.IO.InvalidDataException(surface.kind);
            }
        }
        foreach (var wind in spec.winds) Wind(Area(wind.rect), wind.direction);
        foreach (var point in spec.recharges)
        {
            ringRadius = point.radius;
            Recharge(Point(point.center));
        }
        foreach (var relay in spec.relays)
            Relay(Point(relay.center), relay.direction, Area(relay.output), relay.outputDirection);
        LabHorizon();
    }

    private static readonly Color LabRock = new Color32(23, 39, 59, 255);
    private static readonly Color LabLedge = new Color32(160, 222, 209, 255);
    private static readonly Color LabGold = new Color32(255, 206, 102, 255);

    private BoxCollider2D LabSolid(string label, Rect rect, bool thin)
    {
        var surface = new GameObject(label);
        surface.transform.SetParent(root, false);
        surface.transform.localPosition = rect.center;
        var shape = surface.AddComponent<BoxCollider2D>();
        shape.size = rect.size;
        if (!thin) return shape;
        var effector = surface.AddComponent<PlatformEffector2D>();
        effector.useOneWay = true;
        effector.useOneWayGrouping = true;
        effector.surfaceArc = 160;
        shape.usedByEffector = true;
        return shape;
    }

    private void LabShelf(Rect rect, bool target, bool thin)
    {
        float left = rect.xMin, right = rect.xMax, top = rect.yMax;
        float width = rect.width, mid = rect.center.x, depth = rect.height;
        var platform = LabSolid(target ? "Landing" : "Runway", rect, thin);
        if ((room == 4 || room == 5) && !target) runway = platform;
        if ((room == 4 || room == 5) && target)
        {
            landing = platform;
            goal = new Rect(left, top - .11f, width, .26f);
            landingBar = Box(mid, top-depth*.5f, width, depth, LabGold, -8);
            preview = new GameObject("Landing preview");
            preview.transform.SetParent(root, false);
            for (float x = left + .25f; x < right; x += .65f)
                Box(x, top-.06f, .42f, .12f, LabGold, -8).transform.SetParent(preview.transform, true);
            SetLanding(false);
            return;
        }
        Box(mid, top - depth * .5f, width, depth, LabRock, -10);
        Box(mid, top - .065f, width, .13f, target ? LabGold : LabLedge, -8);
        // 以地面刻线提示跨距。薄台下方保持可见、可穿。
        if (!thin)
            for (float x = left + .5f; x < right; x += 1f)
                Box(x, top - .28f, .045f, .14f, new Color32(80, 116, 129, 255), -9);
        if (!target) return;
        goal = new Rect(left, top - .11f, width, .26f);
        float beaconX = thin && room == 3 ? mid : right - .8f;
        Box(beaconX, top + 1.85f, .38f, .38f, LabGold, -6).transform.localRotation =
            Quaternion.Euler(0, 0, 45);
        Box(beaconX, top + 1.85f, .17f, .17f, LabRock, -5).transform.localRotation =
            Quaternion.Euler(0, 0, 45);
        for (int i = 0; i < 3; i++)
            Box(beaconX, top + .43f + i * .38f, .05f, .13f, LabGold, -6);
    }

    private void LabWall(Rect rect, bool wallSkills)
    {
        var wall = LabSolid("Wall", rect, false);
        if (wallSkills) climbingWall = wall;
        Box(rect.center.x, rect.center.y, rect.width, rect.height, LabRock, -10);
        float face = rect.center.x < bounds.center.x ? rect.xMax - .05f : rect.xMin + .05f;
        Box(face, rect.center.y, .1f, rect.height, LabLedge, -9);
        for (float y = rect.yMin + .5f; y < rect.yMax; y += 1f)
            Box(rect.center.x, y, .31f, .06f, LabLedge, -8);
    }

    private void LabHorizon()
    {
        // 远景独立排序，避免遮住个人风、机关或角色。
        void Back(float x, float y, float w, float h, Color color, int order, float angle = 0)
        {
            var item = Box(x, y, w, h, color, order);
            item.sortingLayerName = "WW_Background";
            item.transform.localRotation = Quaternion.Euler(0, 0, angle);
        }
        var sky = new Color32(33, 58, 87, 255);
        var haze = new Color32(79, 126, 145, 255);
        Back(bounds.center.x, bounds.center.y, 120, 80, sky, -50);
        for (int i = 0; i < 24; i++)
            Back(bounds.center.x, bounds.yMax - i * .6f, 120, .63f, Color.Lerp(sky, haze, i / 23f), -49);
        for (int i = -7; i <= 7; i++)
        {
            float x = bounds.center.x + i * 5;
            float ridge = 1.6f * Mathf.Sin(i * 3.6f + room);
            Back(x, ridge - 4, 12, 12, new Color32(54, 94, 117, 255), -45, 45);
            Back(x + 2, -ridge - 7, 11, 11, new Color32(40, 70, 93, 255), -44, 45);
        }
    }
}
#endif
