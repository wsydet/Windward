#if UNITY_EDITOR
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Input;
using Game.Module;
using Game.Player;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

internal sealed partial class WindpathIntegrationLab : MonoBehaviour
{
    const string Token = "Windward.WindpathIntegrationLab";
    static readonly string[] Names = {"环上轻盈","折翼连招","蹬墙","弹射","风舟","P2 旗坡","F8 树冠环"};
    bool CanDash => room<18 || compare;
    bool compare, flying;
    int aboard, contacts;
    string feedback;
    bool touching;
    string Stock => $"旗{actor.Session.RemainingUses} 冲{(Move?1:0)}";
    void Contact(string label)
    {
        // 正式会话先响应 Accepted 自动补旗。实验按弹射前的余量做对照。
        if (room==16 && !hadFlag) Uses.SetValue(actor.Session,0);
        string before = Stock;
        if (compare)
        {
            Spent.SetValue(actor.Session,false);
            Uses.SetValue(actor.Session,1);
            dash.RefillUses();
        }
        feedback = $"{label} ×{++contacts}  {before} → {Stock}";
        Trace.Add(feedback);
    }
    int entry, room, failures;
    Transform root, player;
    Vector2 spawn, feet;
    Rect goal;
    bool grounded, ready, won, loading;
    Camera view;
    Sprite tile;
    readonly PlayerModule trial = new PlayerModule();
    PlayerController controller;
    WindwardFlagActor actor;
    GameInputRequest inputLease;
    string sequence;
    int cursor;
    Keyboard device;
    public readonly List<string> Trace = new();
    public string Status => $"{room} G={compare} ready={ready} pos={feet} grounded={grounded} goal={won} retries={failures} {feedback}";
    [MenuItem("风径/B7 能力整合/E13–E19")]
    public static void Launch() => Begin(13);
    static void Begin(int first)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        SessionState.SetInt(Token, first);
        EditorApplication.EnterPlaymode();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        int first = SessionState.GetInt(Token, 0);
        if (first == 0) return;
        SessionState.EraseInt(Token);
        var host = new GameObject("B7 Integration Lab");
        DontDestroyOnLoad(host);
        host.AddComponent<WindpathIntegrationLab>().entry = first;
    }

    async UniTaskVoid StartTrial()
    {
        await UniTask.WaitUntil(() => GameLauncher.IsValid && GameLauncher.Instance.Fsm != null &&
            GameLauncher.Instance.Fsm.Is<MainState>() && !GameLauncher.Instance.Fsm.IsTransitioning,
            cancellationToken: destroyCancellationToken);
        await UniTask.Delay(500, ignoreTimeScale:true, cancellationToken:destroyCancellationToken);
        Ember.UI.EUIManager.Instance.ClosePageByDef(Game.UI.GamePages.EUIMainPage);
        Ember.UI.EUIManager.Instance.ClearBackground();
        view = gameObject.AddComponent<Camera>();
        view.orthographic = true;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color32(13, 28, 47, 255);
        view.depth = 100;
        tile = Sprite.Create(Texture2D.whiteTexture, new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),
            new Vector2(.5f,.5f), Texture2D.whiteTexture.width);
        inputLease = GameInputModule.Instance.Service.Request(this, 10000, new GameInputRule("gameplay", GameInputPermission.Allow));
        ((IEmberModule)trial).OnInit();
        Open(entry);
    }

    void Start()
    {
        EditorApplication.playModeStateChanged += OnMode;
        StartTrial().Forget();
    }

    void OnMode(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode) DisposeTrial();
    }

    SpriteRenderer Box(float x,float y,float w,float h,Color color,int order)
    {
        var item = new GameObject("Mark").AddComponent<SpriteRenderer>();
        item.transform.SetParent(root,false);
        item.transform.localPosition = new Vector3(x,y);
        item.transform.localScale = new Vector3(w,h,1);
        item.sprite = tile;
        item.color = color;
        item.sortingLayerName = "WW_Terrain";
        item.sortingOrder = order;
        return item;
    }

    public void Open(int index) => Build(index,false).Forget();

    async UniTask Build(int index,bool retry)
    {
        if (disposed || !view || !tile || loading || index < 13 || index > 19) return;
        loading = true;
        try
        {
            ReleaseRoom();
            if (!retry) { failures = 0; Trace.Clear(); compare = false; }
            else failures++;
            room = index;
            root = new GameObject("B7 E" + room).transform;
            Layout();
            contacts = aboard = 0;
            touching = false;
            feedback = "";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameResource/Player/Windward/WindwardPlayer.prefab");
            player = Instantiate(prefab,root).transform;
            pose = player.GetComponentInChildren<SpriteRenderer>();
            // jump6 最后一格右侧为背旗。保留原轴心、握杆和角色，仅在实验内使用裁窄的悬挂姿势。
            var sheet = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/GameResource/Player/Windward/Sheets/jump6.png");
            hanging = Sprite.Create(sheet,new Rect(224,0,21,26),new Vector2(16f/21,.5f),10);
            copies.Add(hanging);
            previousPose = null;
            actor = player.gameObject.AddComponent<WindwardFlagActor>();
            player.gameObject.AddComponent<Game.WindwardFlow.WindwardLife>();
            actor.ConfigureArrival(true,1);
            if (room==16 && !player.GetComponent<PlayerLaunchTarget2D>()) player.gameObject.AddComponent<PlayerLaunchTarget2D>();
            controller = player.GetComponent<PlayerController>();
            var config = Instantiate(Resources.Load<PlayerConfig>(PlayerModule.CONFIG_PATH));
            using var so = new SerializedObject(config);
            so.FindProperty("_scheme").objectReferenceValue = LocalScheme();
            so.FindProperty("_scene").stringValue = player.gameObject.scene.name;
            so.ApplyModifiedPropertiesWithoutUndo();
            feet = spawn;
            Physics2D.SyncTransforms();
            using var request = PlayerEntryRequest.ForLevelTrial("windpath-integration-lab",config.Scene+".unity",config,spawn+Vector2.up*.9f);
            Destroy(config);
            using var session = await trial.PrepareAsync(controller,request,GameInputModule.Instance,
                PlayerDataModule.Instance,destroyCancellationToken);
            var ctx = controller.Context;
            foreach (string id in new[]{"air-jump","ledge-hang","ledge-climb","wall-jump","wall-slide"})
                if (ctx.Abilities.TryGet(id,out var power)) power.SetOpen(room==15 && id.StartsWith("wall-"));
            foreach (string id in new[]{"ground-dash","air-dash"})
                if (ctx.Skills.TryGet(id,out var skill)) skill.SetOpen(CanDash && id == "air-dash");
            ctx.Skills.TryGet("air-dash",out dash);
            trial.StartSession(session);
            ready = true;
            flying = won = grounded = dashing = false;
            light = flash = 0;
            hadFlag = hadMove = true;
            Trace.Add("Start "+room);
        }
        finally { loading = false; }
    }

    void ReleaseRoom()
    {
        ready = won = false;
        if (device != null) EndReplay();
        if (!root) return;
        RestoreGravity();
        rings.Clear();
        ferries.Clear();
        ClearCanopy();
        trial.StopSession();
        foreach (var copy in copies) Destroy(copy);
        copies.Clear();
        root.gameObject.SetActive(false);
        Destroy(root.gameObject);
    }

    bool disposed;
    void OnDestroy() => DisposeTrial();

    void DisposeTrial()
    {
        if (disposed) return;
        disposed = true;
        EditorApplication.playModeStateChanged -= OnMode;
        ReleaseRoom();
        ((IEmberModule)trial).OnDestroy();
        inputLease?.Dispose();
        if (tile) Destroy(tile);
    }

    public void Replay(int index,string keys,bool alternate=false)
    {
        if (!ready || loading || index < 13 || index > 19) return;
        compare=alternate;
        Trace.Clear();
        failures=-1;
        Build(index,true).Forget();
        QueueKeys(keys);
    }

    public void ContinueReplay(string keys)
    {
        if (ready && !loading && device == null) QueueKeys(keys);
    }

    void QueueKeys(string keys)
    {
        sequence = keys;
        cursor = 0;
        actions = GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
        originalDevices = actions.devices.HasValue
            ? new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(actions.devices.Value.ToArray())
            : null;
        device = InputSystem.AddDevice<Keyboard>();
        actions.devices = new InputDevice[] { device };
    }

    InputActionAsset actions;
    UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>? originalDevices;
    void EndReplay()
    {
        if (actions) actions.devices = originalDevices;
        if (device.added) InputSystem.RemoveDevice(device);
        device = null;
    }

    void FixedUpdate()
    {
        if (!ready || !EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (device != null)
        {
            int mask = cursor < sequence.Length ? System.Convert.ToInt32(sequence.Substring(cursor,2),16) : 0;
            var keys = new List<Key>();
            if ((mask&1)!=0) keys.Add(Key.D);
            if ((mask&2)!=0) keys.Add(Key.A);
            if ((mask&4)!=0) keys.Add(Key.Space);
            if ((mask&8)!=0) keys.Add(Key.J);
            if ((mask&16)!=0) keys.Add(Key.LeftShift);
            if ((mask&32)!=0) keys.Add(Key.W);
            if ((mask&64)!=0) keys.Add(Key.S);
            InputSystem.QueueStateEvent(device,new KeyboardState(keys.ToArray()));
            if ((cursor += 2) > sequence.Length+4) EndReplay();
        }
        var ctx = controller.Context;
        RestoreGravity();
        RestoreRingGravity();
        bool jumping = controller.CurrentStateId=="wall-jump";
        ((IEmberFixedUpdate)trial).FixedUpdate();
        var body = ctx.Motor.Body;
        feet = body.position - Vector2.up*.875f;
        grounded = ctx.JumpWindow.HasGroundSupport;
        if (ctx.Dash.IsActive)
        {
            if (!dashing)
            {
                direction = new Vector2(Mathf.Sign(ctx.Input.Horizontal), Mathf.Sign(ctx.Input.Vertical));
                if (ctx.Input.Horizontal == 0) direction.x = 0;
                if (ctx.Input.Vertical == 0) direction.y = 0;
                if (direction == Vector2.zero) direction.x = ctx.Dash.Direction;
                direction.Normalize();
            }
            body.linearVelocity = direction * 23;
        }
        dashing = ctx.Dash.IsActive;
        if (room==15)
        {
            if (!touching && ctx.ContactWall!=0) Trace.Add("触墙 "+Stock);
            touching = ctx.ContactWall!=0;
            if (!jumping && controller.CurrentStateId=="wall-jump") Contact("蹬墙");
        }
        if (room==17)
        {
            var trip = ferries[0];
            TickFerry(trip);
            if (trip.riding && grounded)
            {
                // 暂缓原生落地补旗，连续承载五步才算站稳。
                if (!hadFlag && Flag) Uses.SetValue(actor.Session,0);
                if (++aboard==1) Trace.Add("登舟 "+Stock);
                if (aboard==5) Contact("站稳");
            }
            else aboard=0;
        }
        if (room==19)
        {
            var field = actor.Session.SelfField;
            TickRing(actor.Session,field && field.IsAlive && field.isActiveAndEnabled && field.Strong);
            TickRingEffects(actor.Session);
        }
        Tick(body);
        Glide(body,ctx.Input.JumpHeld);
        if (Trace.Count >= 3000) Trace.RemoveRange(0,500);
        if (!won) Trace.Add($"{cursor/2} {feet:F2} {controller.CurrentStateId} g={grounded} v={body.linearVelocity:F1} move={Move} flag={Flag} glide={flying} wall={ctx.ContactWall} boat={aboard} wave={actor.Session.InAction} waves={actor.Session.GeneratedCount} ring={ringSpent} light={light:F2} gravity={body.gravityScale:F2}");
        if (!core.Contains(feet)) { Retry(); return; }
        bool arrived = grounded && goal.Contains(feet);
        if (arrived && !won) Trace.Add("Arrived "+feet);
        won = arrived;
    }

    void Retry() => Build(room,true).Forget();

    void Update()
    {
        if (!ready || !EditorApplication.isPlayingOrWillChangePlaymode) return;
        ((IEmberUpdate)trial).Update();
        view.orthographicSize = Mathf.Max(12,21 / view.aspect);
        var kb = Keyboard.current;
        if (kb == null) return;
        for(int i=0;i<7;i++)
            if (kb[Key.Digit1+i].wasPressedThisFrame) { Open(13+i); return; }
        if (kb.rKey.wasPressedThisFrame) Retry();
        else if (kb.gKey.wasPressedThisFrame && room!=14) { compare=!compare; Retry(); }
        else if (kb.enterKey.wasPressedThisFrame && won) Open(room==19?13:room+1);
    }

    void OnGUI()
    {
        if (!ready) return;
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width/56,12,48), font = EditorStyles.label.font };
        style.normal.textColor = Color.white;
        void Strip(float top,string text)
        {
            var rect = new Rect(0,top,Screen.width,style.fontSize*2);
            GUI.color = new Color(.03f,.09f,.15f,.94f);
            GUI.DrawTexture(rect,Texture2D.whiteTexture);
            GUI.color = Color.white;
            int size = style.fontSize;
            float width = style.CalcSize(new GUIContent(text)).x;
            if (width > rect.width - 16)
                style.fontSize = Mathf.Max(1,Mathf.FloorToInt(size*(rect.width-16)/width));
            GUI.Label(rect,text,style);
            style.fontSize = size;
        }
        string mode = room switch {
            13 => compare?"穿环补满＋自动轻盈":"穿环只补满",
            14 => "空冲或挥旗后按住空格再展",
            15 or 16 or 17 => compare?"事件补满":"事件保留余量",
            _ => compare?"追加空冲与滑翔":"原能力"
        };
        string tip = room switch {
            13 => "环仅取一次，试试穿环后松开空格",
            14 => "按住空格滑翔，试右上冲再向左挥旗",
            15 => "贴右墙重新按跳才触发，向左落金台",
            16 => "从上方落到红菇弹射时触发",
            17 => "舟上站稳五步触发，朝右挥旗驱舟",
            18 => "高岸前起跳，向左挥旗，再按 D",
            _ => "左挥后趁强风穿环续旗，再左挥到右岸"
        };
        Strip(0,$"E{room} {Names[room-13]}   1–7 选房   R 重试   {(room==14?"":"G 切换")} {mode}   {Stock}  {feedback}");
        Strip(Screen.height-style.fontSize*2,won?"金台抵达 · Enter 下一房":
            $"AD 移动  空格跳  J 挥旗  {(CanDash?"下落按空格滑翔  Shift＋方向空冲":"")}   {tip}");
    }
    readonly List<Object> copies = new();
    Game.Entity.EntityPowerRuntime dash;
    bool Move => CanDash && dash.RemainingUses > 0;
    bool Flag => actor.Session.RemainingUses > 0;
    bool hadFlag, hadMove, dashing;
    Vector2 direction;
    float flash, light, gravity;
    Rigidbody2D scaled;
    static readonly Color Cyan = new Color32(72,237,255,255);
    static readonly Color Gold = new Color32(255,210,91,255);
    static readonly Color Dim = new Color32(92,108,132,255);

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

    sealed class Ring
    {
        public Vector2 center;
        public bool spent;
        public readonly List<SpriteRenderer> marks = new();
    }
    readonly List<Ring> rings = new();
    readonly SpriteRenderer[] badges = new SpriteRenderer[9];

    void Platform(float a,float b,float y,Color tint)
    {
        float x = (a+b)/2;
        var block = Box(x,y-.46f,b-a,.92f,new Color(.18f,.28f,.4f),1);
        block.gameObject.AddComponent<BoxCollider2D>();
        Box(x,y-.08f,b-a,.16f,tint,2);
        for (float t=a+.5f;t<b;t+=1) Box(t,y-.24f,.04f,.16f,tint,3);
    }

    void CreateIndicators()
    {
        for (int i=0;i<silk.Length;i++) silk[i]=Box(0,0,.1f,.1f,Color.red,80);
        for (int i=0;i<badges.Length;i++) badges[i]=Box(0,0,.1f,.1f,Cyan,90);
        badges[1].sortingOrder = 91;
    }

    void AddRing(float x,float y)
    {
        var ring = new Ring { center = new Vector2(x,y) };
        rings.Add(ring);
        for (int i=0;i<24;i++)
        {
            float a = i*15*Mathf.Deg2Rad;
            var dot = Box(x+2*Mathf.Cos(a),y+2*Mathf.Sin(a),.16f,.4f,Cyan,8);
            dot.transform.rotation = Quaternion.Euler(0,0,i*15);
            ring.marks.Add(dot);
        }
    }

    void RestoreGravity()
    {
        if (scaled) scaled.gravityScale = gravity;
        scaled = null;
    }

    void Tick(Rigidbody2D body)
    {
        light = Mathf.Max(0,light-Time.fixedDeltaTime);
        flash = Mathf.Max(0,flash-Time.fixedDeltaTime);
        if (grounded)
        {
            light = 0;
            if (room!=17 || !ferries[0].riding) dash.RefillUses();
        }
        foreach (var ring in rings)
        {
            if (ring.spent || grounded || Vector2.Distance(body.position,ring.center)>2.2f) continue;
            ring.spent = true;
            foreach (var dot in ring.marks) { dot.color = Dim; dot.transform.localScale *= .5f; }
            Spent.SetValue(actor.Session,false);
            Uses.SetValue(actor.Session,1);
            dash.RefillUses();
            light = compare ? .85f : 0;
            flash = .12f;
            Trace.Add("Ring "+ring.center+" at "+feet);
        }
        if (light>0 && body.linearVelocityY<0 && body.gravityScale>0)
        {
            scaled = body;
            gravity = body.gravityScale;
            body.gravityScale *= .1f;
        }
        if (Move && !hadMove || Flag && !hadFlag) flash = .12f;
        hadMove = Move;
        hadFlag = Flag;
    }

    readonly SpriteRenderer[] silk = new SpriteRenderer[21];
    void Glide(Rigidbody2D body,bool held)
    {
        flying = CanDash && held && !grounded && !dashing && !actor.Session.InAction &&
            body.linearVelocityY<=0 && controller.CurrentStateId!="wall-slide";
        if (!flying) return;
        if (!scaled) { scaled = body; gravity = body.gravityScale; }
        body.gravityScale = 0;
        body.linearVelocityY = light>0 || IsLight ? -.85f : -2.5f;
    }

    SpriteRenderer pose;
    Sprite hanging, previousPose;
    void Canopy()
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
            Piece(19+i,side*.83f,.99f+bob*.5f,.065f,1.83f+bob,-side*43,Gold);
        }
    }

    void LateUpdate()
    {
        if (!ready) return;
        Canopy();
        void Mark(int i,float x,float y,float w,float h,float angle,Color c)
        {
            var mark = badges[i];
            mark.transform.position = player.position + new Vector3(x,y+(flying && i<4 ? 1.65f : 0));
            mark.transform.rotation = Quaternion.Euler(0,0,angle);
            mark.transform.localScale = new Vector3(w,h,1);
            mark.color = c;
            mark.enabled = i >= 4 || i < 2 || CanDash;
        }
        Color red = !Flag ? Dim : flash>0 ? Color.white : new Color(1,.25f,.24f);
        Color blue = !Move ? Dim : flash>0 ? Color.white : Cyan;
        Mark(0,-.2f,1.45f,.08f,.82f,0,red);
        Mark(1,Flag ? -.62f : -.33f,1.6f,Flag ? .84f : .23f,.5f,0,red);
        if (flying)
        {
            Mark(0,-.42f,1.45f,.62f,.62f,45,Dim);
            Mark(1,-.42f,1.45f,.43f,.43f,45,Flag ? Gold : Color.black);
        }
        for(int i=0;i<2;i++)
        {
            Mark(2+i,.69f,1.65f-i*.35f,.92f,.2f,Move ? 25-i*24+6*Mathf.Sin(Time.time*7) : -72,blue);
        }
        for(int i=0;i<5;i++)
        {
            float phase = Mathf.Repeat(Time.time*3+i*.37f,1);
            Mark(4+i,(i-2)*.35f,-1.9f+phase,.09f,.45f,0,new Color(.56f,1,.81f,light>0 ? 1-phase : 0));
        }
    }
}
#endif
