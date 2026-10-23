using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Audio;
using Ember.Camera;
using Game.Player;
using Game.SceneFlow;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>Original room cameras and scene-owned presentation; no player simulation changes.</summary>
    [DefaultExecutionOrder(32000)]
    public sealed class WindwardRoomPresentation : GameSceneParticipant
    {
        [SerializeField] private WindwardRoomCameraTrigger[] _rooms;
        [SerializeField] private SpriteRenderer _background;
        [SerializeField] private AudioSource _music;
        [SerializeField] private Color _clearColor;
        [SerializeField] private float _musicVolume=.3f;
        private PlayerController _bound;
        private bool _started;
        private float _fade;
        private Color _previousClear;
        private CinemachineBlendDefinition _previousBlend;
        public WindwardRoomCameraTrigger Current { get; private set; }
        public WindwardRoomCameraTrigger[] Rooms => _rooms;
        public AudioSource Music => _music;
        public SpriteRenderer Background => _background;
        public int Switches { get; private set; }
        public int MusicStarts { get; private set; }
        public bool Released => !_started;

        public void Enter(WindwardRoomCameraTrigger room,PlayerController player)
        {
            if(!_started||player!=_bound||!room.isActiveAndEnabled)return;
            var manager=EmberCameraManager.Instance;
            manager.Switch(room.Registration.CameraKey);
            if(manager.ActiveCamera==room.Camera){Current=room;Switches++;}
        }
        private void Committed(PlayerController player)
        {
            if(player==null||player.gameObject.scene!=gameObject.scene)return;
            bool first=_bound==null;_bound=player;
            foreach(var room in _rooms)
            {
                room.Camera.Follow=room.FollowPlayer?player.transform:null;
                room.Camera.LookAt=null;room.Camera.PreviousStateIsValid=false;
            }
            Physics2D.SyncTransforms();
            var body=player.Context.Motor.Body;
            var physical=body.GetComponentsInChildren<Collider2D>().Where(c=>c.enabled&&!c.isTrigger&&c.attachedRigidbody==body).ToArray();
            var target=_rooms.FirstOrDefault(r=>r.isActiveAndEnabled&&r.GetComponents<BoxCollider2D>().Any(b=>b.enabled&&physical.Any(p=>b.bounds.Intersects(p.bounds))));
            if(target!=null)
            {
                Enter(target,player);target.Camera.UpdateCameraState(Vector3.up,-1);
                EmberCameraManager.Instance.Brain.ResetState();
            }
            if(first){_fade=0;_music.volume=0;_music.Play();MusicStarts++;}
        }
        private void LateUpdate()
        {
            if(!_started)return;
            var camera=EmberCameraManager.Instance.MainCamera;
            _background.transform.position=camera.transform.TransformPoint(new Vector3(0,0,10));
            _background.transform.rotation=camera.transform.rotation;
            if(_bound!=null){_fade=Mathf.Min(.5f,_fade+Time.deltaTime);_music.volume=_musicVolume*(_fade/.5f);}
        }
        private sealed class Prepared : IGameScenePreparedParticipant
        {
            private WindwardRoomPresentation _owner;
            public Prepared(WindwardRoomPresentation owner)=>_owner=owner;
            public void Start()=>_owner.Begin();
            public void Dispose(){if(_owner!=null)_owner.End();_owner=null;}
        }
        private void Begin()
        {
            var manager=EmberCameraManager.Instance;
            _previousClear=manager.MainCamera.backgroundColor;_previousBlend=manager.Brain.DefaultBlend;
            manager.MainCamera.backgroundColor=_clearColor;
            manager.Brain.DefaultBlend=new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut,.5f);
            foreach(var r in _rooms){r.Registration.RegisterCamera();r.Camera.gameObject.SetActive(false);}
            _music.outputAudioMixerGroup=EmberAudioManager.Instance.BgmMixerGroup;
            _music.playOnAwake=false;_music.volume=0;_background.enabled=true;_started=true;
            PlayerModule.Instance.SessionCommitted+=Committed;
        }
        private void End()
        {
            if(!_started)return;_started=false;
            if(PlayerModule.IsValid)PlayerModule.Instance.SessionCommitted-=Committed;
            if(_music!=null){_music.Stop();_music.volume=0;}
            if(_background!=null)_background.enabled=false;
            foreach(var r in _rooms)
            {
                if(r==null)continue;
                if(r.Camera!=null){r.Camera.Follow=null;r.Camera.LookAt=null;r.Camera.gameObject.SetActive(false);}
                if(r.Registration!=null)r.Registration.UnregisterCamera();
            }
            if(EmberCameraManager.IsValid)
            {
                var manager=EmberCameraManager.Instance;
                if(manager.MainCamera!=null)manager.MainCamera.backgroundColor=_previousClear;
                if(manager.Brain!=null)manager.Brain.DefaultBlend=_previousBlend;
            }
            _bound=null;Current=null;
        }
        private void OnDestroy()=>End();
        public override UniTask<IGameScenePreparedParticipant> PrepareAsync(GameScenePreparationContext context)
        {
            context.Cancellation.ThrowIfCancellationRequested();
            if(_started||_rooms==null||_rooms.Length==0||_background==null||_music==null||_music.clip==null)
                throw new InvalidOperationException("Original room presentation is not fully wired.");
            return UniTask.FromResult<IGameScenePreparedParticipant>(new Prepared(this));
        }
    }
}
