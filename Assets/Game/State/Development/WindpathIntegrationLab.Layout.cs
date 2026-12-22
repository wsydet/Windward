#if UNITY_EDITOR
using UnityEngine;
using Game.WindwardPlayer;
using System.Collections.Generic;

internal sealed partial class WindpathIntegrationLab : MonoBehaviour
{
#pragma warning disable CS0649 // JsonUtility 赋值
    [System.Serializable] private class LayoutFile { public int version; public RoomSpec[] rooms; }
    [System.Serializable] private class RoomSpec
    {
        public int id;
        public string code, hint, extraWave, lightness;
        public float[] ring, wheel, outlet;
        public float[] bounds, spawn, checkpoint, token;
        public SurfaceSpec[] surfaces;
        public WindSpec[] winds;
    }
    [System.Serializable] private class SurfaceSpec { public string kind; public float[] rect; public bool goal; }
    [System.Serializable] private class WindSpec { public float[] rect; public int direction; }
#pragma warning restore CS0649
    BoxCollider2D runway;
    Rect core;
    void Layout()
    {
        core = new Rect(-20,-10,40,20);
        spawn = new Vector2(-16,3);
        if (room >= 18)
        {
            var path = System.IO.Path.Combine(Application.dataPath,"Game/State/Development/WindpathTrial.json");
            var file = JsonUtility.FromJson<LayoutFile>(System.IO.File.ReadAllText(path));
            var spec = System.Array.Find(file.rooms,r=>r.id == (room==18 ? 7 : 13));
            core = new Rect(spec.bounds[0]+1,spec.bounds[1]+2,40,21);
            spawn = new Vector2(spec.spawn[0],spec.spawn[1]);
            foreach (var shelf in spec.surfaces)
            {
                var r = shelf.rect;
                TrialShelf(new Rect(r[0],r[1],r[2],r[3]),shelf.goal,shelf.kind);
            }
            if (room==19)
            {
                LoadRingEffects(spec);
                ringRadius = spec.ring[2];
                Recharge(new Vector2(spec.ring[0],spec.ring[1]));
            }
        }
        else
        {
            Platform(-20,-11,3,Color.white);
            if (room==13) AddRing(-2,4);
            if (room==15) PlatformWall();
            if (room==16) Spring("up",new Rect(-4,-3,8,.5f));
            if (room==17) AddSkiff(new Rect(-4,-3,8,7));
            float end = room switch {15=>-10,16=>5,17=>10,_=>12};
            float y = room switch {15=>-5,16=>1,_=>-2};
            float width = room==15 ? 7 : 20-end;
            TrialShelf(new Rect(end,y-.2f,width,.2f),true,"oneWay");
        }
        view.transform.position = new Vector3(0,room>=18 ? 5.1875f : 0,-20);
        CreateIndicators();
    }

    void PlatformWall()
    {
        TrialShelf(new Rect(2,-10,2,18),false,"solid");
        for (int i=-9;i<8;i++) Box(2,i,.18f,.6f,Cyan,2);
    }

    sealed class FerryTrip
    {
        public Game.Entity.EntityTranslationSupport2D support;
        public System.Func<float> wind;
        public Vector2 origin;
        public float end, empty;
        public bool riding;
    }
    readonly List<FerryTrip> ferries = new();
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
        Box(x+rect.height,y-.3f,.12f,.6f,TrialGold,-8);
    }
    void TickFerry(FerryTrip trip)
    {
        var support = trip.support;
        float wind = trip.wind();
        bool riding = controller.Context.Support.Source == support;
        float x = support.Body.position.x;
        if (riding != trip.riding)
            Trace.Add($"{support.name} riding={riding} x={x:F2} feet={feet}");
        trip.riding = riding;
        if ((x >= trip.end && support.Velocity.x > 0) || (x <= trip.origin.x && support.Velocity.x < 0))
            support.SetVelocity(Vector2.zero);
        trip.empty = riding || wind != 0 || actor.Session?.SelfField?.IsAlive == true ? 0 : trip.empty + Time.fixedDeltaTime;
        if (trip.empty > .65f && x > trip.origin.x+.01f)
        {
            Trace.Add($"{support.name} reset x={x:F2}");
            support.Teleport(trip.origin);
            support.SetVelocity(Vector2.zero);
            trip.empty = 0;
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
            bool up = kind == "up";
            var mushroom = obj.AddComponent<WindwardMushroom>();
            mushroom.Configure(id,up,1,20,16,14,16);
            mushroom.ConfigureTail(tail);
            mushroom.Launched += t => Contact("弹射");
            cap.color = new Color32(255,135,107,255);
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
    private void TrialShelf(Rect rect, bool target, string kind)
    {
        bool thin = kind == "oneWay" || kind == "landing";
        float left = rect.xMin, right = rect.xMax, top = rect.yMax;
        float width = rect.width, mid = rect.center.x, depth = rect.height;
        var platform = TrialSolid(target ? "Landing" : "Runway", rect, thin);
        if (kind == "runway") runway = platform;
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

}
#endif
