#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Camera;
using Ember.Core;
using Game.Entity;
using Game.Player;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private async UniTask RoomPresentation()
        {
            if(UnityEditor.SessionState.GetBool("WindwardS4.ConfinerOnly",false)){await ConfinerTravel();return;}
            var flow=WindwardFlowModule.Instance;var manager=EmberCameraManager.Instance;
            var ids=new[]{"prologue","forest","summit"};var oldClear=manager.MainCamera.backgroundColor;var oldBlend=manager.Brain.DefaultBlend;
            for(int i=0;i<ids.Length;i++)
            {
                string id=ids[i];var level=UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/"+id+"Level.asset");
                Check(i==0?await flow.StartNewAsync(level):await flow.EnterAsync(level),id+" presentation scene session");
                var player=PlayerModule.Instance.Controller;var view=Find<WindwardRoomPresentation>(player.gameObject.scene);
                await Wait(()=>view.Current!=null&&view.Music.isPlaying&&Mathf.Abs(view.Music.volume-.3f)<.001f,id+" initial room and source BGM fade");
                Check(view.MusicStarts==1&&view.Music.loop&&view.Background.enabled&&view.Background.sprite!=null,id+" one looping source BGM and background");
                Check(view.Rooms.Length==(i==0?4:i==1?18:10)&&view.Rooms.All(r=>r.isActiveAndEnabled),id+" enabled original room count excludes disabled checks");
                Check(manager.ActiveCamera==view.Current.Camera&&Mathf.Abs(manager.MainCamera.orthographicSize-11.25f)<.01f,id+" original entry lens and active room");
                var initial=view.Current;var baseline=flow.Active.Recovery.Checkpoint;
                var next=view.Rooms.Where(r=>!r.FollowPlayer&&r!=initial).OrderBy(r=>Vector2.Distance(r.GetComponent<BoxCollider2D>().bounds.center,player.Context.Motor.Position)).First();
                Place(player,next.GetComponent<BoxCollider2D>().bounds.center);
                await Wait(()=>view.Current==next,id+" physical room trigger switch");
                await UniTask.Delay(TimeSpan.FromSeconds(.65),cancellationToken:this.GetCancellationTokenOnDestroy());
                Check(manager.ActiveCamera==next.Camera&&Vector2.Distance(manager.MainCamera.transform.position,next.Camera.transform.position)<.1f,id+" static room settles to original center");
                Check(Vector3.Distance(view.Background.transform.position,manager.MainCamera.transform.TransformPoint(new Vector3(0,0,10)))<.05f,id+" background follows output camera with source offset");
                if(i==1)
                {
                    foreach(var room in view.Rooms.Where(r=>r.FollowPlayer))
                    {
                        Place(player,room.GetComponent<BoxCollider2D>().bounds.center);
                        await Wait(()=>view.Current==room,"follow room trigger "+room.SourceId);
                        var confiner=room.Camera.GetComponent<CinemachineConfiner2D>();var bounds=confiner.BoundingShape2D.bounds;
                        var composer=room.Camera.GetComponent<CinemachinePositionComposer>();
                        Check(composer!=null&&room.Camera.Follow==player.transform&&confiner.Damping==0,"source follow composer and polygon bound "+room.SourceId);
                        float previousAspect=manager.MainCamera.aspect;
                        try
                        {
                            foreach(float aspect in new[]{16f/9f,4f/3f})
                            {
                                manager.MainCamera.aspect=aspect;confiner.InvalidateLensCache();
                                foreach(float y in new[]{bounds.min.y+1,bounds.max.y-1})
                                {
                                    Place(player,new Vector2(bounds.center.x,y));
                                    room.Camera.PreviousStateIsValid=false;room.Camera.UpdateCameraState(Vector3.up,-1);manager.Brain.ResetState();
                                    await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                                    var state=room.Camera.State;var p=state.GetFinalPosition();float h=state.Lens.OrthographicSize,w=h*aspect;
                                    Check(p.x-w>=bounds.min.x-.08f&&p.x+w<=bounds.max.x+.08f&&p.y-h>=bounds.min.y-.08f&&p.y+h<=bounds.max.y+.08f,"confiner screen edges aspect="+aspect+" y="+y+" center="+p);
                                }
                            }
                        }
                        finally{manager.MainCamera.aspect=previousAspect;confiner.InvalidateLensCache();}
                    }
                }
                // Only the new camera restore hook is asserted; do not repeat the full death business suite.
                flow.Active.Recovery.SetBaseline(baseline);
                Check(await flow.Active.Recovery.RecoverAsync(PlayerModule.Instance,GameLauncher.Instance.Fsm,WorldResetReason2D.Death),id+" formal recovery for camera rebinding");
                await Wait(()=>view.Current==initial&&manager.ActiveCamera==initial.Camera,id+" recovery selects original checkpoint room");
                Check(view.MusicStarts==1&&view.Music.isPlaying,id+" recovery does not restart BGM");
                await UniTask.Delay(TimeSpan.FromSeconds(.15),cancellationToken:this.GetCancellationTokenOnDestroy());
                string shot=Path.ChangeExtension(_report,null)+"-"+id+".png";
                await UniTask.WaitForEndOfFrame(this);
                var texture=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(shot,texture.EncodeToPNG());Destroy(texture);
                _log.Add("Presentation screenshot: "+shot);
                if(i==2)
                {
                    var sprite=UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/GameResource/Windward/Art/SourcePreserved/Mountain/EmbeddedTopSprite.asset");
                    var plan=Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText("Migration/Mountain/s4-presentation-plan.json"));int found=0;
                    foreach(var cell in plan["embeddedSprite"]["cells"])
                    {
                        var map=player.gameObject.scene.GetRootGameObjects().Single(g=>g.name==(string)cell["map"]).GetComponentInChildren<Tilemap>(true);var p=cell["cell"];
                        if(map.GetSprite(new Vector3Int((int)p[0],(int)p[1],(int)p[2]))==sprite)found++;
                    }
                    Check(sprite!=null&&found==17,"17 embedded cells retain exact native source Sprite");
                }
                var keys=view.Rooms.Select(r=>r.Registration.CameraKey).ToArray();var music=view.Music;
                Check(await flow.SaveAndReturnAsync(),id+" presentation release");
                Check(music==null&&keys.All(k=>manager.GetCamera(k)==null)&&manager.MainCamera.backgroundColor==oldClear&&manager.Brain.DefaultBlend.Time==oldBlend.Time,id+" releases music/cameras and restores host presentation");
            }
            Check(_errors.Count==0,"no presentation runtime errors");
        }
        private async UniTask ConfinerTravel()
        {
            var flow=WindwardFlowModule.Instance;var manager=EmberCameraManager.Instance;
            var level=UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/forestLevel.asset");
            Check(await flow.StartNewAsync(level),"focused forest confiner session");
            var player=PlayerModule.Instance.Controller;var view=Find<WindwardRoomPresentation>(player.gameObject.scene);
            var probe=new GameObject("ConfinerSamplingTarget");float oldAspect=manager.MainCamera.aspect;
            try
            {
                using(var pause=PlayerModule.Instance.Pause())
                foreach(var room in view.Rooms.Where(r=>r.FollowPlayer))
                {
                    view.Enter(room,player);room.Camera.Follow=probe.transform;
                    var confiner=room.Camera.GetComponent<CinemachineConfiner2D>();var bounds=confiner.BoundingShape2D.bounds;
                    foreach(float aspect in new[]{16f/9f,4f/3f})
                    {
                        manager.MainCamera.aspect=aspect;confiner.InvalidateLensCache();var positions=new Vector3[2];
                        for(int n=0;n<2;n++)
                        {
                            probe.transform.position=new Vector3(bounds.center.x,n==0?bounds.min.y+1:bounds.max.y-1,0);
                            room.Camera.PreviousStateIsValid=false;room.Camera.UpdateCameraState(Vector3.up,-1);
                            await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                            room.Camera.PreviousStateIsValid=false;room.Camera.UpdateCameraState(Vector3.up,-1);
                            positions[n]=room.Camera.State.GetFinalPosition();
                            float h=room.Camera.State.Lens.OrthographicSize,w=h*aspect;var p=positions[n];
                            Check(p.x-w>=bounds.min.x-.08f&&p.x+w<=bounds.max.x+.08f&&p.y-h>=bounds.min.y-.08f&&p.y+h<=bounds.max.y+.08f,"focused screen bound "+room.SourceId+" aspect="+aspect+" position="+p);
                        }
                        float expected=bounds.size.y-2*room.Camera.Lens.OrthographicSize;
                        Check(positions[1].y-positions[0].y>expected-.2f,"vertical confiner travel "+room.SourceId+" aspect="+aspect+" bottom="+positions[0]+" top="+positions[1]+" expected="+expected);
                    }
                    room.Camera.Follow=player.transform;
                }
            }
            finally{manager.MainCamera.aspect=oldAspect;Destroy(probe);foreach(var room in view.Rooms.Where(r=>r.FollowPlayer)){room.Camera.Follow=player.transform;room.Camera.GetComponent<CinemachineConfiner2D>().InvalidateLensCache();}}
            Check(await flow.SaveAndReturnAsync(),"focused confiner release");Check(_errors.Count==0,"no focused confiner errors");
        }
    }
}
#endif
