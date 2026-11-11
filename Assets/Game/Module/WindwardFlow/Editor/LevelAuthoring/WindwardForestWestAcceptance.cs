using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.Camera;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.Player;
using Game.Player.Editor;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Sixteen-node candidate follow-up: explicitly selected legal starts and original contacts.</summary>
    [InitializeOnLoad]
    public static partial class WindwardForestWestAcceptance
    {
        private const string Key = "Windward.ForestWest.Acceptance";
        public const string Evidence = "docs/implementation/evidence/stage2-forest-west-20261030";
        private static string CandidateRoot => SessionState.GetString(Key+".CandidateRoot",WindwardForestWestBuilder.Root);
        public static readonly string[] States = new[]{"Crossroad_LeftSlot0","Crossroad_LeftSlot2","TravelWithMantis_Right","FallingMantis_Right","Crossroad_LeftSlot4","TravelWithMantis_RightSlot0","Crossroad_RightSlot1","WindAboveMantis_Left","WindAboveMantis_Right","EndOfForest_Left"}.SelectMany(p=>new[]{"_Single_Locked","_Single_Ready","_Single_Spent"}.Select(s=>p+s)).ToArray();
        private static readonly string[] Allowed=States.Concat(new[]{"Upper-C-T","Upper-T-C","C-T","C-F","Save-T","Save-F","Death-T","Death-F","Carrier-T","Carrier-F","Dandelion-FLeft","Dandelion-FLow","Dandelion-FHigh","Wind-F","Mushroom-T","Mushroom-F","Pickup-T1","Pickup-T11","Pickup-F9","T-MainSingle","C-T-MainAdjacent","F-MainSingle","Cancel"}).Concat(CrownCases).Concat(OpeningCases).ToArray();
        private static readonly List<object> Frames = new(), LaunchEvents = new();
        private static readonly HashSet<string> Launched = new(), DeathContacts = new();
        private static readonly List<(WindwardMushroom source, Action<PlayerLaunchTarget2D> callback)> Subscriptions = new();
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _previous;
        private static PlayerController _player;
        private static Action<float, float> _healthChanged;
        private static EntityHealth _observedHealth;
        private static string _phase, _initialRun, _initialPlayer;
        private static double _at, _phaseAt, _phaseGameAt, _sampleAt, _waitingAt = -1;
        private static int _maxPlayers, _mismatch, _recoveries, _deathImpulses;
        private static bool _observing;
        private static int _caseGeneration;
        private static int _frameOrigin;
        private static double _realOrigin;
        [Serializable] private sealed class Cases { public string[] values; }
        private static string Output => SessionState.GetString(Key + ".Output", "");
        private static string[] Selected => JsonUtility.FromJson<Cases>(SessionState.GetString(Key + ".Cases", "{}"))?.values;
        static WindwardForestWestAcceptance() => EditorApplication.update += ()=>{if(!EditorApplication.isPlaying)Tick();};
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallPlayTick()
        {if(!string.IsNullOrEmpty(SessionState.GetString(Key,"")))Cysharp.Threading.Tasks.PlayerLoopHelper.AddAction(Cysharp.Threading.Tasks.PlayerLoopTiming.Update,new PlayTick());if(UpperCandidate||CrownCandidate)EnsureStartupPacing();}
        private sealed class PlayTick : Cysharp.Threading.Tasks.IPlayerLoopItem
        {public bool MoveNext(){if(!EditorApplication.isPlaying)return false;Tick();return !string.IsNullOrEmpty(SessionState.GetString(Key,""));}}
        public static string Start(string[] cases) => StartCandidate(cases,WindwardForestWestBuilder.Root,Evidence);
        public static string StartCandidate(string[] cases,string candidateRoot,string evidenceRoot)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || !string.IsNullOrEmpty(SessionState.GetString(Key, ""))) throw new InvalidOperationException("Another trial is active.");
            if (cases == null || cases.Length == 0 || cases.Any(c => !Allowed.Contains(c))) throw new ArgumentException("Select named cases explicitly.");
            if(!((candidateRoot==WindwardForestWestBuilder.Root&&evidenceRoot==Evidence)||
                (candidateRoot==WindwardSizedPortsCandidate.Root&&evidenceRoot==WindwardSizedPortsCandidate.Evidence)||
                (candidateRoot==WindwardTravelUpperBuilder.Root&&evidenceRoot==WindwardTravelUpperBuilder.Evidence)||
                (candidateRoot==WindwardForestCrownBuilder.Root&&evidenceRoot==WindwardForestCrownBuilder.Evidence)||
                (candidateRoot==WindwardForestOpeningBuilder.Root&&evidenceRoot==WindwardForestOpeningBuilder.Evidence)))throw new ArgumentException("Select the declared candidate/evidence pair.");
            SessionState.SetString(Key+".CandidateRoot",candidateRoot);
            string output = evidenceRoot + "/editor-" + Guid.NewGuid().ToString("N") + "/";
            Directory.CreateDirectory(output);
            File.Copy("Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestAcceptance.cs",output+"driver.cs.txt");
            File.Copy("Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestCases.cs",output+"driver-cases.cs.txt");
            if(candidateRoot==WindwardForestCrownBuilder.Root||candidateRoot==WindwardForestOpeningBuilder.Root)File.Copy("Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestCrownCases.cs",output+"driver-crown.cs.txt");
            if(candidateRoot==WindwardForestOpeningBuilder.Root)
            {
                foreach(var name in new[]{"WindwardForestOpeningCases","WindwardRoomDefinition","WindwardRoomGraph","WindwardRoomPortal"})
                {string source=name=="WindwardForestOpeningCases"?"Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/"+name+".cs":"Assets/Game/Module/WindwardFlow/"+name+".cs";File.Copy(source,output+name+".cs.txt");}
            }
            SessionState.SetString(Key + ".Output", output);
            SessionState.SetString(Key + ".Cases", JsonUtility.ToJson(new Cases { values = cases }));
            SessionState.SetString(Key, "0");
            Begin(cases[0]);
            return output;
        }
        private static void Begin(string name)
        {
            _caseGeneration++;
            SessionState.EraseBool(Key+".StartupFocused");
            _observing = false; _phase = null; _initialRun = _initialPlayer = null; _waitingAt = -1;
            _maxPlayers = _mismatch = _recoveries = _deathImpulses = 0;
            Frames.Clear(); LaunchEvents.Clear(); Launched.Clear(); DeathContacts.Clear(); ResetMain();
            SessionState.SetBool(Key + ".Stopping", false);
            SessionState.SetString(Key + ".Since", EditorApplication.timeSinceStartup.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            ConfigureStart(name,out var level,out var mode,out var point,out var checkpoint);
            var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.configuration==level);
            File.WriteAllText(Output+name+"-request.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{name,level=AssetDatabase.GetAssetPath(level),mode=mode.ToString(),point=new[]{point.x,point.y},checkpoint,configurationHash=AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(level)).ToString()},Newtonsoft.Json.Formatting.Indented));

            var dirtyDependencies = AssetDatabase.GetDependencies(new[] { descriptor.ScenePath, AssetDatabase.GetAssetPath(level) }, true)
                .Select(AssetDatabase.LoadMainAssetAtPath).Where(a => a != null && EditorUtility.IsDirty(a)).Select(AssetDatabase.GetAssetPath).ToArray();
            File.WriteAllText(Output + name + "-dependencies-before-start.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { caseName = name, dirtyDependencies }, Newtonsoft.Json.Formatting.Indented));
            EmberLevelTrialSession.Start(descriptor,mode,point,checkpoint);
        }
        private static void Phase(string phase, double now) { _phase = phase; _phaseAt = now; _phaseGameAt=Time.timeAsDouble;_fixedAt=Time.fixedTimeAsDouble;_settledAt=-1;_jumpUntil=_releaseUntil=0; }
        private static void Contacts()
        {
            if (_player == null) return;
            var shape = _player.GetComponent<BoxCollider2D>();
            foreach (var trap in UnityEngine.Object.FindObjectsByType<EntityContactTrap>())
                if (trap.Shape != null && trap.Shape.Distance(shape).isOverlapped) DeathContacts.Add(trap.StableId);
        }
        private static void EnsureStartupPacing()
        {
            if(!EditorApplication.isPlaying||string.IsNullOrEmpty(SessionState.GetString(Key,"")))return;
            if(!SessionState.GetBool(Key+".PacingCaptured",false))
            {
                var record=new{Application.runInBackground,Application.targetFrameRate,scope="Temporary observer startup pacing; no product lifecycle/input changes"};
                SessionState.SetInt(Key+".PreviousFps",Application.targetFrameRate);SessionState.SetBool(Key+".PreviousBackground",Application.runInBackground);SessionState.SetBool(Key+".PacingCaptured",true);
                _frameOrigin=Time.frameCount;_realOrigin=Time.realtimeSinceStartupAsDouble;
                if(Selected!=null)File.WriteAllText(Output+Selected[int.Parse(SessionState.GetString(Key,"0"))]+"-startup-pacing.json",Newtonsoft.Json.JsonConvert.SerializeObject(record));
            }
            Application.runInBackground=true;Application.targetFrameRate=60;
            if(CrownCandidate&&!SessionState.GetBool(Key+".StartupFocused",false))
            {var type=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");if(type!=null)EditorWindow.GetWindow(type).Focus();SessionState.SetBool(Key+".StartupFocused",true);}
        }
        private static void Observe()
        {
            if (!SessionState.GetBool(Key + ".PacingCaptured", false))
            {
                SessionState.SetInt(Key + ".PreviousFps", Application.targetFrameRate);
                SessionState.SetBool(Key + ".PreviousBackground", Application.runInBackground);
                SessionState.SetBool(Key + ".PacingCaptured", true);
                _frameOrigin = Time.frameCount; _realOrigin = Time.realtimeSinceStartupAsDouble;
            }
            Application.runInBackground = true; Application.targetFrameRate = 60;
            _player = PlayerModule.Instance.Controller;
            _actions = Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
            _previous = _actions.devices?.ToArray();
            _keyboard = InputSystem.AddDevice<Keyboard>("Forest west input"); _actions.devices = new InputDevice[] { _keyboard };
            var gameView=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");if(gameView!=null)EditorWindow.GetWindow(gameView).Focus();
            foreach (var mushroom in UnityEngine.Object.FindObjectsByType<WindwardMushroom>())
            {
                var source = mushroom;
                Action<PlayerLaunchTarget2D> callback = target => { Launched.Add(source.name);  LaunchEvents.Add(new { source = source.name, elapsed = EditorApplication.timeSinceStartup - _at, x = target.transform.position.x, y = target.transform.position.y }); };
                source.Launched += callback; Subscriptions.Add((source, callback));
            }
            ObserveMechanisms();
            _healthChanged = (before, after) => { if (after <= 0) Contacts(); };
            _observedHealth = _player.Context.Health;
            _observedHealth.Changed += _healthChanged;
        }
        private static void ReleaseHealth()
        {
            if (_observedHealth != null && _healthChanged != null) _observedHealth.Changed -= _healthChanged;
            _observedHealth = null; _healthChanged = null;
        }
        private static void RestorePacing()
        {
            if (!SessionState.GetBool(Key + ".PacingCaptured", false)) return;
            Application.targetFrameRate = SessionState.GetInt(Key + ".PreviousFps", -1);
            Application.runInBackground = SessionState.GetBool(Key + ".PreviousBackground", false);
            SessionState.EraseBool(Key + ".PacingCaptured");
        }
        private static object[] CrownContacts()
        {
            if(!CrownCandidate||_player==null)return Array.Empty<object>();
            var contacts=new List<ContactPoint2D>();_player.Context.Sensors.Shape.GetContacts(contacts);
            return contacts.Select(c=>(object)new{a=c.collider==null?null:c.collider.transform.root.name,b=c.otherCollider==null?null:c.otherCollider.transform.root.name,point=new[]{c.point.x,c.point.y},normal=new[]{c.normal.x,c.normal.y},c.separation,c.enabled}).ToArray();
        }
        private static object Snapshot()
        {
            if (_player == null || !PlayerModule.IsValid || WindwardFlowModule.Instance.Active == null) return null;
            var flow = WindwardFlowModule.Instance; var life = flow.Active; var p = _player.Context.Motor.Position;
            var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
            var presentation = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
            var flag = _player.GetComponent<WindwardFlagActor>().Session;
            return new { elapsed = EditorApplication.timeSinceStartup - _at, gameTime=Time.timeAsDouble, deltaTime=Time.deltaTime,
                pacing=new{Application.runInBackground,targetFps=Application.targetFrameRate,actualFps=(Time.frameCount-_frameOrigin)/Math.Max(.001,Time.realtimeSinceStartupAsDouble-_realOrigin)},
                wind=new{velocity=_player.GetComponent<Game.WindwardWind.WindwardWindReceiver>().Velocity,applied=_player.GetComponent<Game.WindwardWind.WindwardWindReceiver>().AppliedVelocity},
                wallMotion=new{_player.Context.Wall.VerticalBranch,_player.Context.Wall.VerticalAvailable,_player.Context.Wall.OriginWall},
                testDevice=new{added=_keyboard!=null&&_keyboard.added,enabled=_keyboard!=null&&_keyboard.enabled,right=_keyboard!=null&&_keyboard.dKey.isPressed,devices=_actions.devices?.Select(d=>d.name).ToArray()},
                clock=new{flow.Clock.Seconds,flow.Clock.Counting,region=flow.Clock.Region.ToString(),phase=flow.Clock.Phase.ToString()},
                input=new{_player.Context.Input.Horizontal,_player.Context.Input.Vertical,_player.Context.Input.JumpRequested,_player.Context.Input.JumpHeld,_player.Context.Input.BufferRemaining},
                contacts=CrownContacts(),body=new{center=new[]{_player.Context.Sensors.Shape.bounds.center.x,_player.Context.Sensors.Shape.bounds.center.y},size=new[]{_player.Context.Sensors.Shape.bounds.size.x,_player.Context.Sensors.Shape.bounds.size.y}},
                field=flag.SelfField==null?null:new[]{flag.SelfField.GetComponent<BoxCollider2D>().bounds.min.x,flag.SelfField.GetComponent<BoxCollider2D>().bounds.min.y,flag.SelfField.GetComponent<BoxCollider2D>().bounds.max.x,flag.SelfField.GetComponent<BoxCollider2D>().bounds.max.y}, flag.InAction,flag.ActionElapsed,
                phase = _phase, x = p.x, y = p.y, vx = _player.Context.Motor.Velocity.x, vy = _player.Context.Motor.Velocity.y, ground = _player.Context.JumpWindow.HasGroundSupport, state = _player.CurrentStateId,
                run = flow.RunId, player = _player.GetEntityId().ToString(), health = _player.Context.Health.Current, life.IsDying, life.IsRebirthing, life.CompletedRecoveries, life.DeathImpulses, checkpoint = life.Recovery.Checkpoint?.CheckpointId,
                room = chapter?.CurrentRoom, loaded = chapter?.LoadedRoomIds, crossings = chapter?.Crossings, error = chapter?.LastError, camera = presentation?.Current?.SourceId, cameraY = EmberCameraManager.Instance.MainCamera.transform.position.y,
                followsPlayer = presentation?.Current?.Camera.Follow == _player.transform, musicStarts = presentation?.MusicStarts, flag.WaveUnlocked, flag.GeneratedCount,flag.FlagJumpCount, flag.RemainingUses, flag.CanWave, wall=_player.Context.ContactWall, chapter.LoadCount, chapter.UnloadCount, carriers=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Select(c=>new{c.name,c.HasRider,c.LaunchCount,c.WindTarget,c.StrongBits,c.WeakBits,c.Returning,view=c.GetComponent<WindwardCarrierPresentation>()==null?null:new{c.GetComponent<WindwardCarrierPresentation>().SitCount,c.GetComponent<WindwardCarrierPresentation>().ReturnCount,c.GetComponent<WindwardCarrierPresentation>().OriginEventCount,c.GetComponent<WindwardCarrierPresentation>().DeathReturnRequests},x=c.transform.position.x,y=c.transform.position.y}).ToArray(),secrets=UnityEngine.Object.FindObjectsByType<WindwardSecretWall>().Select(s=>new{s.name,s.Revealed,s.RevealCount,s.Alpha}).ToArray(),dandelions=UnityEngine.Object.FindObjectsByType<WindwardDandelion>().Select(d=>new{d.name,d.InWind,d.Occupied,d.LaunchEnabled}).ToArray(),platforms=UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>().Select(c=>new{c.StableId,phase=c.Phase.ToString()}).ToArray() };
        }
        private static void Tick()
        {
            string cursor = SessionState.GetString(Key, ""); if (string.IsNullOrEmpty(cursor)) return;
            int index = int.Parse(cursor); string name = Selected[index]; double now = EditorApplication.timeSinceStartup;
            try
            {
                if (SessionState.GetBool(Key + ".Stopping", false))
                {
                    if (EditorApplication.isPlayingOrWillChangePlaymode || EmberLevelTrialSession.Active || WindwardLevelAuthoringAdapter.Instance.IsCleaning) return;
                    File.WriteAllText(Output + name + "-cleanup.json", Newtonsoft.Json.JsonConvert.SerializeObject(new { play = false, trial = false, cleaning = false, EmberLevelTrialSession.LastError, scenes = Enumerable.Range(0, UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i => { var s = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i); return new { s.path, s.isDirty }; }).ToArray() }, Newtonsoft.Json.Formatting.Indented));
                    if (++index == Selected.Length) { File.WriteAllText(Output + "complete.json", JsonUtility.ToJson(new Cases { values = Selected })); SessionState.EraseString(Key); return; }
                    SessionState.SetString(Key, index.ToString());
                    try { Begin(Selected[index]); } catch (Exception error) { Finish(Selected[index], false, error.ToString()); }
                    return;
                }
                if(name=="Cancel"&&EditorApplication.isPlaying&&WindwardFlowModule.IsValid&&WindwardFlowModule.Instance.EntryLoadingHeld&&!WindwardLevelAuthoringAdapter.Instance.TrialReady){Finish(name,true,null);return;}
                if (!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {
                    // Asset validation and the editor's Play/domain transition are not
                    // product startup time. Start this bound only once Play is running.
                    if (!EditorApplication.isPlaying) return;
                    if(UpperCandidate||CrownCandidate)EnsureStartupPacing();
                    if (_waitingAt < 0) _waitingAt = now;
                    if (now - _waitingAt > 55) throw new TimeoutException(EmberLevelTrialSession.Status); return;
                }
                var flow = WindwardFlowModule.Instance; var life = flow.Active; var player = PlayerModule.Instance.Controller;
                var p = player.Context.Motor.Position; bool ground = player.Context.JumpWindow.HasGroundSupport;
                if (!_observing)
                {
                    // Play's domain reload clears non-serialized observer fields after Begin.
                    ResetMain();
                    _observing = true; _at = now; _sampleAt = 0; Observe(); _initialRun = flow.RunId; _initialPlayer = player.GetEntityId().ToString();
                    Phase(name.Contains("Main")?"main-warmup":InitialPhase(name),now);
                }
                var chapter = UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();
                var presentation = UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                _maxPlayers = Math.Max(_maxPlayers, UnityEngine.Object.FindObjectsByType<PlayerController>().Length);
                if (chapter.LastError != null) throw new InvalidOperationException(chapter.LastError);
                if (!life.IsDying && !life.IsRebirthing && (presentation.Current==null||!presentation.Current.SourceId.StartsWith(ExpectedCamera(chapter.CurrentRoom),StringComparison.Ordinal))) _mismatch++;
                _recoveries = Math.Max(_recoveries, life.CompletedRecoveries); _deathImpulses = Math.Max(_deathImpulses, life.DeathImpulses);
                if (now >= _sampleAt) { _sampleAt = now + .025; Frames.Add(Snapshot());
                    if(Frames.Count%100==0) File.WriteAllText(Output+name+"-live.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{elapsed=now-_at,phase=_phase,x=p.x,y=p.y,ground,wall=player.Context.ContactWall,rode=_rode}));
                }
                double t = now - _phaseAt; var keys = Array.Empty<InputKey>();
                _rode|=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Any(c=>c.HasRider);
                if(flow.RunId!=_initialRun||(!name.StartsWith("Death-")&&!name.StartsWith("Pickup-")&&!name.StartsWith("Save-")&&player.GetEntityId().ToString()!=_initialPlayer)||presentation.MusicStarts!=1)throw new InvalidOperationException("Ownership changed during continuous route");
                if(player.CurrentStateId=="air-jump")throw new InvalidOperationException("Future air-jump state is outside this selected original-mechanism route");
                var result=MainRoute(name,now,p,ground,flow,life,player);if(result.finished)return;keys=result.keys;
                if (life.IsDying && _phase != "recover" && !name.StartsWith("Death-"))
                {
                    Contacts();
                    if (!name.StartsWith("Death-")) throw new InvalidOperationException("Original hazard hit during continuous route.");
                    keys = Array.Empty<InputKey>(); Phase("recover", now);
                }
                if (now - _at > 90) throw new TimeoutException(name + " / " + _phase);
                if(_keyboard!=null&&_keyboard.added)InputSystem.QueueStateEvent(_keyboard, new KeyboardState(keys));
            }
            catch (Exception error) { Finish(name, false, error.ToString()); }
        }
        private static void Finish(string name, bool passed, string failure)
        {
            try
            {
            passed &= name=="Cancel" || _mismatch==0 && _maxPlayers==1 && ((!name.Contains("Main")&&name!="C-T"&&name!="C-F")||_recoveries==0&&_deathImpulses==0);
            object terminal=null;
            try{terminal=Snapshot();}catch(Exception error){passed=false;failure=(failure??"")+" / Terminal observer: "+error;}
            File.WriteAllText(Output + name + ".json", Newtonsoft.Json.JsonConvert.SerializeObject(new { name, passed, failure = failure ?? (passed ? null : "Completion assertions failed"), phase = _phase, initialRun = _initialRun, initialPlayer = _initialPlayer,
                storage = PlayerDevelopmentEnvironment.StorageRoot, maxPlayers = _maxPlayers, cameraMismatch = _mismatch, recoveries = _recoveries, deathImpulses = _deathImpulses, launched = Launched.ToArray(), deathContacts = DeathContacts.ToArray(), launchEvents = LaunchEvents.ToArray(),mechanisms=MechanismResult(), terminal, frames = Frames.ToArray() }, Newtonsoft.Json.Formatting.Indented));
            }
            finally
            {
            try
            {
            ReleaseMechanisms();
            ReleaseHealth();
            foreach (var sub in Subscriptions) if (sub.source != null) sub.source.Launched -= sub.callback;
            Subscriptions.Clear(); _healthChanged = null; _player = null;
            if (_actions != null) _actions.devices = _previous == null ? null : new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_previous);
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            }
            finally
            {
                _keyboard = null; _actions = null; _previous = null;
                try { RestorePacing(); }
                finally { SessionState.SetBool(Key + ".Stopping", true); EmberLevelTrialSession.Stop(); }
            }
            }
        }
    }
}
