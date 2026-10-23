using System;
using System.Linq;
using UnityEngine;

namespace Game.WindwardStickers
{
    public sealed class WindwardFlagLayout : ScriptableObject
    {
        [Serializable] public sealed class Definition
        {
            public int id;
            public Sprite little, big;
            public Vector2 littleSize, bigSize;
        }
        [SerializeField] private Definition[] _definitions = Array.Empty<Definition>();
        [SerializeField] private Vector2 _canvasSize;
        [SerializeField] private Rect[] _blocked = Array.Empty<Rect>();
        [SerializeField] private Sprite _background, _flag;
        public Vector2 CanvasSize => _canvasSize;
        public Sprite Background => _background;
        public Sprite Flag => _flag;
        public Definition Find(int id) => _definitions.FirstOrDefault(d => d.id == id);
        public bool CanPlace(int id, Vector2 normalized)
        {
            var d = Find(id);
            if (d == null || id == 0 || id == 3 || !float.IsFinite(normalized.x) || !float.IsFinite(normalized.y) ||
                _canvasSize.x <= 0 || _canvasSize.y <= 0) return false;
            Vector2 center = Vector2.Scale(normalized - Vector2.one * .5f, _canvasSize);
            var box = new Rect(center - d.bigSize * .5f, d.bigSize);
            if (box.xMin < -_canvasSize.x * .5f || box.xMax > _canvasSize.x * .5f ||
                box.yMin < -_canvasSize.y * .5f || box.yMax > _canvasSize.y * .5f) return false;
            return !_blocked.Any(r => r.Overlaps(box));
        }
    }
}
