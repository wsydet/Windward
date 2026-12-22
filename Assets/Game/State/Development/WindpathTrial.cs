#if UNITY_EDITOR
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Input;
using Game.Module;
using Game.Player;
using Game.WindwardPlayer;
using Game.WindwardWind;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

internal sealed partial class WindpathTrial : MonoBehaviour
{
    const string Token = "Windward.WindpathTrial";
    static readonly string[] Names = { "", "风桥", "逆流", "回湾", "树井", "背风壁", "溪阶", "旗坡", "菌阶", "花心", "林岔", "试乘", "落叶渡", "树冠环", "林口", "断枝", "回头菇", "树洞", "花墙", "远渡", "返廊", "云埠", "迎壁", "云梯", "双环", "雪菇", "越岭", "云背", "峰井", "晴坡", "峰旗" };
    // 房号兼作直达键，路线可以独立调整。
    static readonly int[] Route = { 6, 7, 1, 2, 3, 8, 4, 5, 9, 10, 11, 12, 13, 14, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30 };
    Vector2? checkpoint;
    bool saved, collected, stepped;
    GameObject gate;
    string roomCode;
    int entry;
    float dwell;
    int room, failures;
    Transform root, player;
    Vector2 spawn, feet, last;
    Rect bounds, goal;
    string hint;
    bool grounded, ready, won, loading;
    Rect core;
    int lastJumpWall;
    Camera view;
    Sprite tile;
    readonly PlayerModule trial = new PlayerModule();
    PlayerController controller;
    WindwardFlagActor actor;
    WindwardWindReceiver receiver;
    GameInputRequest inputLease;
    string sequence;
    int cursor;
    Keyboard device;
    public readonly List<string> Trace = new();
    public string Status => $"{room} ready={ready} pos={feet} grounded={grounded} goal={won} retries={failures} saved={saved} sticker={collected} bag={string.Join("/", finds)}";

    [MenuItem("Windward/风径候选/序章 P1–P5")]
    public static void Launch() => Begin(Route[0]);

    [MenuItem("风径/风径候选/森林 F1–F9")]
    public static void Forest() => Begin(8);

    [MenuItem("风径/风径候选/B3 试乘 F6")]
    public static void Ferry() => Begin(11);

    [MenuItem("风径/风径候选/B8 树冠环 F8")]
    public static void Canopy() => Begin(13);

    [MenuItem("风径/风径候选/B8 林口 F9")]
    public static void Edge() => Begin(14);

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
        var host = new GameObject("Windpath Trial");
        DontDestroyOnLoad(host);
        host.AddComponent<WindpathTrial>().entry = first;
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

    public void Open(int index) { if (System.Array.IndexOf(Route,index) >= 0) Build(index,false).Forget(); }

    async UniTask Build(int index,bool retry,bool returning=false)
    {
        if (disposed || !view || !tile || loading) return;
        loading = true;
        try
        {
            ReleaseRoom();
            if (!retry) { ridgeStage = 0; wellStage = index == 28 && descending ? 4 : 0; descending = false; saved = collected = false;  failures = 0; Trace.Clear(); }
            else failures++;
            if (returning) (saved, collected, failures) = parentState;
            room = index;
            root = new GameObject("Candidate " + room).transform;
            if (Summit) SummitLayout();
            else if (SideRoom) SideLayout();
            else { Layout(); DrawDoors(); }
            if (saved && checkpoint.HasValue) spawn = checkpoint.Value;
            if (returning)
            {
                spawn = new Vector2(goal.center.x,goal.yMin+.11f);
                if (room == 5) SetLanding(true);
            }
            confirmNewRun = false;
            if (failures > 0) Box(last.x,Mathf.Max(bounds.yMin+.3f,last.y),.38f,.09f,new Color(1,.43f,.31f),35);
            view.transform.position = new Vector3(CameraX(spawn.x),CameraY(spawn.y),-20);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameResource/Player/Windward/WindwardPlayer.prefab");
            player = Instantiate(prefab,root).transform;
            if (InCanopy || Summit) SetupGlide();
            actor = player.gameObject.AddComponent<WindwardFlagActor>();
            if (Summit) actor.ConfigureArrival(true,1);
            player.gameObject.AddComponent<Game.WindwardFlow.WindwardLife>();
            receiver = player.GetComponent<WindwardWindReceiver>();
            controller = player.GetComponent<PlayerController>();
            if (room >= 8 && !player.GetComponent<PlayerLaunchTarget2D>())
                player.gameObject.AddComponent<PlayerLaunchTarget2D>();
            var config = Instantiate(Resources.Load<PlayerConfig>(PlayerModule.CONFIG_PATH));
            using var so = new SerializedObject(config);
            so.FindProperty("_scheme").objectReferenceValue = Summit ? LocalScheme() : AssetDatabase.LoadAssetAtPath<PlayerScheme>(
                "Assets/GameResource/Windward/Shared/PlayerScheme/807358c2/Scheme.asset");
            so.FindProperty("_scene").stringValue = player.gameObject.scene.name;
            so.ApplyModifiedPropertiesWithoutUndo();
            feet = spawn;
            Physics2D.SyncTransforms();
            using var request = PlayerEntryRequest.ForLevelTrial("windpath-trial",config.Scene+".unity",config,spawn+Vector2.up*.9f);
            Destroy(config);
            using var session = await trial.PrepareAsync(controller,request,GameInputModule.Instance,
                PlayerDataModule.Instance,destroyCancellationToken);
            var ctx = controller.Context;
            foreach (string id in new[]{"air-jump","ledge-hang","ledge-climb","wall-jump","wall-slide"})
                if (ctx.Abilities.TryGet(id,out var power)) power.SetOpen((room == 22 || room == 4 || room == 5 || room == 18 || (room == 20 && branch == 18)) && id.StartsWith("wall-"));
            foreach (string id in new[]{"ground-dash","air-dash"})
                if (ctx.Skills.TryGet(id,out var skill)) skill.SetOpen(Summit && id == "air-dash");
            if (Summit) ctx.Skills.TryGet("air-dash",out dash);
            trial.StartSession(session);
            if (Summit) InputSystem.onEvent += SummitEvent;
            ready = true;
            won = grounded = stepped = false;
            dwell = 0;
            lastJumpWall = room == 4 && saved ? 1 : 0;
            Trace.Add("Start "+room);
        }
        finally { loading = false; }
    }

    void ReleaseRoom()
    {
        ready = won = false;
        if (Summit) InputSystem.onEvent -= SummitEvent;
        if (device != null) EndReplay();
        if (!root) return;
        ferries.Clear();
        ClearCanopy();
        ClearWind();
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
        if (!ready || loading || System.Array.IndexOf(Route, index) < 0) return;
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
            int mask = cursor < sequence.Length ? System.Convert.ToInt32(Summit ? sequence.Substring(cursor,2) : sequence[cursor].ToString(),16) : 0;
            var keys = new List<Key>();
            if ((mask&1)!=0) keys.Add(Key.D);
            if ((mask&2)!=0) keys.Add(Key.A);
            if ((mask&4)!=0) keys.Add(Key.Space);
            if ((mask&8)!=0) keys.Add(Key.J);
            if ((mask&16)!=0) keys.Add(Key.LeftShift);
            if ((mask&32)!=0) keys.Add(Key.W);
            if ((mask&64)!=0) keys.Add(Key.S);
            // 回放高位表示同一物理步再按另一动作键，保留两次原生事件的次序。
            if ((mask&128)!=0)
            {
                InputSystem.QueueStateEvent(device,new KeyboardState(keys.ToArray()));
                keys.Add((mask&8)!=0 ? Key.LeftShift : Key.J);
            }
            InputSystem.QueueStateEvent(device,new KeyboardState(keys.ToArray()));
            if ((cursor += Summit ? 2 : 1) > sequence.Length+2) EndReplay();
        }
        var ctx = controller.Context;
        RestoreRingGravity();
        int detach = CheckWall(ctx);
        bool jumpingFromWall = controller.CurrentStateId == "wall-jump";
        bool hadFlag = Summit && Flag;
        if (Summit) ResolveSummitInput();
        ((IEmberFixedUpdate)trial).FixedUpdate();
        if (room == 4 && !jumpingFromWall && controller.CurrentStateId == "wall-jump")
        {
            int side = ctx.ContactWall;
            Trace.Add($"Tree jump {side} {feet}");
            if (side != 0 && side == -lastJumpWall) gate.SetActive(false);
            lastJumpWall = side;
        }
        // 不覆盖挥旗反冲或更快的离墙速度，只抵掉玩家向墙输入造成的贴靠。
        if (detach != 0 && actor.Session is { InAction: false } &&
            ctx.Motor.Body.linearVelocityX * detach > -8f)
            ctx.Motor.Body.linearVelocityX = -8f * detach;
        feet = ctx.Motor.Body.position - Vector2.up*.875f;
        grounded = ctx.JumpWindow.HasGroundSupport;
        TickWind();
        if (Summit) SummitMotion(hadFlag);
        if (InCanopy || Summit) Glide(ctx.Motor.Body,ctx.Input.JumpHeld);
        TickForest();
        if (Summit && TickSummit(jumpingFromWall)) return;
        FinishWall(ctx);
        if (room == 5 && !stepped && grounded && ctx.Sensors.Ground == landing)
        {
            stepped = true;
            Trace.Add("On platform " + feet);
        }
        if (Trace.Count >= 6000) Trace.RemoveRange(0, 1000);
        if (actor.Session != null)
            Trace.Add($"{Time.fixedTime:F2} {feet:F2} {controller.CurrentStateId} ground={grounded} wall={ctx.ContactWall} action={actor.Session.InAction} wave={actor.Session.GeneratedCount} strong={actor.Session.SelfField?.Strong} wind={receiver.ContactCount}/{receiver.Velocity}/{receiver.AppliedVelocity} quiet={OpposedAtBody(ctx.Sensors.Shape)} detach={detach} vx={ctx.Motor.Body.linearVelocityX:F2} vy={ctx.Motor.Body.linearVelocityY:F2} frame={cursor}{rideTrace}");
        if (InCanopy && actor.Session != null)
            Trace[^1] += $" ring={ringSpent} extra={HasWave} glide={flying} flag={Flag} gold={landing.enabled} jet={(ambient ? ambient.Strong ? 2 : 1 : 0)}";
        if (!core.Contains(feet)) { Retry(); return; }
        if (token13.HasValue && !finds.Contains("13") && Vector2.Distance(feet + Vector2.up*.8f, token13.Value) < 1.1f)
        {
            collected = true;
            finds.Add("13");
            token13 = null;
            tokenMarker.SetActive(false);
            Trace.Add("Sticker 13");
        }
        if (!SideRoom && (!Summit || ctx.Sensors.Ground == runway) && !saved && checkpoint.HasValue && (room != 11 || (dock.enabled && ctx.Sensors.Ground == dock)))
        {
            dwell = grounded && checkpointArea.Contains(feet) && (room != 3 || Mathf.Abs(ctx.Motor.Body.linearVelocityX) <= 3)
                ? dwell + Time.fixedDeltaTime : 0;
            if (dwell > 0 && (room != 3 || dwell >= .2f))
            {
                saved = true;
                if (Summit) SummitSave();
                if (room == 13) Recharge(pendingRing);
                if (room == 14) DeployRelay(actor.Session?.GeneratedCount ?? 0);
                if (room == 11) ferries[1].support.gameObject.SetActive(true);
                if (room == 3 && gate) gate.SetActive(false);
                Trace.Add("Checkpoint " + feet);
            }
        }
        if (SideRoom) { TickSide(jumpingFromWall); return; }
        if (room == 28) return;
        if (room == 30) { won = summitResult != null; return; }
        bool arrived = (!Summit || ((saved || room is 24 or 26 or 27 or 29) && landing.enabled && ctx.Sensors.Ground == landing)) && (!InCanopy || (landing.enabled && ctx.Sensors.Ground == landing)) && grounded && goal.Contains(feet) && (room != 5 || landing.enabled)
            && (room != 11 || (landing.enabled && ctx.Sensors.Ground == landing));
        if (arrived && !won) Trace.Add("Arrived "+feet);
        won = arrived;
    }

    void Retry()
    {
        last = feet;
        Trace.Add("Retry "+last);
        Build(room,true).Forget();
    }

    float CameraX(float x) => room is 13 or 26
        ? Mathf.Clamp(x + 8, bounds.xMin + 21, bounds.xMax - 21)
        : bounds.center.x;

    void Update()
    {
        if (!ready || !EditorApplication.isPlayingOrWillChangePlaymode) return;
        ((IEmberUpdate)trial).Update();
        view.orthographicSize = Mathf.Max(23.625f / 2, 42 / (2 * view.aspect));
        if (room == 28) view.transform.position = new Vector3(21,CameraY(feet.y),-20);
        if (room is 13 or 26)
        {
            var p = view.transform.position;
            p.x = Mathf.Lerp(p.x, CameraX(feet.x), 1 - Mathf.Exp(-10 * Time.deltaTime));
            view.transform.position = p;
        }
        var kb = Keyboard.current;
        if (kb == null || SummitMenu(kb)) return;
        for (int i=0;i<10;i++)
            if (kb[i == 9 ? Key.Digit0 : Key.Digit1+i].wasPressedThisFrame) { Open(i+1); return; }
        if (kb.leftBracketKey.wasPressedThisFrame) Open(11);
        else if (kb.rightBracketKey.wasPressedThisFrame) Open(12);
        else if (kb.commaKey.wasPressedThisFrame) Open(13);
        else if (kb.periodKey.wasPressedThisFrame) Open(14);
        else if (kb.f1Key.wasPressedThisFrame) Open(21);
        else if (kb.f2Key.wasPressedThisFrame) Open(22);
        else if (kb.f3Key.wasPressedThisFrame) Open(23);
        else if (kb.f4Key.wasPressedThisFrame) Open(24);
        else if (kb.f5Key.wasPressedThisFrame) Open(25);
        else if (kb.f6Key.wasPressedThisFrame) Open(26);
        else if (room == 21 && kb.f7Key.wasPressedThisFrame) keyboardAssist = !keyboardAssist;
        else if (kb.f8Key.wasPressedThisFrame) Open(27);
        else if (kb.f9Key.wasPressedThisFrame) Open(28);
        else if (kb.f10Key.wasPressedThisFrame) Open(29);
        else if (kb.f11Key.wasPressedThisFrame) Open(30);
        else if (room == 29 && canDescend && kb.sKey.wasPressedThisFrame && AtHatch) { descending = true; Open(28); }
        else if (kb.rKey.wasPressedThisFrame) Retry();
        else if (SideInput(kb)) return;
        else if (kb.enterKey.wasPressedThisFrame && won) Open(Route[(System.Array.IndexOf(Route, room) + 1) % Route.Length]);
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
            if (width > rect.width) style.fontSize = Mathf.Max(1,Mathf.FloorToInt(size * rect.width / width));
            GUI.Label(rect,text,style);
            style.fontSize = size;
        }
        string progress = saved ? "  ·  已存点" : "";
        if (collected) progress += "  ·  贴纸 13";
        if (finds.Count > 0) progress += "  背包 " + string.Join("/", finds);
        if (room == 30 && summitResult != null)
        {
            Strip(0,summitResult);
            Strip(style.fontSize*2,"当前背包    ·    贴纸 " + StickerList);
            Strip(Screen.height-style.fontSize*2,SummitHint());
            return;
        }
        if (Summit)
        {
            Strip(0,$"{roomCode}  {Names[room]}{progress}    F1–F6 / F8–F11 山顶   R 重试   WASD 方向   空格 跳 / 按住滑翔   J 挥旗   左Shift 空冲");
            Strip(Screen.height-style.fontSize*2,SummitHint());
            return;
        }
        Strip(0,$"{roomCode}   {Names[room]}{progress}      1–0 直达  [ ] F6–7  , . F8–9    R 重试    A D 移动    空格 跳跃    J 挥旗");
        string next = room == 3 ? "前往森林" : room == 14 ? "前往山顶" : room == 26 ? "返回序章" : "下一房";
        Strip(Screen.height-style.fontSize*2,room == 12 && feet.x > 11 && !finds.Contains("9") ?
            (feet.y < 6 ? "向左取 9 号    ·    R 回蓝台" : "9 号    ·    走出金台右沿立即松 D，落到粉线后向左") +
            (won ? "    ·    E 远渡    Enter 林道" : "") :
            SideRoom ? SideHint() : won && DoorHint != null ? DoorHint + "    ·    Enter → 林道" : won ? $"已抵达    ·    Enter {next}" :
            room == 11 && landing.enabled ? "金台已展开    ·    从船头向右跳" :
            room == 11 && saved ? "跳进风舟朝右挥旗    ·    乘舟到金灯" :
            room == 11 && dock.enabled ? "蓝台已展开    ·    跳到旗下" :
            InCanopy && grounded && feet.y < 2 ? "安全平台    ·    R 回到" + (saved ? "蓝旗" : "起点") :
            InCanopy && landing.enabled ? "金台已展开    ·    按住空格滑翔，松开收旗落岸" :
            room == 14 && saved ? "从蓝旗跑到右缘长跳，近最高点朝左挥旗吹轮，接通喷口展开金台，再转右" :
            InCanopy && HasWave ? (room == 13 ? "已补旗，再朝左挥一次展开金台，转右滑翔" : "蓝台已展开，松开空格落到蓝旗") :
            room == 13 && saved ? "右缘长跳，朝左挥旗，转右滑翔穿环，再挥一次展开金台" :
            room >= 6 ? hint :
            room == 5 && landing.enabled ? "踏板展开了，落到金色平台上" :
            room == 5 && cancelledAtWall ? "墙面平静了，重新按跳向左蹬墙" :
            room == 3 && !saved && failures < 2 ? "在蓝旗下站稳，打开蓝门" :
            room == 3 && saved ? finds.Contains("13") ? "蓝门已开    ·    13 号已收集" : "蓝门已开    ·    上路直达，下路取贴纸" :
            failures >= 2 ? hint : failures == 1 ? "红线标记上次停下的位置    ·    观察风向再试一次" :
            room == 4 ? (gate.activeSelf ? (saved ? "贴左壁直跳，松跳再向右蹬过树干" : hint) : "蓝门已开，向右越过树干") :
            room == 5 ? "观察墙面风纹，蹬墙展开虚线台" : "落在金色平台上");
    }
}
#endif
