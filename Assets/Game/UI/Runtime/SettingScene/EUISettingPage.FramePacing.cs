using Game.WindwardFlow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public partial class EUISettingPage
    {
        private Button _vSyncButton, _frameLimitButton;
        private TMP_Text _vSyncText, _frameLimitText;

        private void InitializeFramePacing()
        {
            var root = (RectTransform)ControlMap["FramePacingRoot"];
            _vSyncButton = root.Find("VSync").GetComponent<Button>();
            _frameLimitButton = root.Find("FrameLimit").GetComponent<Button>();
            _vSyncText = _vSyncButton.GetComponentInChildren<TMP_Text>(true);
            _frameLimitText = _frameLimitButton.GetComponentInChildren<TMP_Text>(true);
            _vSyncButton.onClick.AddListener(ToggleVSync);
            _frameLimitButton.onClick.AddListener(CycleFrameLimit);
        }
        private void ToggleVSync()
        {
            WindwardFramePacing.Set(!WindwardFramePacing.VSync, WindwardFramePacing.FrameLimit);
            RefreshFramePacing();
        }
        private void CycleFrameLimit()
        {
            int current = WindwardFramePacing.FrameLimit;
            WindwardFramePacing.Set(false, current == 60 ? 120 : current == 120 ? 144 : 60);
            RefreshFramePacing();
        }
        private void RefreshFramePacing()
        {
            _vSyncText.text = WindwardFramePacing.VSync ? "垂直同步：开启（跟随显示器）" : "垂直同步：关闭";
            _frameLimitText.text = "关闭同步后的帧率上限：" + WindwardFramePacing.FrameLimit;
            _frameLimitButton.interactable = !WindwardFramePacing.VSync;
        }
        private void DisposeFramePacing()
        {
            if (_vSyncButton != null) _vSyncButton.onClick.RemoveListener(ToggleVSync);
            if (_frameLimitButton != null) _frameLimitButton.onClick.RemoveListener(CycleFrameLimit);
            _vSyncButton = _frameLimitButton = null;
            _vSyncText = _frameLimitText = null;
        }
    }
}
