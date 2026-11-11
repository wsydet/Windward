using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    /// <summary>
    /// Windward 镜头小关的制作草稿。仅存来源、内容引用和审查依据；不替代运行关卡、加载或存档注册。
    /// </summary>
    public sealed class WindwardCameraRoomDraft : ScriptableObject
    {
        [Serializable]
        public sealed class SourceConnection
        {
            [SerializeField] private WindwardCameraRoomDraft _target;
            [SerializeField] private string _evidencePath;
            [SerializeField, TextArea] private string _observation;
            public WindwardCameraRoomDraft Target => _target;
            public string EvidencePath => _evidencePath;
            public string Observation => _observation;

            public SourceConnection(WindwardCameraRoomDraft target, string evidencePath, string observation)
            {
                _target = target;
                _evidencePath = evidencePath;
                _observation = observation;
            }
        }

        [Header("制作草稿：不代表已完成正式单关或组合验证")]
        [SerializeField] private string _roomId;
        [SerializeField] private SceneAsset _sourceScene, _contentScene;
        [SerializeField] private string _legacyLevelId, _sourceBlockId, _sourceTriggerId, _sourceCameraKey;
        [SerializeField] private string[] _retainedSourceRoots = Array.Empty<string>();
        [SerializeField, TextArea] private string _boundaryReview, _sharedOwnershipReview;
        [Header("逐小关挑战依据；等级刻度尚未确认，不在这里自动评级")]
        [SerializeField, TextArea] private string _challengeEvidence, _requiredActionsReview, _failureCostReview;
        [Header("仅记录原整关的连接观察；不是独立场景运行路由")]
        [SerializeField] private SourceConnection[] _observedSourceConnections = Array.Empty<SourceConnection>();

        public string RoomId => _roomId;
        public SceneAsset SourceScene => _sourceScene;
        public SceneAsset ContentScene => _contentScene;
        public string LegacyLevelId => _legacyLevelId;
        public string SourceBlockId => _sourceBlockId;
        public string SourceTriggerId => _sourceTriggerId;
        public string SourceCameraKey => _sourceCameraKey;
        public string BoundaryReview => _boundaryReview;
        public string SharedOwnershipReview => _sharedOwnershipReview;
        public string ChallengeEvidence => _challengeEvidence;
        public string RequiredActionsReview => _requiredActionsReview;
        public string FailureCostReview => _failureCostReview;
        public IReadOnlyList<string> RetainedSourceRoots => Array.AsReadOnly(_retainedSourceRoots);
        public IReadOnlyList<SourceConnection> ObservedSourceConnections => Array.AsReadOnly(_observedSourceConnections);

        public void SetSource(string roomId, SceneAsset sourceScene, SceneAsset contentScene,
            string legacyLevelId, string sourceBlockId, string sourceTriggerId, string sourceCameraKey,
            string[] retainedSourceRoots)
        {
            if (string.IsNullOrWhiteSpace(roomId) || sourceScene == null || contentScene == null ||
                string.IsNullOrWhiteSpace(legacyLevelId) || string.IsNullOrWhiteSpace(sourceBlockId) ||
                string.IsNullOrWhiteSpace(sourceTriggerId) || string.IsNullOrWhiteSpace(sourceCameraKey))
                throw new ArgumentException("镜头草稿需要完整来源与场景引用。");
            if (!string.IsNullOrEmpty(_roomId) && (_roomId != roomId || _sourceScene != sourceScene ||
                _legacyLevelId != legacyLevelId || _sourceBlockId != sourceBlockId ||
                _sourceTriggerId != sourceTriggerId || _sourceCameraKey != sourceCameraKey))
                throw new InvalidOperationException("已有镜头草稿不能通过更新来源重分配稳定身份。");
            var roots = retainedSourceRoots?.ToArray() ?? throw new ArgumentNullException(nameof(retainedSourceRoots));
            if (roots.Length == 0 || roots.Any(string.IsNullOrWhiteSpace) || roots.Distinct(StringComparer.Ordinal).Count() != roots.Length)
                throw new ArgumentException("保留源根清单不能为空或重复。");
            _roomId = roomId; _sourceScene = sourceScene; _contentScene = contentScene;
            _legacyLevelId = legacyLevelId; _sourceBlockId = sourceBlockId;
            _sourceTriggerId = sourceTriggerId; _sourceCameraKey = sourceCameraKey;
            _retainedSourceRoots = roots;
        }

        public void SetReview(string boundary, string sharedOwnership, string challenge,
            string requiredActions, string failureCost, SourceConnection[] observedSourceConnections)
        {
            var connections = observedSourceConnections?.ToArray() ?? throw new ArgumentNullException(nameof(observedSourceConnections));
            if (connections.Any(c => c == null || c.Target == null || c.Target == this || string.IsNullOrWhiteSpace(c.EvidencePath)) ||
                connections.Select(c => c.Target).Distinct().Count() != connections.Length)
                throw new ArgumentException("原路线观察必须指定不重复的其他草稿与证据。");
            _boundaryReview = boundary; _sharedOwnershipReview = sharedOwnership;
            _challengeEvidence = challenge; _requiredActionsReview = requiredActions;
            _failureCostReview = failureCost; _observedSourceConnections = connections;
        }

        public string[] ValidateSourceMapping()
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(_roomId) || string.IsNullOrWhiteSpace(_legacyLevelId) ||
                string.IsNullOrWhiteSpace(_sourceBlockId) || string.IsNullOrWhiteSpace(_sourceTriggerId) ||
                string.IsNullOrWhiteSpace(_sourceCameraKey)) errors.Add("来源身份缺失。");
            else
            {
                using var sha = System.Security.Cryptography.SHA256.Create();
                string digest = BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(_sourceCameraKey)))
                    .Replace("-", "").Substring(0, 16).ToLowerInvariant();
                if (_roomId != "wwr-" + _legacyLevelId + "-" + digest) errors.Add("稳定小关ID与来源镜头不匹配。");
                if (!_sourceBlockId.StartsWith(_legacyLevelId + "/", StringComparison.Ordinal) ||
                    !_sourceTriggerId.StartsWith(_sourceBlockId + "/", StringComparison.Ordinal) ||
                    !_sourceCameraKey.StartsWith(_sourceBlockId + "/", StringComparison.Ordinal)) errors.Add("来源章节、旧块与镜头身份不一致。");
            }
            if (_sourceScene == null || _contentScene == null || _sourceScene == _contentScene) errors.Add("需要不同的源场景与内容草稿场景。");
            if (_retainedSourceRoots == null || _retainedSourceRoots.Length == 0 ||
                _retainedSourceRoots.Any(string.IsNullOrWhiteSpace) ||
                _retainedSourceRoots.Distinct(StringComparer.Ordinal).Count() != _retainedSourceRoots.Length) errors.Add("保留源根清单缺失或重复。");
            if (_observedSourceConnections == null || _observedSourceConnections.Any(c => c == null || c.Target == null ||
                c.Target == this || string.IsNullOrWhiteSpace(c.EvidencePath)) ||
                _observedSourceConnections.Select(c => c.Target).Distinct().Count() != _observedSourceConnections.Length)
                errors.Add("原路线连接观察无效。");
            return errors.ToArray();
        }
    }

    [CustomEditor(typeof(WindwardCameraRoomDraft))]
    public sealed class WindwardCameraRoomDraftInspector : UnityEditor.Editor
    {
        private static readonly string[] SourceFields =
        {
            "_roomId", "_sourceScene", "_legacyLevelId", "_sourceBlockId", "_sourceTriggerId", "_sourceCameraKey"
        };

        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox("这是镜头小关的制作草稿，尚未通过正式单关或组合试玩。连接列表只记录原整关观察。", MessageType.Info);
            serializedObject.Update();
            using (new EditorGUI.DisabledScope(true))
                foreach (string field in SourceFields) EditorGUILayout.PropertyField(serializedObject.FindProperty(field));
            DrawPropertiesExcluding(serializedObject, SourceFields.Concat(new[] { "m_Script" }).ToArray());
            serializedObject.ApplyModifiedProperties();
            foreach (string error in ((WindwardCameraRoomDraft)target).ValidateSourceMapping())
                EditorGUILayout.HelpBox(error, MessageType.Error);
        }
    }
}
