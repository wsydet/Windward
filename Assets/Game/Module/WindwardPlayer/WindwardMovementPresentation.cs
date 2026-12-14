using System;
using System.Collections.Generic;
using Ember.Audio;
using Game.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardPlayer
{
    [Serializable]
    public sealed class WindwardSpriteSequence
    {
        public Sprite[] frames;
        public float[] times;
        public float duration;
        [Tooltip("参考挂点身份；None 表示直接回退到碰撞体底边。")]
        public WindwardEffectAnchor anchor;
        [Tooltip("世界单位偏移，不随朝向镜像；0 表示只使用挂点位置。")]
        public Vector2 offset;
        [Tooltip("只覆盖该状态该帧触发的那一次生成；空数组等于现行为。")]
        public WindwardEffectFrameOffset[] frameOffsets = Array.Empty<WindwardEffectFrameOffset>();
        public Sprite Sample(float elapsed)
        {
            if (frames == null || frames.Length == 0) return null;
            int index = 0;
            while (index + 1 < times.Length && times[index + 1] <= elapsed) index++;
            return frames[index];
        }
        public bool HasFrames => frames != null && frames.Length > 0;
    }

    /// <summary>Reads the committed player session; never writes input, physics, FSM, or signed animation.</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(PlayerController))]
    public sealed class WindwardMovementPresentation : MonoBehaviour
    {
        private PlayerController _player;
        private WindwardMovementPresentationProfile _profile;
        private PlayerContext _context;
        private bool _observed, _airborne, _jumping;
        private float _previousFlightTime, _stepTime, _slideTime, _previousX;
        private int _stepIndex;
        private string _stateId;
        private float _stateElapsed;
        private int _stateFrames;
        private readonly List<EmberAudioPlayback> _sounds = new();
        private readonly List<WindwardTransientSprite> _effects = new();
        public int JumpSounds { get; private set; }
        public int LandSounds { get; private set; }
        public int StepSounds { get; private set; }
        public int DustBursts { get; private set; }
        public WindwardEffectSequenceId? LastEffectSequence { get; private set; }
        public Vector3 LastEffectPosition { get; private set; }
        public GameObject LastEffectObject { get; private set; }
        private void Awake()
        {
            _player = GetComponent<PlayerController>();
            _profile = Resources.Load<WindwardMovementPresentationProfile>("Config/WindwardPlayer/MovementPresentation");
            if (_profile == null) throw new InvalidOperationException("Windward movement presentation profile missing.");
        }
        private void LateUpdate()
        {
            bool paused = Time.timeScale == 0;
            for (int i = _sounds.Count - 1; i >= 0; i--)
            {
                var sound = _sounds[i];
                if (sound.IsFinished) { sound.Dispose(); _sounds.RemoveAt(i); }
                else sound.SetPaused(paused);
            }
            _effects.RemoveAll(effect => effect == null);
            if (paused) return;
            var context = _player.Context;
            bool eligible = _player.IsRunning && context != null && context.Health?.Current > 0 &&
                !context.ExternalMotion.IsInteractionLocked && _player.CurrentStateId != "windward-rebirth" &&
                _player.CurrentStateId != "windward-life-entry";
            if (!eligible) { _observed = false; _airborne = false; _stepTime = _slideTime = 0; return; }
            TrackState();
            bool supported = context.JumpWindow.HasGroundSupport;
            var velocity = context.Motor.Velocity;
            var flight = context.VerticalMotion;
            bool jumping = flight.OrdinaryActive || flight.WallActive;
            float flightTime = flight.WallActive ? flight.WallElapsed : flight.OrdinaryElapsed;
            if (!_observed || _context != context)
            {
                _context = context; _observed = true; _airborne = false; _jumping = jumping;
                _previousFlightTime = flightTime; _previousX = velocity.x;
                return;
            }
            // A new button press during an existing flight is not a newly accepted jump.
            bool newJump = jumping && velocity.y > 0 && (!_jumping || flightTime < _previousFlightTime);
            if (newJump)
            {
                Play(_profile.jump); JumpSounds++;
                Spawn(flight.WallActive
                    ? (context.Wall.VerticalBranch ? WindwardEffectSequenceId.JumpWallVertical : WindwardEffectSequenceId.JumpWall)
                    : Mathf.Abs(velocity.x) > .5f ? WindwardEffectSequenceId.JumpMoving : WindwardEffectSequenceId.JumpStill);
            }
            // Match the public sensor distinction used by the player's landing observer:
            // spawn/interaction-lock settlement near ground is not an airborne landing.
            if (!supported && !context.Sensors.IsGrounded) _airborne = true;
            if (_airborne && supported)
            {
                Play(_profile.land); LandSounds++;
                Spawn(Mathf.Abs(velocity.x) > .5f ? WindwardEffectSequenceId.LandMoving : WindwardEffectSequenceId.LandStill);
                _airborne = false;
            }
            // Source run clip: first event at 7/60, then every 14/60 seconds.
            bool running = supported && Mathf.Abs(velocity.x) > .5f && Mathf.Abs(context.Input.Horizontal) > .1f &&
                GetComponent<WindwardFlagActor>()?.Session?.InAction != true;
            if (running)
            {
                _stepTime += Time.deltaTime;
                if (_stepTime >= 7f / 60f)
                {
                    _stepTime -= 14f / 60f;
                    if (_profile.steps.Length > 0) Play(_profile.steps[_stepIndex++ % _profile.steps.Length]);
                    StepSounds++;
                }
                if (_previousX * velocity.x < 0) Spawn(WindwardEffectSequenceId.Turn);
            }
            else _stepTime = 0;
            if (context.Wall.Sliding && velocity.y < -1)
            {
                _slideTime += Time.deltaTime;
                if (_slideTime >= 10f / 60f) { _slideTime = 0; Spawn(WindwardEffectSequenceId.Slide); }
            }
            else _slideTime = 0;
            _jumping = jumping; _previousFlightTime = flightTime; _previousX = velocity.x;
        }
        private void TrackState()
        {
            string current = _player.CurrentStateId;
            if (!string.Equals(current, _stateId, StringComparison.Ordinal)) { _stateId = current; _stateElapsed = 0; }
            else _stateElapsed += Time.deltaTime;
            _stateFrames = Mathf.FloorToInt(_stateElapsed * 60f);
        }
        private void Play(AudioClip clip)
        {
            // Source Player AudioSource volume=0.5, each jump/land/step one-shot multiplier=1.
            if (clip != null) _sounds.Add(EmberAudioManager.Instance.PlayOwnedSFX(clip, .5f));
        }
        private void Spawn(WindwardEffectSequenceId id)
        {
            var sequence = _profile.GetSequence(id);
            if (sequence == null || !sequence.HasFrames) return;
            string stateId = StateFor(id);
            int frame = WindwardEffectTriggers.ResolveFrame(id, stateId, _stateFrames);
            Vector2 offset = WindwardEffectAnchors.OffsetFor(sequence, stateId, frame);
            // 美术在 Sprite 子树内相对根有横向偏移，朝向翻转时脚底/墙面相对根也会翻转；
            // 偏移跟着朝向镜像，才能在左右两个朝向都贴住可见脚底或墙面。
            if (!_context.Facing.FacesRight) offset.x = -offset.x;
            var shape = _context.Sensors.Shape.bounds;
            Vector3 position = WindwardEffectAnchors.Resolve(transform, sequence.anchor, ResolveWallSide(), shape, offset);
            var go = new GameObject("Windward movement dust");
            SceneManager.MoveGameObjectToScene(go, gameObject.scene);
            go.transform.position = position;
            go.transform.localScale = new Vector3(_context.Facing.FacesRight ? -1 : 1, 1, 1);
            var effect = go.AddComponent<WindwardTransientSprite>(); effect.Initialize(sequence);
            _effects.Add(effect); DustBursts++;
            LastEffectSequence = id; LastEffectPosition = position; LastEffectObject = go;
        }
        private string StateFor(WindwardEffectSequenceId id) => id switch
        {
            WindwardEffectSequenceId.JumpStill or WindwardEffectSequenceId.JumpMoving => "jump",
            WindwardEffectSequenceId.JumpWall or WindwardEffectSequenceId.JumpWallVertical => "wall-jump",
            WindwardEffectSequenceId.LandStill or WindwardEffectSequenceId.LandMoving =>
                _player.CurrentStateId == "hard-land" ? "hard-land" : "land",
            WindwardEffectSequenceId.Slide => "wall-slide",
            WindwardEffectSequenceId.Turn => "move",
            _ => _player.CurrentStateId,
        };
        /// <summary>墙面按实际接触面选择；接触信息缺失时退回朝向。</summary>
        private int ResolveWallSide()
        {
            var sensors = _context.Sensors;
            bool left = sensors.LeftWall != null, right = sensors.RightWall != null;
            if (left != right) return right ? 1 : -1;
            int contact = _context.ContactWall;
            if (contact != 0) return contact;
            return _context.Facing.FacesRight ? 1 : -1;
        }
        private void OnDisable()
        {
            foreach (var sound in _sounds) sound.Dispose(); _sounds.Clear();
            foreach (var effect in _effects) if (effect != null) Destroy(effect.gameObject);
            _effects.Clear(); _context = null; _observed = false; _airborne = false;
            _stateId = null; _stateElapsed = 0; _stateFrames = 0;
        }
    }

    public sealed class WindwardTransientSprite : MonoBehaviour
    {
        private WindwardSpriteSequence _sequence;
        private SpriteRenderer _renderer;
        private float _elapsed;
        public float Duration => _sequence != null ? _sequence.duration : 0f;
        public void Initialize(WindwardSpriteSequence sequence)
        {
            _sequence = sequence; _renderer = gameObject.AddComponent<SpriteRenderer>();
            WindwardVisualLayers.ActorEffect(_renderer); _renderer.sprite = sequence.Sample(0);
        }
        /// <summary>按已播放秒数采样；工作台在非 Play 状态下也调用本方法。</summary>
        public void Sample(float elapsed)
        {
            if (_sequence == null || _renderer == null) return;
            if (elapsed >= _sequence.duration)
            {
                if (Application.isPlaying) Destroy(gameObject);
                return;
            }
            _renderer.sprite = _sequence.Sample(elapsed);
        }
        private void Update()
        {
            if (_sequence == null) return;
            _elapsed += Time.deltaTime;
            Sample(_elapsed);
        }
    }
}
