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
        public Sprite Sample(float elapsed)
        {
            if (frames == null || frames.Length == 0) return null;
            int index = 0;
            while (index + 1 < times.Length && times[index + 1] <= elapsed) index++;
            return frames[index];
        }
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
        private readonly List<EmberAudioPlayback> _sounds = new();
        private readonly List<WindwardTransientSprite> _effects = new();
        public int JumpSounds { get; private set; }
        public int LandSounds { get; private set; }
        public int StepSounds { get; private set; }
        public int DustBursts { get; private set; }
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
                Spawn(flight.WallActive ? (context.Wall.VerticalBranch ? _profile.jumpWallVertical : _profile.jumpWall)
                    : Mathf.Abs(velocity.x) > .5f ? _profile.jumpMoving : _profile.jumpStill);
            }
            // Match the public sensor distinction used by the player's landing observer:
            // spawn/interaction-lock settlement near ground is not an airborne landing.
            if (!supported && !context.Sensors.IsGrounded) _airborne = true;
            if (_airborne && supported)
            {
                Play(_profile.land); LandSounds++;
                Spawn(Mathf.Abs(velocity.x) > .5f ? _profile.landMoving : _profile.landStill);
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
                if (_previousX * velocity.x < 0) Spawn(_profile.turn);
            }
            else _stepTime = 0;
            if (context.Wall.Sliding && velocity.y < -1)
            {
                _slideTime += Time.deltaTime;
                if (_slideTime >= 10f / 60f) { _slideTime = 0; Spawn(_profile.slide); }
            }
            else _slideTime = 0;
            _jumping = jumping; _previousFlightTime = flightTime; _previousX = velocity.x;
        }
        private void Play(AudioClip clip)
        {
            // Source Player AudioSource volume=0.5, each jump/land/step one-shot multiplier=1.
            if (clip != null) _sounds.Add(EmberAudioManager.Instance.PlayOwnedSFX(clip, .5f));
        }
        private void Spawn(WindwardSpriteSequence sequence)
        {
            if (sequence?.frames == null || sequence.frames.Length == 0) return;
            var shape = _context.Sensors.Shape.bounds;
            var go = new GameObject("Windward movement dust");
            SceneManager.MoveGameObjectToScene(go, gameObject.scene);
            go.transform.position = new Vector3(shape.center.x, shape.min.y, transform.position.z);
            go.transform.localScale = new Vector3(_context.Facing.FacesRight ? -1 : 1, 1, 1);
            var effect = go.AddComponent<WindwardTransientSprite>(); effect.Initialize(sequence);
            _effects.Add(effect); DustBursts++;
        }
        private void OnDisable()
        {
            foreach (var sound in _sounds) sound.Dispose(); _sounds.Clear();
            foreach (var effect in _effects) if (effect != null) Destroy(effect.gameObject);
            _effects.Clear(); _context = null; _observed = false; _airborne = false;
        }
    }

    public sealed class WindwardTransientSprite : MonoBehaviour
    {
        private WindwardSpriteSequence _sequence;
        private SpriteRenderer _renderer;
        private float _elapsed;
        public void Initialize(WindwardSpriteSequence sequence)
        {
            _sequence = sequence; _renderer = gameObject.AddComponent<SpriteRenderer>();
            WindwardVisualLayers.ActorEffect(_renderer); _renderer.sprite = sequence.Sample(0);
        }
        private void Update()
        {
            if (_sequence == null) return;
            _elapsed += Time.deltaTime;
            if (_elapsed >= _sequence.duration) { Destroy(gameObject); return; }
            _renderer.sprite = _sequence.Sample(_elapsed);
        }
    }
}
