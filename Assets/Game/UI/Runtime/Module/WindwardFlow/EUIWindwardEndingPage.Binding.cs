/*=============================================================
 * author       : Bingo
 * prefab name  : EUIWindwardEndingPanel
 * page name    : WindwardEnding
 * update time  : 2026/10/24 14:03:16
 * ============================================================
 * 本文件为自动生成，请勿修改
*/
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Game.UI
{
    public partial class EUIWindwardEndingPage : Ember.UI.EUILogic
    {
        /// <summary>
        /// Animator/EUISafeArea/Center/Title
        /// </summary>
        private TMPro.TextMeshProUGUI Title;

        /// <summary>
        /// Animator/EUISafeArea/Center/Stats
        /// </summary>
        private TMPro.TextMeshProUGUI Stats;

        /// <summary>
        /// Animator/EUISafeArea/Center/PreviousLabel
        /// </summary>
        private TMPro.TextMeshProUGUI PreviousLabel;

        /// <summary>
        /// Animator/EUISafeArea/Center/CurrentLabel
        /// </summary>
        private TMPro.TextMeshProUGUI CurrentLabel;

        /// <summary>
        /// Animator/EUISafeArea/Center/PreviousHost
        /// </summary>
        private UnityEngine.RectTransform PreviousHost;

        /// <summary>
        /// Animator/EUISafeArea/Center/CurrentHost
        /// </summary>
        private UnityEngine.RectTransform CurrentHost;

        /// <summary>
        /// Animator/EUISafeArea/Center/Message
        /// </summary>
        private TMPro.TextMeshProUGUI Message;

        /// <summary>
        /// Animator/EUISafeArea/Center/Confirm
        /// </summary>
        private UnityEngine.UI.Button Confirm;

        /// <summary>
        /// Animator/EUISafeArea/Center/Confirm/ConfirmLabel
        /// </summary>
        private TMPro.TextMeshProUGUI ConfirmLabel;

        /// <summary>
        /// Animator/EUISafeArea/Center/Cancel
        /// </summary>
        private UnityEngine.UI.Button Cancel;

        /// <summary>
        /// Animator/EUISafeArea/Center/Cancel/CancelLabel
        /// </summary>
        private TMPro.TextMeshProUGUI CancelLabel;



    public override void OnBind()
    {
        base.OnBind();
            Title = ControlMap["Title"] as TMPro.TextMeshProUGUI;
            Stats = ControlMap["Stats"] as TMPro.TextMeshProUGUI;
            PreviousLabel = ControlMap["PreviousLabel"] as TMPro.TextMeshProUGUI;
            CurrentLabel = ControlMap["CurrentLabel"] as TMPro.TextMeshProUGUI;
            PreviousHost = ControlMap["PreviousHost"] as UnityEngine.RectTransform;
            CurrentHost = ControlMap["CurrentHost"] as UnityEngine.RectTransform;
            Message = ControlMap["Message"] as TMPro.TextMeshProUGUI;
            Confirm = ControlMap["Confirm"] as UnityEngine.UI.Button;
            ConfirmLabel = ControlMap["ConfirmLabel"] as TMPro.TextMeshProUGUI;
            Cancel = ControlMap["Cancel"] as UnityEngine.UI.Button;
            CancelLabel = ControlMap["CancelLabel"] as TMPro.TextMeshProUGUI;

    }
}
}
