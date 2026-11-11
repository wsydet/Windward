#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Ember.UIExtension;
using Ember.UIExtension.Editor;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Game.WindwardStickers.Editor
{
    public static class WindwardS5PresentationSetup
    {
        private const string CONFIG = "Assets/GameResource/Resources/Config/WindwardStickers/FlagPresentation.asset";
        public static string WirePresentation()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS5PresentationSetup.WirePresentation");

            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Edit mode required.");
            if (AssetDatabase.LoadAssetAtPath<WindwardFlagPresentation>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(CONFIG)) != null) throw new InvalidOperationException("Already wired; inspect instead of replaying.");
            var data = ScriptableObject.CreateInstance<WindwardFlagPresentation>();
            data.putDown = Frames("putdown"); data.pickUp = Frames("pickup");
            data.flagIn = new AnimationCurve(new Keyframe(0,-1082.25f,0,0),new Keyframe(.41666666f,-117,701.99994f,701.99994f),new Keyframe(.6666667f,0,0,0),new Keyframe(1.8333334f,0,0,0));
            data.flagOut = new AnimationCurve(new Keyframe(0,0,0,0),new Keyframe(.16666667f,-117,-702,-702),new Keyframe(.6666667f,-1116,0,0));
            data.backIn = AnimationCurve.EaseInOut(0,0,.6666667f,1); data.backOut = AnimationCurve.EaseInOut(0,1,.6666667f,0);
            AssetDatabase.CreateAsset(data,CONFIG);
            string cursorPath = WindwardFlagEditorSetup.ROOT + "/Atlas/Cursor.png"; ImportSprite(cursorPath,100);
            var root = PrefabUtility.LoadPrefabContents(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardFlagEditorSetup.PAGE));
            try
            {
                var binding = root.GetComponent<EUIBinding>();
                var center = root.transform.Find("Animator/EUISafeArea/Center");
                var background = center.Find("Background").GetComponent<Image>();
                var go = new GameObject("Cursor",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
                go.layer = LayerMask.NameToLayer("UI"); var rect = (RectTransform)go.transform; rect.SetParent(center,false);rect.sizeDelta=new Vector2(64,64);
                var cursor = go.GetComponent<Image>();cursor.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(cursorPath));cursor.raycastTarget=false;
                using(var so=new SerializedObject(binding))
                {
                    var entries=so.FindProperty("bindings");
                    Append(entries,"Background",background.gameObject,typeof(Image)); Append(entries,"Cursor",go,typeof(Image));
                    so.FindProperty("fadeInTime").floatValue=0;so.FindProperty("fadeOutTime").floatValue=0;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                var validation=EUIBindingEditorUtility.ValidateBinding(binding);
                if(validation.HasError)throw new InvalidOperationException(string.Join(";",validation.Issues.Select(i=>i.Message)));
                PrefabUtility.SaveAsPrefabAsset(root,WindwardFlagEditorSetup.PAGE);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
            var saved=AssetDatabase.LoadAssetAtPath<GameObject>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(WindwardFlagEditorSetup.PAGE));
            if(!EUIBindingCodeGenUtility.TryRegenerateCode(saved.GetComponent<EUIBinding>(),out var error))throw new InvalidOperationException(error);
            AssetDatabase.SaveAssets();return "Original frames and curves wired; existing EUI appended two bindings and regenerated.";
        }
        private static Sprite[] Frames(string name)
        {
            var result=AssetDatabase.LoadAllAssetsAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Player/Windward/Sheets/"+name+".png")).OfType<Sprite>().OrderBy(s=>s.name,StringComparer.Ordinal).ToArray();
            if(result.Length!=9)throw new InvalidOperationException(name+" requires nine existing S1 slices, got "+result.Length);return result;
        }
        private static void Append(SerializedProperty entries,string name,GameObject go,Type type)
        {
            for(int i=0;i<entries.arraySize;i++)if(entries.GetArrayElementAtIndex(i).FindPropertyRelative("Name").stringValue==name)throw new InvalidOperationException("Binding already exists: "+name);
            entries.arraySize++;var p=entries.GetArrayElementAtIndex(entries.arraySize-1);
            p.FindPropertyRelative("Name").stringValue=name;p.FindPropertyRelative("GameObject").objectReferenceValue=go;
            p.FindPropertyRelative("Type").intValue=(int)EUIBinding.WidgetTypes.Extension;
            p.FindPropertyRelative("ClassName").stringValue=type.FullName;p.FindPropertyRelative("IsFramework").boolValue=false;
        }
        private static void ImportSprite(string path,float ppu)
        {
            AssetDatabase.ImportAsset(path);var i=(TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));
            i.textureType=TextureImporterType.Sprite;i.spriteImportMode=SpriteImportMode.Single;i.spritePixelsPerUnit=ppu;
            i.filterMode=FilterMode.Point;i.textureCompression=TextureImporterCompression.Uncompressed;i.mipmapEnabled=false;i.SaveAndReimport();
        }
        public static string AssembleForest()
        {
            global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Require("WindwardS5PresentationSetup.AssembleForest");

            if(EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)throw new InvalidOperationException("Saved edit scene required.");
            var plan=JObject.Parse(File.ReadAllText("Migration/Mountain/s5-presentation-assembly-plan.json"));
            string previous=EditorSceneManager.GetActiveScene().path;
            var scene=EditorSceneManager.OpenScene("Assets/Game/Levels/Windward/forest.unity");
            try
            {
                var existing=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardStickerPickup>(true)).ToArray();
                if(existing.Length!=0)throw new InvalidOperationException("Forest pickups already exist; inspect partial state, do not recreate.");
                var catalog=AssetDatabase.LoadAssetAtPath<WindwardStickerCatalog>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve("Assets/GameResource/Resources/Config/WindwardStickers/Content.asset"));catalog.Validate();
                foreach(var p in plan["pickups"])
                {
                    string id=(string)p["id"],path=(string)p["image"];ImportSprite(path,16);
                    if(!catalog.TryResolve(id,out var level,out var type,out var position)||level!="forest"||type!=(int)p["typeId"])throw new InvalidOperationException("Catalog mismatch: "+id);
                    var go=new GameObject(id);go.transform.position=position;
                    var renderer=go.AddComponent<SpriteRenderer>();renderer.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));renderer.sortingOrder=20;
                    var area=go.AddComponent<BoxCollider2D>();area.isTrigger=true;area.size=new Vector2((float)p["trigger"]["x"],(float)p["trigger"]["y"]);area.offset=new Vector2((float)p["offset"]["x"],(float)p["offset"]["y"]);
                    var pickup=go.AddComponent<WindwardStickerPickup>();using(var so=new SerializedObject(pickup))
                    {so.FindProperty("_catalog").objectReferenceValue=catalog;so.FindProperty("_pickupId").stringValue=id;so.FindProperty("_visual").objectReferenceValue=renderer;so.ApplyModifiedPropertiesWithoutUndo();}
                }
                EditorSceneManager.SaveScene(scene);return "Assembled ten forest pickups at catalog world origins; original scene content retained.";
            }
            finally{EditorSceneManager.OpenScene(previous);}
        }
    }
}
#endif
