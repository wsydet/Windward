using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    [CustomEditor(typeof(WindwardRoomGraph))]
    public sealed class WindwardRoomGraphEditor : UnityEditor.Editor
    {
        private WindwardRoomGraph _draft;
        private string _fingerprint, _message;
        private bool _valid;
        private void OnDisable() { if (_draft != null) DestroyImmediate(_draft); }
        private void ResetDraft()
        {
            if (_draft != null) DestroyImmediate(_draft);
            _draft = Instantiate((WindwardRoomGraph)target); _draft.hideFlags = HideFlags.HideAndDontSave;
            _valid = false; _message = null;
        }
        public override void OnInspectorGUI()
        {
            var graph = (WindwardRoomGraph)target;
            if (_draft == null) ResetDraft();
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                serializedObject.Update();
                DrawPropertiesExcluding(serializedObject, "m_Script", "layoutMode", "layoutRoots");
                serializedObject.ApplyModifiedProperties();
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("空间布局草稿", EditorStyles.boldLabel);
                using (var draft = new SerializedObject(_draft))
                {
                    draft.Update(); EditorGUI.BeginChangeCheck();
                    EditorGUILayout.PropertyField(draft.FindProperty("layoutMode"));
                    EditorGUILayout.PropertyField(draft.FindProperty("layoutRoots"), true);
                    if (EditorGUI.EndChangeCheck()) { draft.ApplyModifiedPropertiesWithoutUndo(); _valid = false; }
                }
                if (GUILayout.Button("预览中心与约束"))
                {
                    _draft.nodes = graph.nodes; _draft.connections = graph.connections; _draft.abilityEntrances = graph.abilityEntrances;
                    _fingerprint = WindwardRoomPuzzleAssembly.Fingerprint(graph);
                    try
                    {
                        _draft.Validate(); var layout = WindwardRoomLayout.Solve(_draft);
                        _message = string.Join("\n", graph.nodes.Select(n => n.room.AuthoringTitle + " → " + layout[n.room.RoomId].Center.ToString("F3") + "  Δ " + layout[n.room.RoomId].Delta.ToString("F3")));
                        _valid = true;
                    }
                    catch (Exception error) { _valid = false; _message = error.Message; }
                }
                if (!string.IsNullOrEmpty(_message)) EditorGUILayout.HelpBox(_message, _valid ? MessageType.Info : MessageType.Error);
                using (new EditorGUI.DisabledScope(!_valid || _fingerprint != WindwardRoomPuzzleAssembly.Fingerprint(graph)))
                    if (GUILayout.Button("应用空间配置（可撤销）"))
                    {
                        Undo.RecordObject(graph, "应用蓝图空间配置");
                        graph.layoutMode = _draft.layoutMode;
                        graph.layoutRoots = _draft.layoutRoots.Select(r => new WindwardRoomLayoutRoot { roomId = r.roomId, center = r.center }).ToArray();
                        EditorUtility.SetDirty(graph); ResetDraft();
                    }
                if (GUILayout.Button("重新读取配置")) ResetDraft();
                EditorGUILayout.HelpBox("图上拖动只排版；连接约束决定世界中心。源内容保持制作坐标，运行开始时冻结。", MessageType.None);
            }
        }
    }
}
