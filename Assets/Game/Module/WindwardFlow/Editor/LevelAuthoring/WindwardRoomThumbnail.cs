using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow.Editor
{
    /// <summary>在独立预览Scene渲染静态内容，合成所属宿主背景，不切换编辑现场、不启动Gameplay或保存源场景。</summary>
    public static class WindwardRoomThumbnail
    {
        public static string ResolveHostScene(WindwardRoomDefinition room, WindwardRoomGraph graph = null)
        {
            if (room == null) throw new ArgumentNullException(nameof(room));
            if (graph != null && !graph.nodes.Any(n => n.room == room))
                throw new InvalidOperationException("小关不属于当前编排。");
            var paths = AssetDatabase.FindAssets("t:WindwardLevel")
                .Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<WindwardLevel>)
                .Where(level => level != null && level.RoomTrial != null && level.RoomTrial.graph != null &&
                    (graph == null || level.RoomTrial.graph == graph) && level.RoomTrial.graph.nodes.Any(n => n.room == room))
                .Select(level => level.ScenePath).Where(path => !string.IsNullOrWhiteSpace(path)).Distinct().ToArray();
            if (paths.Length != 1)
                throw new InvalidOperationException(paths.Length == 0 ? "当前编排尚无正式试玩宿主，无法确定共享背景。请先关联试玩配置。" : "当前编排对应多个宿主，需先明确所用背景，不能任意选择。");
            return paths[0];
        }
        private static void RequireSavedScene(string path)
        {
            var scene = SceneManager.GetSceneByPath(path);
            if (scene.IsValid() && scene.isLoaded && scene.isDirty)
                throw new InvalidOperationException("场景有未保存修改，请先保存后生成预览：" + path);
        }
        private static T[] Components<T>(Scene scene) where T : Component
            => scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();
        public static string Capture(WindwardRoomDefinition room, WindwardRoomGraph graph = null)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("请先停止试玩。");
            if(room==null||string.IsNullOrEmpty(room.ContentScenePath))throw new InvalidOperationException("缺少独立内容场景。");
            string hostPath = ResolveHostScene(room, graph);
            RequireSavedScene(room.ContentScenePath); RequireSavedScene(hostPath);
            Scene host = default, preview = default;
            RenderTexture target=null;Texture2D image=null;var previous=RenderTexture.active;
            try
            {
                host = EditorSceneManager.OpenPreviewScene(hostPath);
                var presentations = Components<WindwardRoomPresentation>(host);
                if (presentations.Length != 1 || presentations[0].Background == null || presentations[0].Background.sprite == null)
                    throw new InvalidOperationException("正式宿主缺少唯一背景配置或背景贴图，无法生成完整预览。");
                var presentation = presentations[0]; var sourceBackground = presentation.Background;
                var clearColor = new SerializedObject(presentation).FindProperty("_clearColor").colorValue;
                preview = EditorSceneManager.OpenPreviewScene(room.ContentScenePath);
                foreach(var shared in presentation.SharedContentVisuals)
                {
                    if(shared==null||shared.scene!=host)throw new InvalidOperationException("共享视觉引用缺失或不属于正式宿主。");
                    if(shared.GetComponentsInChildren<Component>(true).Any(c=>c is not (Transform or Grid or UnityEngine.Tilemaps.Tilemap or UnityEngine.Tilemaps.TilemapRenderer or SpriteRenderer)))
                        throw new InvalidOperationException("共享预览仅接受明确的静态渲染层，不能克隆玩家/机关/宿主行为。");
                    var copy=UnityEngine.Object.Instantiate(shared);copy.name=shared.name;SceneManager.MoveGameObjectToScene(copy,preview);
                }
                var cameraObject=new GameObject("Windward Thumbnail Camera",typeof(Camera));SceneManager.MoveGameObjectToScene(cameraObject,preview);
                var camera=cameraObject.GetComponent<Camera>();camera.enabled=false;camera.scene=preview;
                var boundary=room.ConnectionBoundary;camera.transform.position=new Vector3(boundary.center.x,boundary.center.y,-100);
                camera.orthographic=true;camera.orthographicSize=boundary.height*.5f;camera.nearClipPlane=.1f;camera.farClipPlane=200;
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=clearColor;camera.aspect=boundary.width/boundary.height;
                // 只复制渲染组件，不克隆宿主/表现模块或玩家。位置与正式LateUpdate的相机相对规则一致。
                var backgroundObject = new GameObject("Windward Thumbnail Background", typeof(SpriteRenderer));
                SceneManager.MoveGameObjectToScene(backgroundObject, preview);
                backgroundObject.layer = sourceBackground.gameObject.layer;
                var background = backgroundObject.GetComponent<SpriteRenderer>();
                EditorUtility.CopySerialized(sourceBackground, background); background.enabled = true;
                background.transform.position = camera.transform.TransformPoint(new Vector3(0, 0, 10));
                background.transform.rotation = camera.transform.rotation;
                var backgroundScale = sourceBackground.transform.lossyScale;
                var localSize = sourceBackground.localBounds.size;
                float backgroundWidth = localSize.x * Mathf.Abs(backgroundScale.x), backgroundHeight = localSize.y * Mathf.Abs(backgroundScale.y);
                if (backgroundWidth <= 0 || backgroundHeight <= 0 || !float.IsFinite(backgroundWidth) || !float.IsFinite(backgroundHeight))
                    throw new InvalidOperationException("正式背景的渲染尺寸无效。");
                // 长段静态总览的取景可以大于单屏。只在预览中等比覆盖，避免上下露底；不拉伸原图、不改运行背景。
                float cover = Mathf.Max(1, Mathf.Max(boundary.width / backgroundWidth, boundary.height / backgroundHeight));
                background.transform.localScale = backgroundScale * cover;
                var lightObject=new GameObject("Windward Thumbnail Light");SceneManager.MoveGameObjectToScene(lightObject,preview);
                var light=lightObject.AddComponent<UnityEngine.Rendering.Universal.Light2D>();light.lightType=Light2D.LightType.Global;light.intensity=1;
                int width=720,height=Mathf.Max(1,Mathf.RoundToInt(width/camera.aspect));
                target=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32);target.Create();camera.targetTexture=target;
                WindwardRoomProtectionPiece.RefreshSharedCoverage(new[]{preview});
                var request=new UniversalRenderPipeline.SingleCameraRequest{destination=target};
                if(GraphicsSettings.currentRenderPipeline!=null)
                {
                    if(!RenderPipeline.SupportsRenderRequest(camera,request))throw new InvalidOperationException("当前管线不支持单相机预览请求。");
                    RenderPipeline.SubmitRenderRequest(camera,request);
                }
                else camera.Render();
                RenderTexture.active=target;image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();
                var folder=Path.GetDirectoryName(room.ContentScenePath).Replace('\\','/')+"/Editor/RoomPreviews";Directory.CreateDirectory(folder);
                var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/"+room.RoomId+".png");File.WriteAllBytes(path,image.EncodeToPNG());AssetDatabase.ImportAsset(path);
                var importer=(TextureImporter)AssetImporter.GetAtPath(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));importer.textureType=TextureImporterType.Default;importer.mipmapEnabled=false;importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=Mathf.NextPowerOfTwo(Mathf.Max(width,height));importer.SaveAndReimport();
                var so=new SerializedObject(room);Undo.RecordObject(room,"更新小关静态截图");so.FindProperty("_authoringScreenshot").objectReferenceValue=AssetDatabase.LoadAssetAtPath<Texture2D>(global::Game.WindwardPlayer.Editor.WindwardArchivedMapInputs.Resolve(path));so.ApplyModifiedProperties();AssetDatabase.SaveAssetIfDirty(room);
                return path;
            }
            finally
            {
                RenderTexture.active=previous;if(image!=null)UnityEngine.Object.DestroyImmediate(image);
                if(target!=null){target.Release();UnityEngine.Object.DestroyImmediate(target);}
                if(preview.IsValid())EditorSceneManager.ClosePreviewScene(preview);
                if(host.IsValid())EditorSceneManager.ClosePreviewScene(host);
            }
        }
    }
}
