using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.LevelAuthoring.Editor;
using Game.Player;
using Game.WindwardPlayer;
using Game.WindwardWind;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Short legal-start diagnostic; actual keyboard input and read-only contact bounds.</summary>
    [InitializeOnLoad]
    public static class WindwardForestCarrierContactProbe
    {
        private const string Key="Windward.ForestCarrier.Contact";
        private static readonly List<object> Frames=new();
        private static double _at=-1,_next,_waiting=-1;
        private static Keyboard _keyboard;
        private static InputActionAsset _actions;
        private static InputDevice[] _previous;
        private static bool _received;
        static WindwardForestCarrierContactProbe()=>EditorApplication.update+=Tick;
        public static string Start()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active)throw new InvalidOperationException("Another trial is active");
            string path=WindwardForestCanopyMainAcceptance.Evidence+"/carrier-contact-"+Guid.NewGuid().ToString("N");Directory.CreateDirectory(path);
            SessionState.SetString(Key,path);SessionState.SetBool(Key+".Stop",false);
            var level=AssetDatabase.LoadAssetAtPath<WindwardLevel>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardForestCanopyBuilder.Root+"/StandOnMantis_Single_Ready_Level.asset"));
            var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.configuration==level);
            try { EmberLevelTrialSession.Start(descriptor,EmberLevelStartMode.Position,new Vector2(65,55.05f)); }
            catch(Exception error){File.WriteAllText(path+"/entry-rejected.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{failure=error.ToString()}));SessionState.EraseString(Key);throw;}
            return path;
        }
        private static float[] Point(Vector3 p)=>new[]{p.x,p.y,p.z};
        private static void Tick()
        {
            var path=SessionState.GetString(Key,"");if(string.IsNullOrEmpty(path))return;
            if(SessionState.GetBool(Key+".Stop",false))
            {
                if(EditorApplication.isPlayingOrWillChangePlaymode||EmberLevelTrialSession.Active||WindwardLevelAuthoringAdapter.Instance.IsCleaning)return;
                File.WriteAllText(path+"/cleanup.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{play=false,trial=false,cleaning=false,EmberLevelTrialSession.LastError,timeScale=Time.timeScale}));SessionState.EraseString(Key);return;
            }
            if(!EditorApplication.isPlaying)return;
            double now=EditorApplication.timeSinceStartup;if(_waiting<0)_waiting=now;
            if(!WindwardLevelAuthoringAdapter.Instance.TrialReady){if(now-_waiting>55)Finish(path,"Entry timeout");return;}
            var p=PlayerModule.Instance.Controller;
            if(_at<0&&(!p.Context.JumpWindow.HasGroundSupport||!UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Any(c=>c.HasRider)))return;
            if(_at<0){_at=now;_next=0;_received=false;Frames.Clear();_actions=Game.Input.GameInputModule.Instance.Service.GetChannel("gameplay").GetAction("Direction").actionMap.asset;_previous=_actions.devices?.ToArray();_keyboard=InputSystem.AddDevice<Keyboard>("Carrier contact diagnostic");_actions.devices=new InputDevice[]{_keyboard};}
            var carriers=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>();_received|=carriers.Any(c=>c.StrongBits!=0||c.WeakBits!=0);
            if(now>=_next)
            {
                _next=now+.02;Frames.Add(new{elapsed=now-_at,player=Point(p.transform.position),feet=p.Context.Sensors.Shape.bounds.min.y,ground=p.Context.JumpWindow.HasGroundSupport,health=p.Context.Health.Current,generated=p.GetComponent<WindwardFlagActor>().Session.GeneratedCount,
                    carriers=carriers.Select(c=>new{c.HasRider,c.WindTarget,c.StrongBits,c.WeakBits,position=Point(c.transform.position),shapes=c.GetComponents<Collider2D>().Select(s=>new{min=Point(s.bounds.min),max=Point(s.bounds.max)}).ToArray()}).ToArray(),
                    fields=UnityEngine.Object.FindObjectsByType<WindwardWindField>().Select(f=>new{f.Direction,f.Strong,shapes=f.GetComponentsInChildren<Collider2D>().Select(s=>new{min=Point(s.bounds.min),max=Point(s.bounds.max)}).ToArray()}).ToArray()});
            }
            double t=now-_at;InputSystem.QueueStateEvent(_keyboard,new KeyboardState(t<.02?new[]{UnityEngine.InputSystem.Key.D}:t<.3?new[]{UnityEngine.InputSystem.Key.J}:Array.Empty<UnityEngine.InputSystem.Key>()));
            if(t>3)Finish(path,null);
        }
        private static void Finish(string path,string failure)
        {
            File.WriteAllText(path+"/result.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{failure,received=_received,frames=Frames.ToArray()},Newtonsoft.Json.Formatting.Indented));
            if(_actions!=null)_actions.devices=_previous==null?null:new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(_previous);
            if(_keyboard!=null&&_keyboard.added)InputSystem.RemoveDevice(_keyboard);
            _keyboard=null;_actions=null;_previous=null;SessionState.SetBool(Key+".Stop",true);EmberLevelTrialSession.Stop();
        }
    }
}
