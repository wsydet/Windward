using UnityEngine;

namespace Game.WindwardWind
{
    /// <summary>常驻自然风与玩家旗风共用接触合成。叶片显示各处的局部抵消。</summary>
    [RequireComponent(typeof(WindwardWindField))]
    public sealed class WindpathCurrent : MonoBehaviour
    {
        [SerializeField] private int _direction = 1;
        private BoxCollider2D _area;
        private WindwardWindField _opposing;
        private Transform[] _leaves;
        private readonly Collider2D[] _hits = new Collider2D[32];

        private void Awake()
        {
            _area = GetComponent<BoxCollider2D>();
            GetComponent<WindwardWindField>().Initialize(_direction, 1.5f);
            _leaves = new Transform[transform.childCount];
            for (int i = 0; i < _leaves.Length; ++i) _leaves[i] = transform.GetChild(i);
        }

        private void FixedUpdate()
        {
            _opposing = null;
            int count = _area.Overlap(new ContactFilter2D { useTriggers = true }, _hits);
            for (int i = 0; i < count; i++)
            if (_hits[i].TryGetComponent<WindwardWindField>(out var field) && field.Direction == -_direction)
                _opposing = field;
        }

        private void Update()
        {
            var counter = _opposing && _opposing.IsAlive ? _opposing.GetComponent<BoxCollider2D>() : null;
            float width = _area.size.x;
            foreach (var leaf in _leaves)
            {
                float ratio = counter && counter.OverlapPoint(leaf.position) ? (_opposing.Strong ? 0 : .375f) : 1;
                Vector3 p = leaf.localPosition;
                p.x = Mathf.Repeat(p.x + width * .5f + _direction * ratio * 2.6f * Time.deltaTime, width) - width * .5f;
                leaf.localPosition = p;
                leaf.localRotation = Quaternion.Euler(0, 0, ratio == 0 ? 90 : _direction * 15);
            }
        }
    }
}

