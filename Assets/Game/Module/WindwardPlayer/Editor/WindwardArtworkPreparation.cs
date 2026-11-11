using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.Core.Editor;
using Game.Player;
using Game.Player.Editor;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace Game.WindwardPlayer.Editor
{
    /// <summary>新项目原图切片与基础动作候选；不改模板方案或旧工程。</summary>
    public static class WindwardArtworkPreparation
    {
        #region 内部参数
        private const string ROOT = "Assets/GameResource/Player/Windward";
        private const string SCHEME = "Assets/GameResource/Resources/Config/WindwardPlayer/WindwardScheme.asset";
        private static readonly string[] Sheets = { "idle-wind 1", "run-5", "jump6", "flag", "flag-sky", "grab-face2wall", "grab", "putdown", "pickup", "death 1", "rebirth" };
        private static readonly int[] Widths = { 32, 32, 32, 42, 42, 42, 42, 42, 42, 40, 40 };
        #endregion

        // --------------------------------------------------------

        #region 内部方法
        private static void Require()
        {
            string reason = EmberProjectSetup.GetTemplateSkillExecutionBlockReason("ember-platformer-replace-animation");
            if (!string.IsNullOrEmpty(reason)) throw new InvalidOperationException(reason);
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play before preparing artwork.");
        }

        private static Sprite[] ImportSheet(string name, int width)
        {
            string path = ROOT + "/Sheets/" + name + ".png";
            if (!File.Exists(path))
                File.Copy("Migration/Mountain/Sources/Assets/Art/temp/" + name + ".png", path);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = 10;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true;
            importer.GetSourceTextureWidthAndHeight(out int textureWidth, out int height);
            if (textureWidth % width != 0) throw new InvalidDataException("Non-integral frame width: " + path);
            var factories = new SpriteDataProviderFactories();
            factories.Init();
            var provider = factories.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var old = provider.GetSpriteRects().ToDictionary(r => r.name);
            var rects = new SpriteRect[textureWidth / width];
            for (int i = 0; i < rects.Length; i++)
            {
                string frameName = name + "_" + i.ToString("D2");
                rects[i] = new SpriteRect
                {
                    name = frameName, rect = new Rect(i * width, 0, width, height),
                    alignment = SpriteAlignment.Custom,
                    // Candidate visual anchor, audited in the new player before A18 sign-off.
                    pivot = new Vector2(.5f, .5f),
                    spriteID = old.TryGetValue(frameName, out var existing) ? existing.spriteID : GUID.Generate()
                };
            }
            provider.SetSpriteRects(rects);
            var pairs = new List<SpriteNameFileIdPair>();
            foreach (var rect in rects)
            {
                var pair = new SpriteNameFileIdPair { name = rect.name };
                pair.SetFileGUID(rect.spriteID); pairs.Add(pair);
            }
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(pairs);
            provider.Apply();
            importer.SaveAndReimport();
            var sprites = AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path)).OfType<Sprite>().OrderBy(s => s.rect.x).ToArray();
            if (sprites.Length != rects.Length || sprites.Any(s => s.pixelsPerUnit != 10 || s.rect.width != width))
                throw new InvalidOperationException("Imported slicing mismatch: " + path);
            return sprites;
        }

        private static AnimationClip Clip(string name, Sprite[] sprites, int first, int count, float fps, bool loop)
        {
            string path = ROOT + "/Animations/" + name + ".anim";
            if (File.Exists(path)) throw new InvalidOperationException("Existing animation retained: " + path);
            var clip = new AnimationClip { name = name, frameRate = fps };
            var keys = new ObjectReferenceKeyframe[count];
            for (int i = 0; i < count; i++) keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprites[first + i] };
            AnimationUtility.SetObjectReferenceCurve(clip, new EditorCurveBinding { path = "Sprite", type = typeof(SpriteRenderer), propertyName = "m_Sprite" }, keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }
        #endregion

        // --------------------------------------------------------

        #region 外部方法
        public static string Prepare()
        {
            Require();
            if (Directory.Exists(ROOT + "/Animations") && Directory.GetFiles(ROOT + "/Animations", "*.anim").Length > 0)
                throw new InvalidOperationException("Preparation already exists; inspect before changing it.");
            Directory.CreateDirectory(ROOT + "/Sheets"); Directory.CreateDirectory(ROOT + "/Animations");
            AssetDatabase.Refresh();
            var sheets = new Dictionary<string, Sprite[]>();
            for (int i = 0; i < Sheets.Length; i++) sheets.Add(Sheets[i], ImportSheet(Sheets[i], Widths[i]));
            var idle = Clip("WindwardIdle", sheets["idle-wind 1"], 0, 9, 10, true);
            var run = Clip("WindwardRun", sheets["run-5"], 0, 7, 60f / 7, true);
            var rise = Clip("WindwardRise", sheets["jump6"], 0, 4, 12, false);
            var fall = Clip("WindwardFall", sheets["jump6"], 4, 4, 12, false);
            var wall = Clip("WindwardWall", sheets["grab-face2wall"], 0, 3, 10, true);
            var scheme = AssetDatabase.LoadAssetAtPath<PlayerScheme>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(SCHEME));
            Undo.RecordObject(scheme.Animation, "Bind Windward basic animation candidates");
            using (var serialized = new SerializedObject(scheme.Animation))
            {
                var slots = serialized.FindProperty("_slots");
                for (int i = 0; i < slots.arraySize; i++)
                {
                    var slot = slots.GetArrayElementAtIndex(i);
                    string id = slot.FindPropertyRelative("_nodeId").stringValue;
                    AnimationClip replacement = id switch
                    {
                        "basic-drive" or "ground" or "idle" => idle,
                        "move" or "accelerate" or "decelerate" => run,
                        "jump" or "wall-jump" => rise,
                        "air" or "fall" => fall,
                        "wall-slide" => wall,
                        _ => null
                    };
                    if (replacement != null) slot.FindPropertyRelative("_clip").objectReferenceValue = replacement;
                }
                serialized.ApplyModifiedProperties();
            }
            PlayerSchemeWorkflow.Validate(scheme); PlayerSchemeWorkflow.Save(scheme);
            var report = new List<string> { "Candidate slicing only; A18 visual and runtime approval pending." };
            foreach (var sheet in sheets)
                foreach (var sprite in sheet.Value)
                {
                    AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprite, out string guid, out long id);
                    report.Add($"{sprite.name}\t{sprite.rect}\t{sprite.pivot}\t{sprite.pixelsPerUnit}\t{guid}\t{id}");
                }
            Directory.CreateDirectory("docs/implementation/evidence");
            File.WriteAllLines("docs/implementation/evidence/s1-sprite-map.tsv", report);
            return $"Imported {sheets.Count} sheets, {sheets.Sum(s => s.Value.Length)} sprites; five basic clips validated. Runtime visual verification pending.";
        }
        #endregion
    }
}
