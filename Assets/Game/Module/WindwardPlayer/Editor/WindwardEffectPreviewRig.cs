using System;
using System.Collections.Generic;
using Ember.Basic;
using Game.Entity;
using Game.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.WindwardPlayer.Editor
{
    /// <summary>工作台预览装配：复制玩家 Prefab、移除玩法组件、按真实片段采样，并以运行时的挂点规则生成特效。</summary>
    internal sealed class WindwardEffectPreviewRig : IDisposable
    {
        #region 内部参数
        public const string PrefabPath = "Assets/GameResource/Player/Windward/WindwardPlayer.prefab";
        private readonly List<PlayerAnimationSlot> _slots = new();
        private AnimatorOverrideController _override;
        private Transform _spriteTransform;
        private Vector3 _spriteLocalPosition;
        private Quaternion _spriteLocalRotation;
        private Vector3 _spriteLocalScale;
        #endregion
        #region 外部方法
        public GameObject Root { get; private set; }
        public Animator Animator { get; private set; }
        public Transform Visual { get; private set; }
        public SpriteRenderer Sprite { get; private set; }
        public BoxCollider2D Collider { get; private set; }
        public PlayerScheme Scheme { get; private set; }
        public PlayerAnimationProfile Profile { get; private set; }
        public int CurrentFrame { get; private set; }

        public static WindwardEffectPreviewRig Build(Scene scene, PlayerScheme scheme)
        {
            if (scheme == null || scheme.Animation == null)
                throw new InvalidOperationException("工作台需要方案资产及其动画方案。");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null) throw new InvalidOperationException("玩家 Prefab 缺失：" + PrefabPath);
            var rig = new WindwardEffectPreviewRig { Scheme = scheme, Profile = scheme.Animation };
            rig.Root = UnityEngine.Object.Instantiate(prefab);
            rig.Root.name = "WindwardPlayer（工作台预览）";
            rig.Root.hideFlags = HideFlags.DontSave;
            SceneManager.MoveGameObjectToScene(rig.Root, scene);
            rig.Root.transform.position = Vector3.zero;
            rig.StripGameplay();
            rig.Wire();
            return rig;
        }

        public void Dispose()
        {
            if (Root != null) UnityEngine.Object.DestroyImmediate(Root);
            if (_override != null) UnityEngine.Object.DestroyImmediate(_override);
            Root = null; Animator = null; Sprite = null; Visual = null; Collider = null; _override = null;
        }

        public bool TrySlot(string nodeId, out PlayerAnimationSlot slot)
        {
            for (int i = 0; i < _slots.Count; i++)
                if (string.Equals(_slots[i].NodeId, nodeId, StringComparison.Ordinal)) { slot = _slots[i]; return true; }
            slot = null;
            return false;
        }

        public AnimationClip ClipOf(PlayerAnimationSlot slot) => slot.Clip != null ? slot.Clip : slot.Key;

        public float FrameRateOf(PlayerAnimationSlot slot)
        {
            var clip = ClipOf(slot);
            return clip != null && clip.frameRate > 0f ? clip.frameRate : 60f;
        }

        public int FrameCountOf(PlayerAnimationSlot slot)
        {
            var clip = ClipOf(slot);
            if (clip == null) return 1;
            return Mathf.Max(1, Mathf.RoundToInt(clip.length * FrameRateOf(slot)));
        }

        /// <summary>采样指定状态的真实动画帧；先复位 Sprite 子树局部姿态，避免上一条片段残留。</summary>
        public void Sample(string nodeId, int frame)
        {
            if (!TrySlot(nodeId, out var slot) || Animator == null) return;
            var clip = ClipOf(slot);
            if (clip == null) return;
            int count = FrameCountOf(slot);
            float time = Mathf.Clamp(frame, 0, count - 1) / FrameRateOf(slot);
            if (time >= clip.length) time = Mathf.Max(0f, clip.length - .0001f);
            ResetSpritePose();
            clip.SampleAnimation(Animator.gameObject, time);
            CurrentFrame = frame;
        }

        public void ApplyFacing(bool facesRight)
        {
            if (Visual == null) return;
            var scale = Visual.localScale;
            scale.x = Mathf.Abs(scale.x) * (facesRight ? 1f : -1f);
            Visual.localScale = scale;
        }

        /// <summary>挂点原始位置（不含序列偏移）；缺挂点时回退碰撞体底边中点。</summary>
        public Vector3 AnchorBase(WindwardEffectAnchor anchor, int wallSide)
            => WindwardEffectAnchors.Resolve(Root.transform, anchor, wallSide, FallbackBounds, Vector2.zero, false);

        public Vector3 ResolvePosition(WindwardSpriteSequence sequence, string stateId, int frame, int wallSide, bool facesRight = true)
        {
            if (sequence == null) return Root.transform.position;
            var offset = WindwardEffectAnchors.OffsetFor(sequence, stateId, frame);
            if (!facesRight) offset.x = -offset.x;
            return WindwardEffectAnchors.Resolve(Root.transform, sequence.anchor, wallSide, FallbackBounds, offset, false);
        }

        public GameObject SpawnEffect(Scene scene, WindwardSpriteSequence sequence, string stateId, int frame, int wallSide, bool facesRight)
        {
            if (sequence == null || !sequence.HasFrames) return null;
            var go = new GameObject("工作台特效 " + sequence.anchor);
            go.hideFlags = HideFlags.DontSave;
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = ResolvePosition(sequence, stateId, frame, wallSide, facesRight);
            go.transform.localScale = new Vector3(facesRight ? -1f : 1f, 1f, 1f);
            var effect = go.AddComponent<WindwardTransientSprite>();
            effect.Initialize(sequence);
            return go;
        }
        #endregion
        #region 内部方法
        private Bounds FallbackBounds
        {
            get
            {
                if (Collider != null) return Collider.bounds;
                var center = Root.transform.position + new Vector3(0f, -.875f, 0f);
                return new Bounds(center, new Vector3(1f, 1.75f, 0f));
            }
        }

        private void StripGameplay()
        {
            // 按 RequireComponent 依赖顺序由外到内移除；用类型名匹配，避免编辑器程序集额外引用场景流程序集。
            RemoveByTypeName("WindwardMovementPresentation");
            RemoveByTypeName("WindwardFlagActor");
            RemoveByTypeName("PlayerSceneParticipant");
            RemoveByTypeName("PlayerController");
            RemoveByTypeName("EntityMotor2D", "EntitySensors2D", "EntityFacing2D");
            RemoveByTypeName("Entity2D");
            RemoveByTypeName("Rigidbody2D");
        }

        private void RemoveByTypeName(params string[] typeNames)
        {
            var components = Root.GetComponents<Component>();
            for (int i = components.Length - 1; i >= 0; i--)
            {
                var component = components[i];
                if (component == null) continue;
                string name = component.GetType().Name;
                for (int n = 0; n < typeNames.Length; n++)
                    if (string.Equals(name, typeNames[n], StringComparison.Ordinal))
                    {
                        UnityEngine.Object.DestroyImmediate(component);
                        break;
                    }
            }
        }

        private void Wire()
        {
            var view = Root.GetComponentInChildren<PlayerAnimationView>(true);
            Animator = view != null ? view.GetComponent<Animator>() : Root.GetComponentInChildren<Animator>(true);
            Sprite = view != null && view.Sprite != null ? view.Sprite : Root.GetComponentInChildren<SpriteRenderer>(true);
            Visual = view != null && view.VisualRoot != null ? view.VisualRoot : Animator != null ? Animator.transform.parent : Root.transform;
            Collider = Root.GetComponent<BoxCollider2D>();
            if (Animator == null) throw new InvalidOperationException("预览玩家缺少 Animator。");
            if (Sprite == null) throw new InvalidOperationException("预览玩家缺少 SpriteRenderer。");
            _override = new AnimatorOverrideController(Profile.Controller) { hideFlags = HideFlags.DontSave };
            var pairs = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            foreach (var slot in Profile.Slots)
            {
                if (slot == null || slot.Key == null) continue;
                _slots.Add(slot);
                if (slot.Clip != null) pairs.Add(new KeyValuePair<AnimationClip, AnimationClip>(slot.Key, slot.Clip));
            }
            _override.ApplyOverrides(pairs);
            Animator.runtimeAnimatorController = _override;
            Animator.applyRootMotion = false;
            Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            Animator.speed = 0f;
            // 编辑期不使用 Animator 自动推进；由 SampleAnimation 在精确帧时间采样，避免 Play 之外的时间累积。
            Animator.enabled = false;
            _spriteTransform = Sprite.transform;
            _spriteLocalPosition = _spriteTransform.localPosition;
            _spriteLocalRotation = _spriteTransform.localRotation;
            _spriteLocalScale = _spriteTransform.localScale;
        }

        private void ResetSpritePose()
        {
            if (_spriteTransform == null) return;
            _spriteTransform.localPosition = _spriteLocalPosition;
            _spriteTransform.localRotation = _spriteLocalRotation;
            _spriteTransform.localScale = _spriteLocalScale;
        }
        #endregion
    }

    /// <summary>工作台菜单与本任务证据入口；不修改场景。</summary>
    internal static class WindwardEffectWorkbenchPaths
    {
        public const string SchemePath = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardScheme.asset";
        public const string ProfilePath = "Assets/GameResource/Resources/Config/WindwardPlayer/MovementPresentation.asset";
    }
}
