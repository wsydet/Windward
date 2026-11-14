using System;
using System.Linq;
using Game.SceneFlow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Explicit, one-time local setup. Source values: post-processing-replication-20261114/evidence.json.</summary>
    public static class WindwardPostProcessingSetup
    {
        public const string Root = "Assets/GameResource/Windward/Rendering/PostProcessing";
        public static void CreateBaselines()
        {
            RequireIdle();
            string[] chapters = { "Prologue", "Forest", "Summit" };
            if (chapters.Any(c => AssetDatabase.LoadMainAssetAtPath(Root + "/" + c + "PostProcess.asset") != null))
                throw new InvalidOperationException("Baseline assets already exist; calibrate them explicitly instead of overwriting.");
            float[] threshold = { .7f, .72f, .74f }, intensity = { .43f, .45f, .37f }, scatter = { .7f, .32f, .31f };
            float[] dirt = { 3.73f, 2.83f, 2.38f }, exposure = { .2f, .59f, .34f }, contrast = { -1, -4, 2 };
            float[] hue = { 1, 1, 0 }, saturation = { 4, 5, 2 }, vignette = { .4f, .38f, .44f }, smooth = { .16f, .17f, .19f }, chromatic = { .05f, .03f, 0 };
            Color[] tint = { new(.9811321f,.9138348f,.44891423f,1), new(.6625705f,.8773585f,.39315593f,1), new(.93333334f,.61435926f,.2705882f,1) };
            Color[] shade = { new(.21698111f,.12505701f,.046057317f,1), new(.11764706f,.18039216f,.121427335f,1), new(.1509434f,.070487715f,.13265799f,1) };
            for (int i = 0; i < chapters.Length; i++)
            {
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Textures/lensDirt" + (i == 0 ? "7" : "8") + ".png");
                if (texture == null) throw new InvalidOperationException("Missing source lens dirt texture.");
                var profile = ScriptableObject.CreateInstance<VolumeProfile>();
                profile.name = chapters[i] + "PostProcess";
                var b = profile.Add<Bloom>(true);
                b.threshold.value=threshold[i]; b.intensity.value=intensity[i]; b.scatter.value=scatter[i];
                b.clamp.value=i==0?65472.28f:65472; b.tint.value=tint[i]; b.highQualityFiltering.value=false;
                // URP 17 candidate baseline, NOT a conversion of the old skipIterations=2.
                b.downscale.value=BloomDownscaleMode.Half; b.filter.value=BloomFilterMode.Gaussian; b.maxIterations.value=6;
                b.dirtTexture.value=texture; b.dirtIntensity.value=dirt[i];
                var c = profile.Add<ColorAdjustments>(true);
                c.postExposure.value=exposure[i]; c.contrast.value=contrast[i]; c.hueShift.value=hue[i]; c.saturation.value=saturation[i];
                c.colorFilter.value=Color.white; // Source override=false; explicit white isolates inherited defaults.
                var v = profile.Add<Vignette>(true);
                v.color.value=shade[i]; v.intensity.value=vignette[i]; v.smoothness.value=smooth[i]; v.center.value=new Vector2(.5f,.5f); v.rounded.value=false;
                profile.Add<ChromaticAberration>(true).intensity.value=chromatic[i];
                profile.Add<Tonemapping>(true).mode.value=i==0?TonemappingMode.None:TonemappingMode.Neutral;
                // Active neutral overrides prevent both the scene sample and RP default from leaking effects.
                profile.Add<DepthOfField>(true).mode.value=DepthOfFieldMode.Off;
                profile.Add<MotionBlur>(true).intensity.value=0;
                profile.Add<FilmGrain>(true).intensity.value=0;
                profile.Add<LensDistortion>(true).intensity.value=0;
                profile.Add<PaniniProjection>(true).distance.value=0;
                profile.Add<ScreenSpaceLensFlare>(true).intensity.value=0;
                profile.Add<ColorLookup>(true).contribution.value=0;
                profile.Add<WhiteBalance>(true);
                profile.Add<SplitToning>(true);
                profile.Add<ChannelMixer>(true);
                profile.Add<LiftGammaGain>(true);
                profile.Add<ShadowsMidtonesHighlights>(true);
                profile.Add<ColorCurves>(true);
                AssetDatabase.CreateAsset(profile,Root+"/"+profile.name+".asset");
                foreach (var component in profile.components) { component.name=component.GetType().Name; AssetDatabase.AddObjectToAsset(component,profile); }
                EditorUtility.SetDirty(profile);
            }
            AssetDatabase.SaveAssets();
        }
        private static void RequireIdle()
        {
            if (Application.dataPath != "C:/Users/wuyu/My/Windward/Assets" || EditorApplication.isPlayingOrWillChangePlaymode ||
                EditorApplication.isCompiling || EditorApplication.isUpdating || EditorUtility.scriptCompilationFailed)
                throw new InvalidOperationException("Requires compiled, idle Windward in Edit mode.");
        }
        public static string Wire(string chapter)
        {
            RequireIdle();
            if (chapter != "Prologue" && chapter != "Forest" && chapter != "Summit") throw new ArgumentException(nameof(chapter));
            var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(Root+"/"+chapter+"PostProcess.asset");
            if (profile == null) throw new InvalidOperationException("Missing chapter profile.");
            string path="Assets/Game/Levels/Windward/"+chapter+"/"+chapter+"Host.unity";
            var scene=SceneManager.GetSceneByPath(path);
            bool opened=!scene.IsValid() || !scene.isLoaded;
            if (!opened && scene.isDirty) throw new InvalidOperationException("Preserve the unsaved Host scene.");
            try
            {
                if (opened) scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                var scope=GameSceneScope.Require(scene);
                if (scope.GetComponent<WindwardPostProcessingParticipant>() != null) throw new InvalidOperationException("Host already wired.");
                var participant=scope.gameObject.AddComponent<WindwardPostProcessingParticipant>();
                using (var p=new SerializedObject(participant)) { p.FindProperty("_profile").objectReferenceValue=profile; p.ApplyModifiedPropertiesWithoutUndo(); }
                using (var s=new SerializedObject(scope))
                {
                    var list=s.FindProperty("_participants");
                    int after=-1;
                    for(int i=0;i<list.arraySize;i++) if(list.GetArrayElementAtIndex(i).objectReferenceValue is WindwardRoomChapterParticipant) after=i;
                    if(after<0)throw new InvalidOperationException("Missing chapter preparation participant.");
                    list.InsertArrayElementAtIndex(after+1);list.GetArrayElementAtIndex(after+1).objectReferenceValue=participant;
                    s.ApplyModifiedPropertiesWithoutUndo();
                }
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Host save failed.");
                return path;
            }
            finally { if(opened && scene.IsValid())EditorSceneManager.CloseScene(scene,true); }
        }
    }
}
