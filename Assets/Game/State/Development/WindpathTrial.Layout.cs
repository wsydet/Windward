#if UNITY_EDITOR
using UnityEngine;
using Game.WindwardPlayer;
using System.Collections.Generic;

internal sealed partial class WindpathTrial : MonoBehaviour
{
    private Rect checkpointArea;
    private Vector2? token13;
    private GameObject tokenMarker, preview;
    private Collider2D climbingWall, lowerWall;
    private BoxCollider2D landing, runway;
    private SpriteRenderer landingBar;

    private void SetLanding(bool deployed)
    {
        landing.enabled = landingBar.enabled = deployed;
        preview.SetActive(!deployed);
        if (room == 5 && gate) gate.SetActive(!deployed);
    }

#pragma warning disable CS0649 // JsonUtility 赋值
    [System.Serializable] private class LayoutFile { public int version; public RoomSpec[] rooms; }
    [System.Serializable] private class RoomSpec
    {
        public int id;
        public string code, hint, extraWave;
        public float[] ring, wheel, outlet;
        public float[] bounds, spawn, checkpoint, token;
        public SurfaceSpec[] surfaces;
        public WindSpec[] winds;
    }
    [System.Serializable] private class SurfaceSpec { public string kind; public float[] rect; public bool goal; }
    [System.Serializable] private class WindSpec { public float[] rect; public int direction; }
#pragma warning restore CS0649

    private void Layout()
    {
        static Rect Area(float[] a) => new Rect(a[0], a[1], a[2], a[3]);
        static Vector2 Point(float[] a) => new Vector2(a[0], a[1]);
        var path = System.IO.Path.Combine(Application.dataPath, InCanopy || room == 4
            ? "Game/State/Development/WindpathTrial.Forest.json" : "Game/State/Development/WindpathTrial.json");
        var file = JsonUtility.FromJson<LayoutFile>(System.IO.File.ReadAllText(path));
        var spec = System.Array.Find(file.rooms, r => r.id == room);
        if (file.version != 1 || spec == null || System.Array.FindAll(spec.surfaces, s => s.goal).Length != 1)
            throw new System.IO.InvalidDataException($"候选房 {room} 缺失、版本不支持或目标数量不唯一");
        bounds = Area(spec.bounds);
        if (bounds.width != (room == 13 ? 84 : 42) || bounds.height != 24)
            throw new System.IO.InvalidDataException("候选房外框尺寸错误");
        core = new Rect(bounds.xMin + 1, bounds.yMin + 2, bounds.width - 2, 21);
        spawn = Point(spec.spawn);
        hint = spec.hint;
        roomCode = spec.code;
        checkpoint = token13 = null;
        tokenMarker = preview = null;
        gate = null;
        climbingWall = lowerWall = landing = runway = null;
        if (spec.checkpoint?.Length == 3)
        {
            var p = Point(spec.checkpoint);
            checkpoint = p;
            float width = spec.checkpoint[2];
            checkpointArea = new Rect(p.x - width / 2, p.y - .11f, width, .26f);
            Color blue = new Color32(80, 185, 255, 255);
            if (!InCanopy) Box(p.x, p.y - .075f, width, .15f, blue, -5);
            Box(p.x, p.y + .65f, .05f, 1.3f, blue, -6);
            Box(p.x + .24f, p.y + 1.15f, .48f, .3f, blue, -6);
        }
        if (spec.token?.Length == 2 && !finds.Contains("13"))
        {
            var p = Point(spec.token);
            token13 = p;
            tokenMarker = Box(p.x, p.y, .72f, .72f, new Color32(255, 149, 179, 255), -4).gameObject;
            tokenMarker.transform.localRotation = Quaternion.Euler(0, 0, 45);
        }
        flowers.Clear();
        pickups.Clear();
        foreach (var surface in spec.surfaces)
        {
            var rect = Area(surface.rect);
            switch (surface.kind)
            {
                case "up":
                case "side":
                case "flower": Spring(surface.kind, rect); break;
                case "dock": BuildDock(rect); break;
                case "skiff": AddSkiff(rect); break;
                case "demo":
                case "mantis": AddFerry(rect); break;
                case "9":
                case "10":
                case "5":
                case "12":
                    var mark = Box(rect.center.x,rect.center.y,.72f,.72f,new Color32(255,149,179,255),-4);
                    mark.transform.localRotation = Quaternion.Euler(0,0,45);
                    mark.gameObject.SetActive(!finds.Contains(surface.kind));
                    pickups.Add((surface.kind,mark));
                    if (surface.kind == "9" && mark.gameObject.activeSelf)
                    {
                        // 在金台外侧画下落箭头和下层回转标记，随贴纸隐藏。
                        void Guide(float x,float y,float width,float angle)
                        {
                            var line = Box(x,y,width,.12f,pink,5).transform;
                            line.localRotation = Quaternion.Euler(0,0,angle);
                            line.SetParent(mark.transform,true);
                        }
                        Guide(18.9f,7.8f,1.6f,90);
                        Guide(18.7f,7.2f,.6f,-45);
                        Guide(19.1f,7.2f,.6f,45);
                        Guide(18.7f,5.4f,1.4f,0);
                        Guide(18.2f,5.6f,.6f,45);
                        Guide(18.2f,5.2f,.6f,-45);
                        Guide(19,4.54f,1.6f,0);
                    }
                    break;
                case "closed":
                    if (room == 10) break;
                    foreach (int angle in new[]{45,-45})
                        Box(rect.center.x,rect.center.y,1.3f,.2f,Color.gray,-4).transform.localRotation = Quaternion.Euler(0,0,angle);
                    break;
                case "creek": TrialCreek(rect); break;
                case "wall":
                case "lowerWall":
                case "exitWall":
                case "upperWall": TrialWall(rect, surface.kind); break;
                case "blue":
                    runway = TrialSolid("Blue", rect, true);
                    blueBar = Box(rect.center.x, rect.center.y, rect.width, rect.height, DockBlue, -5);
                    for (float x = rect.xMin+.22f; x < rect.xMax; x += .65f)
                        Box(x, rect.center.y, .42f, .12f, DockBlue, -6);
                    runway.enabled = blueBar.enabled = saved;
                    break;
                case "solid":
                case "runway":
                case "oneWay":
                case "landing": TrialShelf(rect, surface.goal, surface.kind); break;
                default: throw new System.IO.InvalidDataException(surface.kind);
            }
        }
        if (room == 11)
        {
            ferries[1].support.gameObject.SetActive(saved);
            SetDock(saved);
        }
        if (InCanopy)
        {
            LoadRingEffects(spec);
            ringRadius = spec.ring[2];
            if (room == 14)
            {
                wheel = Point(spec.wheel);
                windArea = Area(spec.outlet);
            }
            if (room == 14 && saved) DeployRelay(0);
            else if (room == 14 || saved) Recharge(Point(spec.ring));
            else pendingRing = Point(spec.ring);
        }
        foreach (var wind in spec.winds) Wind(Area(wind.rect), wind.direction);
        TrialHorizon();
    }

    readonly List<string> finds = new();
    readonly List<(string id, SpriteRenderer mark)> pickups = new();
    readonly List<(WindwardDandelion plant, SpriteRenderer cap)> flowers = new();

    BoxCollider2D dock;
    SpriteRenderer dockBar;
    static readonly Color DockBlue = new Color32(80,185,255,255);

    void BuildDock(Rect rect)
    {
        dock = TrialSolid("Blue dock",rect,true);
        dockBar = Box(rect.center.x,rect.center.y,rect.width,rect.height,DockBlue,-7);
        for (float x=rect.xMin+.25f;x<rect.xMax;x+=.65f)
            Box(x,rect.yMin,.4f,.08f,DockBlue,-8);
    }

    void SetDock(bool active)
    {
        dock.enabled = dockBar.enabled = active;
        ferries[0].lamp.color = active ? Color.white : DockBlue;
    }

    sealed class FerryTrip
    {
        public Game.Entity.EntityTranslationSupport2D support;
        public System.Func<float> wind;
        public Vector2 origin;
        public float end, empty;
        public bool riding;
        public SpriteRenderer lamp;
        public float previousX, carried;
        public bool launched;
    }

    readonly List<FerryTrip> ferries = new();
    string rideTrace;

    // 水平渡线，rect 表示左缘、踏面高度、车宽和航程。
    void AddFerry(Rect rect)
    {
        float x = rect.center.x, y = rect.yMin;
        var obj = TrialSolid("Mantis",new Rect(rect.x,y-.6f,rect.width,.6f),true).gameObject;
        obj.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        var motion = obj.AddComponent<WindwardCarrierMotion>();
        motion.Configure(WindwardCarrierKind.Mantis,1,normalY:0,windY:0,weak:6,strong:7);
        ferries.Add(new FerryTrip { support=motion.Support, wind=()=>motion.WindTarget, origin=obj.transform.position, end=x+rect.height });
        Color leaf = new Color32(176,232,104,255);
        void Part(float dx,float dy,float w,float h,Color color,int order)
            => Box(x+dx,y+dy,w,h,color,order).transform.SetParent(obj.transform,true);
        Part(0,-.3f,rect.width,.6f,leaf,-4);
        if (rect.width > 4) Part(2,-.08f,2.6f,.16f,Color.white,-3);
        Part(0,-.6f,rect.width*.75f,.32f,leaf,-4);
        Part(rect.width*.42f,-.3f,.19f,.19f,TrialRock,-3);
        foreach (int side in new[]{-1,1}) Part(side*rect.width*.3f,-.84f,.12f,.55f,leaf,-4);
        MarkRoute(rect,leaf);
    }

    void AddSkiff(Rect rect)
    {
        float x = rect.center.x, y = rect.y;
        var hull = TrialSolid("Wind skiff",new Rect(rect.x,y-.6f,rect.width,.6f),true);
        var obj = hull.gameObject;
        obj.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        var skiff = obj.AddComponent<WindpathTrialSkiff>();
        skiff.Configure(hull, () => actor && actor.Session?.InAction == true && controller.Context.Support.Source == skiff.Support);
        ferries.Add(new FerryTrip { support=skiff.Support, wind=()=>skiff.WindTarget,
            origin=obj.transform.position, end=x+rect.height });
        Color teal = new Color32(42,183,195,255);
        Color brass = new Color32(255,180,82,255);
        void Part(float dx,float dy,float w,float h,Color color)
            => Box(x+dx,y+dy,w,h,color,-4).transform.SetParent(obj.transform,true);
        Part(0,-.3f,rect.width,.6f,teal);
        Part(0,-.76f,rect.width-1.4f,.32f,TrialRock);
        Part(0,-.84f,rect.width-2.2f,.08f,brass);
        foreach (int side in new[]{-1,1})
        {
            const float width = .9f, height = .95f;
            float dx = side*(rect.width-width)*.5f;
            var rim = obj.AddComponent<BoxCollider2D>();
            rim.size = new Vector2(width,height);
            rim.offset = new Vector2(dx,(height+hull.size.y)*.5f);
            Part(dx,height*.5f,width,height,teal);
            Part(dx,height-.08f,width,.16f,brass);
            const float railWidth = .22f, railHeight = 1.35f;
            float railX = dx-side*(width-railWidth)*.5f;
            float railY = height+railHeight*.5f;
            var rail = Box(x+railX,y+railY,railWidth,railHeight,brass,-3);
            rail.transform.SetParent(obj.transform,true);
            var guard = obj.AddComponent<BoxCollider2D>();
            guard.offset = new Vector2(railX,railY+hull.size.y*.5f);
            guard.size = new Vector2(railWidth,railHeight);
            skiff.AddRail(guard,rail);
        }
        MarkRoute(rect,teal);
    }

    void MarkRoute(Rect rect, Color leaf)
    {
        float x = rect.center.x, y = rect.y;
        for (float d=rect.width*.5f;d<rect.height;d+=.8f)
            Box(x+d,y-.3f,.3f,.08f,leaf,-8);
        if (room != 11) Box(x+rect.height,y-.3f,.12f,.6f,TrialGold,-8);
        else
        {
            var trip = ferries[ferries.Count-1];
            trip.previousX = x;
            float stop = trip.end + rect.width*.5f;
            var color = ferries.Count == 1 ? DockBlue : TrialGold;
            for (float d=rect.height;d<rect.height+rect.width*.5f;d+=.8f)
                Box(x+d,y-.3f,.3f,.08f,color,-8);
            Box(stop,y-.3f,.12f,1.3f,color,-5);
            trip.lamp = Box(stop,y+.45f,.48f,.48f,color,-3);
        }
    }

    // 反冲腾空不计里程。只累计连续两帧由同一辆车承载的净位移。
    void CheckDock(FerryTrip trip, float x, bool riding)
    {
        bool first = trip == ferries[0];
        bool aboard = riding && trip.riding;
        if (trip.wind() > 0 && x <= trip.origin.x+.5f &&
            (first ? !riding : riding || trip.riding))
            trip.launched = true;
        if (aboard && trip.launched) trip.carried += x-trip.previousX;
        trip.previousX = x;
        if (!trip.launched || x < trip.end) return;
        if (first && !dock.enabled && !riding)
        {
            SetDock(true);
            Trace.Add($"Blue dock x={x:F2}");
        }
        else if (!first && !landing.enabled && aboard && trip.carried >= 2.5f)
        {
            SetLanding(true);
            trip.lamp.color = Color.white;
            Trace.Add($"Gold dock x={x:F2} carried={trip.carried:F2}");
        }
    }

    void TickFerry(FerryTrip trip)
    {
        var support = trip.support;
        if (!support.gameObject.activeSelf) return;
        float wind = trip.wind();
        bool riding = controller.Context.Support.Source == support;
        float x = support.Body.position.x;
        if (room == 11) CheckDock(trip,x,riding);
        if (riding != trip.riding)
            Trace.Add($"{support.name} riding={riding} x={x:F2} feet={feet}");
        trip.riding = riding;
        rideTrace += $" car={x:F2}/{wind}/{riding}";
        if ((x >= trip.end && support.Velocity.x > 0) || (x <= trip.origin.x && support.Velocity.x < 0))
            support.SetVelocity(Vector2.zero);
        trip.empty = riding || wind != 0 || actor.Session?.SelfField?.IsAlive == true ? 0 : trip.empty + Time.fixedDeltaTime;
        if (trip.empty > .65f && x > trip.origin.x+.01f)
        {
            Trace.Add($"{support.name} reset x={x:F2}");
            support.Teleport(trip.origin);
            support.SetVelocity(Vector2.zero);
            trip.launched = false;
            trip.carried = 0;
            trip.previousX = trip.origin.x;
            trip.empty = 0;
        }
    }

    void TickForest()
    {
        rideTrace = null;
        foreach (var trip in ferries) TickFerry(trip);
        foreach (var (plant, cap) in flowers)
        {
            Color color = plant.LaunchEnabled ? TrialLedge : Color.gray;
            if (cap.color != color) Trace.Add($"Flower {plant.transform.position.x} enabled={plant.LaunchEnabled} wind={plant.InWind}");
            cap.color = color;
        }
        foreach (var (id, mark) in pickups)
            if (mark.gameObject.activeSelf && Vector2.Distance(feet + Vector2.up*.8f,mark.transform.position)<1.1f)
            {
                finds.Add(id);
                mark.gameObject.SetActive(false);
                Trace.Add("Sticker " + id);
            }
    }

    void Spring(string kind, Rect rect)
    {
        var shape = TrialSolid(kind,rect,false);
        shape.isTrigger = true;
        var obj = shape.gameObject;
        float x = rect.center.x, y = rect.center.y;
        string id = kind + x;
        var tail = new Game.Entity.LaunchTailSpec2D(120,120,20,true,5,60,true);
        Box(x,y-.55f,.26f,1,TrialLedge,-8);
        var cap = Box(x,y,rect.width,rect.height,TrialLedge,-6);
        if (kind == "flower")
        {
            var probe = obj.AddComponent<BoxCollider2D>();
            probe.size = new Vector2(rect.width,2);
            var plant = obj.AddComponent<WindwardDandelion>();
            float heart = room == 12 ? 1.9f : 1f;
            plant.Configure(id,shape,probe,tail,16,14,16,heart);
            if (room == 18) plant.Launched += _ => flowerJump = bounced;
            plant.Launched += t => Trace.Add($"Flower launch {x} dx={t.transform.position.x-x:F2}");
            flowers.Add((plant,cap));
            Box(x,y,2*heart,rect.height,Color.white,-5);
        }
        else
        {
            bool up = kind == "up";
            var mushroom = obj.AddComponent<WindwardMushroom>();
            if (room == 25)
            {
                mushroom.Configure(id,up,1,20,16,17,16);
                mushroom.Launched += _ => { if (up == saved) EnableShelf(up ? landing : runway); };
            }
            else mushroom.Configure(id,up,1,20,16,14,16);
            mushroom.ConfigureTail(tail);
            if (room == 19) mushroom.CarrierLaunched += car => { if (car.Support == ferries[1].support && ferries[1].riding) { flew = true; Trace.Add("Mantis launch"); } };
            if (room == 16 || room == 18) mushroom.Launched += _ => bounced = true;
            mushroom.Launched += t => Trace.Add("Mushroom " + id);
            cap.color = new Color32(255,135,107,255);
            if (!up) Chevron(new Vector2(x,y+.7f),1,Color.white);
        }
    }

    private static readonly Color TrialRock = new Color32(23, 39, 59, 255);
    private static readonly Color TrialLedge = new Color32(160, 222, 209, 255);
    private static readonly Color TrialGold = new Color32(255, 206, 102, 255);

    private BoxCollider2D TrialSolid(string label, Rect rect, bool thin)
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

    // 从左上到右下，碰撞面与坡面标线共用同一条斜边。
    private void TrialCreek(Rect rect)
    {
        var angle = Quaternion.Euler(0, 0, -Mathf.Atan2(rect.height, rect.width) * Mathf.Rad2Deg);
        float length = rect.size.magnitude;
        Vector2 center = (Vector3)rect.center + angle * Vector3.down * .5f;
        var slope = TrialSolid("Creek", new Rect(center - new Vector2(length, 1) * .5f,
            new Vector2(length, 1)), false);
        slope.transform.localRotation = angle;
        Box(center.x, center.y, length, 1, TrialRock, -10).transform.localRotation = angle;
        Box(rect.center.x, rect.center.y, length, .12f, TrialLedge, -8).transform.localRotation = angle;
        Box(rect.center.x, rect.yMin + .25f, rect.width, .5f, new Color32(58, 158, 212, 140), -7);
    }

    private void TrialShelf(Rect rect, bool target, string kind)
    {
        bool thin = kind == "oneWay" || kind == "landing";
        float left = rect.xMin, right = rect.xMax, top = rect.yMax;
        float width = rect.width, mid = rect.center.x, depth = rect.height;
        var platform = TrialSolid(target ? "Landing" : "Runway", rect, thin);
        if (kind == "runway") runway = platform;
        if (kind == "landing")
        {
            landing = platform;
            landingBar = Box(mid, top-depth*.5f, width, depth, TrialGold, -8);
            preview = new GameObject("Landing preview");
            preview.transform.SetParent(root, false);
            for (float x = left + .25f; x < right; x += .65f)
                Box(x, top-.06f, .42f, .12f, TrialGold, -8).transform.SetParent(preview.transform, true);
            SetLanding(false);
            if (room == 11 || InCanopy) goal = new Rect(left, top-.11f, width, .26f);
            return;
        }
        Box(mid, top - depth * .5f, width, depth, TrialRock, -10);
        Box(mid, top - .065f, width, .13f, target ? TrialGold : TrialLedge, -8);
        // 以地面刻线提示跨距。薄台下方保持可见、可穿。
        if (!thin)
            for (float x = left + .5f; x < right; x += 1f)
                Box(x, top - .28f, .045f, .14f, new Color32(80, 116, 129, 255), -9);
        if (!target) return;
        goal = new Rect(left, top - .11f, width, .26f);
        float beaconX = right - .8f;
        Box(beaconX, top + 1.85f, .38f, .38f, TrialGold, -6).transform.localRotation =
            Quaternion.Euler(0, 0, 45);
        Box(beaconX, top + 1.85f, .17f, .17f, TrialRock, -5).transform.localRotation =
            Quaternion.Euler(0, 0, 45);
        for (int i = 0; i < 3; i++)
            Box(beaconX, top + .43f + i * .38f, .05f, .13f, TrialGold, -6);
    }

    private void TrialWall(Rect rect, string kind)
    {
        var wall = TrialSolid("Wall", rect, false);
        if (kind == "upperWall") climbingWall = wall;
        if (kind == "lowerWall") lowerWall = wall;
        Box(rect.center.x, rect.center.y, rect.width, rect.height, TrialRock, -10);
        if (kind == "exitWall" || kind == "upperWall" || (room == 3 && !saved))
        {
            var barrier = new Rect(rect.x, rect.yMax, rect.width, bounds.yMax - rect.yMax);
            gate = TrialSolid("Blue gate", barrier, false).gameObject;
            Box(barrier.center.x, barrier.center.y, barrier.width, barrier.height,
                new Color32(80, 185, 255, 155), -6).transform.SetParent(gate.transform, true);
        }
        if (kind == "lowerWall" || kind == "upperWall") return;
        float face = rect.center.x < bounds.center.x ? rect.xMax - .05f : rect.xMin + .05f;
        Box(face, rect.center.y, .1f, rect.height, TrialLedge, -9);
        for (float y = rect.yMin + .5f; y < rect.yMax; y += 1f)
            Box(rect.center.x, y, .31f, .06f, TrialLedge, -8);
    }

    private void TrialHorizon()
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
