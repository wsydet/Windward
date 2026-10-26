/*=============================================================
 * author       : Bingo
 * prefab name  : EUIWindwardRunDialogPanel
 * page name    : WindwardRunDialog
 * update time  : 2026/10/24 12:17:57
 * ============================================================
 * 本文件为自动生成，请勿修改
*/
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Game.UI
{
    public partial class EUIWindwardRunDialogPage : Ember.UI.EUILogic
    {
        /// <summary>
        /// Animator/EUISafeArea/Center/Card/Message
        /// </summary>
        private TMPro.TextMeshProUGUI Message;

        /// <summary>
        /// Animator/EUISafeArea/Center/Card/Confirm
        /// </summary>
        private UnityEngine.UI.Button Confirm;

        /// <summary>
        /// Animator/EUISafeArea/Center/Card/Confirm/Label
        /// </summary>
        private TMPro.TextMeshProUGUI ConfirmLabel;

        /// <summary>
        /// Animator/EUISafeArea/Center/Card/Cancel
        /// </summary>
        private UnityEngine.UI.Button Cancel;

        /// <summary>
        /// Animator/EUISafeArea/Center/Card/Cancel/Label
        /// </summary>
        private TMPro.TextMeshProUGUI CancelLabel;



    public override void OnBind()
    {
        base.OnBind();
            Message = ControlMap["Message"] as TMPro.TextMeshProUGUI;
            Confirm = ControlMap["Confirm"] as UnityEngine.UI.Button;
            ConfirmLabel = ControlMap["ConfirmLabel"] as TMPro.TextMeshProUGUI;
            Cancel = ControlMap["Cancel"] as UnityEngine.UI.Button;
            CancelLabel = ControlMap["CancelLabel"] as TMPro.TextMeshProUGUI;

    }
}
}
