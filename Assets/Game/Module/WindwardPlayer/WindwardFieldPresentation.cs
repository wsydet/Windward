using System;
using System.Collections.Generic;
using Game.WindwardWind;
using UnityEngine;

namespace Game.WindwardPlayer
{
    /// <summary>Visual streaks only. No collider, rigidbody, audio, or motion contribution.</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(WindwardWindField))]
    public sealed class WindwardFieldPresentation : MonoBehaviour
    {
        private sealed class Streak
        {
            public SpriteRenderer renderer;
            public float elapsed, speed, drift;
        }
        private WindwardWindField _field;
        private BoxCollider2D _area;
        private WindwardSpriteSequence _sequence;
        private System.Random _random;
        private float _untilEmission = 5f / 60f;
        private readonly List<Streak> _streaks = new();
        public int Emitted { get; private set; }
        public int LiveStreaks => _streaks.Count;
        private void Awake()
        {
            _field = GetComponent<WindwardWindField>(); _area = GetComponent<BoxCollider2D>();
            _sequence = Resources.Load<WindwardMovementPresentationProfile>("Config/WindwardPlayer/MovementPresentation")?.wind;
            _random = new System.Random(Guid.NewGuid().GetHashCode());
        }
        private void Update()
        {
            if (!_field.IsAlive || _sequence?.frames == null || Time.deltaTime <= 0) return;
            var bounds = _area.bounds;
            _untilEmission -= Time.deltaTime;
            if (_untilEmission <= 0)
            {
                int count = _random.Next(1, 4);
                for (int i = 0; i < count; i++)
                {
                    var go = new GameObject("Windward wind streak"); go.transform.SetParent(transform, false);
                    go.transform.position = new Vector3(_field.Direction > 0 ? bounds.min.x : bounds.max.x,
                        Mathf.Lerp(bounds.min.y, bounds.max.y, (i + (float)_random.NextDouble()) / count), transform.position.z);
                    go.transform.localScale = new Vector3(_field.Direction * (_field.Strong ? 2.5f : 1), 1, 1);
                    var view = go.AddComponent<SpriteRenderer>(); WindwardVisualLayers.Wind(view);
                    view.sprite = _sequence.Sample(0);
                    _streaks.Add(new Streak { renderer = view, speed = _field.Direction * (_field.Strong ? 40 : 20),
                        drift = (float)_random.NextDouble() * 2 - 1 }); Emitted++;
                }
                _untilEmission = _random.Next(3, 9) / 60f;
            }
            for (int i = _streaks.Count - 1; i >= 0; i--)
            {
                var streak = _streaks[i]; streak.elapsed += Time.deltaTime;
                streak.renderer.transform.position += new Vector3(streak.speed, streak.drift, 0) * Time.deltaTime;
                float x = streak.renderer.transform.position.x;
                if (x < bounds.min.x - .1f || x > bounds.max.x + .1f)
                { Destroy(streak.renderer.gameObject); _streaks.RemoveAt(i); continue; }
                streak.renderer.sprite = _sequence.Sample(streak.elapsed % _sequence.duration);
                streak.renderer.color = new Color(1, 1, 1, _field.Strong ? .7f : .35f);
            }
        }
        private void OnDisable()
        {
            foreach (var streak in _streaks) if (streak.renderer != null) Destroy(streak.renderer.gameObject);
            _streaks.Clear();
        }
    }
}
