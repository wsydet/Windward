using System;
using Ember.Core;
using Game.Player;
using Game.WindwardFlow;
using UnityEngine;

namespace Game.UI
{
    public partial class EUIMainPage
    {
        #region 内部参数
        private bool _readingProgress;
        #endregion
        // --------------------------------------------------------
        #region 内部方法

        private void RestartProgress() => WindwardFlowModule.Instance.RequestRestartConfirmation();

        private async void ContinueProgress()
        {
            if (_readingProgress) return;
            _readingProgress = true;
            Btn_Start.interactable = Btn_Settings.interactable = Btn_Continue.interactable = false;
            Txt_Status.text = "正在读取槽位 0…";
            try
            {
                var flow = WindwardFlowModule.Instance;
                if (flow.RestartConfirmationPending) return;
                var saved = await flow.ReadAsync();
                var catalog = Resources.Load<WindwardMenuCatalog>("Config/WindwardFlow/MenuCatalog");
                if (catalog == null) throw new InvalidOperationException("正式关卡目录缺失。");
                if (!await flow.ContinueAsync(catalog.Find(saved.LevelId)) && Txt_Status != null)
                    Txt_Status.text = "无法继续：" + flow.LastError;
            }
            catch (Exception error) { if (Txt_Status != null) Txt_Status.text = "读取失败：" + error.Message; }
            finally
            {
                _readingProgress = false;
                if (Btn_Start != null) Btn_Start.interactable = true;
                if (Btn_Settings != null) Btn_Settings.interactable = true;
                if (Btn_Continue != null) Btn_Continue.interactable = true;
            }
        }
        #endregion
    }
}
