using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Ember.Camera;
using Game.SceneFlow;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow
{
    /// <summary>Host-owned chapter filter. Preparing a candidate never changes the rendered world.</summary>
    [DisallowMultipleComponent]
    public sealed class WindwardPostProcessingParticipant : GameSceneParticipant
    {
        [SerializeField] private VolumeProfile _profile;
        public VolumeProfile Profile => _profile;
        public Volume ActiveVolume => _prepared?.Volume;
        private Prepared _prepared;
        private const float Priority = 100;

        private static void ValidateOutput(Camera camera)
        {
            var data = camera != null ? camera.GetComponent<UniversalAdditionalCameraData>() : null;
            if (data == null || data.renderType != CameraRenderType.Base || !data.renderPostProcessing ||
                (data.volumeLayerMask.value & 1) == 0)
                throw new InvalidOperationException("Chapter post-processing requires the existing Base output camera with post-processing and Default Volume layer enabled.");
        }

        public override UniTask<IGameScenePreparedParticipant> PrepareAsync(GameScenePreparationContext context)
        {
            context.Cancellation.ThrowIfCancellationRequested();
            if (_prepared != null || context.Scene != gameObject.scene || _profile == null ||
                !_profile.TryGet<Bloom>(out _) || !_profile.TryGet<ColorAdjustments>(out _) ||
                !_profile.TryGet<Vignette>(out _) || !_profile.TryGet<ChromaticAberration>(out _) ||
                !_profile.TryGet<Tonemapping>(out _))
                throw new InvalidOperationException("Chapter post-processing profile or Host ownership is invalid.");
            var camera = EmberCameraManager.IsValid ? EmberCameraManager.Instance.MainCamera : null;
            ValidateOutput(camera);
            GameObject holder = null;
            try
            {
                holder = new GameObject("Windward Chapter Post Processing");
                holder.SetActive(false);
                SceneManager.MoveGameObjectToScene(holder, context.Scene);
                holder.transform.SetParent(transform, false);
                holder.layer = 0;
                var volume = holder.AddComponent<Volume>();
                volume.enabled = false;
                volume.isGlobal = true;
                volume.priority = Priority;
                volume.weight = 1;
                volume.blendDistance = 0;
                volume.sharedProfile = _profile;
                _prepared = new Prepared(this, volume, camera, context.Cancellation);
                return UniTask.FromResult<IGameScenePreparedParticipant>(_prepared);
            }
            catch
            {
                if (holder != null) Destroy(holder);
                throw;
            }
        }

        private sealed class Prepared : IGameScenePreparedParticipant
        {
            private WindwardPostProcessingParticipant _owner;
            private readonly Camera _camera;
            private readonly CancellationToken _cancellation;
            private bool _started;
            public Volume Volume { get; private set; }
            public Prepared(WindwardPostProcessingParticipant owner, Volume volume, Camera camera, CancellationToken cancellation)
            { _owner = owner; Volume = volume; _camera = camera; _cancellation = cancellation; }
            public void Start()
            {
                _cancellation.ThrowIfCancellationRequested();
                if (_owner == null || !_owner.isActiveAndEnabled || Volume == null || _started ||
                    !ReferenceEquals(_owner._prepared, this) || !EmberCameraManager.IsValid ||
                    EmberCameraManager.Instance.MainCamera != _camera)
                    throw new InvalidOperationException("Chapter post-processing candidate is no longer valid.");
                ValidateOutput(_camera);
                // Fail before enabling if another owner would compete. Never disable someone else's Volume.
                foreach (var other in VolumeManager.instance.GetVolumes(_camera.GetComponent<UniversalAdditionalCameraData>().volumeLayerMask))
                    if (other != Volume && other.isActiveAndEnabled && other.weight > 0 && other.priority >= Priority)
                        throw new InvalidOperationException("Another high-priority Volume is still active: " + other.name);
                Volume.gameObject.SetActive(true);
                Volume.enabled = true;
                _started = true;
            }
            public void Dispose()
            {
                if (Volume != null)
                {
                    Volume.enabled = false; // Synchronous removal, including during a paused frame or deferred Destroy.
                    Volume.gameObject.SetActive(false);
                    Destroy(Volume.gameObject);
                    Volume = null;
                }
                if (_owner != null && ReferenceEquals(_owner._prepared, this)) _owner._prepared = null;
                _owner = null;
            }
        }
    }
}
