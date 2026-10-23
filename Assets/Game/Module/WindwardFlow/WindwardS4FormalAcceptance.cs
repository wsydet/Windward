#if UNITY_EDITOR
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Camera;
using Game.Entity;
using Game.Player;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private async UniTask FormalEntries()
        {
            var flow=WindwardFlowModule.Instance;
            var ids=new[]{"prologue","forest","summit"};
            var levels=ids.Select(id=>UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/"+id+"Level.asset")).ToArray();
            Check(levels.All(l=>l!=null)&&levels[0].Next==levels[1]&&levels[1].Next==levels[2]&&levels[2].Next==null,"formal three-level table and explicit chain");
            Check(await flow.StartNewAsync(levels[0]),"formal prologue start: "+flow.LastError);
            for(int i=0;i<levels.Length;i++)
            {
                string id=ids[i]; var player=PlayerModule.Instance.Controller;var life=flow.Active;
                var scene=player.gameObject.scene;
                Check(flow.Level==levels[i]&&scene.path==levels[i].ScenePath,id+" owns formal scene");
                var checkpoint=life.Recovery.Checkpoint;
                Check(checkpoint.CheckpointId==id+"/entry",id+" entry baseline before later checkpoints");
                Vector2 baseline=checkpoint.Player.Position;
                async UniTask Settle(PlayerController p)
                {
                    var body=p.Context.Motor.Body;
                    await Wait(()=>p.Context.JumpWindow.HasGroundSupport&&Mathf.Abs(body.linearVelocity.y)<.05f&&Mathf.Abs(body.position.x-baseline.x)<.1f,id+" stable entry landing");
                }
                await Settle(player);
                var safe=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindwardRegion>()).ToArray();
                Check(safe.Length==(i==1?3:2),id+" explicit challenge plus approved safe registrations");
                var camera=EmberCameraManager.Instance.GetCamera("windward-"+id);
                Check(camera!=null&&camera.Follow==player.transform&&EmberCameraManager.Instance.ActiveCamera==camera,id+" formal camera follows committed player");
                var trap=Find<EntityContactTrap>(scene);Vector3 originalTrap=trap.transform.position;
                int deaths=flow.Clock.Deaths;
                try
                {
                    trap.transform.position=player.Context.Motor.Position;Physics2D.SyncTransforms();
                    await Wait(()=>life.IsDying,id+" source lethal trigger enters death");
                    trap.transform.position=originalTrap;Physics2D.SyncTransforms();
                    await Wait(()=>life.CompletedRecoveries==1&&!life.IsRebirthing&&!life.IsWorldRecovery&&!life.Recovery.IsBlocked,id+" entry rebirth completes");
                }
                finally {if(trap!=null)trap.transform.position=originalTrap;}
                await Settle(player);
                Check(player.IsRunning&&player.Context.Health.Current>0&&flow.Clock.Deaths==deaths+1&&life.Recovery.Checkpoint.CheckpointId==id+"/entry",id+" entry death restores control and counts once");
                string run=flow.RunId;
                Check(await flow.SaveAndReturnAsync(),id+" save entry and release");
                var saved=await flow.ReadAsync();
                Check(saved.RunId==run&&saved.LevelId==id&&saved.Checkpoint.CheckpointId==id+"/entry"&&saved.Checkpoint.Player.Position==baseline&&saved.Project.deaths==deaths+1,id+" disk preserves entry origin and progress");
                Check(await flow.ContinueAsync(levels[i]),id+" continue formal entry: "+flow.LastError);
                player=PlayerModule.Instance.Controller;await Settle(player);
                await Wait(()=>flow.Active.CanActivateCheckpoint,id+" resumed control ready");
                Check(flow.RunId==run&&flow.Clock.Deaths==deaths+1&&player.IsRunning,id+" resume preserves run and control");
                scene=player.gameObject.scene;var exit=Find<WindwardExit>(scene);
                string target=i<2?ids[i+1]:"ending";
                Check(exit.SourceLevelId==id&&exit.DestinationId==target,id+" explicit source and destination");
                Check(!await flow.TransferExitAsync("wrong-source",target)&&flow.Level==levels[i],id+" rejects mismatched source");
                Place(player,exit.transform.position);
                if(i<2)
                {
                    await Wait(()=>flow.Level==levels[i+1]&&!flow.IsTransitioning,id+" physical exit commits next level");
                    Check(player==null&&!scene.isLoaded&&flow.LastSaveSucceeded&&(await flow.ReadAsync()).LevelId==ids[i+1],id+" exit releases old ownership and saves destination");
                }
                else
                {
                    await Wait(()=>flow.LastError!=null&&flow.LastError.Contains("S6 ending"),"summit explicit ending gate");
                    Check(flow.Level==levels[i]&&!flow.IsTransitioning&&flow.RunId==run,"summit ending waits for S6 without false transition");
                }
            }
            Check(await flow.SaveAndReturnAsync(),"formal entry sequence saves and releases");
            Check(_errors.Count==0,"no formal entry runtime errors");
        }
    }
}
#endif
