using Ember.Camera;
using Game.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed class WindwardRoomCameraTrigger : MonoBehaviour
    {
        [SerializeField] private string _sourceId;
        [SerializeField] private WindwardRoomPresentation _owner;
        [SerializeField] private EmberCameraRegistration _registration;
        [SerializeField] private bool _follow;
        public string SourceId => _sourceId;
        public EmberCameraRegistration Registration => _registration;
        public CinemachineCamera Camera => _registration.GetComponent<CinemachineCamera>();
        private WindwardRoomCameraPolicy _policy;
        public bool FollowPlayer => _policy==null && _follow;
        public WindwardRoomCameraPolicy Policy=>_policy;
        public void ConfigureRoom(WindwardRoomDefinition room)
        {
            if(!room.UsesScreenPerimeter)return;
            _policy=Camera.GetComponent<WindwardRoomCameraPolicy>();
            if(_policy==null)_policy=Camera.gameObject.AddComponent<WindwardRoomCameraPolicy>();
            _policy.Configure(room);Camera.Follow=null;
        }
        public void BindPlayer(Transform target)
        {Camera.Follow=FollowPlayer?target:null;if(_policy!=null)_policy.Bind(target);}
        public void BindOwner(WindwardRoomPresentation owner)
        {
            if (_owner != null && _owner != owner) throw new System.InvalidOperationException("镜头已有其他表现所有者。");
            _owner = owner;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            // 独立内容由标准端口在同一提交点切换小关/镜头，避免身体先擦到镜头框时提前切镜。
            if (GetComponentInParent<WindwardRoomContent>()?.owner != null) return;
            var player=other.GetComponentInParent<PlayerController>();
            if(player!=null && _owner!=null) _owner.Enter(this,player);
        }
    }
}
