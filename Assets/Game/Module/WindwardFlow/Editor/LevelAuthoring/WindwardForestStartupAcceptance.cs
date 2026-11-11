using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.LevelAuthoring.Editor;
using Game.Entity;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using InputKey=UnityEngine.InputSystem.Key;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Observe the existing dynamic-start failure before formal trial readiness.</summary>
    [InitializeOnLoad]
    public static class WindwardForestStartupAcceptance
    {
        private const string Key="Windward.ForestStartup";
        public const string Evidence="docs/implementation/evidence/stage2-forest-startup-20261029";
        private static readonly List<object> Frames=new();
        private static double _at=-1,_readyAt=-1,_next;
        private static object _firstReady;
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _previous;
        private static int _cycle;
        private static CollapsingPlatform2D _platform;
        private static Action<CollapsingPlatformPhase> _platformCallback;
        private static readonly List<object> Events=new();
        private static void ObservePhase(CollapsingPlatformPhase phase)
        {
            if(_cycle==0&&phase==CollapsingPlatformPhase.Counting)_cycle=1;
            else if(_cycle==1&&phase==CollapsingPlatformPhase.Hidden)_cycle=2;
            else if(_cycle==2&&phase==CollapsingPlatformPhase.WaitingForClearance)_cycle=3;
            else if(_cycle==3&&phase==CollapsingPlatformPhase.Ready)_cycle=4;
            Events.Add(new{elapsed=EditorApplication.timeSinceStartup-_at,phase=phase.ToString(),cycle=_cycle});
        }
        private static void ReleaseInput()
        {
            if(_platform!=null&&_platformCallback!=null)_platform.PhaseChanged-=_platformCallback;
            _platform=null;_platformCallback=null;
            if(_actions!=null)_actions.devices=_previous==null?null:new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_previous);
            if(_keyboard!=null&&_keyboard.added)InputSystem.RemoveDevice(_keyboard);
            _keyboard=null;_actions=null;_previous=null;
        }
        static WindwardForestStartupAcceptance()=>EditorApplication.update+=Tick;
        public static string Start(string mode)
        {
            if(mode!="Dynamic"&&mode!="Static"&&mode!="Cancel")throw new ArgumentException("Explicit scoped mode required");
            if(EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active||SessionState.GetBool(Key,false))throw new InvalidOperationException("Another trial is active");
            string output=Evidence+"/"+mode.ToLowerInvariant()+"-"+Guid.NewGuid().ToString("N");Directory.CreateDirectory(output);
            SessionState.SetString(Key+".Output",output);SessionState.SetString(Key+".Mode",mode);SessionState.SetBool(Key+".Stop",false);SessionState.SetBool(Key,true);
            var level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestCanopyBuilder.Root+"/BounceOtherWay_Single_Ready_Level.asset"));
            var d=WindwardLevelAuthoringAdapter.Instance.Discover().Single(x=>x.configuration==level);
            try{EmberLevelTrialSession.Start(d,EmberLevelStartMode.Position,mode=="Static"?level.PlayerConfig.Spawn:new Vector2(114.5f,69.66f));}
            catch{SessionState.SetBool(Key,false);throw;}return output;
        }
        private static object Snapshot()
        {
            var p=UnityEngine.Object.FindObjectsByType<PlayerController>().SingleOrDefault(p=>p.gameObject.scene.name=="ForestCanopyHost");
            var life=p?.GetComponent<WindwardLife>();var body=p?.GetComponent<Rigidbody2D>();
            return new{elapsed=EditorApplication.timeSinceStartup-_at,trialReady=WindwardLevelAuthoringAdapter.Instance.TrialReady,status=EmberLevelTrialSession.Status,
                moduleValid=PlayerModule.IsValid,hasSession=PlayerModule.IsValid&&PlayerModule.Instance.HasSession,playerState=PlayerModule.IsValid?PlayerModule.Instance.State.ToString():null,
                x=p==null?(float?)null:p.transform.position.x,y=p==null?(float?)null:p.transform.position.y,health=p?.Context?.Health.Current,state=p?.CurrentStateId,
                playerRunning=p?.IsRunning,simulated=body?.simulated,timeScale=Time.timeScale,lifeBound=life?.Flow!=null,phase=life?.Flow?.Clock.Phase.ToString(),
                dying=life?.IsDying,rebirthing=life?.IsRebirthing,recoveries=life?.CompletedRecoveries,deaths=life?.DeathImpulses,loadingHeld=life?.Flow?.EntryLoadingHeld,
                platforms=UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>().Select(c=>new{c.StableId,phase=c.Phase.ToString(),remaining=c.RemainingSeconds}).ToArray()};
        }
        private static void Tick()
        {
            if(!SessionState.GetBool(Key,false))return;
            string output=SessionState.GetString(Key+".Output","");
            if(SessionState.GetBool(Key+".Stop",false))
            {
                if(EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active||WindwardLevelAuthoringAdapter.Instance.IsCleaning)return;
                File.WriteAllText(output+"/cleanup.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{play=false,trial=false,cleaning=false,EmberLevelTrialSession.LastError,timeScale=Time.timeScale,scenes=Enumerable.Range(0,UnityEngine.SceneManagement.SceneManager.sceneCount).Select(i=>{var s=UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);return new{s.path,s.isDirty};}).ToArray()},Newtonsoft.Json.Formatting.Indented));SessionState.SetBool(Key,false);return;
            }
            if(!EditorApplication.isPlaying)return;
            double now=EditorApplication.timeSinceStartup;if(_at<0){_at=now;_next=0;Frames.Clear();_firstReady=null;_readyAt=-1;}
            if(now>=_next){Frames.Add(Snapshot());_next=now+.02;}
            bool ready=WindwardLevelAuthoringAdapter.Instance.TrialReady;string mode=SessionState.GetString(Key+".Mode","");
            if(ready&&_readyAt<0)
            {
                _readyAt=now;_firstReady=Snapshot();_cycle=0;
                Events.Clear();
                if(mode=="Dynamic"){_platform=UnityEngine.Object.FindObjectsByType<CollapsingPlatform2D>().Single(c=>c.StableId.StartsWith("forest/578296993/"));_platformCallback=ObservePhase;_platform.PhaseChanged+=_platformCallback;}
                _actions=Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;
                _previous=_actions.devices?.ToArray();_keyboard=InputSystem.AddDevice<Keyboard>("ForestStartupInput");_actions.devices=new InputDevice[]{_keyboard};
            }
            if(ready&&mode=="Dynamic")
            {
                var p=PlayerModule.Instance.Controller;double t=now-_readyAt;
                var keys=new List<InputKey>();
                if(t<.18){keys.Add(InputKey.A);keys.Add(InputKey.Space);}
                else{float stop=p.Context.Motor.Position.x+p.Context.Motor.Velocity.x*.12f;if(stop>113.18f)keys.Add(InputKey.A);else if(stop<112.98f)keys.Add(InputKey.D);}
                InputSystem.QueueStateEvent(_keyboard,new KeyboardState(keys.ToArray()));
            }
            bool cancel=mode=="Cancel"&&PlayerModule.IsValid&&PlayerModule.Instance.HasSession&&!ready;
            bool finished=_readyAt>=0&&now-_readyAt>(mode=="Dynamic"?5:1.2);
            if(cancel||finished||now-_at>50)
            {
                var end=Newtonsoft.Json.Linq.JObject.FromObject(Snapshot());var first=_firstReady==null?null:Newtonsoft.Json.Linq.JObject.FromObject(_firstReady);
                var p=PlayerModule.IsValid?PlayerModule.Instance.Controller:null;
                bool passed=cancel||first!=null&&(float)first["health"]==100&&!(bool)first["dying"]&&(int)first["deaths"]==0&&p!=null&&p.Context.JumpWindow.HasGroundSupport&&p.Context.Health.Current==100&&WindwardFlowModule.Instance.Active.DeathImpulses==0&&(mode!="Dynamic"||_cycle==4);
                File.WriteAllText(output+"/result.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{mode,passed,firstReady=_firstReady,terminal=end,cycle=_cycle,phaseEvents=Events.ToArray(),cancelBeforeReady=cancel,frames=Frames.ToArray()},Newtonsoft.Json.Formatting.Indented));
                ReleaseInput();
                SessionState.SetBool(Key+".Stop",true);EmberLevelTrialSession.Stop();
            }
        }
    }
}
