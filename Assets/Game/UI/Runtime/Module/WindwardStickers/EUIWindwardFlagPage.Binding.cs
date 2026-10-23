/*=============================================================
 * author       : Bingo
 * prefab name  : EUIWindwardFlagPanel
 * page name    : WindwardFlag
 * update time  : 2026/10/24 0:19:44
 * ============================================================
 * 本文件为自动生成，请勿修改
*/
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Game.UI
{
    public partial class EUIWindwardFlagPage : Ember.UI.EUILogic
    {
        /// <summary>
        /// Animator/EUISafeArea/Center/FlagSurface
        /// </summary>
        private UnityEngine.RectTransform FlagSurface;

        /// <summary>
        /// Animator/EUISafeArea/Center/FlagSurface/Placed
        /// </summary>
        private UnityEngine.RectTransform PlacedRoot;

        /// <summary>
        /// Animator/EUISafeArea/Center/FlagSurface/Preview
        /// </summary>
        private UnityEngine.UI.Image Preview;

        /// <summary>
        /// Animator/EUISafeArea/Center/Bag
        /// </summary>
        private UnityEngine.RectTransform BagRoot;

        /// <summary>
        /// Animator/EUISafeArea/Center/Hint
        /// </summary>
        private TMPro.TextMeshProUGUI Hint;

        /// <summary>
        /// Animator/EUISafeArea/Center/Background
        /// </summary>
        private UnityEngine.UI.Image Background;

        /// <summary>
        /// Animator/EUISafeArea/Center/Cursor
        /// </summary>
        private UnityEngine.UI.Image Cursor;



    public override void OnBind()
    {
        base.OnBind();
            FlagSurface = ControlMap["FlagSurface"] as UnityEngine.RectTransform;
            PlacedRoot = ControlMap["PlacedRoot"] as UnityEngine.RectTransform;
            Preview = ControlMap["Preview"] as UnityEngine.UI.Image;
            BagRoot = ControlMap["BagRoot"] as UnityEngine.RectTransform;
            Hint = ControlMap["Hint"] as TMPro.TextMeshProUGUI;
            Background = ControlMap["Background"] as UnityEngine.UI.Image;
            Cursor = ControlMap["Cursor"] as UnityEngine.UI.Image;

    }
}
}
