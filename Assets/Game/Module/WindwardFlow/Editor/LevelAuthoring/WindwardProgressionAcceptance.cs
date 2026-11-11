using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.LevelAuthoring.Editor;
using Game.Player;
using Game.WindwardPlayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using InputKey = UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    /// <summary>仅独立A-X-B诊断候选；显式Start，不在编译或加载时启动。</summary>
    [InitializeOnLoad]
    public static partial class WindwardProgressionAcceptance
    {
        private const string Key="Windward.ProgressionAcceptance";
        private const string Root="Assets/Game/Development/Windward/LevelAuthoring/AbilityProgression20261031";
        private const string Evidence="docs/implementation/evidence/level-ability-progression-20261031";
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _devices;
        private static PlayerController _player;
        private static WindwardFlagSession _flag;
        private static double _wait=-1,_start=-1,_stageAt,_sample=-1;
        private static int _stage,_generated;
        private static bool _navigationHolding;
        private static double _navigationEnd,_navigationSettle;
        private static InputKey _navigationKey;
        private static readonly List<object> Frames=new();
        static WindwardProgressionAcceptance()=>EditorApplication.update+=()=>{if(!EditorApplication.isPlaying)Tick();};
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install(){if(SessionState.GetBool(Key,false))PlayerLoopHelper.AddAction(PlayerLoopTiming.Update,new Driver());}
        private sealed class Driver:IPlayerLoopItem
        {public bool MoveNext(){if(!EditorApplication.isPlaying)return false;Tick();return SessionState.GetBool(Key,false);}}
        public static string Start(bool persistence = false)
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardProgressionAcceptance.Start");

            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||EditorUtility.scriptCompilationFailed||EmberLevelTrialSession.Active||SessionState.GetBool(Key,false))
                throw new InvalidOperationException("先完成编译并结束其他试玩。");
            var level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/A/DefaultTrials/Adjacent_Ready_Level.asset"));
            if(level==null)throw new InvalidOperationException("缺少独立诊断候选。");
            _wait=_start=_sample=-1;_stage=0;_generated=0;Frames.Clear();
            _navigationHolding=false;_navigationEnd=_navigationSettle=0;
            _persistenceBusy=false;_persistenceRound=0;Lifecycle.Clear();
            SessionState.SetBool(Key+".Persistence",persistence);
            SessionState.SetBool(Key,true);SessionState.SetBool(Key+".Stopping",false);
            string output=persistence?"docs/implementation/evidence/level-ability-persistence-20261031/p4-lifecycle-":Evidence+"/p2-traversal-";
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            SessionState.SetString(Key+".Result",output+DateTime.UtcNow.ToString("yyyyMMddTHHmmssfffffffZ")+".json");
            try{WindwardRoomGraphWindow.Start(level);}catch{SessionState.EraseBool(Key);throw;}
            return SessionState.GetString(Key+".Result","");
        }
        private static void Pacing()
        {
            if(SessionState.GetBool(Key+".Pacing",false))return;
            SessionState.SetBool(Key+".Background",Application.runInBackground);SessionState.SetInt(Key+".Fps",Application.targetFrameRate);
            SessionState.SetInt(Key+".InputBackground",(int)InputSystem.settings.backgroundBehavior);
            SessionState.SetInt(Key+".EditorInput",(int)InputSystem.settings.editorInputBehaviorInPlayMode);
            SessionState.SetBool(Key+".Pacing",true);Application.runInBackground=true;Application.targetFrameRate=60;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView")).Focus();
        }
        private static void Finish(bool passed,string error)
        {
            File.WriteAllText(SessionState.GetString(Key+".Result",""),Newtonsoft.Json.JsonConvert.SerializeObject(new{
                passed,error,scope="Actual input A-X-B gate/contact/return; isolated storage, no formal adoption",
                storage=Game.Player.Editor.PlayerDevelopmentEnvironment.StorageRoot,
                runtimeMvid=typeof(WindwardRoomGraph).Assembly.ManifestModule.ModuleVersionId.ToString(),
                editorMvid=typeof(WindwardProgressionAcceptance).Assembly.ManifestModule.ModuleVersionId.ToString(),frames=Frames.ToArray()
                ,persistence=SessionState.GetBool(Key+".Persistence",false),lifecycle=Lifecycle.ToArray()
            },Newtonsoft.Json.Formatting.Indented));
            if(_actions!=null)_actions.devices=_devices==null?null:new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_devices);
            if(_keyboard!=null&&_keyboard.added)InputSystem.RemoveDevice(_keyboard);
            _keyboard=null;_actions=null;
            if(SessionState.GetBool(Key+".Pacing",false))
            {
                Application.runInBackground=SessionState.GetBool(Key+".Background",false);Application.targetFrameRate=SessionState.GetInt(Key+".Fps",-1);
                InputSystem.settings.backgroundBehavior=(InputSettings.BackgroundBehavior)SessionState.GetInt(Key+".InputBackground",0);
                InputSystem.settings.editorInputBehaviorInPlayMode=(InputSettings.EditorInputBehaviorInPlayMode)SessionState.GetInt(Key+".EditorInput",0);
                SessionState.EraseBool(Key+".Pacing");
            }
            SessionState.SetBool(Key+".Stopping",true);EmberLevelTrialSession.Stop();
        }
        private static void Require(bool condition,string error){if(!condition)throw new InvalidOperationException(error);}
        private static void Next(){_stage++;_stageAt=Time.timeAsDouble;}
        private static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            try
            {
                if(SessionState.GetBool(Key+".Stopping",false))
                {
                    if(EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active||WindwardLevelAuthoringAdapter.Instance.IsCleaning)return;
                    File.WriteAllText(SessionState.GetString(Key+".Result","")+".cleanup.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{
                        play=false,trial=false,scenes=Enumerable.Range(0,UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i=>{var s=UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);return new{s.path,s.isDirty};}).ToArray()}));
                    SessionState.EraseBool(Key);return;
                }
                if(!EditorApplication.isPlaying)
                {if(!EditorApplication.isPlayingOrWillChangePlaymode&&!EmberLevelTrialSession.Active&&!string.IsNullOrEmpty(EmberLevelTrialSession.LastError))Finish(false,EmberLevelTrialSession.LastError);return;}
                Pacing();if(_wait<0)_wait=EditorApplication.timeSinceStartup;
                if(_persistenceBusy)return;
                if(!WindwardLevelAuthoringAdapter.Instance.TrialReady)
                {if(EditorApplication.timeSinceStartup-_wait>180)throw new TimeoutException("正式启动超过180秒："+EmberLevelTrialSession.Status);return;}
                var flow=WindwardFlowModule.Instance;var player=PlayerModule.Instance.Controller;
                var chapter=player.gameObject.scene.GetRootGameObjects()
                    .SelectMany(root=>root.GetComponentsInChildren<WindwardRoomChapterParticipant>(true)).Single();
                if(_start<0)
                {
                    _start=_stageAt=Time.timeAsDouble;_stage=0;if(!SessionState.GetBool(Key+".Persistence",false))Frames.Clear();_player=player;_flag=player.GetComponent<WindwardFlagActor>().Session;
                    _actions=Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
                    _devices=_actions.devices?.ToArray();_keyboard=InputSystem.AddDevice<Keyboard>("Windward progression input");_actions.devices=new InputDevice[]{_keyboard};
                    if(!_keyboard.enabled)InputSystem.EnableDevice(_keyboard);
                }
                double elapsed=Time.timeAsDouble-_start,t=Time.timeAsDouble-_stageAt;
                if(elapsed>55)throw new TimeoutException("通行观察超过55秒，阶段"+_stage);
                Require(player==_player&&ReferenceEquals(_flag,player.GetComponent<WindwardFlagActor>().Session),"跨关更换了玩家或挥旗Session。");
                Require(string.IsNullOrEmpty(chapter.LastError),chapter.LastError);
                float x=player.Context.Motor.Position.x;var keys=new List<InputKey>();
                var run=flow.ReadRoomAbilityProgress();Require(run!=null,"缺少Flow拥有的能力资格。");
                string a=AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/A/Room.asset")).RoomId;
                string b=AssetDatabase.LoadAssetAtPath<WindwardRoomDefinition>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(Root+"/B/Room.asset")).RoomId;
                if(_stage==0){keys.Add(InputKey.D);if(t>.4&&t<.6)keys.Add(InputKey.J);if(x>58.4f)Next();}
                else if(_stage==1)
                {
                    keys.Add(InputKey.D);
                    Require(!run.HasEvent("fixture-wave-contact")&&!_flag.WaveUnlocked&&_flag.GeneratedCount==0,"未触发对象已提前授予。");
                    Require(x<59.45f,"未解锁时实体门禁被穿过。");
                    if(t>.8){Require(chapter.Crossings==1,"未解锁时已通行高出口。");Next();}
                }
                else if(_stage==2)
                {
                    // 输入仍经真实键盘/运动器；低帧率时先释放并等制动完成，再反馈修正，不改Transform。
                    double now=Time.timeAsDouble;
                    if(_navigationHolding)
                    {
                        if(now<_navigationEnd)keys.Add(_navigationKey);
                        else{_navigationHolding=false;_navigationSettle=now+.65;}
                    }
                    else if(now>=_navigationSettle)
                    {
                        if(Mathf.Abs(x-50)<=1.25f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.1f)Next();
                        else{_navigationKey=x>50?InputKey.A:InputKey.D;_navigationEnd=now+.1;_navigationHolding=true;keys.Add(_navigationKey);}
                    }
                }
                else if(_stage==3){if(t<.4)keys.Add(InputKey.Space);if(run.HasEvent("fixture-wave-contact")){Require(chapter.UnlockCommits==1&&_flag.WaveUnlocked,"接触后未提交唯一授予。");Next();}else if(t>2.5)throw new InvalidOperationException("跳起未接触指定解锁对象。");}
                else if(_stage==4){keys.Add(InputKey.D);if(x>63&&chapter.CurrentRoom==b){Require(_flag.WaveUnlocked,"B能力未开放。");Next();}}
                else if(_stage==5){if(t>.15&&t<.35)keys.Add(InputKey.J);if(t>1){Require(_flag.GeneratedCount==1,"解锁后的真实挥旗没有生成。");_generated=_flag.GeneratedCount;Next();}}
                else if(_stage==6){keys.Add(InputKey.A);if(x<18&&chapter.CurrentRoom==a){Require(run.HasEvent("fixture-wave-contact")&&run.Owned.Contains(WindwardAbilityPlan.FlagWave)&&!_flag.WaveUnlocked,"返程撤销U或未限制本地能力。");Next();}}
                else if(_stage==7){if(t>.15&&t<.35)keys.Add(InputKey.J);if(t>1){Require(_flag.GeneratedCount==_generated&&chapter.Crossings>=4&&chapter.UnlockCommits==1,"返程禁用失败、重复授予或跨关缺失。");if(SessionState.GetBool(Key+".Persistence",false)){_persistenceBusy=true;InputSystem.QueueStateEvent(_keyboard,new KeyboardState());RunPersistence().Forget();}else Finish(true,null);return;}}
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(keys.ToArray()));
                if(Time.timeAsDouble-_sample>.1)
                {
                    _sample=Time.timeAsDouble;Frames.Add(new{elapsed,round=_persistenceRound,stage=_stage,x,y=player.Context.Motor.Position.y,vx=player.Context.Motor.Velocity.x,state=player.CurrentStateId,
                        keys=keys.Select(key=>key.ToString()).ToArray(),
                        chapter.CurrentRoom,chapter.Crossings,chapter.UnlockCommits,expected=chapter.ExpectedAllowedAbilities,actual=chapter.ActualAllowedAbilities,
                        owned=run.Owned,events=run.Events,_flag.WaveUnlocked,_flag.GeneratedCount,uses=_flag.RemainingUses});
                }
            }
            catch(Exception error){Finish(false,error.ToString());}
        }
    }
}
