using System;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    /// <summary>仅人工验收工具。文件占用仅作用于本次隔离目录，不修改生产保存实现。</summary>
    public sealed class WindwardS6ManualWindow : EditorWindow
    {
        private FileStream _lock;
        private string _error;
        public bool SaveBlocked => _lock != null;
        [MenuItem("Windward/Acceptance/S6 Keyboard Manual")]
        public static void Open() => GetWindow<WindwardS6ManualWindow>("S6 人工验收").Show();
        public static string LaunchEnding()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new InvalidOperationException("请先完成编译并停在已保存的编辑场景。");
            var report = WindwardS4Setup.LaunchS6EndingView("docs/implementation/evidence/s6-ending-20261024-141945-9658eb.json", false, true);
            Open(); return report;
        }
        public static string Launch()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new InvalidOperationException("请先完成编译并停在已保存的编辑场景。");
            var report = WindwardS4Setup.LaunchManual();
            Open(); return report;
        }
        private void OnEnable() { EditorApplication.playModeStateChanged += StateChanged; }
        private void OnDisable() { ReleaseLock(); EditorApplication.playModeStateChanged -= StateChanged; }
        private void StateChanged(PlayModeStateChange state)
        { if (state == PlayModeStateChange.ExitingPlayMode) ReleaseLock(); }
        private void Record(string message)
        {
            string report = SessionState.GetString("WindwardS4.Report", "");
            if (!string.IsNullOrEmpty(report)) File.AppendAllText(Path.ChangeExtension(report, ".tsv"), DateTime.Now.ToString("O") + "\tS6_MANUAL " + message + "\n");
        }
        public void BlockSave()
        {
            if (_lock != null) return;
            if (!EditorApplication.isPlaying || !SessionState.GetBool("WindwardS4.Manual", false))
                throw new InvalidOperationException("仅允许本次隔离人工会话。");
            string root = Path.GetFullPath(SessionState.GetString("WindwardS4.Root", ""));
            string allowed = Path.GetFullPath("Library/WindwardS4") + Path.DirectorySeparatorChar;
            if (!root.StartsWith(allowed, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("隔离目录不匹配。");
            _lock = new FileStream(Path.Combine(root, "EmberProgress/WindwardS4/index.json"), FileMode.Open, FileAccess.Read, FileShare.Read);
            _error = null; Record("SAVE_BLOCKED: exclusive replacement denied in isolated slot only");
        }
        public void ReleaseLock()
        {
            if (_lock == null) return;
            _lock.Dispose(); _lock = null; Record("SAVE_UNBLOCKED");
        }
        private void OnGUI()
        {
            if (SessionState.GetBool("WindwardS6.EndingManual", false))
            {
                EditorGUILayout.HelpBox("结尾人工现场：独立存档副本，非零成绩及不同前后旗面。只准备条件，不自动判定通过。", MessageType.Info);
                var runner = UnityEngine.Object.FindAnyObjectByType<WindwardS4AcceptanceRunner>();
                if (runner != null) EditorGUILayout.LabelField(runner.ManualStatus, EditorStyles.wordWrappedLabel);
                EditorGUILayout.LabelField("保存状态", SaveBlocked ? "已阻止保存（测试条件）" : "正常");
                using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying || runner == null || runner.ManualBusy))
                {
                    if (GUILayout.Button("制造保存失败")) { try { BlockSave(); } catch (Exception e) { _error = e.Message; } }
                    if (GUILayout.Button("恢复保存")) ReleaseLock();
                    var flow = WindwardFlowModule.Instance;
                    using (new EditorGUI.DisabledScope(flow.Active == null || flow.EndingPending || flow.IsTransitioning))
                        if (GUILayout.Button("触发山顶完成事务")) runner.ManualEndingComplete();
                }
                EditorGUILayout.HelpBox("1 制造保存失败 → 触发山顶完成事务。\n2 在 Game 看成绩/前后旗面，点取消。\n3 再触发完成 → 恢复保存 → Game 点重试。\n4 返回菜单 → 继续，核对相同成绩与旗面。", MessageType.None);
                if (!string.IsNullOrEmpty(_error)) EditorGUILayout.HelpBox(_error, MessageType.Error);
                return;
            }
            EditorGUILayout.HelpBox("本窗口仅控制隔离存档的人工失败条件，不会自动执行验收或改动正式存档。点击 Game 后使用 R；按钮在游戏画面中点击。", MessageType.Info);
            EditorGUILayout.LabelField("保存状态", SaveBlocked ? "已阻止保存（测试条件）" : "正常");
            using (new EditorGUI.DisabledScope(!EditorApplication.isPlaying))
            {
                if (GUILayout.Button("制造保存失败")) { try { BlockSave(); } catch (Exception e) { _error = e.Message; } }
                if (GUILayout.Button("恢复保存")) ReleaseLock();
                if (GUILayout.Button("请求正常退出（保存成功后停止 Play）"))
                {
                    Record("USER_REQUEST normal quit");
                    WindwardFlowModule.Instance.RequestQuitAsync().Forget();
                }
            }
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("正常退出专项：制造保存失败 → 请求正常退出 → Game 中取消退出；再请求正常退出 → 恢复保存 → Game 中重试保存并退出。成功会停止 Play，Unity 编辑器保持打开。不要点击顶部停止按钮代替正常退出。", MessageType.Info);
            EditorGUILayout.HelpBox("1. 短按 R，再长按 R 一秒，检查回菜单与继续。\n2. 制造保存失败，回 Game 长按 R，点击取消返回。\n3. 再长按 R，恢复保存后点击重试。\n4. 主菜单重新开始：先取消，再确认，检查清轮与续玩。", MessageType.None);
            if (!string.IsNullOrEmpty(_error)) EditorGUILayout.HelpBox(_error, MessageType.Error);
        }
    }
}
