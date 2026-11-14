#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Ember.Camera;
using Ember.Core;
using Game.Entity;
using Game.Player;
using Game.SceneFlow;
using Game.WindwardStickers;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.WindwardFlow
{
    /// <summary>Opt-in, short rendering/lifecycle checks in the existing isolated authoring trial.</summary>
    public sealed class WindwardPostProcessingValidation : MonoBehaviour
    {
        private readonly List<object> _checks = new(), _frames = new();
        private readonly List<string> _errors = new();
        private string _output, _mode;
        private bool _observing;
        private Volume _watchedVolume;
        private float _watchedBloom;
        private static string StorageRoot => SessionState.GetString("Game.Player.Development."+Application.dataPath+".Root", "");
        private bool _watchPersistence;
        private int _persistenceFrames;
        private Camera Main => EmberCameraManager.Instance.MainCamera;
        private WindwardFlowModule Flow => WindwardFlowModule.Instance;
        private static WindwardPostProcessingParticipant Filter => FindFirstObjectByType<WindwardPostProcessingParticipant>();
        private static WindwardRoomChapterParticipant Chapter => FindFirstObjectByType<WindwardRoomChapterParticipant>();
        private static WindwardLevel Level(string chapter) => AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/Chapters/" + chapter + "Chapter.asset");
        public string Status { get; private set; }
        private void Check(bool ok, string label, object detail = null)
        {
            _checks.Add(new { ok, label, detail });
            if (!ok) throw new InvalidOperationException(label);
        }
        private async UniTask Wait(Func<bool> condition, string label, float seconds = 20)
        {
            double end = Time.realtimeSinceStartupAsDouble + seconds;
            while (!condition())
            {
                if (Time.realtimeSinceStartupAsDouble > end) throw new TimeoutException(label + ": " + Flow.LastError);
                await UniTask.NextFrame(this.GetCancellationTokenOnDestroy());
            }
        }
        private void Log(string text, string stack, LogType type)
        { if (type is LogType.Error or LogType.Exception or LogType.Assert) _errors.Add(text + "\n" + stack); }
        private void EndCamera(ScriptableRenderContext context, Camera camera)
        {
            if (!_observing || !EmberCameraManager.IsValid || camera != Main) return;
            var stack = VolumeManager.instance.stack;
            var b = stack.GetComponent<Bloom>();
            var c = stack.GetComponent<ColorAdjustments>();
            var v = stack.GetComponent<Vignette>();
            var tone = stack.GetComponent<Tonemapping>();
            var ca = stack.GetComponent<ChromaticAberration>();
            if (_frames.Count < 400) _frames.Add(new { frame=Time.frameCount, camera=camera.name, bloom=b.intensity.value, threshold=b.threshold.value,
                scatter=b.scatter.value, dirt=b.dirtTexture.value!=null?b.dirtTexture.value.name:null, dirtIntensity=b.dirtIntensity.value, exposure=c.postExposure.value,
                vignette=v.intensity.value, tone=tone.mode.value.ToString(), chromatic=ca.intensity.value });
            if (_watchPersistence)
            {
                _persistenceFrames++;
                var active = Filter?.ActiveVolume;
                if (active == null || !active.isActiveAndEnabled || active != _watchedVolume || Math.Abs(b.intensity.value-_watchedBloom)>.0001f)
                    _errors.Add("Forest filter changed during death/recovery at rendered frame " + Time.frameCount);
            }
        }
        public void Begin(string mode)
        {
            if (Status != null || (mode != "forest" && mode != "three" && mode != "ui" && mode != "calibration")) throw new InvalidOperationException("Choose one explicit validation phase.");
            if (!Application.isPlaying || string.IsNullOrEmpty(StorageRoot) || !Path.GetFullPath(StorageRoot).StartsWith(Path.GetFullPath("Library/PlayerFormalAcceptance")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Validation requires the existing isolated authoring trial.");
            _mode=mode;
            _output="docs/implementation/post-processing-replication-20261114/"+mode+"-"+DateTime.Now.ToString("HHmmss");
            if(mode=="calibration")_output="docs/implementation/post-processing-replication-20261114/calibration-v2/run-"+DateTime.Now.ToString("HHmmss");
            Directory.CreateDirectory(_output);
            Status="running";
            Run().Forget();
        }
        private async UniTask Run()
        {
            string failure=null;
            bool oldBackground=Application.runInBackground;
            int oldFps=Application.targetFrameRate;
            try
            {
                Application.runInBackground=true; Application.targetFrameRate=60;
                Application.logMessageReceived+=Log;
                RenderPipelineManager.endCameraRendering+=EndCamera; _observing=true;
                Check(PlayerModule.Instance.Controller!=null && Flow.Active!=null,"isolated product session is running");
                Check(Main.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing,"real Ember MainCamera runs post-processing");
                var ui=Main.GetComponent<UniversalAdditionalCameraData>().cameraStack.Single();
                Check(ui.name=="UICamera" && !ui.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing,"UI remains on the existing Overlay without post-processing");
                if (_mode=="forest") await Forest(); else if(_mode=="ui") await FinishForestUI(); else if(_mode=="calibration") await Calibrated(); else await Three();
                Check(_errors.Count==0,"no runtime errors during selected checks",_errors.ToArray());
                Status="passed";
            }
            catch(Exception error) { failure=error.ToString(); Status="failed"; }
            finally
            {
                _watchPersistence=false; _observing=false;
                RenderPipelineManager.endCameraRendering-=EndCamera;
                Application.logMessageReceived-=Log;
                Application.runInBackground=oldBackground; Application.targetFrameRate=oldFps;
                File.WriteAllText(_output+"/report.json",Newtonsoft.Json.JsonConvert.SerializeObject(new {status=Status,failure,checks=_checks,frames=_frames,errors=_errors,
                    storage=StorageRoot, frameSize=new[]{Screen.width,Screen.height},quality=QualitySettings.names[QualitySettings.GetQualityLevel()],
                    colorSpace=QualitySettings.activeColorSpace.ToString(), runtimeMvid=typeof(WindwardPostProcessingParticipant).Assembly.ManifestModule.ModuleVersionId.ToString()},Newtonsoft.Json.Formatting.Indented));
            }
        }
        private async UniTask<Texture2D> Capture(string name)
        {
            await UniTask.WaitForEndOfFrame(this);
            var texture=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(_output+"/"+name+".png",texture.EncodeToPNG());
            return texture;
        }
        private async UniTask PresentationReady()
        {
            // Product Completion can precede the independently owned Loading reveal.
            await Wait(()=>!Flow.IsTransitioning && !Flow.EntryLoadingHeld &&
                !FindObjectsByType<Ember.UIExtension.EUITransitionBlock>(FindObjectsSortMode.None).Any(b=>b.HasActiveBlocks),"Loading reveal finished",15);
            await UniTask.Delay(200,ignoreTimeScale:true);
        }
        private void StackMatches(string chapter)
        {
            var stack=VolumeManager.instance.stack;
            var p=Filter;
            Check(p!=null && p.Profile.name==chapter+"PostProcess" && p.ActiveVolume.isActiveAndEnabled,"unique committed "+chapter+" filter");
            var volumes=FindObjectsByType<Volume>(FindObjectsSortMode.None).Where(v=>v.isActiveAndEnabled && v.weight>0 && v.priority>=100).ToArray();
            Check(volumes.Length==1 && volumes[0]==p.ActiveVolume,"only one chapter Volume is active",volumes.Select(v=>v.name).ToArray());
            p.Profile.TryGet<Bloom>(out var b); p.Profile.TryGet<ColorAdjustments>(out var c); p.Profile.TryGet<Vignette>(out var v);
            Check(Math.Abs(stack.GetComponent<Bloom>().intensity.value-b.intensity.value)<.0001f &&
                stack.GetComponent<Bloom>().dirtTexture.value==b.dirtTexture.value && Math.Abs(stack.GetComponent<ColorAdjustments>().postExposure.value-c.postExposure.value)<.0001f &&
                Math.Abs(stack.GetComponent<Vignette>().intensity.value-v.intensity.value)<.0001f,"rendered stack consumes chapter values and texture");
            Check(stack.GetComponent<Tonemapping>().mode.value==(chapter=="Prologue"?TonemappingMode.None:TonemappingMode.Neutral),chapter+" explicit tonemapping");
            Check(Math.Abs(stack.GetComponent<ChromaticAberration>().intensity.value-(chapter=="Prologue"?.05f:chapter=="Forest"?.03f:0))<.0001f,chapter+" explicit chromatic aberration");
            Check(stack.GetComponent<DepthOfField>().mode.value==DepthOfFieldMode.Off && stack.GetComponent<MotionBlur>().intensity.value==0 &&
                stack.GetComponent<LensDistortion>().intensity.value==0 && stack.GetComponent<FilmGrain>().intensity.value==0 &&
                stack.GetComponent<ColorAdjustments>().colorFilter.value==Color.white,"non-target defaults explicitly neutralized");
        }
        private async UniTask Swatches(string chapter = "Forest")
        {
            var go=new GameObject("Temporary UI isolation swatches",typeof(RectTransform),typeof(Canvas));
            var canvas=go.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=Main.GetComponent<UniversalAdditionalCameraData>().cameraStack.Single(); canvas.planeDistance=1; canvas.sortingOrder=32760;
            go.layer=LayerMask.NameToLayer("UI");
            var colors=new[]{Color.white,Color.red,Color.green,Color.blue};
            try
            {
                for(int i=0;i<4;i++)
                {
                    var patch=new GameObject("Swatch "+i,typeof(RectTransform),typeof(Image)); patch.layer=go.layer; patch.transform.SetParent(go.transform,false);
                    var rect=patch.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.zero;
                    rect.sizeDelta=new Vector2(40,40);rect.anchoredPosition=new Vector2(8+i*44,8);patch.GetComponent<Image>().color=colors[i];
                }
                await UniTask.NextFrame(); await UniTask.NextFrame();
                var on=await Capture(chapter.ToLowerInvariant()+"-on-ui-swatches");
                Filter.ActiveVolume.enabled=false;
                await UniTask.NextFrame(); await UniTask.NextFrame();
                var off=await Capture(chapter.ToLowerInvariant()+"-off-ui-swatches");
                Check(Math.Abs(VolumeManager.instance.stack.GetComponent<Bloom>().intensity.value-.25f)<.0001f,"disabled chapter falls back to preserved sample/default Bloom");
                var first=on.GetPixels32();var second=off.GetPixels32();int changed=0;
                for(int i=0;i<first.Length;i++)if(!first[i].Equals(second[i]))changed++;
                Check(changed>first.Length/100,"post-processing changes the actual Game output",new {changed,pixels=first.Length});
                for(int i=0;i<4;i++)
                {
                    var a=on.GetPixel(28+i*44,28);var b=off.GetPixel(28+i*44,28);
                    Check(Vector4.Distance(a,b)<.001f && Vector4.Distance(a,colors[i])<.02f,"Overlay color patch "+i+" stays unchanged",new {on=a.ToString(),off=b.ToString()});
                }
                Destroy(on);Destroy(off);
            }
            finally {if(Filter?.ActiveVolume!=null)Filter.ActiveVolume.enabled=true;Destroy(go);}
            await UniTask.NextFrame();await UniTask.NextFrame();
        }
        private async UniTask Forest()
        {
            await UniTask.NextFrame(); await UniTask.NextFrame();
            StackMatches("Forest");
            using(PlayerModule.Instance.Pause()) await Swatches();
            StackMatches("Forest");
            var chapter=Chapter; var volume=Filter.ActiveVolume;
            Check(chapter.LoadedRoomIds.Length>1,"one-hop neighbor content is loaded",chapter.LoadedRoomIds);
            Check(FindObjectsByType<Volume>(FindObjectsInactive.Include,FindObjectsSortMode.None).All(v=>v.gameObject.scene==Main.gameObject.scene || v==Filter.ActiveVolume),"Content scenes contain no extra Volumes");
            await CandidateCleanup();
            Flow.SetUserPaused(true);await UniTask.NextFrame();
            Check(Filter.ActiveVolume==volume && Filter.ActiveVolume.isActiveAndEnabled,"pause retains chapter filter");
            Destroy(await Capture("forest-pause"));
            Flow.SetUserPaused(false);
            await Wait(()=>PlayerModule.Instance.Controller.Context.JumpWindow.HasGroundSupport,"forest landing");
            var player=PlayerModule.Instance.Controller;var life=Flow.Active;
            _watchedVolume=volume; Filter.Profile.TryGet<Bloom>(out var watchedBloom); _watchedBloom=watchedBloom.intensity.value; _watchPersistence=true;
            int completed=life.CompletedRecoveries;
            player.Context.Health.Restore(0); // Public health input exercises the real death state and product handler.
            await Wait(()=>life.DeathCurtain!=null && life.DeathCurtain.State==Ember.UI.EUICurtainState.Covered,"death Loading curtain",10);
            Destroy(await Capture("forest-death-covered"));
            await Wait(()=>life.CompletedRecoveries==completed+1 && !life.IsDying,"death recovery",15);
            await UniTask.NextFrame();await UniTask.NextFrame();
            _watchPersistence=false;
            Check(_persistenceFrames>2 && Filter.ActiveVolume==volume,"death keeps the same filter across rendered frames",new {_persistenceFrames});
            StackMatches("Forest");
            Destroy(await Capture("forest-recovered"));
            await FinishForestUI();
        }
        private async UniTask FinishForestUI()
        {
            // Existing Rest entry supplies the flag editor's real Safe-region prerequisite.
            var rest=AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/Forest/Trials/Rest/Adjacent_Ready_Level.asset");
            if(Flow.Level!=rest)Check(await Flow.EnterAsync(rest),"enter existing Rest preset for UI preconditions: "+Flow.LastError);
            var player=PlayerModule.Instance.Controller;
            await Wait(()=>Flow.Clock.Region==WindwardRegionKind.Safe,"Rest safe region");
            await Wait(()=>player.Context.JumpWindow.HasGroundSupport && !player.Context.Actions.IsActive && !player.Context.Landing.IsActive,"stable flag editor actor");
            using(PlayerModule.Instance.Pause())
            {
                var calibrationVolume=Filter.ActiveVolume;
                VolumeProfile candidate=null;
                try
                {
                    Destroy(await Capture("forest-baseline-max6"));
                    candidate=calibrationVolume.profile; // Volume creates independent component clones; shared assets stay read-only.
                    candidate.TryGet<Bloom>(out var bloom);bloom.maxIterations.value=7;
                    await UniTask.NextFrame();await UniTask.NextFrame();
                    Destroy(await Capture("forest-candidate-max7"));
                }
                finally
                {
                    calibrationVolume.profile=null;
                    if(candidate!=null){foreach(var component in candidate.components)Destroy(component);Destroy(candidate);}
                }
            }
            await UniTask.NextFrame();await UniTask.NextFrame();
            var flag=player.GetComponent<WindwardFlagEditor>();
            Check(flag.TryOpen(),"open existing flag editor: "+flag.LastError);
            await Wait(()=>flag.ContentReady,"flag editor ready",10);
            // Flag editing already holds its own interaction lock. PlayerModule.Pause would close it by design.
            Destroy(await Capture("forest-flag-on"));
            Filter.ActiveVolume.enabled=false;await UniTask.NextFrame();await UniTask.NextFrame();
            Destroy(await Capture("forest-flag-off"));Filter.ActiveVolume.enabled=true;
            Check(flag.RequestClose(),"close flag editor");await Wait(()=>!flag.Opened,"flag editor close",10);
            var volume=Filter.ActiveVolume;
            GameLauncher.Instance.Fsm.TransitionTo<SettingsState>(SettingsContext.Gameplay);
            await Wait(()=>Flow.UserPaused && PlayerModule.Instance.State==PlayerSessionState.Paused,"settings pauses actual world");
            await UniTask.Delay(250,ignoreTimeScale:true);
            Destroy(await Capture("forest-settings-paused"));
            Check(Filter.ActiveVolume==volume && volume.isActiveAndEnabled,"settings retains same chapter filter");
            GameLauncher.Instance.Fsm.Pop();
            await Wait(()=>!Flow.UserPaused && PlayerModule.Instance.State==PlayerSessionState.Running,"settings returns to gameplay");
            Check(await Flow.SaveAndReturnAsync(),"return through existing product save/return transaction");
            await UniTask.NextFrame();await UniTask.NextFrame();
            Check(Filter==null && !FindObjectsByType<Volume>(FindObjectsSortMode.None).Any(v=>v.priority>=100 && v.isActiveAndEnabled),"exit releases all chapter Volumes");
            Check(Math.Abs(VolumeManager.instance.stack.GetComponent<Bloom>().intensity.value-.25f)<.0001f,"exit restores entry sample state");
            Destroy(await Capture("menu-restored"));
        }
        private async UniTask CandidateCleanup()
        {
            var running=Filter;
            var go=new GameObject("Temporary filter lifecycle scope");
            var filter=go.AddComponent<WindwardPostProcessingParticipant>();
            using(var so=new SerializedObject(filter)){so.FindProperty("_profile").objectReferenceValue=running.Profile;so.ApplyModifiedPropertiesWithoutUndo();}
            var scope=go.AddComponent<GameSceneScope>();
            using(var so=new SerializedObject(scope)){var list=so.FindProperty("_participants");list.arraySize=1;list.GetArrayElementAtIndex(0).objectReferenceValue=filter;so.ApplyModifiedPropertiesWithoutUndo();}
            var active=running.ActiveVolume;
            using(var cancellation=new CancellationTokenSource())
            {
                var candidate=await scope.PrepareAsync(77001,null,cancellation.Token);
                Check(filter.ActiveVolume!=null && !filter.ActiveVolume.isActiveAndEnabled,"candidate Prepare keeps its Volume disabled");
                cancellation.Cancel();bool cancelled=false;
                try{candidate.Start();}catch(OperationCanceledException){cancelled=true;}
                candidate.Dispose();
                Check(cancelled && filter.ActiveVolume==null && running.ActiveVolume==active,"cancelled candidate releases only itself");
            }
            var failed=await scope.PrepareAsync(77002,null,CancellationToken.None);bool conflict=false;
            try{failed.Start();}catch(InvalidOperationException){conflict=true;}
            failed.Dispose();
            Check(conflict && filter.ActiveVolume==null && running.ActiveVolume.isActiveAndEnabled,"failed competing Start leaves committed filter unchanged");
            var replacement=await scope.PrepareAsync(77003,null,CancellationToken.None);
            var replacementVolume=filter.ActiveVolume;
            failed.Dispose();
            Check(filter.ActiveVolume==replacementVolume && !replacementVolume.isActiveAndEnabled,"late old Dispose cannot release a new candidate");
            replacement.Dispose();Destroy(go);
            await UniTask.NextFrame();
        }
        private async UniTask Calibrated()
        {
            string[] chapters={"Prologue","Forest","Summit"};
            float[] intensities={1f,1.1f,.9f},scatters={.7f,.6f,.6f};
            for(int index=0;index<chapters.Length;index++)
            {
                string chapter=chapters[index];
                if(index>0)
                {
                    var target=index==1?AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/Forest/Trials/Rest/Adjacent_Ready_Level.asset"):Level("Summit");
                    Check(await Flow.EnterAsync(target),"selected "+chapter+" calibration entry");
                }
                await PresentationReady();
                StackMatches(chapter);
                var presentation=FindFirstObjectByType<WindwardRoomPresentation>();
                var volume=Filter.ActiveVolume;
                Check(presentation.Background.enabled,chapter+" background stays enabled");
                Check(!volume.HasInstantiatedProfile(),chapter+" consumes saved shared Profile");
                Filter.Profile.TryGet<Bloom>(out var bloom);
                Check(Math.Abs(bloom.intensity.value-intensities[index])<.0001f&&Math.Abs(bloom.threshold.value-.55f)<.0001f&&
                    Math.Abs(bloom.scatter.value-scatters[index])<.0001f,chapter+" saved calibration values match rendered values");
                using(PlayerModule.Instance.Pause())
                {
                    Texture2D on=null,off=null;VolumeProfile diagnostic=null;
                    try
                    {
                        on=await Capture(chapter.ToLowerInvariant()+"-enhanced-background-on");
                        diagnostic=volume.profile;diagnostic.TryGet<Bloom>(out var muted);muted.intensity.value=0;
                        await UniTask.NextFrame();await UniTask.NextFrame();
                        off=await Capture(chapter.ToLowerInvariant()+"-bloom-off-background-on");
                        var a=on.GetPixels32();var b=off.GetPixels32();
                        double delta=0;int changed=0,samples=0,whitePixels=0,whiteChanged=0;
                        for(int y=on.height/10;y<on.height*9/10;y++)for(int x=on.width/10;x<on.width*9/10;x++)
                        {
                            int p=y*on.width+x;int d=Math.Abs(a[p].r-b[p].r)+Math.Abs(a[p].g-b[p].g)+Math.Abs(a[p].b-b[p].b);
                            if(d>0)changed++;delta+=d;samples++;
                        }
                        for(int y=(int)(on.height*.94f);y<(int)(on.height*.995f);y++)for(int x=(int)(on.width*.3f);x<(int)(on.width*.7f);x++)
                        {
                            int p=y*on.width+x;
                            if(b[p].r==255&&b[p].g==255&&b[p].b==255){whitePixels++;if(a[p].r!=255||a[p].g!=255||a[p].b!=255)whiteChanged++;}
                        }
                        Check(changed>0&&delta/(samples*3)>.1,chapter+" Bloom alone changes actual output",new{changed,samples,meanChannelDelta=delta/(samples*3)});
                        // Text antialiasing can contain no exact-white pixels. Keep this observation;
                        // the controlled Overlay swatches below provide the deterministic UI check.
                        File.WriteAllText(_output+"/"+chapter.ToLowerInvariant()+"-capture.json",Newtonsoft.Json.JsonConvert.SerializeObject(new{
                            chapter,backgroundEnabled=presentation.Background.enabled,profile=Filter.Profile.name,profilePath=AssetDatabase.GetAssetPath(Filter.Profile),
                            intensity=bloom.intensity.value,threshold=bloom.threshold.value,scatter=bloom.scatter.value,room=Chapter.CurrentRoom,
                            camera=Main.transform.position.ToString(),halfHeight=Main.orthographicSize,aspect=Main.aspect,
                            changed,samples,meanChannelDelta=delta/(samples*3),whitePixels,whiteChanged},Newtonsoft.Json.Formatting.Indented));
                    }
                    finally
                    {
                        volume.profile=null;
                        if(diagnostic!=null){foreach(var component in diagnostic.components)Destroy(component);Destroy(diagnostic);}
                        if(on!=null)Destroy(on);if(off!=null)Destroy(off);
                    }
                }
                await UniTask.NextFrame();await UniTask.NextFrame();
                using(PlayerModule.Instance.Pause()) await Swatches(chapter);
                StackMatches(chapter);
            }
        }
        private async UniTask Three()
        {
            await PresentationReady();StackMatches("Prologue");Destroy(await Capture("prologue-baseline"));
            var old=Filter.ActiveVolume;
            Check(await Flow.TransferExitAsync(Flow.Level.LevelId,Level("Forest").LevelId),"normal chapter exit transaction Prologue to Forest: "+Flow.LastError);
            await PresentationReady();
            Check(old==null || !old.isActiveAndEnabled,"previous chapter filter released before new frame");StackMatches("Forest");Destroy(await Capture("forest-baseline"));
            old=Filter.ActiveVolume;
            Check(await Flow.TransferExitAsync(Flow.Level.LevelId,Level("Summit").LevelId),"normal chapter exit transaction Forest to Summit: "+Flow.LastError);
            await PresentationReady();
            Check(old==null || !old.isActiveAndEnabled,"forest filter released on Summit entry");StackMatches("Summit");Destroy(await Capture("summit-baseline"));
            Check(await Flow.SaveAndReturnAsync(),"Summit save and return");await UniTask.NextFrame();await UniTask.NextFrame();
            Check(Filter==null && !FindObjectsByType<Volume>(FindObjectsSortMode.None).Any(v=>v.priority>=100 && v.isActiveAndEnabled),"three-chapter session releases filters on return");
            Check(Math.Abs(VolumeManager.instance.stack.GetComponent<Bloom>().intensity.value-.25f)<.0001f,"three-chapter exit restores sample defaults");
            Destroy(await Capture("menu-restored"));
        }
    }
}
#endif
