#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ember.UI;
using Ember.UIExtension;
using Ember.UIExtension.Editor;
using Game.Input;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.WindwardStickers.Editor
{
    public static class WindwardFlagEditorSetup
    {
        public const string ROOT = "Assets/GameResource/Resources/UI/Module/WindwardStickers";
        public const string PAGE = ROOT + "/Prefabs/EUIWindwardFlagPanel.prefab";
        public const string ITEM = ROOT + "/Prefabs/EUIWindwardStickerItem.prefab";
        public static string Build()
        {
            if (File.Exists(PAGE) || File.Exists(ITEM)) throw new InvalidOperationException("Existing assets must be inspected and resumed explicitly.");
            var pageRequest = new EUICreationRequest { PrefabName = "EUIWindwardFlagPanel", ClassName = "EUIWindwardFlagPage",
                PageName = "WindwardFlag", ClassPath = "Module/WindwardStickers", Role = EUIBindingRole.Page,
                PageType = PageType.Overlay, UseUIUpdate = true, UseMask = false, ClickMaskToClose = false,
                FadeInTime = .15f, FadeOutTime = .15f };
            var itemRequest = new EUICreationRequest { PrefabName = "EUIWindwardStickerItem", ClassName = "EUIWindwardStickerItem",
                ClassPath = "Module/WindwardStickers", Role = EUIBindingRole.Item };
            foreach (var request in new[] { pageRequest, itemRequest })
                if (!EUICreationService.TryBuildPlan(request, out _, out var preflight)) throw new InvalidOperationException(preflight.Error);
            foreach (string file in new[] { "Atlas", "StaticTexture", "DynamicTexture" }
                .SelectMany(category => Directory.GetFiles(ROOT + "/" + category, "*.png")))
            {
                string path = file.Replace('\\', '/'); AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
                importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
                importer.filterMode = FilterMode.Point; importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false; importer.SaveAndReimport();
            }
            var plan = JObject.Parse(File.ReadAllText("Migration/Mountain/s5-flag-editor-plan.json"));
            const string layoutPath = "Assets/GameResource/Resources/Config/WindwardStickers/FlagLayout.asset";
            if (File.Exists(layoutPath)) throw new InvalidOperationException("Layout exists.");
            var layout = ScriptableObject.CreateInstance<WindwardFlagLayout>();
            using (var so = new SerializedObject(layout))
            {
                so.FindProperty("_canvasSize").vector2Value = new Vector2(1919, 1080);
                so.FindProperty("_background").objectReferenceValue = Sprite("back");
                so.FindProperty("_flag").objectReferenceValue = Sprite("Flag-big");
                var blocks = so.FindProperty("_blocked"); blocks.arraySize = plan["blockedRects"].Count();
                for (int i = 0; i < blocks.arraySize; i++) { var r = plan["blockedRects"][i]; blocks.GetArrayElementAtIndex(i).rectValue = new Rect((float)r["x"], (float)r["y"], (float)r["width"], (float)r["height"]); }
                var defs = so.FindProperty("_definitions"); defs.arraySize = plan["definitions"].Count();
                for (int i = 0; i < defs.arraySize; i++)
                {
                    var d = plan["definitions"][i]; int id = (int)d["id"]; var p = defs.GetArrayElementAtIndex(i);
                    p.FindPropertyRelative("id").intValue = id;
                    p.FindPropertyRelative("little").objectReferenceValue = Sprite(id + "-little");
                    p.FindPropertyRelative("big").objectReferenceValue = Sprite(id + "-big");
                    p.FindPropertyRelative("littleSize").vector2Value = new Vector2((float)d["littleX"], (float)d["littleY"]);
                    p.FindPropertyRelative("bigSize").vector2Value = new Vector2((float)d["bigX"], (float)d["bigY"]);
                }
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            AssetDatabase.CreateAsset(layout, layoutPath);
            // An independent, owned UI service: no changes to the signed gameplay asset/maps/bindings.
            var actions = ScriptableObject.CreateInstance<InputActionAsset>();
            var map = actions.AddActionMap("FlagEditor");
            map.AddAction("Edit", InputActionType.Button, "<Keyboard>/e");
            map.AddAction("Confirm", InputActionType.Button, "<Keyboard>/enter");
            map.AddAction("Cancel", InputActionType.Button, "<Keyboard>/escape");
            var move = map.AddAction("Navigate", InputActionType.Value, expectedControlLayout: "Vector2");
            move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            const string inputPath = "Assets/GameResource/Resources/Config/WindwardStickers/FlagEditor.inputactions";
            File.WriteAllText(inputPath, actions.ToJson()); UnityEngine.Object.DestroyImmediate(actions); AssetDatabase.ImportAsset(inputPath);
            var config = ScriptableObject.CreateInstance<GameInputConfig>();
            config.Configure(AssetDatabase.LoadAssetAtPath<InputActionAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(inputPath)), new GameInputChannelConfig("flag-editor", "FlagEditor", true));
            AssetDatabase.CreateAsset(config, "Assets/GameResource/Resources/Config/WindwardStickers/FlagInput.asset");
            foreach (var request in new[] { pageRequest, itemRequest })
            { var result = EUICreationService.Create(request); if (!result.Success) throw new InvalidOperationException(result.Error + result.BuildAffectedAssetsSummary()); }
            Assemble(PAGE, true); Assemble(ITEM, false); AssetDatabase.SaveAssets();
            return "Created through EUICreationService; saved, validated and regenerated both bindings.";
        }
        private static Sprite Sprite(string name)
        {
            string category = name == "Cursor" ? "Atlas" :
                name == "back" || name == "Flag-big" ? "StaticTexture" : "DynamicTexture";
            return AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(ROOT + "/" + category + "/" + name + ".png"));
        }
        private static RectTransform Rect(string name, Transform parent, Vector2 size, Vector2 pos = default)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.layer = LayerMask.NameToLayer("UI");
            var rect = (RectTransform)go.transform; rect.SetParent(parent, false); rect.sizeDelta = size; rect.anchoredPosition = pos; return rect;
        }
        private static void Assemble(string path, bool page)
        {
            var root = PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
            try
            {
                var entries = new List<EUIBindingEntrySnapshot>();
                Action<Component, string> bind = (component, name) => entries.Add(new EUIBindingEntrySnapshot { Name = name,
                    GameObjectPath = AnimationUtility.CalculateTransformPath(component.transform, root.transform),
                    WidgetType = EUIBinding.WidgetTypes.Extension, ClassName = component.GetType().FullName });
                if (page)
                {
                    var center = root.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(r => r.name == "Center") ?? (RectTransform)root.transform;
                    var back = Rect("Background", center, new Vector2(1919, 1080)).gameObject.AddComponent<Image>(); back.sprite = Sprite("back"); back.raycastTarget = false;
                    var flag = Rect("FlagSurface", center, new Vector2(1919, 1080)); flag.gameObject.AddComponent<Image>().sprite = Sprite("Flag-big"); bind(flag, "FlagSurface");
                    var placed = Rect("Placed", flag, new Vector2(1919, 1080)); bind(placed, "PlacedRoot");
                    var preview = Rect("Preview", flag, new Vector2(240, 240)).gameObject.AddComponent<Image>(); preview.raycastTarget = false; bind(preview, "Preview");
                    var bag = Rect("Bag", center, new Vector2(1400, 160), new Vector2(-398, -339)); bind(bag, "BagRoot");
                    var text = Rect("Hint", center, new Vector2(1600, 100), new Vector2(0, 460)).gameObject.AddComponent<TextMeshProUGUI>();
                    text.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Packages/com.ember/SharedAssets/Fonts/NotoSerifSC/NovelSerif SDF.asset"));
                    text.fontSize = 26; text.alignment = TextAlignmentOptions.Center; text.raycastTarget = false; bind(text, "Hint");
                }
                else { var icon = Rect("Icon", root.transform, new Vector2(96, 96)).gameObject.AddComponent<Image>(); icon.raycastTarget = false; bind(icon, "Icon"); }
                var binding = root.GetComponent<EUIBinding>(); EUIBindingEditorUtility.SetBindings(binding, entries);
                var validation = EUIBindingEditorUtility.ValidateBinding(binding);
                if (validation.HasError) throw new InvalidOperationException(string.Join("\n", validation.Issues.Select(i => i.Message)));
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            var saved = AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
            if (!EUIBindingCodeGenUtility.TryRegenerateCode(saved.GetComponent<EUIBinding>(), out var error)) throw new InvalidOperationException(error);
        }
    }
}
#endif
