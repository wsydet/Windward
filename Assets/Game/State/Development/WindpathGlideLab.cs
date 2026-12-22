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

internal sealed partial class WindpathGlideLab : MonoBehaviour
{
    const string Token = "Windward.WindpathGlideLab";
    static readonly string[] Names = { "举旗渡谷", "折翼再展", "上升风带", "风息接力", "同岸对照", "控风" };
    bool DoubleJump => room == 11 && compare;
    bool CanDash => room == 8 || room == 10;
    bool compare, flying, lifting;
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
    public string Status => $"{room} ready={ready} pos={feet} grounded={grounded} goal={won} retries={failures} jump={DoubleJump} glide={flying} lift={lifting}";

    [MenuItem("风径/B6 红旗滑翔/E7–E12")]
    public static void Launch() => Begin(7);

    [MenuItem("风径/B6 红旗滑翔/E12 控风")]
    public static void LaunchWind() => Begin(12);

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
        var host = new GameObject("B6 Glide Lab");
        DontDestroyOnLoad(host);
        host.AddComponent<WindpathGlideLab>().entry = first;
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
        if (disposed || !view || !tile || loading || index < 7 || index > 12) return;
        loading = true;
        try
        {
            ReleaseRoom();
            if (!retry) { failures = 0; Trace.Clear(); compare = false; }
            else failures++;
            room = index;
            root = new GameObject("B6 E" + room).transform;
            Layout();
            view.transform.position = new Vector3(0,0,-20);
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
            controller = player.GetComponent<PlayerController>();
            var config = Instantiate(Resources.Load<PlayerConfig>(PlayerModule.CONFIG_PATH));
            using var so = new SerializedObject(config);
            so.FindProperty("_scheme").objectReferenceValue = LocalScheme();
            so.FindProperty("_scene").stringValue = player.gameObject.scene.name;
            so.ApplyModifiedPropertiesWithoutUndo();
            feet = spawn;
            Physics2D.SyncTransforms();
            using var request = PlayerEntryRequest.ForLevelTrial("windpath-glide-lab",config.Scene+".unity",config,spawn+Vector2.up*.9f);
            Destroy(config);
            using var session = await trial.PrepareAsync(controller,request,GameInputModule.Instance,
                PlayerDataModule.Instance,destroyCancellationToken);
            var ctx = controller.Context;
            foreach (string id in new[]{"air-jump","ledge-hang","ledge-climb","wall-jump","wall-slide"})
                if (ctx.Abilities.TryGet(id,out var power)) power.SetOpen(DoubleJump && id == "air-jump");
            foreach (string id in new[]{"ground-dash","air-dash"})
                if (ctx.Skills.TryGet(id,out var skill)) skill.SetOpen(CanDash && id == "air-dash");
            ctx.Abilities.TryGet("air-jump",out jump);
            ctx.Skills.TryGet("air-dash",out dash);
            trial.StartSession(session);
            ready = true;
            lifting = flying = won = grounded = dashing = false;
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

    public void Replay(int index,string keys)
    {
        if (!ready || loading || index < 7 || index > 12) return;
        Open(index);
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
        Tick(body);
        Glide(body,ctx.Input.JumpHeld);
        if (Trace.Count >= 3000) Trace.RemoveRange(0,500);
        if (!won) Trace.Add($"{cursor/2} {feet:F2} {controller.CurrentStateId} g={grounded} v={body.linearVelocity:F1} move={Move} flag={Flag} glide={flying} lift={lifting} wave={actor.Session.InAction} waves={actor.Session.GeneratedCount} light={light:F2} gravity={body.gravityScale:F2}");
        if (room == 12 && feet.x >= -1.22f && feet.x <= 12.22f &&
            feet.y + 1.65f >= 6 + Mathf.Max(0,Mathf.Abs(Mathf.Repeat(feet.x,1)-.5f)-.28f))
        {
            Trace.Add("Spike "+feet);
            Retry();
            return;
        }
        if (feet.y < -10 || Mathf.Abs(feet.x)>20.6f || feet.y>9.4f) { Retry(); return; }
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
        for (int i=0;i<6;i++)
            if (kb[Key.Digit1+i].wasPressedThisFrame) { Open(i+7); return; }
        if (kb.rKey.wasPressedThisFrame) Retry();
        else if (room == 11 && kb.gKey.wasPressedThisFrame) { compare = !compare; Retry(); }
        else if (kb.enterKey.wasPressedThisFrame && won) Open(room==12 ? 7 : room+1);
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
        string mode = room == 12 ? "风中按住上升，松开惯性上冲后下落" : DoubleJump ? "空中再按空格二跳" : "下落按住空格滑翔，松开收旗";
        Strip(0,$"E{room}  {Names[room-7]}   1–6 选房   R 重试   AD 移动   空格跳   J 挥旗   {mode}");
        string tip = room switch
        {
            7 => "白线起跳，举旗飞向金台   ·   空中可反复展开，左右转向",
            8 => "左 Shift + WASD 八向空冲   ·   试试滑翔中斜上冲，按住空格再展旗",
            9 => "在青色风带里展旗上升   ·   松开下落，升高后向右滑出",
            12 => "左侧练习开合   ·   提前松开，间歇展旗从红刺下穿过（只判身体）   ·   向右滑出至金台",
            10 => "左 Shift + WASD 空冲，向左挥旗借力   ·   穿环恢复红旗和青翼，短暂轻盈",
            _ => $"G 切换并重来   ·   当前{(DoubleJump ? "二段跳" : "滑翔")}   ·   试试同一条起跳线"
        };
        Strip(Screen.height-style.fontSize*2,won ? "已抵达金台    ·    Enter "+(room==12?"返回 E7":"下一房") : tip);
        if (room == 12) WindControls(style.fontSize*2);
    }

    const float FreeFallSpeed = 20f; // 当前角色普通跳跃方案的终速
    float riseSpeed = 9f, windSpeed = 8f;
    float FallSpeed => FreeFallSpeed - windSpeed;

    void WindControls(float top)
    {
        var matrix = GUI.matrix;
        float scale = Mathf.Clamp(Screen.width / 1400f, .65f, 3f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale,scale,1));
        var label = new GUIStyle(GUI.skin.label) { font = EditorStyles.label.font, fontSize = 17 };
        float y = top/scale + 10;
        GUI.color = new Color(.03f,.09f,.15f,.96f);
        GUI.DrawTexture(new Rect(10,y,286,185),Texture2D.whiteTexture);
        GUI.color = Color.white;
        float Slider(string title,float value,float min,float max)
        {
            GUI.Label(new Rect(24,y+5,260,27),$"{title}    {value:F1} 格/秒",label);
            float next = GUI.HorizontalSlider(new Rect(24,y+36,256,24),value,min,max);
            y += 60;
            return Mathf.Round(next*10f)/10f;
        }
        riseSpeed = Slider("开伞上升速度",riseSpeed,1f,16f);
        windSpeed = Slider("上升风速",windSpeed,0f,FreeFallSpeed);
        float vy = controller.Context.Motor.Body.linearVelocityY;
        string motion = Mathf.Abs(vy)<.05f ? "静止" : vy>0 ? "向上" : "向下";
        GUI.contentColor = Cyan;
        GUI.Label(new Rect(24,y,260,28),$"收伞合成终速  ↓ {FallSpeed:F1} 格/秒",label);
        GUI.contentColor = Color.white;
        GUI.Label(new Rect(24,y+26,260,28),$"实时垂直速度  {motion} {Mathf.Abs(vy):F1}",label);
        GUI.matrix = matrix;
    }

    readonly List<Object> copies = new();
    Game.Entity.EntityPowerRuntime jump, dash;
    bool Move => (CanDash || DoubleJump) && (DoubleJump ? jump : dash).RemainingUses > 0;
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
                if (def.objectReferenceValue.name == "AirJumpAbility")
                    item.FindPropertyRelative("_enabled").boolValue = true;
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

    void Layout()
    {
        float start = room == 12 ? -5 : room == 9 ? -4 : room == 10 ? 2 : 1;
        spawn = new Vector2(-16,start);
        Platform(-20,-10,start,Color.white);
        Box(-10.9f,start+.05f,.25f,.1f,Color.white,4);
        float end = room switch { 7 => 7, 8 => 11, 9 => 6, 10 => 13, 12 => 14, _ => -.8f };
        float height = room switch { 7 => -4, 8 => 0, 9 => 2, 10 => -1, _ => 0 };
        Platform(end,20,height,Gold);
        goal = new Rect(end,height-.3f,20-end,.6f);
        Box(end+2,height+1,.09f,2,Gold,4);
        Box(end+2.6f,height+1.7f,1.2f,.6f,Gold,4);
        if (room == 10) { AddRing(-4,5); AddRing(6,4); }
        if (room == 12) WindCourse();
        if (room == 9)
        {
            Box(-2,0,9,14,new Color(.1f,.65f,.8f,.18f),0);
        }
        if (room == 9 || room == 12)
            for (int i=0;i<wind.Length;i++) wind[i]=Box(0,0,.08f,.75f,Cyan,1);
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

    const System.Reflection.BindingFlags Fields = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
    static readonly System.Reflection.FieldInfo Spent = typeof(WindwardFlagSession).GetField("_spent",Fields);
    static readonly System.Reflection.FieldInfo Uses = typeof(WindwardFlagSession).GetField("_arrivalUses",Fields);

    void Tick(Rigidbody2D body)
    {
        light = Mathf.Max(0,light-Time.fixedDeltaTime);
        flash = Mathf.Max(0,flash-Time.fixedDeltaTime);
        if (grounded)
        {
            light = 0;
            if (DoubleJump) jump.RefillUses();
            else dash.RefillUses();
        }
        foreach (var ring in rings)
        {
            if (ring.spent || grounded || Vector2.Distance(body.position,ring.center)>2.2f) continue;
            ring.spent = true;
            foreach (var dot in ring.marks) { dot.color = Dim; dot.transform.localScale *= .5f; }
            Spent.SetValue(actor.Session,false);
            Uses.SetValue(actor.Session,1);
            dash.RefillUses();
            light = .85f;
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
    readonly SpriteRenderer[] wind = new SpriteRenderer[28];

    float coast;
    void WindCourse()
    {
        coast = 0;
        Box(2,0,22,18,new Color(.1f,.65f,.8f,.16f),0);
        Box(5.5f,7.75f,13,2.5f,new Color(.46f,.1f,.18f),2);
        for (int i=0;i<13;i++)
        {
            var tooth = Box(i-.5f,6.5f,.7f,.7f,new Color(1,.24f,.31f),3);
            tooth.transform.rotation = Quaternion.Euler(0,0,45);
            Box(i-.5f,6.12f,.2f,.14f,Color.white,4);
        }
    }

    void Glide(Rigidbody2D body,bool held)
    {
        if (room == 12)
        {
            bool inside = feet.x >= -9 && feet.x <= 13 && Mathf.Abs(feet.y) <= 9;
            if (grounded || !inside || actor.Session.InAction) coast = 0;
            else if (held || coast > 0)
            {
                flying = lifting = held;
                scaled = body;
                gravity = body.gravityScale;
                body.gravityScale = 0;
                coast = held ? riseSpeed : Mathf.Max(0,coast-36*Time.fixedDeltaTime);
                body.linearVelocityY = coast;
                return;
            }
            else if (body.linearVelocityY <= 0)
            {
                // 普通下落叠加向上托力。终速设为 20 时完全沿用角色重力。
                flying = lifting = false;
                scaled = body;
                gravity = body.gravityScale;
                float fallSpeed = FallSpeed;
                float lift = gravity * (windSpeed/FreeFallSpeed);
                float remaining = Mathf.Max(0,fallSpeed + body.linearVelocityY);
                body.gravityScale = Mathf.Min(gravity-lift,remaining/(-Physics2D.gravity.y*Time.fixedDeltaTime));
                if (body.linearVelocityY < -fallSpeed) body.linearVelocityY = -fallSpeed;
                return;
            }
        }
        bool wasLifting = lifting;
        flying = !DoubleJump && held && !grounded && !dashing && !actor.Session.InAction &&
                 (body.linearVelocityY <= 0 || wasLifting);
        lifting = flying && room == 9 && feet.x >= -6.5f && feet.x <= 2.5f && feet.y >= -7 && feet.y <= 7;
        if (!flying) return;
        if (!scaled) { scaled = body; gravity = body.gravityScale; }
        body.gravityScale = 0;
        body.linearVelocityY = lifting ? Mathf.Clamp((5.4f-feet.y)*4,0,8)
            : (light > 0 ? -.85f : -2.5f);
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
        if (room == 9 || room == 12)
            for (int i=0;i<wind.Length;i++)
            {
                float t = Mathf.Repeat(Time.time*.47f+i*.267f,1);
                wind[i].transform.position = room == 12 ? new Vector3(-8.6f+i%14*1.56f,-9+18*t) : new Vector3(-5.9f+i%7*1.3f,-7+14*t);
                wind[i].color = new Color(.35f,1,1,Mathf.Sin(t*Mathf.PI)*.65f);
            }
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
            mark.enabled = i >= 4 || i < 2 || CanDash || DoubleJump;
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
            float angle = DoubleJump ? (i==0 ? 48 : -48) : 25-i*24+6*Mathf.Sin(Time.time*7);
            Mark(2+i,DoubleJump ? .36f+i*.39f : .69f,DoubleJump ? 1.55f : 1.65f-i*.35f,
                DoubleJump ? .65f : .92f,.2f,Move ? angle : -72,blue);
        }
        for(int i=0;i<5;i++)
        {
            float phase = Mathf.Repeat(Time.time*3+i*.37f,1);
            Mark(4+i,(i-2)*.35f,-1.9f+phase,.09f,.45f,0,new Color(.56f,1,.81f,light>0 ? 1-phase : 0));
        }
    }
}
#endif
