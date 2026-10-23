using System;
using System.Collections.Generic;
using System.Linq;
using Ember.UI;
using Ember.UIExtension;
using Game.WindwardStickers;
using UnityEngine;

namespace Game.UI
{
    public partial class EUIWindwardFlagPage
    {
        private WindwardFlagEditor _owner;
        private readonly List<EUIItem> _items = new();
        private long _version = -1;
        public bool BagShown => BagRoot != null && BagRoot.gameObject.activeSelf;
        public bool CursorShown => Cursor != null && Cursor.gameObject.activeSelf;
        public float RenderedFlagY => FlagSurface.anchoredPosition.y;
        public float RenderedBackgroundAlpha => Background.color.a;
        public int VisibleItemCount => _items.Count;
        public bool AllItemsBound => _items.All(i => i.Logic is EUIWindwardStickerItem { Bound: true });
        public override bool NeedUpdate => true;
        public override void OnOpen(object param)
        {
            base.OnOpen(param); _owner = param as WindwardFlagEditor; _version = -1; Sample();
        }
        public override void OnUpdate() { base.OnUpdate(); Sample(); }
        private void Sample()
        {
            if (_owner == null || !_owner.Opened || !_owner.CanEdit) return;
            var size = Page.RectTransform.rect.size;
            float scale = Mathf.Min(size.x / 1920f, size.y / 1080f);
            FlagSurface.parent.localScale = Vector3.one * scale;
            if (_version != _owner.ViewVersion) { Rebuild(); _version = _owner.ViewVersion; }
            FlagSurface.anchoredPosition = new Vector2(0, _owner.FlagY);
            var color = Background.color; color.a = _owner.BackgroundAlpha; Background.color = color;
            BagRoot.gameObject.SetActive(_owner.BagVisible);
            Cursor.gameObject.SetActive(_owner.CursorVisible);
            Hint.gameObject.SetActive(_owner.CursorVisible);
            var pending = _owner.Pending;
            Cursor.rectTransform.anchoredPosition = (pending != null
                ? Vector2.Scale(pending.Position - Vector2.one * .5f, _owner.Layout.CanvasSize)
                : BagRoot.anchoredPosition + new Vector2((_owner.Selected % 7) * 200, -(_owner.Selected / 7) * 160)) + new Vector2(28,-28);
            Preview.gameObject.SetActive(pending != null && _owner.ContentReady);
            if (pending != null)
            {
                var definition = _owner.Layout.Find(pending.TypeId);
                Preview.sprite = definition.big; Preview.rectTransform.sizeDelta = definition.bigSize;
                Preview.rectTransform.anchoredPosition = Vector2.Scale(pending.Position - Vector2.one * .5f, _owner.Layout.CanvasSize);
                Preview.color = pending.IsValid ? Color.white : new Color(1, .5f, .5f, .5f);
            }
            Hint.text = _owner.Saving ? "正在保存…" : _owner.SavePending ? "保存未完成，按 Enter 重试；已放置贴纸保留" :
                pending != null ? "方向键 / WASD 移动　Enter 放置　Esc 取消　E 关闭" : "方向键 / WASD 选择　Enter 拿起贴纸　E / Esc 关闭";
            if (!string.IsNullOrEmpty(_owner.LastError) && !_owner.SavePending) Hint.text += "\n" + _owner.LastError;
        }
        private void Rebuild()
        {
            ClearItems();
            var progress = _owner.Progress;
            var prefab = Resources.Load<GameObject>("UI/Module/WindwardStickers/Prefabs/EUIWindwardStickerItem");
            void Add(Transform parent, Vector2 position, Sprite sprite, Vector2 size, bool selected)
            {
                var go = UnityEngine.Object.Instantiate(prefab, parent, false);
                if (!EUIItemFactory.TryCreate(go, out var item, out var error))
                { UnityEngine.Object.Destroy(go); throw new InvalidOperationException(error); }
                _items.Add(item); item.BeginUse(); item.RectTransform.anchoredPosition = position;
                ((EUIWindwardStickerItem)item.Logic).Present(sprite, size, selected);
                item.Show();
            }
            foreach (var placement in progress.flag.OrderBy(p => p.layer))
            {
                var definition = _owner.Layout.Find(placement.typeId);
                Add(PlacedRoot, Vector2.Scale(new Vector2(placement.x, placement.y) - Vector2.one * .5f, _owner.Layout.CanvasSize), definition.big, definition.bigSize, false);
            }
            for (int i = 0; i < progress.bag.Length; i++)
            {
                var definition = _owner.Layout.Find(progress.bag[i].typeId);
                Add(BagRoot, new Vector2((i % 7) * 200, -(i / 7) * 160), definition.little, definition.littleSize, i == _owner.Selected);
            }
        }
        private void ClearItems()
        {
            foreach (var item in _items) { var go = item.GameObject; item.Dispose(); if (go != null) UnityEngine.Object.Destroy(go); }
            _items.Clear(); if (Preview != null) Preview.gameObject.SetActive(false);
        }
        public override void OnClose()
        {
            var owner = _owner; _owner = null; ClearItems(); if (owner != null) owner.PageClosed(); base.OnClose();
        }
        public override void OnDispose() { ClearItems(); _owner = null; base.OnDispose(); }
    }
}
