using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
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
using InputKey=UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    /// <summary>三主题集中验收；正式隔离入口与真实输入。制作数据、玩家运动和伤害对象均不在运行中改写。</summary>
    [InitializeOnLoad]
    public static partial class WindwardAllThemeAcceptance
    {
        private const string Key="Windward.AllTheme.Acceptance",Root=WindwardAllThemeBatchBuilder.Root,Evidence=WindwardAllThemeBatchBuilder.Evidence;
        [Serializable] public sealed class Case
        {
            public string id,kind,chapter,room,target,port,targetPort,checkpoint,trap,actor,state="Ready";
            public bool adjacent,upper;public float x,y;
        }
        [Serializable] private sealed class Selection{public Case[] cases;}
        private static Case[] Selected=>JsonUtility.FromJson<Selection>(SessionState.GetString(Key+".Cases","{}"))?.cases;
        private static Case Current=>Selected[int.Parse(SessionState.GetString(Key,"0"))];
        private static string Output=>SessionState.GetString(Key+".Output","");
        private static readonly List<object> Frames=new(),Events=new();
        private static readonly HashSet<string> DeathContacts=new();
        private static Keyboard _keyboard;private static InputActionAsset _actions;private static InputDevice[] _devices;
        private static PlayerController _player;private static EntityHealth _health;private static Action<float,float> _healthChanged;
        private static string _phase,_run,_playerId,_reloadError;private static double _at,_phaseAt,_gameAt,_sampleAt,_waitingAt=-1,_settled=-1,_jumpUntil,_releaseUntil;
        private static bool _observing,_reloadDone;private static int _maxPlayers,_cameraMismatch,_generation;
        private static Vector2 _initialPosition;
        static WindwardAllThemeAcceptance()=>EditorApplication.update+=()=>{if(!EditorApplication.isPlaying)Tick();};
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] private static void Install()
        {if(!string.IsNullOrEmpty(SessionState.GetString(Key,"")))PlayerLoopHelper.AddAction(PlayerLoopTiming.Update,new PlayTick());}
        private sealed class PlayTick:IPlayerLoopItem
        {public bool MoveNext(){if(!EditorApplication.isPlaying)return false;Tick();return !string.IsNullOrEmpty(SessionState.GetString(Key,""));}}
        public static string[] ListCases()=>Cases().Select(c=>c.id).ToArray();
        public static string Start(string[] ids)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardAllThemeAcceptance.Start");

            if(Application.dataPath!="C:/Users/wuyu/My/Windward/Assets"||EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active||!string.IsNullOrEmpty(SessionState.GetString(Key,""))||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorUtility.scriptCompilationFailed)throw new InvalidOperationException("需要目标Windward已编译、无活动试玩的编辑模式。");
            if(!File.Exists(Evidence+"/centralized-run-authorization.json"))throw new InvalidOperationException("缺少本组三主题长测试授权记录。");
            var known=Cases().ToDictionary(c=>c.id);if(ids==null||ids.Length==0||ids.Distinct().Count()!=ids.Length||ids.Any(id=>!known.ContainsKey(id)))throw new ArgumentException("请选择明确且不重复的用例。");
            string output=Evidence+"/editor-batch-"+Guid.NewGuid().ToString("N")+"/";Directory.CreateDirectory(output);
            foreach(string name in new[]{"WindwardAllThemeAcceptance","WindwardAllThemeAcceptanceCases","WindwardAllThemeAcceptanceExtras","WindwardAllThemeAcceptanceConnections"})File.Copy("Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/"+name+".cs",output+name+".cs.txt");
            SessionState.SetString(Key+".Output",output);SessionState.SetString(Key+".Cases",JsonUtility.ToJson(new Selection{cases=ids.Select(id=>known[id]).ToArray()}));SessionState.SetString(Key,"0");Begin(Current);return output;
        }
        private static WindwardRoomGraph Graph(string chapter)=>AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/"+chapter+"/"+chapter+"_Graph.asset"));
        private static WindwardLevel Level(Case c)=>AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/"+c.chapter+"/Trials/"+Graph(c.chapter).Room(c.room).name+"/"+(c.adjacent?"Adjacent":"Single")+"_"+c.state+"_Level.asset"));
        private static void Begin(Case c)
        {
            _generation++;_observing=false;_phase=null;_waitingAt=-1;_reloadDone=false;_reloadError=null;_settled=-1;_maxPlayers=_cameraMismatch=0;Frames.Clear();Events.Clear();DeathContacts.Clear();ResetExtras();
            SessionState.EraseBool(Key+".Focused");SessionState.SetBool(Key+".Stopping",false);
            var level=Level(c);var mode=EmberLevelStartMode.Entrance;var point=level.RoomTrial.StartSpawn;string checkpoint=null;
            if(c.kind=="Connection"){mode=EmberLevelStartMode.Position;point=level.RoomTrial.graph.Room(c.room).Port(c.port).spawn;}
            if(c.kind is "Death" or "Save"){mode=EmberLevelStartMode.Checkpoint;checkpoint=c.checkpoint;}
            if(c.kind is "Cloud" or "Wide"){mode=EmberLevelStartMode.Position;point=new Vector2(c.x,c.y);}
            var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.configuration==level);
            File.WriteAllText(Output+c.id+"-request.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{c,level=AssetDatabase.GetAssetPath(level),mode=mode.ToString(),position=new[]{point.x,point.y},checkpoint,hash=AssetDatabase.GetAssetDependencyHash(AssetDatabase.GetAssetPath(level)).ToString()},Newtonsoft.Json.Formatting.Indented));
            EmberLevelTrialSession.Start(descriptor,mode,point,checkpoint);
        }
        private static void Pacing()
        {
            if(!SessionState.GetBool(Key+".Pacing",false)){SessionState.SetBool(Key+".Background",Application.runInBackground);SessionState.SetInt(Key+".Fps",Application.targetFrameRate);SessionState.SetInt(Key+".InputBackground",(int)InputSystem.settings.backgroundBehavior);SessionState.SetInt(Key+".EditorInput",(int)InputSystem.settings.editorInputBehaviorInPlayMode);SessionState.SetBool(Key+".Pacing",true);}
            Application.runInBackground=true;Application.targetFrameRate=60;InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            if(!SessionState.GetBool(Key+".Focused",false)){var type=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");if(type!=null)EditorWindow.GetWindow(type).Focus();SessionState.SetBool(Key+".Focused",true);}
        }
        private static void Observe()
        {
            _player=PlayerModule.Instance.Controller;_actions=Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;_devices=_actions.devices?.ToArray();_keyboard=InputSystem.AddDevice<Keyboard>("All theme acceptance input");_actions.devices=new InputDevice[]{_keyboard};
            if(!_keyboard.enabled)InputSystem.EnableDevice(_keyboard);
            var gameView=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");if(gameView!=null)EditorWindow.GetWindow(gameView).Focus();
            _health=_player.Context.Health;_healthChanged=(before,after)=>{if(after<=0)foreach(var trap in UnityEngine.Object.FindObjectsByType<EntityContactTrap>())if(trap.Shape!=null&&trap.Shape.Distance(_player.Context.Sensors.Shape).isOverlapped)DeathContacts.Add(trap.StableId);};_health.Changed+=_healthChanged;ObserveExtras();
        }
        private static void ReleaseInput()
        {
            ReleaseExtras();
            if(_health!=null&&_healthChanged!=null)_health.Changed-=_healthChanged;_health=null;_healthChanged=null;
            if(_actions!=null)_actions.devices=_devices==null?null:new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if(_keyboard!=null&&_keyboard.added)InputSystem.RemoveDevice(_keyboard);_keyboard=null;_actions=null;_devices=null;_player=null;
        }
        private static void Phase(string phase){_phase=phase;_phaseAt=EditorApplication.timeSinceStartup;_gameAt=Time.timeAsDouble;_settled=-1;_jumpUntil=_releaseUntil=0;}
        private static double T=>Time.timeAsDouble-_gameAt;
        private static HashSet<string> Expected(WindwardRoomChapterParticipant chapter,WindwardLife life)
        {
            var c=Current;var graph=WindwardFlowModule.Instance.Level.RoomTrial.graph;var result=new HashSet<string>{chapter.CurrentRoom};if(c.adjacent)result.UnionWith(graph.PhysicalNeighbors(chapter.CurrentRoom));
            string checkpoint=life.Recovery.Checkpoint?.CheckpointId;var owner=graph.nodes.SingleOrDefault(n=>n.room.CheckpointIds.Contains(checkpoint));
            string recoveryRoom=owner!=null?owner.room.RoomId:checkpoint==graph.Room(c.room).LegacyLevelId+"/entry"?c.room:null;
            if(recoveryRoom!=null){result.Add(recoveryRoom);if(c.adjacent)result.UnionWith(graph.PhysicalNeighbors(recoveryRoom));}
            foreach(var carrier in UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>())
            {
                var view=carrier.GetComponent<WindwardCarrierPresentation>();
                if(view.DeathReturnPending||carrier.HasRider||carrier.Returning||carrier.CloudStarted||carrier.Launch.IsLaunching||carrier.StrongBits!=0||carrier.WeakBits!=0||carrier.Support.Velocity.sqrMagnitude>.0001f)
                {var node=graph.nodes.SingleOrDefault(n=>n.room.ContentScenePath==carrier.gameObject.scene.path);if(node!=null)result.Add(node.room.RoomId);}
            }
            var queue=new Queue<string>(result);while(queue.Count>0)foreach(string id in graph.Room(queue.Dequeue()).RequiredRoomIds)if(result.Add(id))queue.Enqueue(id);return result;
        }
        private static object Snapshot()
        {
            if(_player==null||!WindwardFlowModule.IsValid||WindwardFlowModule.Instance.Active==null)return null;
            var flow=WindwardFlowModule.Instance;var life=flow.Active;var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();var view=UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();var p=_player.Context.Motor.Position;var v=_player.Context.Motor.Velocity;var flag=_player.GetComponent<WindwardFlagActor>().Session;var box=_player.Context.Sensors.Shape.bounds;
            var contacts=new List<ContactPoint2D>();_player.Context.Motor.Body.GetContacts(contacts);var command=_player.Context.Motor.CommandVelocity;var self=_player.Context.ExternalMotion.SelfVelocity;
            return new{phase=_phase,elapsed=EditorApplication.timeSinceStartup-_at,game=Time.timeAsDouble,p=new[]{p.x,p.y},v=new[]{v.x,v.y},body=new[]{box.min.x,box.min.y,box.max.x,box.max.y},ground=_player.Context.JumpWindow.HasGroundSupport,wall=_player.Context.ContactWall,state=_player.CurrentStateId,motion=new{command=new[]{command.x,command.y},self=new[]{self.x,self.y},_player.Context.Motor.IsFrozen,_player.Context.Actions.IsActive,landing=_player.Context.Landing.IsActive,rolling=_player.Context.Rolling.IsActive,dash=_player.Context.Dash.IsActive,ledge=_player.Context.Ledge.IsActive,_player.Context.ExternalMotion.OverrideReason,contacts=contacts.Select(c=>new{c.enabled,c.separation,normal=new[]{c.normal.x,c.normal.y},collider=c.collider!=null?c.collider.name:null,other=c.otherCollider!=null?c.otherCollider.name:null,scene=c.collider!=null?c.collider.gameObject.scene.path:null,otherScene=c.otherCollider!=null?c.otherCollider.gameObject.scene.path:null}).ToArray()},scenes=Enumerable.Range(0,UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i=>UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).path).ToArray(),input=new{_player.Context.Input.Horizontal,_player.Context.Input.Vertical,keyboardEnabled=_keyboard!=null&&_keyboard.enabled,a=_keyboard!=null&&_keyboard.aKey.isPressed,d=_keyboard!=null&&_keyboard.dKey.isPressed,space=_keyboard!=null&&_keyboard.spaceKey.isPressed,j=_keyboard!=null&&_keyboard.jKey.isPressed,background=InputSystem.settings.backgroundBehavior.ToString(),editorInput=InputSystem.settings.editorInputBehaviorInPlayMode.ToString(),devices=_actions?.devices?.Select(d=>d.name).ToArray()},player=_player.GetEntityId().ToString(),run=flow.RunId,health=_player.Context.Health.Current,life.IsDying,life.IsRebirthing,life.DeathImpulses,life.CompletedRecoveries,checkpoint=life.Recovery.Checkpoint?.CheckpointId,chapter.CurrentRoom,chapter.CheckpointRoom,chapter.Crossings,chapter.LoadCount,chapter.UnloadCount,loaded=chapter.LoadedRoomIds,expected=Expected(chapter,life).OrderBy(s=>s).ToArray(),chapter.LastError,camera=view.Current?.SourceId,view.MusicStarts,flag.WaveUnlocked,flag.RemainingUses,flag.GeneratedCount,flag.CanWave,carriers=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Select(m=>new{m.name,m.HasRider,m.CloudStarted,m.Returning,m.StrongBits,m.WeakBits,p=new[]{m.transform.position.x,m.transform.position.y}}).ToArray()};
        }
        private static void Tick()
        {
            string cursor=SessionState.GetString(Key,"");if(string.IsNullOrEmpty(cursor))return;var c=Current;double now=EditorApplication.timeSinceStartup;
            try
            {
                if(SessionState.GetBool(Key+".Stopping",false))
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active||WindwardLevelAuthoringAdapter.Instance.IsCleaning)return;
                    File.WriteAllText(Output+c.id+"-cleanup.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{play=false,trial=false,cleaning=false,EmberLevelTrialSession.LastError,scenes=Enumerable.Range(0,UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i=>{var scene=UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);return new{scene.path,scene.isDirty};}).ToArray()},Newtonsoft.Json.Formatting.Indented));
                    if(File.Exists(Output+"stop-after-current.request.json"))
                    {
                        string original=Output+"interrupted-selection.json";if(!File.Exists(original))File.WriteAllText(original,JsonUtility.ToJson(new Selection{cases=Selected}));
                        SessionState.SetString(Key+".Cases",JsonUtility.ToJson(new Selection{cases=Selected.Take(int.Parse(cursor)+1).ToArray()}));
                    }
                    int next=int.Parse(cursor)+1;if(next==Selected.Length){File.WriteAllText(Output+"complete.json",JsonUtility.ToJson(new Selection{cases=Selected}));SessionState.EraseString(Key);return;}SessionState.SetString(Key,next.ToString());Begin(Current);return;
                }
                if(!EditorApplication.isPlaying)return;Pacing();
                if(c.kind=="Cancel"&&WindwardFlowModule.IsValid&&WindwardFlowModule.Instance.EntryLoadingHeld&&!WindwardLevelAuthoringAdapter.Instance.TrialReady){Finish(true,null);return;}
                if(!WindwardLevelAuthoringAdapter.Instance.TrialReady){if(_waitingAt<0)_waitingAt=now;if(now-_waitingAt>55)throw new TimeoutException(EmberLevelTrialSession.Status);return;}
                _waitingAt=-1;
                var flow=WindwardFlowModule.Instance;var life=flow.Active;var player=PlayerModule.Instance.Controller;var chapter=UnityEngine.Object.FindAnyObjectByType<WindwardRoomChapterParticipant>();var presentation=UnityEngine.Object.FindAnyObjectByType<WindwardRoomPresentation>();
                if(!_observing){_observing=true;_at=now;_sampleAt=0;_reloadDone=false;_reloadError=null;Frames.Clear();Events.Clear();DeathContacts.Clear();Observe();_run=flow.RunId;_playerId=player.GetEntityId().ToString();_initialPosition=player.Context.Motor.Position;Phase("warmup");}
                _maxPlayers=Math.Max(_maxPlayers,UnityEngine.Object.FindObjectsByType<PlayerController>().Length);
                if(chapter.LastError!=null)throw new InvalidOperationException(chapter.LastError);
                var content=UnityEngine.Object.FindObjectsByType<WindwardRoomContent>().Single(x=>x.roomId==chapter.CurrentRoom);
                if(!life.IsDying&&!life.IsRebirthing&&(presentation.Current!=content.cameraTrigger||EmberCameraManager.Instance.ActiveCamera!=content.cameraTrigger.Camera))_cameraMismatch++;
                if(flow.RunId!=_run||c.kind is not ("Death" or "Save")&&player.GetEntityId().ToString()!=_playerId||presentation.MusicStarts!=1)throw new InvalidOperationException("Run/player/music ownership changed.");
                if(player.CurrentStateId=="air-jump")throw new InvalidOperationException("Future air-jump state is outside scope.");
                if(now>=_sampleAt){_sampleAt=now+.04;Frames.Add(Snapshot());if(Frames.Count%100==0)File.WriteAllText(Output+c.id+"-live.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{phase=_phase,elapsed=now-_at,x=player.Context.Motor.Position.x,y=player.Context.Motor.Position.y}));}
                var keys=Route(c,player,life,chapter);
                if(SessionState.GetBool(Key+".Stopping",false))return;
                if(c.kind!="Death"&&(life.DeathImpulses>0||life.CompletedRecoveries>0))throw new InvalidOperationException("Unexpected real death during non-death case.");
                if(now-_at>60)throw new TimeoutException(c.id+" / "+_phase);
                if(_keyboard!=null&&_keyboard.added)InputSystem.QueueStateEvent(_keyboard,new KeyboardState(keys));
            }
            catch(Exception error){Finish(false,error.ToString());}
        }
        private static void Finish(bool passed,string error)
        {
            var c=Current;try
            {
                passed&=c.kind=="Cancel"||_maxPlayers==1&&_cameraMismatch==0;object terminal=null;try{terminal=Snapshot();}catch(Exception e){passed=false;error=(error??"")+" / snapshot: "+e;}
                File.WriteAllText(Output+c.id+".json",Newtonsoft.Json.JsonConvert.SerializeObject(new{c.id,c.kind,passed,error,phase=_phase,run=_run,player=_playerId,initial=new[]{_initialPosition.x,_initialPosition.y},storage=PlayerDevelopmentEnvironment.StorageRoot,maxPlayers=_maxPlayers,cameraMismatch=_cameraMismatch,deathContacts=DeathContacts.ToArray(),events=Events,terminal,frames=Frames},Newtonsoft.Json.Formatting.Indented));
            }
            finally
            {
                ReleaseInput();if(SessionState.GetBool(Key+".Pacing",false)){Application.runInBackground=SessionState.GetBool(Key+".Background",false);Application.targetFrameRate=SessionState.GetInt(Key+".Fps",-1);InputSystem.settings.backgroundBehavior=(InputSettings.BackgroundBehavior)SessionState.GetInt(Key+".InputBackground",(int)InputSettings.BackgroundBehavior.ResetAndDisableNonBackgroundDevices);InputSystem.settings.editorInputBehaviorInPlayMode=(InputSettings.EditorInputBehaviorInPlayMode)SessionState.GetInt(Key+".EditorInput",(int)InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus);SessionState.EraseBool(Key+".Pacing");}
                SessionState.SetBool(Key+".Stopping",true);EmberLevelTrialSession.Stop();
            }
        }
        private static async UniTaskVoid Reload(WindwardLevel level)
        {
            int generation=_generation;Func<bool> owns=()=>generation==_generation&&EditorApplication.isPlaying&&!SessionState.GetBool(Key+".Stopping",false);
            try{ReleaseInput();var flow=WindwardFlowModule.Instance;if(!await flow.RequestReturnAsync())throw new InvalidOperationException(flow.LastError);if(!owns())return;if(!await flow.ContinueAsync(level))throw new InvalidOperationException(flow.LastError);if(!owns())return;Observe();_reloadDone=true;}catch(Exception error){if(owns())_reloadError=error.ToString();}
        }
    }
}
