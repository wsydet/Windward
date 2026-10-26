using Cysharp.Threading.Tasks;
using Game.WindwardFlow;
namespace Game.UI
{
    public partial class EUIWindwardRunDialogPage
    {
        private WindwardFlowModule _flow;
        public override bool NeedUpdate => true;
        public override void OnInit() { base.OnInit(); Confirm.onClick.AddListener(Accept); Cancel.onClick.AddListener(CancelCommand); }
        public override void OnOpen(object param) { base.OnOpen(param); _flow = param as WindwardFlowModule; Sample(); }
        public override void OnUpdate() { base.OnUpdate(); Sample(); }
        private void Sample()
        {
            if (_flow == null) return;
            Message.text = _flow.RunCommandMessage;
            ConfirmLabel.text = _flow.QuitPending ? "重试保存并退出" : _flow.ReturnPending ? "重试保存并返回" : "确认重新开始";
            CancelLabel.text = _flow.QuitPending ? "取消退出" : _flow.ReturnPending ? "取消返回" : "取消";
            Confirm.interactable = Cancel.interactable = !_flow.RunCommandBusy;
        }
        private void Accept() { if (_flow == null) return; if (_flow.ReturnPending) _flow.RetryReturnAsync().Forget(); else _flow.ConfirmRestartAsync().Forget(); }
        private void CancelCommand() { if (_flow == null) return; if (_flow.ReturnPending) _flow.CancelReturn(); else _flow.CancelRestart(); }
        public override void OnClose() { _flow = null; base.OnClose(); }
        public override void OnDispose() { Confirm.onClick.RemoveListener(Accept); Cancel.onClick.RemoveListener(CancelCommand); _flow = null; base.OnDispose(); }
    }
}
