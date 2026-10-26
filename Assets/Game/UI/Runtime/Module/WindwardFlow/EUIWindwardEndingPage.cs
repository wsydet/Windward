using System;
using Cysharp.Threading.Tasks;
using Ember.UI;
using Ember.UIExtension;
using Game.WindwardFlow;
using Game.WindwardStickers;
using UnityEngine;

namespace Game.UI
{
    public partial class EUIWindwardEndingPage
    {
        private WindwardFlowModule _flow;
        private EUIItem _previous, _current;
        public int PreviousCount => (_previous?.Logic as EUIWindwardFlagSnapshotItem)?.DisplayedCount ?? 0;
        public int CurrentCount => (_current?.Logic as EUIWindwardFlagSnapshotItem)?.DisplayedCount ?? 0;
        public string StatisticsText => Stats.text;
        public override bool NeedUpdate => true;
        public override void OnInit()
        { base.OnInit(); Confirm.onClick.AddListener(Accept); Cancel.onClick.AddListener(CancelCompletion); }
        public override void OnOpen(object param)
        {
            base.OnOpen(param); Clear();
            _flow = param as WindwardFlowModule ?? throw new ArgumentException("Ending requires a Windward session.");
            var snapshot = _flow.ReadEndingSnapshot() ?? throw new InvalidOperationException("Frozen completion missing.");
            Stats.text = Format(snapshot.challengeSeconds, snapshot.deaths);
            PreviousLabel.text = snapshot.endingPrevious == null ? "上次完成 · 暂无记录" : "上次完成";
            try
            {
                if (snapshot.endingPrevious != null) _previous = Create(PreviousHost, snapshot.endingPrevious.flag);
                _current = Create(CurrentHost, snapshot.lastCompleted.flag);
            }
            catch { Clear(); throw; }
            Sample();
        }
        public static string Format(double seconds, int deaths)
        {
            var time = TimeSpan.FromSeconds(seconds);
            return $"挑战用时  {(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}     死亡  {deaths}";
        }
        private static EUIItem Create(RectTransform host, WindwardFlagPlacement[] flag)
        {
            var prefab = Resources.Load<GameObject>(EUIWindwardFlagSnapshotItem.ResourcePath);
            if (prefab == null) throw new InvalidOperationException("Signed snapshot Item missing.");
            var go = UnityEngine.Object.Instantiate(prefab, host, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
            if (!EUIItemFactory.TryCreate(go, out var item, out var error))
            { UnityEngine.Object.Destroy(go); throw new InvalidOperationException(error); }
            try { item.Show(new WindwardFlagViewSnapshot(flag)); return item; }
            catch { item.Dispose(); UnityEngine.Object.Destroy(go); throw; }
        }
        private static void Release(ref EUIItem item)
        {
            var old = item; item = null;
            if (old == null) return;
            var go = old.GameObject; old.Dispose();
            if (go != null) { go.SetActive(false); UnityEngine.Object.Destroy(go); }
        }
        private void Clear() { Release(ref _previous); Release(ref _current); }
        private void Sample()
        {
            if (_flow == null) return;
            Message.text = _flow.EndingMessage;
            ConfirmLabel.text = _flow.EndingCommitted ? "返回菜单" : "重试保存";
            CancelLabel.text = "取消 · 返回山顶";
            Confirm.interactable = !_flow.EndingBusy;
            Cancel.gameObject.SetActive(!_flow.EndingCommitted);
            var confirmRect = (RectTransform)Confirm.transform;
            confirmRect.anchoredPosition = new Vector2(_flow.EndingCommitted ? 0 : -220, confirmRect.anchoredPosition.y);
            Cancel.interactable = !_flow.EndingBusy;
        }
        public override void OnUpdate() { base.OnUpdate(); Sample(); }
        private void Accept()
        { if (_flow == null) return; if (_flow.EndingCommitted) _flow.LeaveEndingAsync().Forget(); else _flow.RetryEndingAsync().Forget(); }
        private void CancelCompletion() { _flow?.CancelEnding(); }
        public override void OnClose() { Clear(); _flow = null; base.OnClose(); }
        public override void OnDispose()
        { Clear(); _flow = null; Confirm.onClick.RemoveListener(Accept); Cancel.onClick.RemoveListener(CancelCompletion); base.OnDispose(); }
    }
}
