/*=============================================================
 * author       : Bingo
 * prefab name  : EUIWindwardRebirthPanel
 * page name    : WindwardRebirth
 * update time  : 2026/10/23 11:04:03
 * ============================================================
 * 本文件为自动生成，请勿修改
*/
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Game.UI
{
    public partial class EUIWindwardRebirthPage : Ember.UI.EUILogic
    {
        /// <summary>
        /// Wipe
        /// </summary>
        private UnityEngine.RectTransform Wipe;

        /// <summary>
        /// Wipe
        /// </summary>
        private UnityEngine.Animator WipeAnimator;



    public override void OnBind()
    {
        base.OnBind();
            Wipe = ControlMap["Wipe"] as UnityEngine.RectTransform;
            WipeAnimator = ControlMap["WipeAnimator"] as UnityEngine.Animator;

    }
}
}
