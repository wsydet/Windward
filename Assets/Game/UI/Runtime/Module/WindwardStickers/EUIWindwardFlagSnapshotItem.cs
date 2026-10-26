using System;
using System.Collections.Generic;
using Ember.UI;
using Ember.UIExtension;
using Game.WindwardStickers;
using UnityEngine;

namespace Game.UI
{
    /// <summary>Read-only flag Item. Host owns its EUIItem and GameObject; no player, input or save access.</summary>
    public partial class EUIWindwardFlagSnapshotItem
    {
        public const string ResourcePath = "UI/Module/WindwardStickers/Prefabs/EUIWindwardFlagSnapshotItem";
        private readonly List<EUIItem> _stickers = new();
        private readonly List<Vector2> _sourceSizes = new();
        private WindwardFlagLayout _layout;
        private Vector2 _lastSize = new(-1, -1);
        public int DisplayedCount => _stickers.Count;
        public override bool NeedUpdate => true;
        public override void OnOpen(object param)
        {
            base.OnOpen(param);
            Present(param == null ? new WindwardFlagViewSnapshot(Array.Empty<Game.WindwardFlow.WindwardFlagPlacement>())
                : param as WindwardFlagViewSnapshot ?? throw new ArgumentException("Flag view requires a display snapshot."));
        }
        public void Present(WindwardFlagViewSnapshot snapshot)
        {
            if (snapshot == null) throw new ArgumentNullException(nameof(snapshot));
            if (Item == null || Item.IsDisposed) throw new InvalidOperationException("A bound, owned Item is required.");
            _layout = Resources.Load<WindwardFlagLayout>("Config/WindwardStickers/FlagLayout");
            var prefab = Resources.Load<GameObject>("UI/Module/WindwardStickers/Prefabs/EUIWindwardStickerItem");
            if (_layout == null || prefab == null) throw new InvalidOperationException("Missing existing flag presentation resources.");
            var placements = snapshot.CopyPlacements();
            foreach (var p in placements)
                if (_layout.Find(p.typeId)?.big == null || !_layout.CanPlace(p.typeId, new Vector2(p.x, p.y)))
                    throw new ArgumentException("Snapshot contains an invalid flag placement.", nameof(snapshot));
            ClearStickers();
            try
            {
                foreach (var p in placements)
                {
                    var definition = _layout.Find(p.typeId);
                    var go = UnityEngine.Object.Instantiate(prefab, PlacedRoot, false);
                    if (!EUIItemFactory.TryCreate(go, out var child, out var error))
                    { UnityEngine.Object.Destroy(go); throw new InvalidOperationException(error); }
                    _stickers.Add(child); _sourceSizes.Add(definition.bigSize);
                    child.BeginUse();
                    var rect = child.RectTransform;
                    rect.anchorMin = rect.anchorMax = new Vector2(p.x, p.y);
                    rect.pivot = Vector2.one * .5f; rect.anchoredPosition = Vector2.zero;
                    ((EUIWindwardStickerItem)child.Logic).Present(definition.big, definition.bigSize, false);
                    child.Show();
                }
                _lastSize = new Vector2(-1,-1); UpdateSizes();
            }
            catch { ClearStickers(); throw; }
        }
        private void UpdateSizes()
        {
            if (_layout == null || PlacedRoot == null) return;
            var size = PlacedRoot.rect.size;
            if (size == _lastSize) return;
            _lastSize = size;
            var scale = new Vector3(size.x / _layout.CanvasSize.x, size.y / _layout.CanvasSize.y, 1);
            for (int i = 0; i < _stickers.Count; i++)
            { _stickers[i].RectTransform.localScale = scale; _stickers[i].RectTransform.sizeDelta = _sourceSizes[i]; }
        }
        public override void OnUpdate() { base.OnUpdate(); UpdateSizes(); }
        public override void OnShow() { base.OnShow(); UpdateSizes(); }
        private void ClearStickers()
        {
            foreach (var child in _stickers)
            {
                var go = child.GameObject; child.Dispose();
                if (go != null) { go.SetActive(false); go.transform.SetParent(null, false); UnityEngine.Object.Destroy(go); }
            }
            _stickers.Clear(); _sourceSizes.Clear(); _lastSize = new Vector2(-1,-1);
        }
        public override void OnClose() { ClearStickers(); _layout = null; base.OnClose(); }
        public override void OnDispose() { ClearStickers(); _layout = null; base.OnDispose(); }
    }
}
