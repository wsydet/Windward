using System;
using System.Collections.Generic;
using Ember.Basic;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardPlayer.Editor
{
    /// <summary>玩家特效挂点与偏移的调参工作台；独立预览场景，不进入 Play、不改场景与 Prefab。</summary>
    public sealed class WindwardEffectWorkbench : EditorWindow
    {
        #region 内部参数
        private static readonly (string Id, string Label)[] States =
        {
            ("jump", "起跳"), ("wall-jump", "墙跳"), ("land", "落地"), ("hard-land", "重落地"),
            ("wall-slide", "滑墙"), ("move", "移动 / 转向"),
        };
        private static readonly (WindwardEffectSequenceId Id, string Label)[] Sequences =
        {
            (WindwardEffectSequenceId.JumpStill, "起跳（原地）"), (WindwardEffectSequenceId.JumpMoving, "起跳（移动）"),
            (WindwardEffectSequenceId.JumpWall, "墙跳"), (WindwardEffectSequenceId.JumpWallVertical, "垂直墙跳"),
            (WindwardEffectSequenceId.LandStill, "落地（原地）"), (WindwardEffectSequenceId.LandMoving, "落地（移动）"),
            (WindwardEffectSequenceId.Slide, "滑墙"), (WindwardEffectSequenceId.Turn, "转身"),
            (WindwardEffectSequenceId.Wind, "风场（未用）"),
        };
        private static readonly string[] SpeedLabels = { "0.25×", "0.5×", "1×" };
        private static readonly float[] SpeedValues = { .25f, .5f, 1f };
        private PlayerScheme _scheme;
        private WindwardMovementPresentationProfile _profile;
        private WindwardEffectPreviewStage _stage;
        private string _stateId = "jump";
        private bool _facesRight = true;
        private int _frame;
        private float _playTime;
        private bool _playing;
        private bool _loop = true;
        private int _speedIndex = 2;
        private bool _simulateMove;
        private float _simulateSpeed = 5f;
        private bool _fakeWall;
        private int _wallSide = 1;
        private WindwardEffectSequenceId _sequence = WindwardEffectSequenceId.JumpStill;
        private string _message = string.Empty;
        private double _lastTick;
        private Vector2 _scroll;
        #endregion
        #region 外部方法
        [MenuItem("Windward/特效/调参工作台", false, 20)]
        public static void Open()
        {
            var window = GetWindow<WindwardEffectWorkbench>("玩家特效调参");
            window.minSize = new Vector2(430f, 560f);
            window.Show();
        }

        internal PlayerScheme Scheme => _scheme;
        internal string StateId => _stateId;
        internal int Frame => _frame;
        internal bool FacesRight => _facesRight;
        internal int WallSide => _wallSide;

        internal WindwardSpriteSequence SelectedSequence
            => _profile != null ? _profile.GetSequence(_sequence) : null;

        internal void NotifyStageClosed()
        {
            _stage = null; _playing = false; _lastTick = 0; Repaint();
        }

        internal void NotifyPreviewFailed(string message)
        {
            _message = "预览装配失败：" + message;
        }
        #endregion
        #region 内部方法
        private void OnEnable()
        {
            EditorApplication.update += OnEditorUpdate;
            LoadAssets();
        }

        private void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
            if (_stage != null && StageUtility.GetCurrentStage() == _stage) StageUtility.GoToMainStage();
            _stage = null; _playing = false;
        }

        private void LoadAssets()
        {
            if (_scheme == null) _scheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(WindwardEffectWorkbenchPaths.SchemePath);
            if (_profile == null) _profile = AssetDatabase.LoadAssetAtPath<WindwardMovementPresentationProfile>(WindwardEffectWorkbenchPaths.ProfilePath);
        }

        private void OnEditorUpdate()
        {
            if (this == null || _stage == null) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            double now = EditorApplication.timeSinceStartup;
            float delta = _lastTick <= 0d ? 0f : Mathf.Min(.1f, (float)(now - _lastTick));
            _lastTick = now;
            _stage.TickEffects();
            if (_playing) Advance(delta);
            if (_simulateMove && delta > 0f) MovePreview(delta);
            if (_playing || _simulateMove || _stage.EffectCount > 0) Repaint();
        }

        private void MovePreview(float delta)
        {
            if (_stage?.Rig == null) return;
            var root = _stage.Rig.Root.transform;
            root.position += new Vector3(_simulateSpeed * delta, 0f, 0f);
        }

        private void Advance(float delta)
        {
            int count = FrameCount;
            if (count <= 1 || _stage?.Rig == null) return;
            float rate = FrameRate;
            float duration = count / rate;
            int previous = _frame;
            _playTime += delta * SpeedValues[_speedIndex];
            bool wrapped = false;
            if (_playTime >= duration)
            {
                if (_loop) { _playTime -= duration; wrapped = true; }
                else { _playTime = Mathf.Max(0f, duration - 1f / rate); _playing = false; }
            }
            int frame = Mathf.Clamp(Mathf.FloorToInt(_playTime * rate), 0, count - 1);
            if (wrapped) ProcessTriggers(-1, frame);
            else if (frame != previous) ProcessTriggers(previous, frame);
            _frame = frame;
            _stage.Rig.Sample(_stateId, frame);
            if (_stage != null) _stage.SetFakeWallIfDirty(_fakeWall, _wallSide);
        }

        private void Seek(int frame, bool spawn)
        {
            int count = FrameCount;
            if (count <= 0) return;
            int previous = _frame;
            _frame = Mathf.Clamp(frame, 0, count - 1);
            if (_stage?.Rig != null) _stage.Rig.Sample(_stateId, _frame);
            if (spawn) ProcessTriggers(previous, _frame);
            Repaint();
        }

        private void ProcessTriggers(int fromExclusive, int toInclusive)
        {
            if (_profile == null || _stage == null || toInclusive <= fromExclusive) return;
            for (int frame = fromExclusive + 1; frame <= toInclusive; frame++)
                foreach (var trigger in WindwardEffectTriggers.All)
                {
                    if (trigger.IsAnyFrame || !trigger.ContainsState(_stateId) || !trigger.TriggersAtFrame(frame)) continue;
                    var sequence = _profile.GetSequence(trigger.Sequence);
                    if (sequence == null || !sequence.HasFrames) continue;
                    _stage.SpawnEffect(sequence, _stateId, frame, _wallSide, _facesRight);
                    _message = "帧 " + frame + " 生成 " + LabelOf(trigger.Sequence);
                }
        }

        private void SetState(string id)
        {
            if (string.Equals(_stateId, id, StringComparison.Ordinal)) return;
            _stateId = id; _frame = 0; _playTime = 0f;
            _stage?.ClearEffects();
            if (_stage?.Rig != null) _stage.Rig.Sample(_stateId, 0);
            if (_playing) ProcessTriggers(-1, 0);
            Repaint();
        }

        private void SetFacing(bool facesRight)
        {
            _facesRight = facesRight;
            if (_stage?.Rig != null) _stage.Rig.ApplyFacing(facesRight);
            Repaint();
        }

        private void TogglePlay()
        {
            if (_stage?.Rig == null) { _message = "请先打开预览。"; return; }
            _playing = !_playing;
            _lastTick = 0d;
            if (_playing)
            {
                int count = FrameCount;
                if (_frame >= count - 1) { _frame = 0; _playTime = 0f; ProcessTriggers(-1, 0); }
                else _playTime = _frame / FrameRate;
            }
            Repaint();
        }

        internal void ApplyOffsetFromHandle(WindwardSpriteSequence sequence, Vector2 offset)
        {
            if (sequence == null || _profile == null) return;
            Undo.RecordObject(_profile, "拖动特效偏移");
            sequence.offset = offset;
            EditorUtility.SetDirty(_profile);
            Repaint();
        }

        private void SetAnchor(WindwardSpriteSequence sequence, WindwardEffectAnchor anchor)
        {
            Undo.RecordObject(_profile, "调整特效挂点");
            sequence.anchor = anchor;
            EditorUtility.SetDirty(_profile);
        }

        private void SetOffset(WindwardSpriteSequence sequence, Vector2 offset)
        {
            Undo.RecordObject(_profile, "调整特效偏移");
            sequence.offset = offset;
            EditorUtility.SetDirty(_profile);
        }

        private int FindOverride(WindwardSpriteSequence sequence, string stateId, int frame)
        {
            var overrides = sequence.frameOffsets;
            if (overrides == null) return -1;
            for (int i = 0; i < overrides.Length; i++)
            {
                if (overrides[i].frame != frame) continue;
                if (!string.IsNullOrEmpty(overrides[i].stateId) && overrides[i].stateId != stateId) continue;
                return i;
            }
            return -1;
        }

        private void WriteOverride(WindwardSpriteSequence sequence, string stateId, int frame, Vector2 offset)
        {
            Undo.RecordObject(_profile, "写入逐帧偏移");
            var list = new List<WindwardEffectFrameOffset>(sequence.frameOffsets ?? Array.Empty<WindwardEffectFrameOffset>());
            int index = FindOverride(sequence, stateId, frame);
            var entry = new WindwardEffectFrameOffset { stateId = stateId, frame = frame, offset = offset };
            if (index >= 0) list[index] = entry; else list.Add(entry);
            sequence.frameOffsets = list.ToArray();
            EditorUtility.SetDirty(_profile);
        }

        private void RemoveOverride(WindwardSpriteSequence sequence, int index)
        {
            if (index < 0) return;
            Undo.RecordObject(_profile, "移除逐帧偏移");
            var list = new List<WindwardEffectFrameOffset>(sequence.frameOffsets);
            list.RemoveAt(index);
            sequence.frameOffsets = list.ToArray();
            EditorUtility.SetDirty(_profile);
        }

        private string LabelOf(WindwardEffectSequenceId id)
        {
            foreach (var entry in Sequences) if (entry.Id == id) return entry.Label;
            return id.ToString();
        }

        private int FrameCount
        {
            get
            {
                if (_stage?.Rig == null || !_stage.Rig.TrySlot(_stateId, out var slot)) return 0;
                return _stage.Rig.FrameCountOf(slot);
            }
        }

        private float FrameRate
        {
            get
            {
                if (_stage?.Rig == null || !_stage.Rig.TrySlot(_stateId, out var slot)) return 60f;
                return _stage.Rig.FrameRateOf(slot);
            }
        }

        private bool HasTriggerAt(int frame)
        {
            foreach (var trigger in WindwardEffectTriggers.All)
                if (!trigger.IsAnyFrame && trigger.ContainsState(_stateId) && trigger.TriggersAtFrame(frame)) return true;
            return false;
        }

        private void EnsureStage()
        {
            if (_stage != null) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode) { _message = "请先退出 Play 再打开预览。"; return; }
            if (StageUtility.GetCurrentStage() != StageUtility.GetMainStage())
            {
                _message = "请先返回主场景；当前存在其他预览或 Prefab 阶段。";
                return;
            }
            if (_scheme == null || _scheme.Animation == null) { _message = "缺少方案或动画方案。"; return; }
            var stage = CreateInstance<WindwardEffectPreviewStage>();
            stage.Window = this;
            _message = string.Empty;
            StageUtility.GoToStage(stage, true);
            _stage = stage;
            _lastTick = 0d;
            _frame = 0; _playTime = 0f;
        }
        #endregion
        #region 界面
        private void OnGUI()
        {
            LoadAssets();
            if (_stage != null && StageUtility.GetCurrentStage() != _stage) _stage = null;
            DrawToolbar();
            if (_scheme == null || _profile == null)
            {
                EditorGUILayout.HelpBox("缺少方案资产或 MovementPresentation.asset。", MessageType.Error);
                return;
            }
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            DrawAnimationSection();
            EditorGUILayout.Space(4f);
            DrawPlaybackSection();
            EditorGUILayout.Space(4f);
            DrawSequenceSection();
            EditorGUILayout.Space(4f);
            DrawSaveSection();
            EditorGUILayout.EndScrollView();
        }

        private void DrawToolbar()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                EditorGUILayout.LabelField("方案", GUILayout.Width(30f));
                _scheme = (PlayerScheme)EditorGUILayout.ObjectField(_scheme, typeof(PlayerScheme), false, GUILayout.MinWidth(120f));
                GUILayout.FlexibleSpace();
                if (GUILayout.Button(_stage == null ? "打开预览场景" : "关闭预览", EditorStyles.toolbarButton, GUILayout.Width(96f)))
                {
                    if (_stage == null) EnsureStage();
                    else if (StageUtility.GetCurrentStage() == _stage) StageUtility.GoToMainStage();
                }
            }
        }

        private void DrawAnimationSection()
        {
            EditorGUILayout.LabelField("动画", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                int stateIndex = Mathf.Max(0, Array.FindIndex(States, state => state.Id == _stateId));
                int nextState = EditorGUILayout.Popup("状态", stateIndex, Array.ConvertAll(States, state => state.Label));
                if (nextState != stateIndex) SetState(States[nextState].Id);
                bool right = EditorGUILayout.ToggleLeft("朝右", _facesRight, GUILayout.Width(64f));
                if (right != _facesRight) SetFacing(right);
            }
            int count = FrameCount;
            float rate = FrameRate;
            using (new EditorGUI.DisabledScope(_stage == null || count <= 1))
            {
                DrawTimeline(count);
                int frame = EditorGUILayout.IntSlider("帧", _frame, 0, Mathf.Max(0, count - 1));
                if (frame != _frame) Seek(frame, true);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("◀ 上一帧")) Seek(_frame - 1, true);
                    if (GUILayout.Button("下一帧 ▶")) Seek(_frame + 1, true);
                    if (GUILayout.Button(_playing ? "暂停" : "播放")) TogglePlay();
                    _loop = GUILayout.Toggle(_loop, "循环", GUILayout.Width(48f));
                    _speedIndex = EditorGUILayout.Popup(_speedIndex, SpeedLabels, GUILayout.Width(64f));
                }
                EditorGUILayout.LabelField("帧 " + _frame + " / " + Mathf.Max(0, count - 1) + "　" + rate.ToString("0.##") + " fps　" +
                    (_stage == null ? "预览未打开" : _playing ? "播放中" : "已暂停"), EditorStyles.miniLabel);
            }
        }

        private void DrawTimeline(int count)
        {
            var rect = GUILayoutUtility.GetRect(0f, 24f, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(rect, new Color(.16f, .16f, .16f, 1f));
            if (count > 1)
            {
                for (int frame = 0; frame < count; frame++)
                {
                    if (!HasTriggerAt(frame)) continue;
                    float width = Mathf.Max(2f, rect.width / count * .7f);
                    EditorGUI.DrawRect(new Rect(rect.x + rect.width * frame / count, rect.y + 3f, width, rect.height - 6f),
                        new Color(1f, .72f, .25f, .9f));
                }
                float x = rect.x + rect.width * Mathf.Clamp01(_frame / (float)(count - 1));
                EditorGUI.DrawRect(new Rect(x, rect.y, 2f, rect.height), Color.white);
                if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
                {
                    int target = Mathf.Clamp(Mathf.RoundToInt((Event.current.mousePosition.x - rect.x) / rect.width * (count - 1)), 0, count - 1);
                    Seek(target, true);
                    Event.current.Use();
                }
            }
        }

        private void DrawPlaybackSection()
        {
            EditorGUILayout.LabelField("播放模式", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                _simulateMove = EditorGUILayout.ToggleLeft("模拟移动", _simulateMove, GUILayout.Width(90f));
                using (new EditorGUI.DisabledScope(!_simulateMove))
                    _simulateSpeed = EditorGUILayout.FloatField("速度", _simulateSpeed, GUILayout.Width(120f));
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                bool wall = EditorGUILayout.ToggleLeft("假墙", _fakeWall, GUILayout.Width(64f));
                int side = EditorGUILayout.Popup(_wallSide < 0 ? 0 : 1, new[] { "左侧", "右侧" }, GUILayout.Width(80f));
                int newSide = side == 0 ? -1 : 1;
                bool changed = wall != _fakeWall || newSide != _wallSide;
                _fakeWall = wall; _wallSide = newSide;
                if (changed && _stage != null) _stage.SetFakeWall(_fakeWall, _wallSide);
                if (GUILayout.Button("复位玩家位置", GUILayout.Width(110f)))
                {
                    _stage?.ResetPlayer();
                    if (_fakeWall) _stage?.SetFakeWall(true, _wallSide);
                    _message = "预览玩家已回到原点。";
                }
            }
        }

        private void DrawSequenceSection()
        {
            EditorGUILayout.LabelField("序列与偏移", EditorStyles.boldLabel);
            var sequence = SelectedSequence;
            if (sequence == null) { EditorGUILayout.HelpBox("配置资产缺少该序列。", MessageType.Warning); return; }
            int index = Mathf.Max(0, Array.FindIndex(Sequences, entry => entry.Id == _sequence));
            int next = EditorGUILayout.Popup("序列", index, Array.ConvertAll(Sequences, entry => entry.Label));
            if (next != index) _sequence = Sequences[next].Id;
            var anchor = (WindwardEffectAnchor)EditorGUILayout.EnumPopup("挂点", sequence.anchor);
            if (anchor != sequence.anchor) SetAnchor(sequence, anchor);
            var offset = EditorGUILayout.Vector2Field("偏移（世界单位）", sequence.offset);
            if (offset != sequence.offset) SetOffset(sequence, offset);
            if (_stage?.Rig != null)
                EditorGUILayout.LabelField("世界位置 " + _stage.Rig.ResolvePosition(sequence, _stateId, _frame, _wallSide, _facesRight).ToString("F3"),
                    EditorStyles.miniLabel);
            EditorGUILayout.Space(2f);
            int overrideIndex = FindOverride(sequence, _stateId, _frame);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("本帧覆盖（" + _stateId + " 帧 " + _frame + "）", EditorStyles.miniBoldLabel);
                GUILayout.FlexibleSpace();
                if (overrideIndex >= 0)
                {
                    var current = sequence.frameOffsets[overrideIndex].offset;
                    var edited = EditorGUILayout.Vector2Field(GUIContent.none, current, GUILayout.Width(140f));
                    if (edited != current) WriteOverride(sequence, _stateId, _frame, edited);
                    if (GUILayout.Button("移除", GUILayout.Width(52f))) RemoveOverride(sequence, overrideIndex);
                }
                else if (GUILayout.Button("写入本帧", GUILayout.Width(76f)))
                    WriteOverride(sequence, _stateId, _frame, WindwardEffectAnchors.OffsetFor(sequence, _stateId, _frame));
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("触发一次（当前帧）"))
                {
                    if (_stage != null && sequence.HasFrames)
                    {
                        var spawned = _stage.SpawnEffect(sequence, _stateId, _frame, _wallSide, _facesRight);
                        _message = spawned != null ? "已在当前帧生成 " + LabelOf(_sequence) : "该序列没有帧数据。";
                    }
                    else _message = "请先打开预览。";
                }
                if (GUILayout.Button("清空预览特效", GUILayout.Width(110f))) _stage?.ClearEffects();
            }
        }

        private void DrawSaveSection()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("保存到配置资产", GUILayout.Height(24f)))
                {
                    Undo.RecordObject(_profile, "保存玩家特效配置");
                    EditorUtility.SetDirty(_profile);
                    AssetDatabase.SaveAssetIfDirty(_profile);
                    _message = "已保存 MovementPresentation.asset（未改场景与 Prefab）。";
                }
                if (GUILayout.Button("撤销全部未保存修改", GUILayout.Height(24f), GUILayout.Width(150f)))
                {
                    Undo.PerformUndo();
                    _message = "已撤销上一步编辑。";
                }
            }
            if (!string.IsNullOrEmpty(_message)) EditorGUILayout.HelpBox(_message, MessageType.None);
        }
        #endregion
    }

    /// <summary>独立预览场景：只承载玩家复制体、挂点、临时特效与假墙，关闭即丢弃。</summary>
    internal sealed class WindwardEffectPreviewStage : PreviewSceneStage
    {
        #region 内部参数
        private sealed class PreviewEffect
        {
            public GameObject Object;
            public WindwardTransientSprite Effect;
            public double StartedAt;
        }
        private readonly List<PreviewEffect> _effects = new();
        private WindwardEffectPreviewRig _rig;
        private GameObject _wallRoot;
        private Sprite _wallSprite;
        private int _wallSide = int.MinValue;
        internal WindwardEffectWorkbench Window;
        internal WindwardEffectPreviewRig Rig => _rig;
        internal int EffectCount => _effects.Count;
        #endregion
        #region 外部方法
        protected override bool OnOpenStage()
        {
            if (!base.OnOpenStage()) return false;
            try
            {
                _rig = WindwardEffectPreviewRig.Build(scene, Window.Scheme);
                _rig.ApplyFacing(Window.FacesRight);
                _rig.Sample(Window.StateId, 0);
                SceneView.duringSceneGui += DrawHandles;
                var view = SceneView.lastActiveSceneView;
                if (view != null) view.Frame(new Bounds(_rig.Root.transform.position + new Vector3(0f, .5f, 0f), new Vector3(3.5f, 3.5f, 1f)), false);
            }
            catch (Exception error)
            {
                EmberDebug.LogError("WindwardEffectWorkbench", "预览装配失败：" + error.Message);
                Window?.NotifyPreviewFailed(error.Message);
            }
            return true;
        }

        protected override GUIContent CreateHeaderContent() => new("玩家特效调参预览（关闭即丢弃）");

        protected override void OnCloseStage()
        {
            SceneView.duringSceneGui -= DrawHandles;
            ClearEffects();
            if (_wallRoot != null) { UnityEngine.Object.DestroyImmediate(_wallRoot); _wallRoot = null; }
            _rig?.Dispose(); _rig = null;
            base.OnCloseStage();
            Window?.NotifyStageClosed();
        }

        internal GameObject SpawnEffect(WindwardSpriteSequence sequence, string stateId, int frame, int wallSide, bool facesRight)
        {
            if (_rig == null) return null;
            var go = _rig.SpawnEffect(scene, sequence, stateId, frame, wallSide, facesRight);
            if (go == null) return null;
            _effects.Add(new PreviewEffect
            {
                Object = go, Effect = go.GetComponent<WindwardTransientSprite>(), StartedAt = EditorApplication.timeSinceStartup,
            });
            RepaintScene();
            return go;
        }

        internal void TickEffects()
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                var entry = _effects[i];
                if (entry.Object == null) { _effects.RemoveAt(i); continue; }
                double elapsed = EditorApplication.timeSinceStartup - entry.StartedAt;
                if (elapsed >= entry.Effect.Duration)
                {
                    UnityEngine.Object.DestroyImmediate(entry.Object);
                    _effects.RemoveAt(i);
                    continue;
                }
                entry.Effect.Sample((float)elapsed);
            }
        }

        internal void ClearEffects()
        {
            for (int i = 0; i < _effects.Count; i++)
                if (_effects[i].Object != null) UnityEngine.Object.DestroyImmediate(_effects[i].Object);
            _effects.Clear();
            RepaintScene();
        }

        internal void ResetPlayer()
        {
            if (_rig == null) return;
            _rig.Root.transform.position = Vector3.zero;
            ClearEffects();
        }

        internal void SetFakeWall(bool visible, int wallSide)
        {
            if (_wallRoot != null) { UnityEngine.Object.DestroyImmediate(_wallRoot); _wallRoot = null; }
            _wallSide = wallSide;
            if (!visible || _rig == null) { RepaintScene(); return; }
            var sprite = WallSprite();
            if (sprite == null) return;
            var anchor = wallSide < 0 ? WindwardEffectAnchor.WallLeft : WindwardEffectAnchor.WallRight;
            Vector3 world = _rig.AnchorBase(anchor, wallSide);
            _wallRoot = new GameObject("假墙（临时）") { hideFlags = HideFlags.DontSave };
            SceneManager.MoveGameObjectToScene(_wallRoot, scene);
            var wall = new GameObject(wallSide < 0 ? "左侧假墙" : "右侧假墙") { hideFlags = HideFlags.DontSave };
            wall.transform.SetParent(_wallRoot.transform, false);
            var renderer = wall.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = new Color(.82f, .84f, .9f, .5f);
            renderer.sortingLayerName = WindwardVisualLayers.WorldObjects;
            renderer.sortingOrder = 20;
            var size = sprite.bounds.size;
            wall.transform.localScale = new Vector3(.3f / Mathf.Max(.0001f, size.x), 4f / Mathf.Max(.0001f, size.y), 1f);
            wall.transform.position = world + new Vector3(wallSide * .15f, 0f, 0f);
            RepaintScene();
        }

        /// <summary>模拟移动时假墙留在世界空间；复位后重建到玩家当前位置。</summary>
        internal void SetFakeWallIfDirty(bool visible, int wallSide)
        {
            if (!visible) return;
            if (_wallSide == wallSide && _wallRoot != null) return;
            SetFakeWall(visible, wallSide);
        }
        #endregion
        #region 内部方法
        private void RepaintScene()
        {
            var view = SceneView.lastActiveSceneView;
            if (view != null) view.Repaint();
            Window?.Repaint();
        }

        private Sprite WallSprite()
        {
            if (_wallSprite == null) _wallSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            return _wallSprite;
        }

        private void DrawHandles(SceneView view)
        {
            if (StageUtility.GetCurrentStage() != this || _rig == null || Window == null) return;
            var sequence = Window.SelectedSequence;
            if (sequence == null) return;
            Vector3 basePosition = _rig.AnchorBase(sequence.anchor, Window.WallSide);
            var offset = WindwardEffectAnchors.OffsetFor(sequence, Window.StateId, Window.Frame);
            Vector3 current = basePosition + new Vector3(offset.x, offset.y, 0f);
            Handles.color = new Color(1f, .82f, .2f, 1f);
            Handles.DrawDottedLine(basePosition, current, 4f);
            Handles.SphereHandleCap(0, basePosition, Quaternion.identity, .08f, EventType.Repaint);
            Handles.Label(basePosition + new Vector3(0f, .18f, 0f), WindwardEffectAnchors.PathOf(sequence.anchor));
            EditorGUI.BeginChangeCheck();
            Vector3 moved = Handles.PositionHandle(current, Quaternion.identity);
            if (EditorGUI.EndChangeCheck())
            {
                Vector2 delta = new(moved.x - basePosition.x, moved.y - basePosition.y);
                Window.ApplyOffsetFromHandle(sequence, delta);
            }
        }
        #endregion
    }
}
