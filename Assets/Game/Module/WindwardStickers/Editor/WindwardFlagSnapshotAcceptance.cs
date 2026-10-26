#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.UI;
using Ember.UIExtension;
using Game.UI;
using Game.WindwardFlow;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Game.WindwardStickers.Editor
{
    [InitializeOnLoad]
    public static class WindwardFlagSnapshotAcceptance
    {
        private const string Pending = "Windward.S5Snapshot.Pending";
        static WindwardFlagSnapshotAcceptance()
        { EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Pending, false)) { SessionState.SetBool(Pending, false); Run().Forget(); } }; }
        public static string Launch()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
                throw new InvalidOperationException("Verified Edit idle required.");
            string path = "docs/implementation/evidence/s5-snapshot-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0,6) + ".json";
            SessionState.SetString(Pending + ".Report", path); SessionState.SetBool(Pending, true);
            EditorApplication.isPlaying = true; return path;
        }
        private static async UniTaskVoid Run()
        {
            string report = SessionState.GetString(Pending + ".Report", "");
            var checks = new List<string>(); var errors = new List<string>(); string failure = "";
            Application.LogCallback log = (m,s,t) => { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) errors.Add(m + "\n" + s); };
            Application.logMessageReceived += log;
            GameObject canvasObject = null, instance = null; EUIItem item = null;
            void Check(bool condition, string name) { if (!condition) throw new Exception(name); checks.Add(name); }
            try
            {
                await UniTask.NextFrame();
                float timeScale = Time.timeScale;
                canvasObject = new GameObject("S5 Snapshot Verification", typeof(RectTransform), typeof(Canvas));
                var canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 32760;
                var prefab = Resources.Load<GameObject>(EUIWindwardFlagSnapshotItem.ResourcePath);
                instance = UnityEngine.Object.Instantiate(prefab, canvasObject.transform, false);
                Check(EUIItemFactory.TryCreate(instance, out item, out var error), "formal snapshot Item factory and generated bindings: " + error);
                var view = (EUIWindwardFlagSnapshotItem)item.Logic;
                item.RectTransform.sizeDelta = new Vector2(960,540);
                item.Show(new WindwardFlagViewSnapshot(Array.Empty<WindwardFlagPlacement>()));
                await UniTask.NextFrame(); Canvas.ForceUpdateCanvases();
                Check(view.DisplayedCount == 0, "empty snapshot has no items or grants");
                var source = new[] {
                    new WindwardFlagPlacement {instanceId="snapshot-high",typeId=13,layer=9,x=.55f,y=.55f},
                    new WindwardFlagPlacement {instanceId="snapshot-low",typeId=1,layer=5,x=.5f,y=.5f} };
                string original = Newtonsoft.Json.JsonConvert.SerializeObject(source);
                var snapshot = new WindwardFlagViewSnapshot(source);
                view.Present(snapshot);
                Check(Newtonsoft.Json.JsonConvert.SerializeObject(source) == original, "snapshot creation/display does not mutate source");
                source[0].x=.1f; source[1].typeId=12; // The frozen display input must remain independent.
                await UniTask.NextFrame(); Canvas.ForceUpdateCanvases(); view.OnUpdate();
                var placed=(RectTransform)instance.transform.Find("Content/FlagSurface/Placed");
                var layout=Resources.Load<WindwardFlagLayout>("Config/WindwardStickers/FlagLayout");
                var low=(RectTransform)placed.GetChild(0); var high=(RectTransform)placed.GetChild(1);
                Check(view.DisplayedCount==2 && low.GetComponentInChildren<Image>().sprite==layout.Find(1).big && high.GetComponentInChildren<Image>().sprite==layout.Find(13).big, "detached snapshot sorts by explicit layer and uses original sprites");
                Check(low.anchorMin==new Vector2(.5f,.5f) && high.anchorMin==new Vector2(.55f,.55f) && high.anchoredPosition==Vector2.zero, "normalized placement remains frozen after source mutation");
                Check(low.GetComponentInChildren<Image>().rectTransform.sizeDelta==layout.Find(1).bigSize, "source sticker dimensions retained");
                Check(Mathf.Abs(low.localScale.x - placed.rect.width/layout.CanvasSize.x)<.0001f && Mathf.Abs(placed.rect.width/placed.rect.height-1919f/1080f)<.001f, "aspect fit and sticker scaling match host dimensions");
                string mutated=Newtonsoft.Json.JsonConvert.SerializeObject(source);
                item.Hide(); Check(!instance.activeSelf && view.DisplayedCount==2, "temporary hide retains owned display");
                item.Show(); await UniTask.NextFrame(); Check(view.DisplayedCount==2 && placed.childCount==2, "show does not duplicate children");
                item.RectTransform.sizeDelta=new Vector2(640,640); await UniTask.NextFrame(); Canvas.ForceUpdateCanvases(); view.OnUpdate();
                Check(Mathf.Abs(low.localScale.x-placed.rect.width/layout.CanvasSize.x)<.0001f && Mathf.Abs(placed.rect.width/placed.rect.height-1919f/1080f)<.001f, "resize fits flag without changing relative sticker sizes");
                var group=instance.GetComponent<CanvasGroup>();
                Check(!group.blocksRaycasts && !group.interactable && instance.GetComponentsInChildren<Canvas>().Length==0 && instance.GetComponentsInChildren<Selectable>().Length==0 && Time.timeScale==timeScale, "read-only Item has no canvas, controls, raycast ownership or time pause");
                ScreenCapture.CaptureScreenshot(Path.ChangeExtension(report,".png"));
                await UniTask.DelayFrame(3);
                item.ResetForPool(); await UniTask.NextFrame();
                Check(view.DisplayedCount==0 && placed.childCount==0 && !instance.activeSelf, "pool return closes and releases all children");
                item.Show(snapshot); await UniTask.NextFrame(); Check(view.DisplayedCount==2 && placed.childCount==2, "new lease reopens immutable snapshot without stale children");
                view.Present(new WindwardFlagViewSnapshot(Array.Empty<WindwardFlagPlacement>())); await UniTask.NextFrame(); Check(view.DisplayedCount==0 && placed.childCount==0, "replacement with empty snapshot clears prior display");
                view.Present(snapshot); item.Dispose(); item.Dispose(); await UniTask.NextFrame();
                Check(item.IsDisposed && placed.childCount==0 && view.DisplayedCount==0, "dispose is idempotent and releases nested items");
                Check(Newtonsoft.Json.JsonConvert.SerializeObject(source)==mutated, "hide, pool reuse and disposal never modify caller data");
                Check(errors.Count==0,"no snapshot lifecycle runtime errors");
            }
            catch(Exception ex) {failure=ex.ToString();}
            finally
            {
                item?.Dispose(); if(instance!=null)UnityEngine.Object.Destroy(instance); if(canvasObject!=null)UnityEngine.Object.Destroy(canvasObject);
                Application.logMessageReceived-=log;
                File.WriteAllText(report,Newtonsoft.Json.JsonConvert.SerializeObject(new {result=string.IsNullOrEmpty(failure)&&errors.Count==0?"PASSED":"FAILED",failure,checks,errors,scope="standalone EUI snapshot display and lifecycle only; no gameplay/save tests"},Newtonsoft.Json.Formatting.Indented));
                EditorApplication.isPlaying=false;
            }
        }
    }
}
#endif
