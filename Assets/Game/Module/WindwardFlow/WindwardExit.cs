using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed class WindwardExit : MonoBehaviour
    {
        [SerializeField] private string _sourceLevelId, _destinationId;
        public string SourceLevelId => _sourceLevelId;
        public string DestinationId => _destinationId;
        private bool _accepted;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_accepted) return;
            var actor = other.GetComponentInParent<WindwardLife>();
            if (actor == null || !actor.CanActivateCheckpoint) return;
            if (!string.IsNullOrEmpty(_sourceLevelId) && actor.Flow.Level?.LevelId != _sourceLevelId) return;
            if (string.IsNullOrEmpty(_destinationId) && actor.Flow.Level?.Next == null) return;
            _accepted = true; Transfer(actor).Forget();
        }
        private async UniTaskVoid Transfer(WindwardLife actor)
        { if (!await actor.Flow.TransferExitAsync(_sourceLevelId, _destinationId)) _accepted = false; }
    }
}
