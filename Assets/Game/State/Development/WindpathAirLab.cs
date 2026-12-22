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

internal sealed partial class WindpathAirLab : MonoBehaviour
{
    const string Token = "Windward.WindpathAirLab";
    static readonly string[] Names = { "", "再起跳", "折向", "练习坪", "风息", "连环", "对照" };
    int entry, room, failures;
    Transform root, player;
    Vector2 spawn, feet;
    Rect goal;
    bool grounded, ready, won, loading, guard = true;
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
    public string Status => $"{room} ready={ready} pos={feet} grounded={grounded} goal={won} retries={failures} guard={guard}";

    [MenuItem("风径/B5 空中实验/E1–E6")]
    public static void Launch() => Begin(1);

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
        var host = new GameObject("B5 Air Lab");
        DontDestroyOnLoad(host);
        host.AddComponent<WindpathAirLab>().entry = first;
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
        if (disposed || !view || !tile || loading || index < 1 || index > 6) return;
        loading = true;
        try
        {
            ReleaseRoom();
            if (!retry) { failures = 0; Trace.Clear(); guard = true; }
            else failures++;
            room = index;
            root = new GameObject("B5 E" + room).transform;
            Layout();
            view.transform.position = new Vector3(0,0,-20);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameResource/Player/Windward/WindwardPlayer.prefab");
            player = Instantiate(prefab,root).transform;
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
            using var request = PlayerEntryRequest.ForLevelTrial("windpath-air-lab",config.Scene+".unity",config,spawn+Vector2.up*.9f);
            Destroy(config);
            using var session = await trial.PrepareAsync(controller,request,GameInputModule.Instance,
                PlayerDataModule.Instance,destroyCancellationToken);
            var ctx = controller.Context;
            foreach (string id in new[]{"air-jump","ledge-hang","ledge-climb","wall-jump","wall-slide"})
                if (ctx.Abilities.TryGet(id,out var power)) power.SetOpen(room == 1 && id == "air-jump");
            foreach (string id in new[]{"ground-dash","air-dash"})
                if (ctx.Skills.TryGet(id,out var skill)) skill.SetOpen(room != 1 && id == "air-dash");
            ctx.Abilities.TryGet("air-jump",out jump);
            ctx.Skills.TryGet("air-dash",out dash);
            trial.StartSession(session);
            ready = true;
            won = grounded = dashing = false;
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
        if (!ready || loading || index < 1 || index > 6) return;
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
        if (Trace.Count >= 3000) Trace.RemoveRange(0,500);
        if (!won) Trace.Add($"{cursor/2} {feet:F2} {controller.CurrentStateId} g={grounded} v={body.linearVelocity:F1} move={Move} flag={Flag} waves={actor.Session.GeneratedCount} light={light:F2} gravity={body.gravityScale:F2}");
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
            if (kb[Key.Digit1+i].wasPressedThisFrame) { Open(i+1); return; }
        if (kb.rKey.wasPressedThisFrame) Retry();
        else if (room == 6 && kb.gKey.wasPressedThisFrame) { guard = !guard; Retry(); }
        else if (kb.enterKey.wasPressedThisFrame && won) Open(room%6+1);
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
        string mode = room == 1 ? "空格再跳" : "左 Shift + WASD 空冲";
        Strip(0,$"E{room}  {Names[room]}    1–6 选房   R 重试   AD 移动   空格 跳   J 挥旗   {mode}");
        string tip = room switch
        {
            1 => "跑到白线长跳，空中松开再按跳   ·   红旗可挥，青箭可跳",
            2 => "同一段路试试斜上冲   ·   反向挥旗借反冲向前",
            3 => $"试试向上冲再挥旗   ·   红旗{(Flag ? "可用" : "已耗")}   青翼{(Move ? "可用" : "已耗")}   ·   落地恢复",
            4 => "朝光环冲刺   ·   补满旗与翼，脚下气流减缓下坠",
            5 => "穿环再冲，朝左挥旗向右飞   ·   灰环已用",
            _ => $"G 切换并重来    {(guard ? "有防护 · 蓝网接住后按 R" : "无防护 · 落空自动重试")}"
        };
        Strip(Screen.height-style.fontSize*2,won ? "已抵达金台    ·    Enter "+(room==6?"返回 E1":"下一房") : tip);
    }

    readonly List<Object> copies = new();
    Game.Entity.EntityPowerRuntime jump, dash;
    bool Move => (room == 1 ? jump : dash).RemainingUses > 0;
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
        float start = room >= 4 ? 2 : -2;
        spawn = new Vector2(-16,start);
        Platform(-20,-10,start,Color.white);
        Box(-10.9f,start+.05f,.25f,.1f,Color.white,4);
        float end = room <= 2 ? -.8f : room==3 ? 12 : room==4 ? 5 : 12;
        float height = room <= 2 ? -1 : room==3 ? -2 : room==4 ? 0 : -3;
        if (room == 3) Platform(-10,12,-2,Cyan);
        if (room == 6 && guard) Platform(-20,20,-8,new Color(.28f,.57f,1));
        Platform(end,20,height,Gold);
        goal = new Rect(end,height-.3f,20-end,.6f);
        Box(end+2,height+1,.09f,2,Gold,4);
        Box(end+2.6f,height+1.7f,1.2f,.6f,Gold,4);
        if (room>=4) AddRing(-4,5);
        if (room>=5) { AddRing(2,4); AddRing(8,3); }
        for (int i=0;i<badges.Length;i++) badges[i]=Box(0,0,.1f,.1f,Cyan,90);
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
            if (room == 1) jump.RefillUses();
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

    void LateUpdate()
    {
        if (!ready) return;
        void Mark(int i,float x,float y,float w,float h,float angle,Color c)
        {
            var mark = badges[i];
            mark.transform.position = player.position + new Vector3(x,y);
            mark.transform.rotation = Quaternion.Euler(0,0,angle);
            mark.transform.localScale = new Vector3(w,h,1);
            mark.color = c;
        }
        Color red = !Flag ? Dim : flash>0 ? Color.white : new Color(1,.25f,.24f);
        Color blue = !Move ? Dim : flash>0 ? Color.white : Cyan;
        Mark(0,-.2f,1.45f,.08f,.82f,0,red);
        Mark(1,Flag ? -.62f : -.33f,1.6f,Flag ? .84f : .23f,.5f,0,red);
        for(int i=0;i<2;i++)
        {
            float angle = room==1 ? (i==0 ? 48 : -48) : 25-i*24+6*Mathf.Sin(Time.time*7);
            Mark(2+i,room==1 ? .36f+i*.39f : .69f,room==1 ? 1.55f : 1.65f-i*.35f,
                room==1 ? .65f : .92f,.2f,Move ? angle : -72,blue);
        }
        for(int i=0;i<5;i++)
        {
            float phase = Mathf.Repeat(Time.time*3+i*.37f,1);
            Mark(4+i,(i-2)*.35f,-1.9f+phase,.09f,.45f,0,new Color(.56f,1,.81f,light>0 ? 1-phase : 0));
        }
    }
}
#endif
