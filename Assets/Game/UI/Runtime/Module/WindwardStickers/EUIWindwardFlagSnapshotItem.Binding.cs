/*=============================================================
 * author       : Bingo
 * prefab name  : EUIWindwardFlagSnapshotItem
 * page name    : 
 * update time  : 2026/10/24 11:39:39
 * ============================================================
 * 本文件为自动生成，请勿修改
*/
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Game.UI
{
    public partial class EUIWindwardFlagSnapshotItem : Ember.UI.EUILogic
    {
        /// <summary>
        /// Content/FlagSurface
        /// </summary>
        private UnityEngine.UI.Image FlagSurface;

        /// <summary>
        /// Content/FlagSurface/Placed
        /// </summary>
        private UnityEngine.RectTransform PlacedRoot;



    public override void OnBind()
    {
        base.OnBind();
            FlagSurface = ControlMap["FlagSurface"] as UnityEngine.UI.Image;
            PlacedRoot = ControlMap["PlacedRoot"] as UnityEngine.RectTransform;

    }
}
}
