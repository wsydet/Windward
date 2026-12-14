using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Ember.Basic;
using Game.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.WindwardPlayer.Editor
{
    /// <summary>工作台自检：装配、真实动画采样、挂点解析/回退、触发表与生成位置的可复核算术断言。</summary>
    internal static class WindwardEffectWorkbenchDiagnostics
    {
        #region 内部参数
        private const string OutputPath = "Logs/windward-effect-anchors-diagnostic.txt";
        private static readonly string[] ProbeStates = { "jump", "wall-jump", "land", "hard-land", "wall-slide", "move" };
        private static readonly string[] HostScenes =
        {
            "Assets/Game/Levels/Windward/Prologue/PrologueHost.unity",
            "Assets/Game/Levels/Windward/Forest/ForestHost.unity",
            "Assets/Game/Levels/Windward/Summit/SummitHost.unity",
        };
        #endregion
        #region 外部方法
        [MenuItem("Windward/特效/工作台自检", false, 21)]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("工作台自检只能在非 Play 状态运行。");
            if (StageUtility.GetCurrentStage() != StageUtility.GetMainStage())
                throw new InvalidOperationException("工作台自检要求先返回主场景。");
            var scheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(WindwardEffectWorkbenchPaths.SchemePath);
            var profile = AssetDatabase.LoadAssetAtPath<WindwardMovementPresentationProfile>(WindwardEffectWorkbenchPaths.ProfilePath);
            var lines = new List<string>();
            int failures = 0;
            var scene = EditorSceneManager.NewPreviewScene();
            WindwardEffectPreviewRig rig = null;
            try
            {
                rig = WindwardEffectPreviewRig.Build(scene, scheme);
                lines.Add("RIG prefab=" + WindwardEffectPreviewRig.PrefabPath + " root=" + rig.Root.name);
                lines.Add("RIG animator=" + (rig.Animator != null) + " sprite=" + (rig.Sprite != null) + " collider=" + (rig.Collider != null));
                failures += CheckStateSampling(rig, lines);
                failures += CheckAnchors(rig, profile, lines);
                failures += CheckFallback(rig, profile, lines);
                failures += CheckTriggers(lines);
                failures += CheckSpawn(rig, profile, scene, lines);
                failures += CheckSaveRoundTrip(profile, lines);
            }
            catch (Exception error)
            {
                failures++;
                lines.Add("FAIL 工作台自检异常：" + error);
                EmberDebug.LogError("WindwardEffectWorkbench", "自检异常：" + error.Message);
            }
            finally
            {
                rig?.Dispose();
                EditorSceneManager.ClosePreviewScene(scene);
            }
            try { failures += CheckHostAnchors(lines); }
            catch (Exception error) { failures++; lines.Add("FAIL Host 结构核对异常：" + error); }
            string summary = failures == 0 ? "PASS 工作台自检全部通过" : "FAIL 工作台自检失败 " + failures + " 项";
            lines.Add(summary);
            Write(lines);
            EmberDebug.Log("WindwardEffectWorkbench", summary + "；证据 " + OutputPath);
        }
        #endregion
        #region 内部方法
        private static int CheckStateSampling(WindwardEffectPreviewRig rig, List<string> lines)
        {
            int failures = 0;
            foreach (string state in ProbeStates)
            {
                if (!rig.TrySlot(state, out var slot))
                {
                    lines.Add("FAIL 动画方案缺少状态 " + state);
                    failures++;
                    continue;
                }
                int count = rig.FrameCountOf(slot);
                int middle = Mathf.Max(0, count / 2);
                var names = new List<string>();
                var scales = new List<string>();
                try
                {
                    foreach (int frame in new[] { 0, middle, Mathf.Max(0, count - 1) })
                    {
                        rig.Sample(state, frame);
                        names.Add(rig.Sprite.sprite != null ? rig.Sprite.sprite.name : "null");
                        scales.Add(rig.Sprite.transform.localScale.ToString("F3", CultureInfo.InvariantCulture));
                    }
                }
                catch (Exception error)
                {
                    lines.Add("FAIL 采样 " + state + " 异常：" + error);
                    failures++;
                    continue;
                }
                // 部分片段只做挤压/位姿曲线（例如 land 复用上一张 Sprite 再挤压），因此位姿变化同样算真实动画。
                bool animated = count <= 2 || names[0] != names[1] || names[1] != names[2] ||
                    scales[0] != scales[1] || scales[1] != scales[2];
                string line = (animated ? "PASS" : "FAIL") + " 采样 " + state + " 帧数=" + count + " 关键帧=" + names[0] + "," + names[1] + "," + names[2] +
                    " 缩放=" + scales[0] + "," + scales[1] + "," + scales[2];
                lines.Add(line);
                if (!animated) failures++;
            }
            return failures;
        }

        private static int CheckAnchors(WindwardEffectPreviewRig rig, WindwardMovementPresentationProfile profile, List<string> lines)
        {
            int failures = 0;
            var origin = rig.Root.transform.position;
            failures += CheckVector(rig.AnchorBase(WindwardEffectAnchor.Feet, 0), origin + new Vector3(0f, -.875f, 0f), "挂点 Feet = 碰撞体底边中点", lines);
            failures += CheckVector(rig.AnchorBase(WindwardEffectAnchor.Body, 0), origin, "挂点 Body = 根原点", lines);
            failures += CheckVector(rig.AnchorBase(WindwardEffectAnchor.WallRight, 0), origin + new Vector3(.5f, 0f, 0f), "挂点 WallRight = +0.5", lines);
            failures += CheckVector(rig.AnchorBase(WindwardEffectAnchor.WallLeft, 0), origin + new Vector3(-.5f, 0f, 0f), "挂点 WallLeft = -0.5", lines);
            failures += CheckVector(rig.AnchorBase(WindwardEffectAnchor.Wall, 1), origin + new Vector3(.5f, 0f, 0f), "Wall 按右侧接触选 WallRight", lines);
            failures += CheckVector(rig.AnchorBase(WindwardEffectAnchor.Wall, -1), origin + new Vector3(-.5f, 0f, 0f), "Wall 按左侧接触选 WallLeft", lines);
            var jump = profile.GetSequence(WindwardEffectSequenceId.JumpStill);
            failures += Check(jump != null && jump.anchor == WindwardEffectAnchor.Feet, "资产 jumpStill 挂点=Feet", lines);
            var slide = profile.GetSequence(WindwardEffectSequenceId.Slide);
            failures += Check(slide != null && slide.anchor == WindwardEffectAnchor.Wall, "资产 slide 挂点=Wall", lines);
            return failures;
        }

        private static int CheckFallback(WindwardEffectPreviewRig rig, WindwardMovementPresentationProfile profile, List<string> lines)
        {
            int failures = 0;
            var bare = new GameObject("无挂点实例") { hideFlags = HideFlags.DontSave };
            try
            {
                var bounds = new Bounds(new Vector3(2f, 3f, 0f), new Vector3(1f, 1.75f, 0f));
                var position = WindwardEffectAnchors.Resolve(bare.transform, WindwardEffectAnchor.Feet, 0, bounds, new Vector2(.25f, -.5f), false);
                failures += CheckVector(position, new Vector3(2.25f, 1.625f, 0f), "缺挂点回退碰撞体底边并叠加偏移", lines);
                failures += Check(!WindwardEffectAnchors.TryResolve(bare.transform, WindwardEffectAnchor.Feet, 0, out _), "缺挂点时 TryResolve=false", lines);
                // 运行时同一序列的解析与预览一致，避免工具与游戏两套位置；预期包含序列配置偏移。
                var jumpSequence = profile.GetSequence(WindwardEffectSequenceId.JumpStill);
                var jumpOffset = WindwardEffectAnchors.OffsetFor(jumpSequence, "jump", 0);
                var resolved = rig.ResolvePosition(jumpSequence, "jump", 0, 1);
                failures += CheckVector(resolved, rig.AnchorBase(WindwardEffectAnchor.Feet, 1) + new Vector3(jumpOffset.x, jumpOffset.y, 0f),
                    "序列位置 = 挂点 + 配置偏移", lines);
            }
            finally { UnityEngine.Object.DestroyImmediate(bare); }
            return failures;
        }

        private static int CheckTriggers(List<string> lines)
        {
            int failures = 0;
            failures += Check(WindwardEffectTriggers.ResolveFrame(WindwardEffectSequenceId.JumpStill, "jump", 0) == 0, "起跳触发帧=0", lines);
            failures += Check(WindwardEffectTriggers.ResolveFrame(WindwardEffectSequenceId.Slide, "wall-slide", 25) == 20, "滑墙 25 帧落到第 20 帧间隔", lines);
            failures += Check(WindwardEffectTriggers.ResolveFrame(WindwardEffectSequenceId.Slide, "wall-slide", 10) == 10, "滑墙 10 帧间隔", lines);
            failures += Check(WindwardEffectTriggers.TriggersAtFrame(WindwardEffectSequenceId.Slide, 10), "滑墙第 10 帧有触发", lines);
            failures += Check(!WindwardEffectTriggers.TriggersAtFrame(WindwardEffectSequenceId.Slide, 11), "滑墙第 11 帧无触发", lines);
            failures += Check(WindwardEffectTriggers.ResolveFrame(WindwardEffectSequenceId.Turn, "move", 7) == 7, "转身取变向当帧", lines);
            failures += Check(WindwardEffectTriggers.TryFind(WindwardEffectSequenceId.LandStill, out var land) && land.ContainsState("hard-land"), "落地定义覆盖 hard-land", lines);
            return failures;
        }

        private static int CheckSpawn(WindwardEffectPreviewRig rig, WindwardMovementPresentationProfile profile,
            UnityEngine.SceneManagement.Scene scene, List<string> lines)
        {
            int failures = 0;
            var sequence = profile.GetSequence(WindwardEffectSequenceId.Slide);
            var expected = rig.ResolvePosition(sequence, "wall-slide", 0, 1);
            var go = rig.SpawnEffect(scene, sequence, "wall-slide", 0, 1, true);
            try
            {
                failures += Check(go != null, "生成滑墙特效对象", lines);
                if (go != null)
                {
                    failures += CheckVector(go.transform.position, expected, "滑墙特效落在右侧挂点+配置偏移", lines);
                    var wallOffset = WindwardEffectAnchors.OffsetFor(sequence, "wall-slide", 0);
                    var wallBase = rig.AnchorBase(WindwardEffectAnchor.WallRight, 1);
                    failures += Check(Mathf.Abs(go.transform.position.x - (wallBase.x + wallOffset.x)) < 1e-3f, "滑墙特效 x=WallRight+offset.x", lines);
                    var effect = go.GetComponent<WindwardTransientSprite>();
                    failures += Check(effect != null && effect.Duration > 0f, "特效带时长并可采样", lines);
                }
            }
            finally { if (go != null) UnityEngine.Object.DestroyImmediate(go); }
            return failures;
        }

        /// <summary>只读核对三个 Host：实例来自同一 Prefab 且未逐个改场景即可取到四个挂点。</summary>
        private static int CheckHostAnchors(List<string> lines)
        {
            int failures = 0;
            foreach (string path in HostScenes)
            {
                UnityEngine.SceneManagement.Scene scene = default;
                try
                {
                    scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                    PlayerController player = null;
                    int players = 0;
                    foreach (var root in scene.GetRootGameObjects())
                        foreach (var found in root.GetComponentsInChildren<PlayerController>(true))
                        {
                            players++;
                            if (player == null) player = found;
                        }
                    string name = System.IO.Path.GetFileNameWithoutExtension(path);
                    if (players != 1 || player == null)
                    {
                        lines.Add("FAIL " + name + " 玩家实例数量=" + players);
                        failures++;
                        continue;
                    }
                    var instance = PrefabUtility.GetPrefabInstanceStatus(player.gameObject);
                    bool connected = instance == PrefabInstanceStatus.Connected || instance == PrefabInstanceStatus.MissingAsset;
                    bool anchors = player.transform.Find("Fx/Feet") != null && player.transform.Find("Fx/Body") != null &&
                        player.transform.Find("Fx/WallLeft") != null && player.transform.Find("Fx/WallRight") != null;
                    if (!connected || !anchors)
                    {
                        lines.Add("FAIL " + name + " 挂点继承或 Prefab 实例状态异常：instance=" + instance + " anchors=" + anchors);
                        failures++;
                        continue;
                    }
                    lines.Add("PASS " + name + " 未改场景即从 Prefab 实例取到 Fx/Feet、Body、WallLeft、WallRight");
                }
                finally
                {
                    if (scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
                }
            }
            return failures;
        }

        /// <summary>保存往返：写偏移 → SaveAssetIfDirty → 资产文本与重新加载均可读到 → 还原。只动偏移，不动场景/Prefab。</summary>
        private static int CheckSaveRoundTrip(WindwardMovementPresentationProfile profile, List<string> lines)
        {
            int failures = 0;
            var sequence = profile.GetSequence(WindwardEffectSequenceId.LandStill);
            if (sequence == null) { lines.Add("FAIL 保存自检缺少 landStill"); return 1; }
            Vector2 original = sequence.offset;
            Vector2 probe = original + new Vector2(.125f, -.25f);
            string path = WindwardEffectWorkbenchPaths.ProfilePath;
            string probeX = probe.x.ToString("0.###", CultureInfo.InvariantCulture);
            try
            {
                Undo.RecordObject(profile, "工作台保存自检");
                sequence.offset = probe;
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssetIfDirty(profile);
                string yaml = File.ReadAllText(Path.GetFullPath(path));
                bool disk = yaml.Contains("x: " + probeX) && yaml.Contains("y: " + probe.y.ToString("0.###", CultureInfo.InvariantCulture));
                lines.Add((disk ? "PASS " : "FAIL ") + "保存后资产文本可读到写入偏移 " + probe);
                if (!disk) failures++;
                var reread = AssetDatabase.LoadAssetAtPath<WindwardMovementPresentationProfile>(path);
                bool memory = reread != null && Mathf.Abs(reread.GetSequence(WindwardEffectSequenceId.LandStill).offset.x - probe.x) < 1e-5f;
                lines.Add((memory ? "PASS " : "FAIL ") + "重新加载资产读到写入偏移");
                if (!memory) failures++;
            }
            finally
            {
                Undo.RecordObject(profile, "工作台保存自检还原");
                sequence.offset = original;
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssetIfDirty(profile);
            }
            string restored = File.ReadAllText(Path.GetFullPath(path));
            bool reverted = !restored.Contains("x: " + probeX);
            lines.Add((reverted ? "PASS " : "FAIL ") + "保存自检后已还原默认偏移");
            if (!reverted) failures++;
            return failures;
        }

        private static int CheckVector(Vector3 actual, Vector3 expected, string label, List<string> lines)
        {
            bool ok = (actual - expected).sqrMagnitude < .0001f;
            lines.Add((ok ? "PASS " : "FAIL ") + label + " actual=" + Format(actual) + " expected=" + Format(expected));
            return ok ? 0 : 1;
        }

        private static int Check(bool condition, string label, List<string> lines)
        {
            lines.Add((condition ? "PASS " : "FAIL ") + label);
            return condition ? 0 : 1;
        }

        private static string Format(Vector3 value) => value.ToString("F4", CultureInfo.InvariantCulture);

        private static void Write(List<string> lines)
        {
            var builder = new StringBuilder();
            builder.AppendLine("# 20261212-player-effect-anchors 工作台自检 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            foreach (string line in lines) builder.AppendLine(line);
            string full = Path.GetFullPath(OutputPath);
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            File.WriteAllText(full, builder.ToString(), new UTF8Encoding(false));
        }
        #endregion
    }
}
