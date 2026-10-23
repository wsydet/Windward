using UnityEngine;

namespace Game.UI
{
    public partial class EUIWindwardStickerItem
    {
        public void Present(Sprite sprite, Vector2 size, bool selected)
        {
            Icon.sprite = sprite; Icon.rectTransform.sizeDelta = size;
            Icon.color = selected ? new Color(1, .8f, .35f, 1) : Color.white;
        }
        public bool Bound => Icon != null;
    }
}
