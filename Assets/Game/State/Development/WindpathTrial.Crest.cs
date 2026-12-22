#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor;

internal sealed partial class WindpathTrial
{
    [MenuItem("风径/风径候选/C5 山顶 S7–S10")]
    public static void Crest() => Begin(27);

    int wellStage;
    readonly Vector2[] rests = { new(7,2),new(31,10),new(20,18),new(18,30),new(19,41) };
    readonly BoxCollider2D[] tiers = new BoxCollider2D[5];
    readonly SpriteRenderer[] beacons = new SpriteRenderer[5];
    bool descending, canDescend, wingRestored;
    float coast;
    string summitResult;
    bool confirmNewRun;

    string StickerList => $"{finds.Count} 枚    {string.Join("/", finds)}";

    bool SummitMenu(Keyboard kb)
    {
        if (room != 30 || !won) return false;
        if (!confirmNewRun)
        {
            confirmNewRun = kb.nKey.wasPressedThisFrame;
            return confirmNewRun;
        }
        if (kb.escapeKey.wasPressedThisFrame) confirmNewRun = false;
        else if (kb.yKey.wasPressedThisFrame)
        {
            finds.Clear();
            summitResult = null;
            parentState = default;
            parentRoom = branch = 0;
            Open(Route[0]);
        }
        return true;
    }
    bool AtHatch => grounded && Mathf.Abs(feet.x-21)<2 && controller.Context.Sensors.Ground == runway;
    float CameraY(float y) => room == 28 ? Mathf.Clamp(y+5,12,36) : bounds.yMax-23.625f/2;

    void Snow(float a,float b,float tip,float top)
    {
        Box((a+b)/2,(top+tip+1)/2,b-a,top-tip-1,TrialRock,-7);
        for (float x=a+.5f;x<b;x++)
            for (int i=0;i<5;i++)
                Box(x,tip+.1f+i*.2f,.18f+i*.2f,.22f,new Color(1,.32f,.23f),-4);
    }

    void LiftMarks(int a,int b,int bottom,int top)
    {
        Box((a+b)*.5f,(top+bottom)*.5f,b-a,top-bottom,new Color(.15f,.8f,1,.14f),-18);
        for (int x=a+1;x<b;x+=2)
        for (int y=bottom+1;y<top;y+=4)
        {
            Box(x,y,.07f,2,Dim,-12);
            for (int i=-1;i<=1;i+=2)
                Box(x+i*.22f,y+.78f,.65f,.1f,TrialLedge,-11).transform.rotation=Quaternion.Euler(0,0,-45*i);
        }
    }


    Transform wellRoof;
    void PrepareSpring()
    {
        if (wellRoof) wellRoof.gameObject.SetActive(false);
        Spring("up",new Rect(24,33.7f,4,.6f));
    }

    void CrestLayout()
    {
        wellRoof=null;
        coast=0;
        wingRestored=canDescend=false;
        checkpoint=null;
        TrialSolid("Left",new Rect(0,0,1,bounds.height),false);
        TrialSolid("Right",new Rect(41,0,1,bounds.height),false);
        if (room==27)
        {
            spawn=new Vector2(9,5);
            runway=Shelf(1,11,5,Blue,true);
            Beacon(9,5,true);
            landing=Shelf(33,41,8,TrialGold,true);
            LiftMarks(11,33,2,20);
            Snow(20,25,15.5f,24);
            Box(16,5,2,6,TrialRock,-5);
            Box(30,5.5f,2,7,TrialRock,-5);
            for(int y=8;y<17;y++) Box(14.5f,y,.12f,.55f,Color.white,2);
            Symbol(new Vector2(13,11),0,null,true);
            Symbol(new Vector2(26,11),0,null,true);
        }
        else if (room==28)
        {
            spawn=rests[wellStage];
            saved=wellStage>0;
            tiers[0]=Shelf(1,10,2,TrialLedge,true);
            runway=tiers[1]=Shelf(26,36,10,Blue,wellStage>=1);
            tiers[2]=Shelf(16,24,18,Blue,wellStage>=2);
            tiers[3]=Shelf(13,23,30,Blue,true);
            landing=tiers[4]=Shelf(14,24,41,TrialGold,true);
            for(int i=1;i<=4;i++) beacons[i]=Beacon(rests[i].x,rests[i].y,i<=wellStage);
            Relay(new Vector2(4,6),-1,new Rect(8,4,19,10),1);
            Box(19,5,1,10,TrialRock,-9);
            leftFace=TrialSolid("Kick",new Rect(11,12,1,12),false);
            Box(11.5f,18,1,12,TrialRock,-8);
            BreathAt(22,16);
            breaths[0].spent=wellStage>=2;
            previousChest=spawn+Vector2.up*.875f;
            Symbol(new Vector2(14,18),35,tiers[2]);
            if (wellStage>=3) PrepareSpring();
            else
            {
                wellRoof=new GameObject("Retracting spikes").transform;
                wellRoof.SetParent(root,false);
                int first=root.childCount;
                LiftMarks(24,33,18,35);
                Snow(24,33,35,38);
                for(int x=24;x<33;x++) Box(x,31,.5f,.12f,Color.white,2);
                Symbol(new Vector2(22,32),180,null);
                while(root.childCount>first) root.GetChild(first).SetParent(wellRoof,true);
            }
            Shelf(18,24,44,TrialLedge,true);
            Box(9.5f,47,19,2,TrialRock,-6);
            Box(32.5f,47,19,2,TrialRock,-6);
            Symbol(new Vector2(21,46),90,null);
        }
        else if (room==29)
        {
            spawn=new Vector2(21,3);
            Shelf(1,19,3,TrialLedge,true);
            runway=Shelf(19,23,3,Blue,true);
            Symbol(new Vector2(21,2),-90,null);
            TrialCreek(new Rect(23,5,5,-2));
            TrialCreek(new Rect(28,2,6,3));
            landing=Shelf(34,41,2,TrialGold,true);
        }
        else
        {
            spawn=new Vector2(5,2);
            runway=Shelf(1,9,2,TrialLedge,true);
            TrialCreek(new Rect(9,6,10,-4));
            Shelf(19,29,6,TrialLedge,true);
            TrialCreek(new Rect(29,2,7,4));
            landing=Shelf(36,41,2,TrialGold,true);
            Box(24,9,.19f,6,Color.white,1);
            Box(26,11,4,2,TrialGold,1);
            Symbol(new Vector2(39,4),0,null);
        }
        goal=new Rect(landing.transform.position.x-landing.size.x/2-.5f,landing.transform.position.y-.1f,landing.size.x+1,.5f);
    }

    // E12 的默认升速 9、托风 8。每步开始由 RestoreRingGravity 复原重力。
    bool CrestLift(Rigidbody2D body,bool held)
    {
        bool inside=room==27 ? feet.x>=11 && feet.x<=33 :
            wellStage==2 && feet.x>=24 && feet.x<=33 && feet.y>=18;
        if (!inside || grounded || dashing || actor.Session.InAction)
        {
            coast=0;
            return false;
        }
        if (!held && coast<=0 && body.linearVelocityY>0) return false;
        flying=held;
        scaledBody=body;
        unscaledGravity=body.gravityScale;
        if (held || coast>0)
        {
            coast=held ? 9 : Mathf.Max(0,coast-36*Time.fixedDeltaTime);
            body.gravityScale=0;
            body.linearVelocityY=coast;
        }
        else
        {
            body.gravityScale=Mathf.Min(unscaledGravity*.6f,Mathf.Max(0,12+body.linearVelocityY)/(-Physics2D.gravity.y*Time.fixedDeltaTime));
            body.linearVelocityY=Mathf.Max(-12,body.linearVelocityY);
        }
        return true;
    }

    void WellJet()
    {
        var field=actor.Session.SelfField;
        var span=SpanAt(wheel.y);
        if (!runway.enabled && field && field.IsAlive && field.Direction==-1 &&
            span.width>0 && span.xMin<=wheel.x && span.xMax>=wheel.x)
        {
            EnableShelf(runway);
            StartWind();
            Trace.Add("Wheel "+feet);
        }
        if (!ambient || !ambient.IsAlive) return;
        foreach(var part in circuit) part.color=Ice;
        foreach(var blade in blades) blade.transform.Rotate(0,0,-4);
        foreach(var leaf in leaves) leaf.enabled=true;
        Drift(outlet,false,false);
        var body=controller.Context.Motor.Body;
        if (windArea.Contains(feet) && !dashing && feet.y<12)
            body.linearVelocityY=Mathf.Max(6,body.linearVelocityY);
    }

    bool TickCrest(bool wasKicking)
    {
        float x=feet.x,y=feet.y;
        bool Hits(float a,float b,float tip) => x>a-.28f && x<b+.28f && y+1.65f>=tip;
        if (room==27)
        {
            if (Hits(20,25,15.5f) || Mathf.Abs(x-16)<1.28f && y<8 || Mathf.Abs(x-30)<1.28f && y<9 || y<4)
            { Retry(); return true; }
        }
        if (room==28)
        {
            var ctx=controller.Context;
            if (wellStage==0) WellJet();
            if (wellStage==1) CrossBreaths(ctx.Motor.Body.position);
            if (ctx.Abilities.TryGet("wall-jump",out var jump))
                jump.SetOpen(wellStage==1 && ctx.Sensors.LeftWall==leftFace);
            if (ctx.Abilities.TryGet("wall-slide",out var slide))
                slide.SetOpen(wellStage==1 && ctx.Sensors.LeftWall==leftFace);
            if (wellStage>=2) foreach(var rim in breaths[0].rim) rim.color=Dim;
            if (wellStage==1 && wingRestored && dash.RemainingUses==0 && !wasKicking && controller.CurrentStateId=="wall-jump" &&
                ctx.Sensors.LeftWall==leftFace && ctx.ContactWall==-1)
            {
                Trace.Add("Well kick "+feet);
                EnableShelf(tiers[2]);
            }
            if (wellStage<4 && grounded && ctx.Sensors.Ground==tiers[wellStage+1])
            {
                saved=true;
                beacons[++wellStage].color=Ice;
                if (wellStage==3) PrepareSpring();
                Trace.Add("Rest "+wellStage+" "+feet);
                if (ambient)
                {
                    ambient.Expire();
                    ambient=null;
                    foreach(var leaf in leaves) leaf.enabled=false;
                    foreach(var part in circuit) part.color=Dormant;
                }
            }
            if (wellStage==4 && x>=19 && x<=23 && y>=46 && ctx.Motor.Body.linearVelocityY>0)
            { Open(29); return true; }
            if (y<rests[wellStage].y-.45f || wellStage==0 && (x>18 && !runway.enabled || y>15) ||
                wellStage==1 && y>26 || wellStage==2 && (Hits(24,33,35) || y>35) ||
                wellStage==4 && y>=47 && (x<19 || x>23))
            { Retry(); return true; }
        }
        if (room==29 && Mathf.Abs(x-21)>2.5f) canDescend=true;
        if (room==30 && summitResult==null && (Mathf.Abs(x-24)<.45f && y<=12 || x>=39))
        {
            summitResult = "首次登顶    ·    贴纸 " + StickerList;
            Trace.Add(summitResult);
        }
        return false;
    }

    string CrestHint() => room switch
    {
        27=>"向右跳，按住空格升高    ·    白线松开，从刺下滑过，过尾再展伞",
        28=>wellStage switch
        {
            0=>runway.enabled ? "乘喷流向右滑至蓝旗" : "原地跳起，朝左 J 吹轮，转右乘喷流",
            1=>tiers[2].enabled ? "落中台存点" : wingRestored ? "已补翼    ·    向左冲贴壁，再按空格向右蹬" : "向左跳，左上冲后滑入亮环补翼",
            2=>"向右跳入风井，白线前松开空格，向左落井肩",
            3=>"从右缘跳上雪菇，弹起后向左落顶台",
            _=>"跳上短阶，从正中向上跳出"
        },
        29=>canDescend ? "右行至金台    ·    回中央木台按 S 下穿" : "沿晴坡向右走，或跳起滑翔",
        _=>"触碰峰旗登顶    ·    右端另有出口"
    };
}
#endif
