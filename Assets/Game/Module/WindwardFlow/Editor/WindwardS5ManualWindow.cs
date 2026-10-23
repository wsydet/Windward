using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    public sealed class WindwardS5ManualWindow : EditorWindow
    {
        [MenuItem("Windward/Acceptance/S5 Keyboard Manual")]
        public static void Open() => GetWindow<WindwardS5ManualWindow>("S5 人工验收").Show();
        private void OnInspectorUpdate() => Repaint();
        private void OnGUI()
        {
            EditorGUILayout.HelpBox("独立存档。观察世界贴纸漂浮、接触后的闪光和音效；再回安全区检查旗面编辑。导航不是原路线验收。", MessageType.Info);
            if (!EditorApplication.isPlaying)
            {
                using (new EditorGUI.DisabledScope(EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode))
                    if (GUILayout.Button("打开 S5 人工现场")) WindwardS4Setup.LaunchWorldSticker(true);
                return;
            }
            var runner = Object.FindAnyObjectByType<WindwardS4AcceptanceRunner>();
            if (runner == null || !SessionState.GetBool("WindwardS4.Manual", false)) return;
            EditorGUILayout.LabelField(runner.ManualStatus, EditorStyles.wordWrappedLabel);
            var flow = WindwardFlowModule.Instance;
            using (new EditorGUI.DisabledScope(runner.ManualBusy || flow.Active == null || flow.IsTransitioning || flow.Active.IsDying || flow.Active.IsRebirthing))
            {
                if (GUILayout.Button("1 到未收集贴纸附近（观察漂浮）")) runner.ManualSticker(false);
                if (GUILayout.Button("2 接触未收集贴纸（闪光／听感）")) runner.ManualSticker(true);
                if (GUILayout.Button("3 回序章安全台（点击 Game，按 E）")) runner.ManualStickerSafe();
                if (GUILayout.Button("森林入口（另十个拾取点）")) runner.ManualLevel("forest");
                if (GUILayout.Button("序章入口")) runner.ManualLevel("prologue");
            }
            EditorGUILayout.HelpBox("安全台落稳后按 E：放下旗→展开→背包／光标。按 E 或 Esc：拾旗→恢复控制。人工结果待你确认；不会自动退出 Play。", MessageType.None);
            EditorGUILayout.SelectableLabel(runner.ManualLog, GUILayout.Height(65));
        }
    }
}
