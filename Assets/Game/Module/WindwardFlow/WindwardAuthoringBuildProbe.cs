#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Ember.Core;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>独立构建验收引导副本专用。仅显式命令行启用，存储仍由既有S8隔离入口安装。</summary>
    public sealed class WindwardAuthoringBuildProbe : MonoBehaviour
    {
        [SerializeField] private WindwardLevel _level;
        [SerializeField] private WindwardLevel[] _testLevels = Array.Empty<WindwardLevel>();
        private async UniTaskVoid Start()
        {
            var args=Environment.GetCommandLineArgs();
            if(Array.IndexOf(args,"-windward-authoring-probe")<0)return;
            int index=Array.IndexOf(args,"-windward-s8-root");
            if(index<0||index+1>=args.Length||!Path.IsPathFullyQualified(args[index+1]))throw new InvalidOperationException("构建探针必须使用独立存储根。");
            string root=args[index+1]; string failure=null;
            try
            {
                int selection=Array.IndexOf(args,"-windward-authoring-level");
                if(selection>=0)
                {
                    if(selection+1>=args.Length)throw new InvalidOperationException("缺少构建测试关卡身份。");
                    string requested=args[selection+1];
                    var choices=(_testLevels??Array.Empty<WindwardLevel>()).Where(level=>level!=null&&level.LevelId==requested).ToArray();
                    if(choices.Length!=1)throw new InvalidOperationException("构建测试关卡不在本引导的明确白名单内。");
                    _level=choices[0];
                }
                Application.runInBackground=true;
                double until=Time.realtimeSinceStartupAsDouble+45;
                while(GameLauncher.CurrentLifetime==null||GameLauncher.Instance.Fsm==null||!GameLauncher.Instance.Fsm.Is<MainState>()||GameLauncher.Instance.Fsm.IsTransitioning)
                { if(Time.realtimeSinceStartupAsDouble>until)throw new TimeoutException("构建Main超时。");await UniTask.NextFrame(this.GetCancellationTokenOnDestroy()); }
                bool entered;
                if (_level.RoomTrial?.authoringReview == true)
                {
                    using var entry = _level.CreateEntry();
                    entered = await WindwardFlowModule.Instance.StartAuthoringAsync(_level, entry);
                }
                else entered = await WindwardFlowModule.Instance.StartNewAsync(_level);
                if(!entered)throw new InvalidOperationException(WindwardFlowModule.Instance.LastError);
                if(WindwardFlowModule.Instance.Active==null)throw new InvalidOperationException("构建未激活产品参与者。");
            }
            catch(Exception error){failure=error.ToString();}
            File.WriteAllText(Path.Combine(root,"authoring-entry.json"),Newtonsoft.Json.JsonConvert.SerializeObject(new{level=_level.LevelId,result=failure==null?"READY":"FAILED",failure}));
        }
    }
}
#endif
