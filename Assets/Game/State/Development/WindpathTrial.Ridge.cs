#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

internal sealed partial class WindpathTrial
{
    [MenuItem("风径/风径候选/C4 山顶 S4–S6")]
    public static void Ridge() => Begin(24);

    sealed class Breath
    {
        public Vector2 center;
        public bool spent, inside;
        public float flash;
        public readonly SpriteRenderer[] rim = new SpriteRenderer[24];
    }

    readonly List<Breath> breaths = new();
    readonly BoxCollider2D[] banks = new BoxCollider2D[2];
    readonly SpriteRenderer[] flags = new SpriteRenderer[2];
    Vector2 previousChest;
    int chain, ridgeStage;
    float wingFlash, flagFlash;
    bool fromHigh;

    void ResetRidge()
    {
        chain = 0;
        wingFlash = flagFlash = 0;
        breaths.Clear();
        if (room != 26) return;
        bounds.width = 84;
        core.width = 82;
    }

    void BreathAt(float x,float y)
    {
        var ring = new Breath { center = new Vector2(x,y) };
        breaths.Add(ring);
        for (int i=0;i<ring.rim.Length;i++)
        {
            var rot = Quaternion.Euler(0,0,i*15);
            Vector2 p = ring.center + (Vector2)(rot*Vector3.right)*2;
            ring.rim[i] = Box(p.x,p.y,.16f,.44f,Ice,10);
            ring.rim[i].transform.rotation = rot;
        }
        for (int i=0;i<3;i++) Box(x-3.3f-i*.72f,y+.18f*i,.5f,.1f,TrialLedge,-2);
    }

    SpriteRenderer Beacon(float x,float y,bool lit)
    {
        Box(x,y+1,.08f,2,Blue,-2);
        return Box(x+.5f,y+1.8f,1,.55f,lit ? Ice : Dim,-2);
    }

    void RidgeLayout()
    {
        TrialSolid("Left",new Rect(0,0,1,24),false);
        TrialSolid("Right",new Rect(bounds.width-1,0,1,24),false);
        checkpoint = null;
        if (room == 24)
        {
            spawn = new Vector2(5,10);
            runway = Shelf(1,9,10,TrialLedge,true);
            landing = Shelf(32,41,8,TrialGold,false);
            BreathAt(18,13);
            BreathAt(29,12);
            foreach (int x in new[]{10,21,32}) Symbol(new Vector2(x,14),0,landing);
        }
        else if (room == 25)
        {
            spawn = new Vector2(5,6);
            Shelf(1,8,6,TrialLedge,true);
            runway = Shelf(16,24,9,Blue,saved);
            landing = Shelf(32,41,10,TrialGold,false);
            Spring("side",new Rect(9,2.7f,4,.6f));
            Spring("up",new Rect(24.5f,4.7f,4,.6f));
            Symbol(new Vector2(12,5),45,runway);
            Symbol(new Vector2(26,7),90,landing);
            checkpoint = new Vector2(20,9);
            checkpointArea = new Rect(15.5f,8.8f,9,.5f);
            pennant = Beacon(20,9,saved);
        }
        else
        {
            spawn = new Vector2(6,15);
            Shelf(4,10,15,TrialLedge,true);
            Shelf(1,12,5,TrialLedge,true);
            Symbol(new Vector2(2.5f,12),-90,null);
            for (int i=0;i<2;i++)
            {
                int x = 30+22*i;
                banks[i] = Shelf(x-4,x+4,5,Blue,true);
                flags[i] = Beacon(x,5,ridgeStage>i);
            }
            runway = banks[0];
            if (saved) checkpoint = new Vector2(8+22*ridgeStage,5);
            landing = Shelf(72,83,5,TrialGold,true);
            Shelf(71,77,9,TrialLedge,true);
            for (int i=0;i<3;i++)
            {
                BreathAt(21+22*i,9);
                BreathAt(24+18*i,19-3*i);
                Symbol(new Vector2(11+22*i,8),0,null);
                Symbol(new Vector2(15+18*i,19-3*i),0,null);
                for (int j=0;j<5;j++)
                {
                    float x = 13+22*i+j*2.6f;
                    Chevron(new Vector2(x,4),i == 2 ? -1 : 1,TrialLedge);
                    Box(x,6,.09f,1.35f,Dim,-3);
                }
            }
            // 第二蓝台上方的下沉气流，留出高空冲刺通道。
            for (int x=49;x<=55;x+=2)
            {
                Box(x,9,.1f,5,TrialLedge,-3);
                for (int y=7;y<=11;y+=2)
                    for (int side=-1;side<=1;side+=2)
                        Box(x+.22f*side,y,.65f,.13f,TrialLedge,-2).transform.rotation =
                            Quaternion.Euler(0,0,45*side);
            }
            Symbol(new Vector2(65,12),0,null);
        }
        goal = new Rect(landing.transform.position.x-landing.size.x/2-.5f,
            landing.transform.position.y-.1f,landing.size.x+1,.5f);
        previousChest = (checkpoint ?? spawn)+Vector2.up*.875f;
        fromHigh = false;
    }

    void CrossBreaths(Vector2 chest)
    {
        Vector2 delta = chest-previousChest;
        foreach (var ring in breaths)
        {
            var offset = ring.center-previousChest;
            float t = Mathf.Clamp01(Vector2.Dot(offset,delta)/Mathf.Max(.00001f,delta.sqrMagnitude));
            if (!ring.inside && !ring.spent && (offset-t*delta).sqrMagnitude <= 4)
            {
                bool refill = dash.RemainingUses == 0;
                bool wave = actor.Session.WaveUnlocked && !Flag;
                ring.flash = Time.time+.24f;
                if (refill)
                {
                    dash.RefillUses();
                    if (room == 28 && wellStage == 1) wingRestored = true;
                    wingFlash = ring.flash;
                    if (room == 24 && chain == 1+2*breaths.IndexOf(ring)) chain++;
                }
                if (wave)
                {
                    Uses.SetValue(actor.Session,1);
                    Spent.SetValue(actor.Session,false);
                    flagFlash = ring.flash;
                }
                ring.spent = refill || wave;
                Trace.Add($"Breath {ring.center} wing={refill} flag={wave} at {feet} frame={cursor}");
            }
            ring.inside = (ring.center-chest).sqrMagnitude <= 4;
            foreach (var part in ring.rim)
                part.color = ring.flash > Time.time ? Color.white : ring.spent ? Dim : Ice;
        }
        previousChest = chest;
    }

    bool TickRidge()
    {
        var ctx = controller.Context;
        CrossBreaths(ctx.Motor.Body.position);
        if ((room == 24 && feet.y < 7.5f) || (room == 25 && saved && feet.y < 4))
        {
            Retry();
            return true;
        }
        if (room != 26) return false;
        if (feet.y > 13) fromHigh = true;
        if (grounded)
        {
            fromHigh = false;
            for (int i=ridgeStage;i<2;i++)
                if (ctx.Sensors.Ground == banks[i])
                {
                    flags[i].color = Ice;
                    ridgeStage = i+1;
                    saved = true;
                    Trace.Add($"Bank {ridgeStage} at {feet}");
                }
        }
        // 低飞经过蓝台时压落，起跳不受影响。末沟只回送失高度的上路玩家。
        if (!dashing && !grounded && feet.x >= 48 && feet.x < 56 &&
            feet.y < 11.6f && ctx.Motor.Body.linearVelocityY < 0)
            ctx.Motor.Body.linearVelocityY = Mathf.Min(-12,ctx.Motor.Body.linearVelocityY);
        if (!dashing && !grounded && feet.y < 9.5f)
            for (int i=0;i<3;i++)
            {
                float distance = (i == 2 ? 72 : 26+22*i)-feet.x;
                if (distance <= 0 || distance >= (i == 2 ? 16 : 14)) continue;
                if (fromHigh && ctx.Motor.Body.linearVelocityY < 0)
                {
                    if (i == 2 && feet.y >= 8.8f) continue;
                    ctx.Motor.Body.linearVelocityX = i == 2 ? -16 : 14;
                    ctx.Motor.Body.linearVelocityY = i == 2 ? -2 : -3;
                }
                else if (flying) ctx.Motor.Body.linearVelocityY = -6.5f;
            }
        return false;
    }

    string RidgeHint()
    {
        if (room == 24)
            return chain == 5 ? "三冲完成    ·    松伞落金台" :
                $"双环三冲  {chain}/5    ·    {(chain % 2 == 0 ? "向右水平冲" : "按住空格滑入亮环补翼")}    ·    漏环按 R 重试";
        if (room == 25)
            return !saved ? "走下岸弹斜菇，松方向收速，滑落蓝旗" :
                "蓝台右缘走落，松方向弹竖菇，转右，水平冲后滑翔到金台";
        if (feet.y >= 8.9f && feet.x >= 70) return "上岸成功    ·    继续右行落金台";
        return feet.y > 11 ? "上路三环四冲    ·    起点向左落下走普通线    ·    失手松伞顺风落下岸" :
            $"下路蓝旗  {ridgeStage}/2    ·    岸边长跳，水平冲后滑入环，再冲过沉风    ·    右端落金台";
    }
}
#endif
