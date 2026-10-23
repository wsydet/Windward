/*=============================================================
 * author       : Bingo
 * prefab name  : EUIWindwardRebirthPanel
 * ui role      : Page (WindwardRebirth)
 * create date  : 2026/10/23 11:03:20
==============================================================*/
using Game.WindwardFlow;
using UnityEngine;

namespace Game.UI
{
    public partial class EUIWindwardRebirthPage
    {
        private WindwardLife _owner;
        public string VisiblePhase { get; private set; }
        public Vector3 StripPositions => new(Wipe.GetChild(0).GetComponent<RectTransform>().anchoredPosition.x,
            Wipe.GetChild(1).GetComponent<RectTransform>().anchoredPosition.x,
            Wipe.GetChild(2).GetComponent<RectTransform>().anchoredPosition.x);
        // ── UI 配置 ──

        // [EmberOptional:begin UIUpdate]
        /// <summary>是否需要每帧 Update；由 EUIBinding「使用 UIUpdate」生成。</summary>
        public override bool NeedUpdate => true;
        // [EmberOptional:end UIUpdate]

        // [EmberOptional:begin OnUpdate]
        public override void OnUpdate()
        {
            base.OnUpdate();
            Sample();
        }
        // [EmberOptional:end OnUpdate]



        // ── 生命周期钩子（在此文件中填充业务逻辑） ──

        public override void OnInit()
        {
            // 在此处初始化业务数据和事件绑定
            base.OnInit();
        }

        public override void OnOpen(object param)
        {
            // UI 开始一次使用，处理传入参数
            base.OnOpen(param);
            _owner = param as WindwardLife;
            Sample();
        }

        public override void OnShow()
        {
            // UI 变为可见
            base.OnShow();
            Sample();
        }

        public override void OnHide()
        {
            // UI 被隐藏
            base.OnHide();
        }

        public override void OnClose()
        {
            // UI 结束本次使用
            base.OnClose();
            _owner = null;
            if (Wipe != null) Wipe.gameObject.SetActive(false);
        }

        public override void OnDispose()
        {
            // 清理：注销事件、释放引用
            base.OnDispose();
            _owner = null;
        }
        private void Sample()
        {
            if (Wipe == null || WipeAnimator == null) return;
            bool visible = _owner != null && _owner.IsDying;
            Wipe.gameObject.SetActive(visible);
            if (!visible) { VisiblePhase = "hidden"; return; }
            var size = Page.RectTransform.rect.size;
            Wipe.localScale = new Vector3(size.x / 1920f, size.y / 1080f, 1);
            float elapsed = _owner.DeathElapsed;
            string state; float normalized;
            if (elapsed < .53333336f) { state = "Rebirth-idle"; normalized = 0; }
            else if (elapsed < 1.2833334f) { state = "Rebirth-dying"; normalized = (elapsed - .53333336f) / .75f; }
            else if (elapsed < 1.5333333f) { state = "Rebirth-Dead"; normalized = 0; }
            else { state = "Rebirth-living"; normalized = Mathf.Clamp01((elapsed - 1.5333333f) / .6666667f); }
            VisiblePhase = state;
            // 原遮幕曲线只负责UI；项目游戏时钟选择采样位置，暂停与事务恢复不漂移。
            WipeAnimator.speed = 0;
            WipeAnimator.Play(state, 0, normalized);
            WipeAnimator.Update(0);
        }
    }
}
