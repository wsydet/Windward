using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    public sealed class WindwardS4ManualWindow : EditorWindow
    {
        [MenuItem("Windward/Acceptance/S4 Keyboard Manual")]
        public static void Open() => GetWindow<WindwardS4ManualWindow>("S4 人工验收").Show();
        private void OnInspectorUpdate() => Repaint();
        private void OnGUI()
        {
            EditorGUILayout.HelpBox("人工表现／听感验收。不会自动执行用例或退出 Play。切关按钮是诊断导航，不代表正式出口验收。", MessageType.Info);
            if (!EditorApplication.isPlaying)
            {
                using (new EditorGUI.DisabledScope(EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode))
                    if (GUILayout.Button("打开独立人工现场")) WindwardS4Setup.LaunchManual();
                return;
            }
            var runner = Object.FindAnyObjectByType<WindwardS4AcceptanceRunner>();
            if (runner == null || !SessionState.GetBool("WindwardS4.Manual", false))
            { EditorGUILayout.LabelField("当前不是 S4 人工会话；保留现有现场。"); return; }
            EditorGUILayout.LabelField(runner.ManualStatus, EditorStyles.wordWrappedLabel);
            using (new EditorGUI.DisabledScope(runner.ManualBusy || WindwardFlowModule.Instance.Active == null || WindwardFlowModule.Instance.Active.IsDying || WindwardFlowModule.Instance.IsTransitioning))
            {
                if (GUILayout.Button("触发一次真实接触死亡")) runner.ManualDeath();
                if (GUILayout.Button("序章入口")) runner.ManualLevel("prologue");
                if (GUILayout.Button("森林入口")) runner.ManualLevel("forest");
                if (GUILayout.Button("山顶入口")) runner.ManualLevel("summit");
            }
            EditorGUILayout.HelpBox("点击 Game 后使用原键盘操作。死亡时持续尝试移动，观察死亡动作、镜头冲量、遮幕闭合、原检查点复生、遮幕打开与控制恢复。向右游玩穿过房间边界，观察取景、背景与 BGM。", MessageType.None);
            EditorGUILayout.SelectableLabel(runner.ManualLog, EditorStyles.wordWrappedLabel, GUILayout.Height(55));
        }
    }
}
