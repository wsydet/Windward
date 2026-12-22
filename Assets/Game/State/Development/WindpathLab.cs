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

internal sealed partial class WindpathLab : MonoBehaviour
{
    const string Token = "Windward.WindpathLab";
    static readonly string[] Names = { "", "借风", "开路", "收脚", "贴墙", "续旗", "接力" };
    int room, failures;
    Transform root, player;
    Vector2 spawn, feet, last;
    Rect bounds, goal;
    string hint;
    bool grounded, ready, won, loading;
    float stable;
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
    public string Status => $"{room} ready={ready} pos={feet} grounded={grounded} goal={won} retries={failures}";

    [MenuItem("Windward/风径实验场/启动六房")]
    public static void Launch()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        SessionState.SetBool(Token, true);
        EditorApplication.EnterPlaymode();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!SessionState.GetBool(Token, false)) return;
        SessionState.EraseBool(Token);
        var lab = new GameObject("Windpath Lab");
        DontDestroyOnLoad(lab);
        lab.AddComponent<WindpathLab>();
    }

    async UniTaskVoid StartLab()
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
        Open(1);
    }

    void Start()
    {
        EditorApplication.playModeStateChanged += OnMode;
        StartLab().Forget();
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
        if (loading || index < 1 || index > 6) return;
        loading = true;
        try
        {
            ReleaseRoom();
            if (!retry) { failures = 0; Trace.Clear(); }
            else failures++;
            room = index;
            root = new GameObject("Lab " + room).transform;
            Layout();
            if (failures > 0) Box(last.x,Mathf.Max(bounds.yMin+.3f,last.y),.38f,.09f,new Color(1,.43f,.31f),35);
            view.transform.position = new Vector3(bounds.center.x,bounds.center.y,-20);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameResource/Player/Windward/WindwardPlayer.prefab");
            player = Instantiate(prefab,root).transform;
            actor = player.gameObject.AddComponent<WindwardFlagActor>();
            player.gameObject.AddComponent<Game.WindwardFlow.WindwardLife>();
            receiver = player.GetComponent<WindwardWindReceiver>();
            controller = player.GetComponent<PlayerController>();
            var config = Instantiate(Resources.Load<PlayerConfig>(PlayerModule.CONFIG_PATH));
            using var so = new SerializedObject(config);
            so.FindProperty("_scheme").objectReferenceValue = AssetDatabase.LoadAssetAtPath<PlayerScheme>(
                "Assets/GameResource/Windward/Shared/PlayerScheme/807358c2/Scheme.asset");
            so.FindProperty("_scene").stringValue = player.gameObject.scene.name;
            so.ApplyModifiedPropertiesWithoutUndo();
            feet = spawn;
            Physics2D.SyncTransforms();
            using var request = PlayerEntryRequest.ForLevelTrial("windpath",config.Scene+".unity",config,spawn+Vector2.up*.9f);
            Destroy(config);
            using var session = await trial.PrepareAsync(controller,request,GameInputModule.Instance,
                PlayerDataModule.Instance,destroyCancellationToken);
            var ctx = controller.Context;
            foreach (string id in new[]{"air-jump","ledge-hang","ledge-climb","wall-jump","wall-slide"})
                if (ctx.Abilities.TryGet(id,out var power)) power.SetOpen(room == 4 && id.StartsWith("wall-"));
            foreach (string id in new[]{"ground-dash","air-dash"})
                if (ctx.Skills.TryGet(id,out var skill)) skill.SetOpen(false);
            trial.StartSession(session);
            ready = true;
            won = grounded = false;
            stable = 0;
            firstWave = finalCharge = 0;
            Trace.Add("Start "+room);
        }
        finally { loading = false; }
    }

    void ReleaseRoom()
    {
        ready = false;
        suppressOutlet = false;
        if (device != null) EndReplay();
        if (!root) return;
        ClearWind();
        trial.StopSession();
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
        if (!ready || loading) return;
        Open(index);
        sequence = keys;
        cursor = 0;
        actions = GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
        originalDevices = actions.devices.HasValue
            ? new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(actions.devices.Value.ToArray())
            : null;
        device = InputSystem.AddDevice<Keyboard>();
        actions.devices = new InputDevice[] { device };
    }

    public void ReplayWithoutOutlet(string keys)
    {
        Replay(6, keys);
        suppressOutlet = true;
    }

    Collider2D climbingWall;
    BoxCollider2D landing, runway;
    int firstWave, finalCharge;
    int Waves => actor.Session.GeneratedCount - firstWave;

    void TrackCrossing(PlayerContext ctx)
    {
        if (grounded && ctx.Sensors.Ground == runway)
        {
            if (landing.enabled) SetLanding(false);
            won = false;
            finalCharge = 0;
            if (!actor.Session.InAction) firstWave = actor.Session.GeneratedCount;
        }
        else if (collectedRings == 3 && !landing.enabled)
        {
            if (finalCharge == 0) finalCharge = actor.Session.GeneratedCount;
            if (Waves >= 4 && actor.Session.GeneratedCount > finalCharge)
            {
                SetLanding(true);
                Trace.Add("Deploy " + feet);
            }
        }
    }
    SpriteRenderer landingBar;
    GameObject preview;
    bool cancelledAtWall;

    void SetLanding(bool deployed)
    {
        landing.enabled = deployed;
        landingBar.enabled = deployed;
        preview.SetActive(!deployed);
    }

    bool OpposedAtBody(Collider2D body)
    {
        bool Touches(Game.WindwardWind.WindwardWindField field, int direction) =>
            field && field.IsAlive && field.Strong && field.Direction == direction &&
            field.GetComponent<BoxCollider2D>().IsTouching(body);
        var personal = actor.Session?.SelfField;
        if (!personal || personal != clippedSource || !personal.IsAlive || !personal.Strong ||
            receiver.ContactCount < 2 || receiver.Velocity != 0 || !Touches(ambient,-1)) return false;
        if (Touches(personal,1)) return true;
        foreach (var band in extraBands)
            if (Touches(band,1)) return true;
        return false;
    }

    // 只影响试跑角色的能力实例。固定步决策前重采样，避免入风后仍有一帧可蹬墙。
    int CheckWall(PlayerContext ctx)
    {
        if (room != 4) return 0;
        ctx.Sensors.Sample();
        int side = ctx.ContactWall;
        bool detach = side != 0 && side * receiver.Velocity <= -8f && !ctx.Sensors.IsGrounded;
        var contact = side > 0 ? ctx.Sensors.RightWall : ctx.Sensors.LeftWall;
        bool canUse = side == 1 && contact == climbingWall && OpposedAtBody(ctx.Sensors.Shape);
        cancelledAtWall = canUse;
        if (ctx.Abilities.TryGet("wall-slide", out var slide)) slide.SetOpen(canUse);
        if (ctx.Abilities.TryGet("wall-jump", out var jump)) jump.SetOpen(canUse);
        return detach ? side : 0;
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
            int mask = cursor < sequence.Length ? System.Convert.ToInt32(sequence[cursor].ToString(),16) : 0;
            var keys = new List<Key>();
            if ((mask&1)!=0) keys.Add(Key.D);
            if ((mask&2)!=0) keys.Add(Key.A);
            if ((mask&4)!=0) keys.Add(Key.Space);
            if ((mask&8)!=0) keys.Add(Key.J);
            InputSystem.QueueStateEvent(device,new KeyboardState(keys.ToArray()));
            if (++cursor > sequence.Length+2) EndReplay();
        }
        var ctx = controller.Context;
        int detach = CheckWall(ctx);
        bool canDeploy = room == 4 && cancelledAtWall && controller.CurrentStateId != "wall-jump";
        if (room == 5) RestoreRingGravity();
        ((IEmberFixedUpdate)trial).FixedUpdate();
        // 不覆盖挥旗反冲或更快的离墙速度，只抵掉玩家向墙输入造成的贴靠。
        if (detach != 0 && actor.Session is { InAction: false } &&
            ctx.Motor.Body.linearVelocityX * detach > -8f)
            ctx.Motor.Body.linearVelocityX = -8f * detach;
        feet = ctx.Motor.Body.position - Vector2.up*.875f;
        grounded = ctx.JumpWindow.HasGroundSupport;
        TickWind();
        if (room == 5) TrackCrossing(ctx);
        if (room == 4)
        {
            if (canDeploy && controller.CurrentStateId == "wall-jump")
            {
                SetLanding(true);
                Trace.Add("Deploy " + feet);
            }
            else if (landing.enabled && grounded && ctx.Sensors.Ground == runway && !won)
            {
                SetLanding(false);
                Trace.Add("Reset landing " + feet);
            }
        }
        if (Trace.Count >= 6000) Trace.RemoveRange(0, 1000);
        if (actor.Session != null)
            Trace.Add($"{Time.fixedTime:F2} {feet:F2} {controller.CurrentStateId} ground={grounded} wall={ctx.ContactWall} action={actor.Session.InAction} wave={actor.Session.GeneratedCount} strong={actor.Session.SelfField?.Strong} wind={receiver.ContactCount}/{receiver.Velocity}/{receiver.AppliedVelocity} ring={ringSpent} outlet={hasRelay && ambient != null} detach={detach} vx={ctx.Motor.Body.linearVelocityX:F2}");
        if (room == 5 && actor.Session != null)
            Trace[^1] += $" rings={collectedRings} flight={Waves} landing={landing.enabled} extra={HasWave} light={IsLight} gravity={gravityRatio:F2} vy={ctx.Motor.Body.linearVelocityY:F2} jump={ctx.Input.JumpHeld}";
        if (!bounds.Contains(feet)) { Retry(); return; }
        if (won) return;
        stable = grounded && goal.Contains(feet) && (room != 4 && room != 5 || landing.enabled && ctx.Sensors.Ground == landing)
            && (room != 3 || Mathf.Abs(ctx.Motor.Body.linearVelocity.x)<=3)
            ? stable+Time.fixedDeltaTime : 0;
        if (stable > 0 && (room != 3 || stable >= .2f)) { won = true; Trace.Add("Arrived "+feet); }
    }

    void Retry()
    {
        last = feet;
        Trace.Add("Retry "+last);
        Build(room,true).Forget();
    }

    void Update()
    {
        if (!ready || !EditorApplication.isPlayingOrWillChangePlaymode) return;
        ((IEmberUpdate)trial).Update();
        if (room == 5)
        {
            view.orthographicSize = Mathf.Max(8, 10 / view.aspect);
            float half = Mathf.Min(bounds.width * .5f, view.orthographicSize * view.aspect);
            float x = Mathf.Clamp(feet.x + half * .35f, bounds.xMin + half, bounds.xMax - half);
            float y = Mathf.Clamp(feet.y - 6, 0, bounds.yMax - 10);
            view.transform.position = new Vector3(x, 4 + y, -20);
        }
        else view.orthographicSize = Mathf.Max(bounds.height*.57f,bounds.width*.53f/view.aspect);
        var kb = Keyboard.current;
        if (kb == null) return;
        for (int i=0;i<6;i++)
            if (kb[Key.Digit1+i].wasPressedThisFrame) { Open(i+1); return; }
        if (kb.rKey.wasPressedThisFrame) Retry();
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
            GUI.Label(rect,text,style);
        }
        Strip(0,$"风径   /   0{room}   {Names[room]}        1–6 选房    R 重试        A D 移动    空格 跳跃    J 挥旗");
        Strip(Screen.height-style.fontSize*2,won ? "已抵达    ·    Enter 下一房" :
            room == 5 ? $"环 {collectedRings}/3   造风 {Waves}/4   " +
                (landing.enabled ? "金色踏板已展开，向右落上去" : hint) :
            room == 4 ? landing.enabled ? "金色踏板已展开，向左落上去" :
                cancelledAtWall ? "双风已抵消，按左和跳跃蹬墙，展开踏板" : hint :
            failures>=2 ? hint : failures==1 ? "红线标记上次停下的位置    ·    观察风向再试一次" : "落在金色平台上");
    }
}
#endif



