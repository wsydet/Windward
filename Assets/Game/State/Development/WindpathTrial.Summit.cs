#if UNITY_EDITOR
using System.Collections.Generic;
using Game.Entity;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

internal sealed partial class WindpathTrial
{
    [MenuItem("风径/风径候选/C3 山顶 S1–S3")]
    public static void Peak() => Begin(21);

    bool Summit => room >= 21 && room <= 30;
    readonly List<Object> copies = new();
    EntityPowerRuntime dash;
    bool dashing, aboard, launched;
    Key firstPress;
    bool keyboardAssist = true, assistThisStep;
    Keyboard shiftSource;

    // 每个原生事件在设备状态写入前观察。单个事件两键同时变为按下才以冲刺优先。
    void SummitEvent(InputEventPtr e,InputDevice source)
    {
        if (!ready || firstPress != Key.None || source is not Keyboard keyboard ||
            (device != null && keyboard != device) || e.handled ||
            (!e.IsA<StateEvent>() && !e.IsA<DeltaStateEvent>())) return;

        bool Press(Key key) => !keyboard[key].isPressed &&
            keyboard[key].ReadValueFromEvent(e,out float value) && value >= keyboard[key].pressPointOrDefault;
        if (Press(Key.LeftShift))
        {
            firstPress = Key.LeftShift;
            shiftSource = keyboard;
        }
        else if (Press(Key.J)) firstPress = Key.J;
    }

    void ResolveSummitInput()
    {
        var session = actor.Session;
        var ctx = controller.Context;
        // 清掉被拒动作的按下沿，不改变次数或持续风场。长按不会在动作结束时补发。
        if (session.InAction || (firstPress == Key.J && session.CanWave))
            ctx.Input.ConsumeDash();
        if (ctx.Dash.IsActive || (firstPress == Key.LeftShift && !grounded && dash.RemainingUses > 0 &&
            !session.InAction && ctx.Wall.ProtectionRemaining <= 0))
            session.ApplyRoomEligibility(true);
        if (firstPress != Key.None) Trace.Add($"First {firstPress} dash={ctx.Dash.IsActive} wave={session.InAction}");
        assistThisStep = keyboardAssist && room == 21 && saved && !landing.enabled &&
            firstPress == Key.LeftShift && shiftSource != null && shiftSource.dKey.isPressed &&
            !shiftSource.wKey.isPressed && !shiftSource.sKey.isPressed && !grounded &&
            !session.InAction && !ctx.Dash.IsActive;
        shiftSource = null;
        firstPress = Key.None;
    }
    Vector2 direction;
    static readonly Color Ice = new Color32(84,240,255,255);
    static readonly Color Blue = new Color32(78,165,255,255);
    readonly SpriteRenderer[] wing = new SpriteRenderer[3];
    readonly Dictionary<BoxCollider2D,SpriteRenderer> decks = new();
    readonly List<(SpriteRenderer mark,BoxCollider2D target)> symbols = new();
    BoxCollider2D low, leftFace, rightFace;
    SpriteRenderer pennant;
    Vector2 target;
    EntityTranslationSupport2D cloud;
    Vector2 nearCloud, farCloud;
    float cloudTime;
    float rideHintRemaining;

    // 只克隆修改链，角色原方案和技能资产保持只读。
    PlayerScheme LocalScheme()
    {
        var scheme = Instantiate(AssetDatabase.LoadAssetAtPath<PlayerScheme>(
            "Assets/GameResource/Windward/Shared/PlayerScheme/807358c2/Scheme.asset"));
        copies.Add(scheme);
        using var local = new SerializedObject(scheme);
        var powers = local.FindProperty("_powers");
        powers.objectReferenceValue = Instantiate(powers.objectReferenceValue);
        copies.Add(powers.objectReferenceValue);
        using var table = new SerializedObject(powers.objectReferenceValue);
        foreach (string group in new[]{"_abilities","_skills"})
        {
            var entries = table.FindProperty(group);
            for (int i=0;i<entries.arraySize;i++)
            {
                var item = entries.GetArrayElementAtIndex(i);
                var def = item.FindPropertyRelative("_definition");
                if (def.objectReferenceValue.name != "AirDashSkill") continue;
                def.objectReferenceValue = Instantiate(def.objectReferenceValue);
                copies.Add(def.objectReferenceValue);
                using var spec = new SerializedObject(def.objectReferenceValue);
                spec.FindProperty("_limitedUses").boolValue = true;
                spec.FindProperty("_cooldownSeconds").floatValue = 0;
                spec.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        table.ApplyModifiedPropertiesWithoutUndo();
        local.ApplyModifiedPropertiesWithoutUndo();
        return scheme;
    }

    BoxCollider2D Shelf(float a,float b,float y,Color tint,bool active)
    {
        var shelf = TrialSolid("Summit",new Rect(a,y-.24f,b-a,.24f),true);
        decks[shelf] = Box((a+b)/2,y-.18f,b-a,.36f,tint,-4);
        for (float x=a+.35f;x<b;x+=.8f) Box(x,y-.08f,.45f,.12f,tint,-5);
        shelf.enabled = decks[shelf].enabled = active;
        return shelf;
    }

    void EnableShelf(BoxCollider2D shelf)
    {
        if (shelf.enabled) return;
        shelf.enabled = decks[shelf].enabled = true;
        Trace.Add($"Open {shelf.transform.position} at {feet}");
    }

    void Symbol(Vector2 p,float angle,BoxCollider2D shelf,bool canopy=false)
    {
        void Stroke(float x,float y,float length,float degrees)
        {
            Vector3 point = (Vector3)p + Quaternion.Euler(0,0,angle)*new Vector3(x,y);
            var stroke = Box(point.x,point.y,length,.15f,Ice,1);
            stroke.transform.rotation = Quaternion.Euler(0,0,angle+degrees);
            symbols.Add((stroke,shelf));
        }
        if (canopy)
        {
            Stroke(0,.38f,1,0);
            Stroke(-.72f,.18f,.68f,40);
            Stroke(.72f,.18f,.68f,-40);
            Stroke(0,-.13f,1,90);
            return;
        }
        Stroke(0,0,2,0);
        Stroke(.6f,.32f,1,-40);
        Stroke(.6f,-.32f,1,40);
        Stroke(-.75f,.28f,.62f,0);
        Stroke(-.75f,-.28f,.62f,0);
    }

    void SummitLayout()
    {
        roomCode = "S"+(room-20);
        bounds = new Rect(0,0,42,24);
        core = new Rect(1,1.8f,40,21.2f);
        token13 = null;
        tokenMarker = preview = gate = null;
        climbingWall = lowerWall = low = leftFace = rightFace = null;
        flowers.Clear();
        pickups.Clear();
        decks.Clear();
        symbols.Clear();
        cloud = null;
        firstPress = Key.None;
        dashing = launched = aboard = false;
        ResetRidge();
        if (room == 28) { bounds.height = 48; core.height = 46; }
        TrialHorizon();
        for (int i=0;i<wing.Length;i++) wing[i] = Box(0,0,.1f,.1f,Ice,92+i);
        if (room >= 27) { CrestLayout(); return; }
        if (room >= 24) { RidgeLayout(); return; }
        spawn = new Vector2(4,2);
        Shelf(1,8,2,TrialLedge,true);
        TrialSolid("Left",new Rect(0,0,1,24),false);
        TrialSolid("Right",new Rect(41,0,1,24),false);
        if (room == 21)
        {
            // 浅槽走回岸边，第二段跳回蓝台。
            Shelf(8,41,2,Dim,true);
            runway = Shelf(16,24,4,Blue,saved);
            landing = Shelf(31,39,10,TrialGold,false);
            Symbol(new Vector2(13,6),0,runway);
            Symbol(new Vector2(27,10),45,landing);
            target = saved ? new Vector2(27,10) : new Vector2(13,6);
            for (int i=0;i<8;i++)
            {
                float angle = i*45;
                var point = Quaternion.Euler(0,0,angle)*Vector3.right;
                Box(4+point.x*1.25f,8+point.y*1.25f,.92f,.15f,Ice,-1).transform.rotation = Quaternion.Euler(0,0,angle);
            }
        }
        else if (room == 22)
        {
            target = new Vector2(12,6);
            low = Shelf(17,25,2,Ice,saved);
            runway = Shelf(13,21,9,Blue,saved);
            landing = Shelf(18,26,16,TrialGold,false);
            rightFace = TrialSolid("East",new Rect(25,0,1,15.6f),false);
            leftFace = TrialSolid("West",new Rect(12,9,1,13),false);
            Box(25.5f,7.8f,1,15.6f,TrialRock,-8);
            Box(12.5f,15.5f,1,13,TrialRock,-8);
            Symbol(target,0,low);
            Symbol(new Vector2(23.5f,7),145,runway);
            Symbol(new Vector2(14.5f,14),35,landing);
        }
        else
        {
            runway = Shelf(19,27,6,Blue,saved);
            landing = Shelf(33,41,8,TrialGold,false);
            Symbol(new Vector2(20,11),0,runway,true);
            Symbol(new Vector2(35,15),0,landing,true);
            StartCloud();
        }
        var p = runway.transform.position;
        checkpoint = new Vector2(p.x,p.y+.12f);
        checkpointArea = new Rect(p.x-4.55f,p.y-.1f,9.1f,.5f);
        Box(p.x,p.y+1,.08f,2,Blue,-2);
        pennant = Box(p.x+.5f,p.y+1.8f,1,.55f,saved ? Ice : Dim,-2);
        goal = new Rect(landing.transform.position.x-4.55f,landing.transform.position.y-.1f,9.1f,.5f);
    }

    void SummitSave()
    {
        pennant.color = Ice;
        if (room == 21) target = new Vector2(27,10);
        if (room == 23) StartCloud();
    }

    void StartCloud()
    {
        if (cloud) cloud.gameObject.SetActive(false);
        nearCloud = saved ? new Vector2(26,9) : new Vector2(10,6);
        farCloud = saved ? new Vector2(31,13) : new Vector2(17,9);
        cloudTime = 0;
        rideHintRemaining = 0;
        launched = aboard = false;
        var hull = TrialSolid("Cloud",new Rect(nearCloud.x-4,nearCloud.y-.4f,8,.4f),true);
        hull.gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        cloud = hull.gameObject.AddComponent<EntityTranslationSupport2D>();
        for (int i=-3;i<=3;i++)
            Box(nearCloud.x+i,nearCloud.y-.3f,2,i%2==0?.6f:1,Color.white,-4).transform.SetParent(cloud.transform,true);
    }

    void TickCloud()
    {
        cloudTime = (cloudTime+Time.fixedDeltaTime)%7;
        float t = Mathf.Clamp01(1-Mathf.Abs(cloudTime-4)/2.5f);
        Vector2 next = Vector2.Lerp(nearCloud,farCloud,t)-Vector2.up*.2f;
        cloud.SetVelocity((next-cloud.Body.position)/Time.fixedDeltaTime);
        var ctx = controller.Context;
        bool riding = ctx.Support.Source == cloud;
        if (aboard && controller.CurrentStateId == "jump" && ctx.Motor.Body.linearVelocityY > 4)
        {
            if (!launched) Trace.Add("Cloud jump "+feet);
            launched = true;
        }
        if (riding && !aboard) Trace.Add("Cloud ride "+feet);
        aboard = riding;
        // 云起步时支撑可能短暂中断，只延续提示，不影响跳离判定。
        rideHintRemaining = launched ? 0 : riding ? .1f : Mathf.Max(0, rideHintRemaining - Time.fixedDeltaTime);
        if (grounded && controller.CurrentStateId != "jump") launched = false;
        if (launched && flying) EnableShelf(saved ? landing : runway);
        rideTrace += $" cloud={cloud.Body.position}/{riding}/{launched}";
    }

    void SummitMotion(bool hadFlag)
    {
        var ctx = controller.Context;
        var body = ctx.Motor.Body;
        bool stationaryFloor = grounded && ctx.Sensors.Ground && !ctx.Sensors.Ground.attachedRigidbody;
        if (stationaryFloor) dash.RefillUses();
        else if (!hadFlag && Flag) Uses.SetValue(actor.Session,0);
        if (ctx.Dash.IsActive && !dashing)
        {
            direction = new Vector2(System.Math.Sign(ctx.Input.Horizontal),System.Math.Sign(ctx.Input.Vertical));
            if (direction == Vector2.zero) direction.x = ctx.Dash.Direction;
            if (assistThisStep && direction == Vector2.right &&
                feet.x >= 21 && feet.x <= 26 && feet.y >= 5 && feet.y <= 9)
            {
                direction.y = 1;
                Trace.Add("Keyboard assist "+feet);
            }
            direction.Normalize();
            if (room == 24 && chain % 2 == 0 && chain < 5 && direction == Vector2.right)
                if (++chain == 5) EnableShelf(landing);
            Trace.Add($"Dash {direction} at {feet}");
        }
        // 最后一帧也按物理已到达的位置判定。
        if ((dashing || ctx.Dash.IsActive) && room <= 22 && direction.x > 0 &&
            (room == 21 && saved ? direction.y > 0 : direction.y == 0) &&
            Mathf.Abs(body.position.x-target.x) < 1.4f && Mathf.Abs(body.position.y-target.y) < 2.2f)
            EnableShelf(room == 22 ? low : saved ? landing : runway);
        dashing = ctx.Dash.IsActive;
        if (dashing) body.linearVelocity = direction*25;
    }

    bool TickSummit(bool jumpingFromWall)
    {
        var ctx = controller.Context;
        if (room >= 27 && TickCrest(jumpingFromWall)) return true;
        if (room is >= 24 and <= 26 && TickRidge()) return true;
        rideTrace = $" dash={dashing} wing={dash.RemainingUses} flag={Flag} glide={flying} blue={runway.enabled} gold={landing.enabled}";
        if (room == 23)
        {
            if (saved && feet.y < 5.75f) { Retry(); return true; }
            TickCloud();
        }
        if (room == 22)
        {
            if (!jumpingFromWall && controller.CurrentStateId == "wall-jump")
            {
                Trace.Add($"Kick {ctx.ContactWall} {feet}");
                if (!saved && low.enabled && ctx.Sensors.RightWall == rightFace && ctx.ContactWall == 1) EnableShelf(runway);
                if (saved && ctx.Sensors.LeftWall == leftFace && ctx.ContactWall == -1) EnableShelf(landing);
            }
            if (saved && feet.y < 8.75f) { Retry(); return true; }
        }
        foreach (var (mark,shelf) in symbols)
            mark.color = shelf && shelf.enabled ? TrialGold : Ice;
        return false;
    }

    void DrawWing()
    {
        for (int i=0;i<wing.Length;i++)
        {
            var piece = wing[i];
            piece.transform.position = player.position + new Vector3(.42f+.1f*i,(flying?3.25f:1.6f)-i*.18f);
            piece.transform.rotation = Quaternion.Euler(0,0,25);
            piece.transform.localScale = new Vector3(.95f-.22f*i,.13f,1);
            piece.color = Time.time < wingFlash ? Color.white : dash.RemainingUses>0 ? Ice : Dim;
        }
    }

    string SummitHint()
    {
        if (room == 30 && summitResult != null) return confirmNewRun
            ? "清空本局背包和首次登顶记录？    Y 确认新局    Esc 取消"
            : "Enter 回访本局（保留背包）    ·    N 开始新局";
        if (won) return "抵达金台    ·    Enter 下一房";
        if (room >= 27) return CrestHint();
        if (room >= 24) return RidgeHint();
        if (room == 21 && saved && !landing.enabled)
            return keyboardAssist ? "蓝台右缘跳，D+左Shift 自动右上    ·    W/S 手动    ·    F7 键盘辅助 开" :
                "蓝台右缘跳，W+D+左Shift 斜上冲    ·    F7 键盘辅助 关";
        if (room == 23)
        {
            string coast = saved ? "金台" : "蓝旗";
            string leg = saved ? "第二段" : "第一段";
            if (saved ? landing.enabled : runway.enabled)
                return $"向右滑翔到{coast}上方，再松开空格落岸";
            if (launched) return $"向右按住空格滑翔，展开{coast}";
            if (rideHintRemaining > 0) return cloudTime >= 2.55f && cloudTime <= 4.3f
                ? $"现在向右跳离！按住空格滑翔到{coast}"
                : $"松开空格随云移动    ·    等到高处再向右跳往{coast}";
            return cloudTime < 1.5f || cloudTime > 6.5f
                ? $"{leg}云已靠岸    ·    现在向右跳上云，落稳松开空格    →    {coast}"
                : $"{leg}岸边等云返回    ·    靠岸再向右跳上云    →    {coast}";
        }
        if (landing.enabled) return "金台已展开    ·    松开空格落到金台";
        if (runway.enabled && !saved) return "蓝台已展开    ·    松开空格落到蓝旗下存点";
        if (room == 22 && low.enabled)
            return saved ? "贴左壁直跳，松跳再按空格向右蹬" : "落到下台，贴右壁直跳，松跳再按空格向左蹬";
        if (grounded && saved && feet.y<3) return "浅槽    ·    跳回蓝旗或按 R 重试";
        if (dash.RemainingUses==0 && !dashing) return "未穿过翼标    ·    落地补翼或按 R 重试";
        return saved ? "蓝台右缘跳，W+D+左Shift 斜上冲穿翼标，按住空格滑翔" :
            "岸边向右跳，D+左Shift 水平穿翼标，按住空格滑翔";
    }
}
#endif
