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
        public bool FollowPlayer => _follow;
        private void OnTriggerEnter2D(Collider2D other)
        {
            var player=other.GetComponentInParent<PlayerController>();
            if(player!=null) _owner.Enter(this,player);
        }
    }
}
