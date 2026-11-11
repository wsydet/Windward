using System;
using System.Collections.Generic;
using System.Linq;
using Game.Entity;
using Game.WindwardWind;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow
{
    /// <summary>内容场景的短期休眠凭证。只暂停本场景，不控制宿主玩家或背景音乐。</summary>
    public sealed class WindwardRoomResidency
    {
        private readonly (GameObject root,bool active)[] _roots;
        private readonly (Animator animator,bool keep)[] _animators;
        private readonly (AudioSource source,bool awake,bool playing,int sample)[] _audio;
        private readonly CollapsingPlatform2D[] _collapses;
        private readonly WindwardWindField[] _winds;
        private bool _restored;
        private static T[] In<T>(Scene scene) where T:Component=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
        public WindwardRoomResidency(Scene scene)
        {
            _roots=scene.GetRootGameObjects().Select(r=>(r,r.activeSelf)).ToArray();
            _animators=In<Animator>(scene).Select(a=>(a,a.keepAnimatorStateOnDisable)).ToArray();
            _audio=In<AudioSource>(scene).Select(a=>(a,a.playOnAwake,a.isPlaying,a.clip!=null?a.timeSamples:0)).ToArray();
            _collapses=In<CollapsingPlatform2D>(scene);_winds=In<WindwardWindField>(scene);
            foreach(var c in _collapses)c.SetResidencySuspended(true);
            foreach(var w in _winds)w.SetResidencySuspended(true);
            foreach(var a in _animators)a.animator.keepAnimatorStateOnDisable=true;
            foreach(var a in _audio){a.source.playOnAwake=false;if(a.playing)a.source.Pause();}
            foreach(var r in _roots)if(r.active)r.root.SetActive(false);
            WindwardRoomProtectionPiece.RefreshSharedCoverage();
        }
        public void Restore()
        {
            if(_restored)throw new InvalidOperationException("休眠凭证不能重复恢复。");_restored=true;
            foreach(var r in _roots)if(r.root!=null&&r.active)r.root.SetActive(true);
            WindwardRoomProtectionPiece.RefreshSharedCoverage();
            foreach(var c in _collapses)if(c!=null)c.SetResidencySuspended(false);
            foreach(var w in _winds)if(w!=null)w.SetResidencySuspended(false);
            foreach(var a in _animators)if(a.animator!=null)a.animator.keepAnimatorStateOnDisable=a.keep;
            foreach(var a in _audio)if(a.source!=null)
            {
                a.source.playOnAwake=a.awake;
                if(a.playing&&a.source.isActiveAndEnabled&&a.source.clip!=null)
                {a.source.Play();a.source.timeSamples=Mathf.Clamp(a.sample,0,Mathf.Max(0,a.source.clip.samples-1));}
            }
        }
    }
    public sealed partial class WindwardRoomChapterParticipant
    {
        [SerializeField,Min(0)] private float _cacheDelay=8;
        [SerializeField,Min(0)] private int _cacheCapacity=3;
        public float CacheSeconds=>float.IsFinite(_cacheDelay)?Mathf.Max(0,_cacheDelay):0;
        public int CacheCapacity=>Mathf.Max(0,_cacheCapacity);
        public string[] DormantRoomIds=>_loaded.Where(p=>p.Value.Dormant).Select(p=>p.Key).OrderBy(x=>x).ToArray();
        public string[] ActiveRoomIds=>_loaded.Where(p=>!p.Value.Dormant&&!p.Value.Unloading).Select(p=>p.Key).OrderBy(x=>x).ToArray();
        public int CacheHits{get;private set;}
        public int Sleeps{get;private set;}
        private static bool HasMovingBody(Loaded item)=>Components<Rigidbody2D>(item.Scene).Any(b=>b.simulated&&b.gameObject.activeInHierarchy&&
            (b.linearVelocity.sqrMagnitude>.0001f||Mathf.Abs(b.angularVelocity)>.01f));
        private void Sleep(string id,Loaded item)
        {
            if(item.Dormant||item.Unloading)return;
            item.Ready=false;item.Dormant=true;item.DormantSince=Time.realtimeSinceStartupAsDouble;
            foreach(var lease in item.PickupLeases)lease.Dispose();item.PickupLeases.Clear();
            item.HitLease?.Dispose();item.HitLease=null;item.CarrierLease?.Dispose();item.CarrierLease=null;
            _presentation.RemoveContentRoom(item.Content.cameraTrigger);
            item.Suspension=new WindwardRoomResidency(item.Scene);Sleeps++;RefreshAbilityGates();
        }
        private void Wake(string id,Loaded item)
        {
            if(!item.Dormant||item.Discard||item.Unloading)throw new InvalidOperationException("内容不能从过期/卸载状态复用："+id);
            _plan.ValidateContentUnchanged(_plan.Graph.Room(id));
            item.Suspension.Restore();item.Suspension=null;
            item.CarrierLease=_life.RegisterContentCarriers(item.Carriers);
            _presentation.AddContentRoom(item.Content.cameraTrigger);
            if(_started){BindPlayerResources(id,item);CreateAbilityGates(id,item);}
            item.Dormant=false;item.Ready=true;CacheHits++;WindwardRoomProtectionPiece.RefreshSharedCoverage();RefreshAbilityGates();
        }
    }
}
