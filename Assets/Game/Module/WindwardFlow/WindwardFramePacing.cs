using System;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>产品显示设置；不属于关卡或存档，不在切镜时反复写入。</summary>
    public static class WindwardFramePacing
    {
        private const string VSyncKey = "Windward.Display.VSync";
        private const string LimitKey = "Windward.Display.FrameLimit";
        public static bool VSync => PlayerPrefs.GetInt(VSyncKey, 1) != 0;
        public static int FrameLimit
        {
            get
            {
                int value = PlayerPrefs.GetInt(LimitKey, 120);
                return value is 60 or 120 or 144 ? value : 120;
            }
        }
        public static void Apply()
        {
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            Application.targetFrameRate = VSync ? -1 : FrameLimit;
        }
        public static void Set(bool vSync, int limit)
        {
            if (limit is not (60 or 120 or 144)) throw new ArgumentOutOfRangeException(nameof(limit));
            PlayerPrefs.SetInt(VSyncKey, vSync ? 1 : 0);
            PlayerPrefs.SetInt(LimitKey, limit);
            PlayerPrefs.Save();
            Apply();
        }
    }
}
