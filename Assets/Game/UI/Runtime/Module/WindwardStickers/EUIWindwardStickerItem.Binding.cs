/*=============================================================
 * author       : Bingo
 * prefab name  : EUIWindwardStickerItem
 * page name    : 
 * update time  : 2026/10/23 23:09:41
 * ============================================================
 * 本文件为自动生成，请勿修改
*/
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Game.UI
{
    public partial class EUIWindwardStickerItem : Ember.UI.EUILogic
    {
        /// <summary>
        /// Icon
        /// </summary>
        private UnityEngine.UI.Image Icon;



    public override void OnBind()
    {
        base.OnBind();
            Icon = ControlMap["Icon"] as UnityEngine.UI.Image;

    }
}
}
