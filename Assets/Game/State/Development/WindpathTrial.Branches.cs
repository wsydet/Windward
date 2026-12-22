#if UNITY_EDITOR
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

internal sealed partial class WindpathTrial
{
    bool InCanopy => room == 13 || room == 14;
    bool SideRoom => room >= 15 && room <= 20;
    (bool saved, bool collected, int failures) parentState;
    int parentRoom, branch;
    bool bounced, flowerJump, kicked, flew, rode, near, prize;
    SpriteRenderer sticker, first;
    readonly BoxCollider2D[] bark = new BoxCollider2D[2];
    readonly float[] crumble = new float[2];
    readonly Color pink = new Color32(255,149,179,255);

    string DoorHint => room switch
    {
        8 => "E 断枝 ◇4",
        5 => "E 回头菇 ◇6",
        10 => "S 下门 树洞 ◇7    W 上门 花墙 ◇8",
        12 => "E 远渡 ◇1 / 11",
        _ => null
    };

    void Door(float x,float y,int direction)
    {
        Box(x,y+1,1.35f,2,new Color(.8f,.3f,.5f,.35f),-7);
        foreach (float size in new[]{.78f,.54f})
            Box(x,y+1,size,size,size>.6f ? pink : TrialRock,-5-(size>.6f?1:0))
                .transform.localRotation = Quaternion.Euler(0,0,45);
        if (direction != 0)
            foreach (int side in new[]{-1,1})
                Box(x+side*.2f,y+1+direction*.83f,.55f,.1f,pink,-4)
                    .transform.localRotation = Quaternion.Euler(0,0,-side*direction*35);
    }

    void DrawDoors()
    {
        if (DoorHint == null) return;
        float x = goal.center.x, y = goal.yMin+.11f;
        if (room == 10)
        {
            hint = "左花弹到蓝旗，向右上金台    ·    S 下门树洞 / W 上门花墙 / Enter 林道";
            Door(x,y-2.4f,-1);
            Door(x,y+2.4f,1);
            Chevron(new Vector2(x+1,y+1),1,TrialGold);
        }
        else Door(x,y,0);
    }

    bool SideInput(Keyboard kb)
    {
        bool use = kb.eKey.wasPressedThisFrame;
        if (SideRoom)
        {
            if (kb.escapeKey.wasPressedThisFrame || (use && (room == 20 || !CanReturn)))
                Build(parentRoom,false,true).Forget();
            else if (use) Build(20,false).Forget();
            return true;
        }
        if (!won || DoorHint == null) return false;
        int target = room == 10 ? kb.sKey.wasPressedThisFrame ? 17 : kb.wKey.wasPressedThisFrame ? 18 : 0
            : !use ? 0 : room == 8 ? 15 : room == 5 ? 16 : 19;
        if (target == 0) return false;
        parentState = (saved,collected,failures);
        parentRoom = room;
        branch = target;
        Build(target,false).Forget();
        return true;
    }

    bool CanReturn => prize || (room == 19 && near && grounded && checkpointArea.Contains(feet));
    string SideHint() => room == 20 ? "沿箭头向右回到岔口    ·    E 直接返回" :
        prize ? "贴纸已记    ·    E 进入返廊    ·    Esc 返回岔口" :
        CanReturn ? "近岸已存    ·    E 走返廊或乘右车吃菇弹向远岸    ·    Esc 返回" :
        room == 18 && flowerJump && !kicked ? "贴纸还需蹬墙    ·    花弹起时按 A 贴左壁，再按 D + 空格向右蹬    ·    E 返回" :
        room == 19 && !near && grounded && checkpointArea.Contains(feet) ? "先乘绿车到站才能存点    ·    R 重试    ·    E 返回" :
        room == 19 && near && !flew && grounded && feet.x >= 15 ? "需要乘车吃菇弹起    ·    R 回近岸    ·    E 返回" :
        hint + "    ·    E / Esc 返回岔口";

    void SideLayout()
    {
        bounds = new Rect(-21,-4,42,24);
        core = new Rect(-20,-2,40,21);
        checkpoint = token13 = null;
        tokenMarker = preview = gate = null;
        climbingWall = lowerWall = landing = runway = null;
        flowers.Clear();
        pickups.Clear();
        bounced = flowerJump = kicked = flew = rode = prize = false;
        near = saved;
        sticker = first = null;
        roomCode = room == 20 ? "→" : "F"+(char)('A'+room-15);
        spawn = new Vector2(-17,3);
        TrialHorizon();

        void Floor(float x,float y,float width,bool thin = true) =>
            TrialShelf(new Rect(x,y-.4f,width,.4f),false,thin?"oneWay":"solid");
        SpriteRenderer Mark(string id,float x,float y)
        {
            var mark = Box(x,y,.78f,.78f,pink,-4);
            mark.transform.localRotation = Quaternion.Euler(0,0,45);
            mark.enabled = !finds.Contains(id);
            Door(x,y-1,0);
            mark.sortingOrder = -3;
            return mark;
        }
        void Bark(int i,float x,float y)
        {
            var shape = TrialSolid("Bark",new Rect(x,y-.4f,4,.4f),true);
            Box(x+2,y-.2f,4,.4f,new Color(.89f,.55f,.28f),-6).transform.SetParent(shape.transform,true);
            for(int j=1;j<4;j++) Box(x+j,y-.2f,.08f,.4f,TrialRock,-5).transform.SetParent(shape.transform,true);
            bark[i]=shape;
            crumble[i]=0;
        }
        if (room != 20) Floor(-20,3,7,false);
        switch(room)
        {
            case 15:
                hint = "连续跳过两块橙色树皮，落地即将塌陷    ◇4";
                Bark(0,-9,3);
                Bark(1,-1,3);
                Floor(7,3,13);
                sticker = Mark("4",11,4);
                break;
            case 16:
                hint = "踏斜菇后按住 A 刹车，落回高枝    ◇6";
                Floor(-13,3,7);
                Spring("side",new Rect(-10,3.7f,3,.4f));
                Wind(new Rect(-5,4,17,7),1);
                Floor(-9,6,8);
                Floor(-6,0,26);
                sticker = Mark("6",-6,7);
                break;
            case 17:
                hint = "穿过透光树缝，沿根前进    ◇7";
                Floor(-13,3,33,false);
                foreach(int side in new[]{-1,1}) TrialWall(new Rect(side*19.6f-.4f,3,.8f,15),"wall");
                TrialWall(new Rect(-3,5.6f,6,13),"wall");
                Box(0,4.3f,6,2.6f,new Color(.12f,.25f,.29f,.8f),-6);
                for(int i=-2;i<=2;i++) Box(i,4.3f,.09f,2.6f,Quiet,-5);
                sticker = Mark("7",11,4);
                Door(17,3,1);
                break;
            case 18:
                hint = "跳上橙台再跳向斜菇，花弹起时贴左壁蹬跳    ◇8";
                Bark(0,-10,3);
                Spring("side",new Rect(-3,3.2f,3,.4f));
                Floor(4,2,10,false);
                Spring("flower",new Rect(5,2.6f,6,.4f));
                TrialWall(new Rect(5.5f,8.5f,1,8),"wall");
                TrialWall(new Rect(11,2,1,10),"wall");
                Floor(12,12,8);
                sticker = Mark("8",14,13);
                break;
            case 19:
                hint = saved ? "登上右车，让车吃菇弹起后跳上远岸    ◇11" : "登上绿螳螂，顺风到站跳至蓝旗    ◇1";
                AddFerry(new Rect(-12,3,5,4));
                Floor(-2,3,5);
                checkpoint = new Vector2(.5f,3);
                checkpointArea = new Rect(-2,2.85f,5,.35f);
                Box(.5f,3.1f,5,.2f,DockBlue,-6);
                first = Mark("1",.5f,4);
                AddFerry(new Rect(4,3,5,6));
                Wind(new Rect(-12,2,9,.9f),1);
                Wind(new Rect(4,2,10,.9f),1);
                foreach (var current in currents) current.Field.GetComponent<BoxCollider2D>().enabled = false;
                ferries[1].support.gameObject.SetActive(saved);
                Spring("side",new Rect(11,2.45f,1,.35f));
                Floor(15,8,5);
                sticker = Mark("11",17,9);
                break;
            case 20:
                spawn = new Vector2(-9,branch == 15 ? 8 : branch == 18 ? 13 : 2);
                if (branch == 15) TrialCreek(new Rect(-12,2,16,7.5f));
                if (branch == 18) TrialWall(new Rect(-11,2,1,15),"wall");
                Floor(-20,2,40,false);
                for(int x=-8;x<10;x+=3) Chevron(new Vector2(x,3),1,TrialGold);
                Door(11,2,0);
                break;
        }
    }

    void TickSide(bool jumpingFromWall)
    {
        if (room == 20)
        {
            if (feet.x >= 11) Build(parentRoom,false,true).Forget();
            return;
        }
        var ground = controller.Context.Sensors.Ground;
        if (room == 15 || room == 18)
        {
            for (int i=0;i<(room==15?2:1);i++)
            {
                var shape = bark[i];
                if (!shape.gameObject.activeSelf) continue;
                if (crumble[i]==0 && ground == shape)
                {
                    crumble[i]=.65f;
                    Trace.Add("Bark "+i);
                }
                if (crumble[i]>0 && (crumble[i]-=Time.fixedDeltaTime)<=0)
                    shape.gameObject.SetActive(false);
            }
        }
        if (room == 16 && grounded && feet.y < 1) { Retry(); return; }
        if (room == 18 && flowerJump && !jumpingFromWall && controller.CurrentStateId=="wall-jump") kicked=true;
        bool Touch(SpriteRenderer mark) => grounded && Vector2.Distance(feet+Vector2.up*.8f,mark.transform.position)<1.25f;
        void Take(string id,SpriteRenderer mark)
        {
            if (!finds.Contains(id)) { finds.Add(id); Trace.Add("Sticker "+id); }
            mark.enabled=false;
        }
        if (room == 19)
        {
            for (int i=0;i<2;i++) currents[i].Field.GetComponent<BoxCollider2D>().enabled = ferries[i].riding;
            if (ferries[0].riding && ferries[0].support.Body.position.x > -9) rode=true;
            if (!near && rode && grounded && checkpointArea.Contains(feet))
            {
                saved = near = true;
                ferries[1].support.gameObject.SetActive(true);
                Take("1",first);
                hint = "乘右车吃菇弹起后跳上远岸    ◇11";
            }
        }
        bool unlocked = room switch
        {
            15 => crumble[0]!=0 && crumble[1]!=0,
            16 => bounced,
            18 => kicked && crumble[0]!=0,
            19 => near && flew,
            _ => true
        };
        if (!prize && unlocked && Touch(sticker))
        {
            Take(room switch {15=>"4",16=>"6",17=>"7",18=>"8",_=>"11"},sticker);
            prize = true;
        }
    }
}
#endif
