#if UNITY_EDITOR || WINDWARD_RECORDING
using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Ember.Core;
using Game.Module;
using UnityEngine;

namespace Game.WindwardFlow
{
    // Only injected into the recording build's copy of FrameworkScene.
    public sealed class WindwardRecordingEntry : MonoBehaviour
    {
        public WindwardLevel[] levels;
        private static int selection;

#if WINDWARD_RECORDING && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Configure()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-ww-room");
            if (i < 0 || i + 1 >= args.Length || !int.TryParse(args[i + 1], out selection)
                || selection < 1 || selection > 32) selection = 1;
            var root = Path.Combine(Application.persistentDataPath, "Recordings", Guid.NewGuid().ToString("N"));
            PlayerDataModule.Instance.UseDefaultConfigurationForNextInit(root);
        }
#endif

        private async UniTaskVoid Start()
        {
            if (selection == 0) return;
            var token = this.GetCancellationTokenOnDestroy();
            var until = Time.realtimeSinceStartupAsDouble + 60;
            while (GameLauncher.CurrentLifetime == null || GameLauncher.Instance.Fsm == null ||
                   !GameLauncher.Instance.Fsm.Is<MainState>() || GameLauncher.Instance.Fsm.IsTransitioning)
            {
                if (Time.realtimeSinceStartupAsDouble > until) throw new TimeoutException("Recording startup");
                await UniTask.NextFrame(token);
            }
            var level = levels[selection - 1];
            var flow = WindwardFlowModule.Instance;
            if (!await flow.StartNewAsync(level) || flow.Active == null)
                throw new InvalidOperationException("Recording entry failed: " + flow.LastError);
            Ember.Basic.EmberDebug.Log("Windward.Recording", "WW_READY " + selection + " " + level.RoomTrial.startRoom);
        }
    }
}
#endif
