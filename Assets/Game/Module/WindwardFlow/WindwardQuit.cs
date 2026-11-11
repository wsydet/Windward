using Cysharp.Threading.Tasks;
using Ember.Core;
using System;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardFlowModule
    {
        private bool _applicationQuitScheduled;
        // Only normal application exit enters this gate. ScriptReload and forced Play stop
        // keep the framework's no-autosave contract.
        private bool OnApplicationWantsToQuit()
        {
            if (_quitApproved || !FrameworkReady) return true;
            if (!_applicationQuitScheduled)
            {
                _applicationQuitScheduled = true;
                RequestApplicationQuitAfterVetoAsync(_frameworkLifetime).Forget();
            }
            return false;
        }

        private async UniTask RequestApplicationQuitAfterVetoAsync(EmberLifetime lifetime)
        {
            try
            {
                // Leave wantsToQuit before reissuing Quit. Menu cleanup may complete synchronously;
                // a nested Application.Quit here would still be cancelled by the original false result.
                await UniTask.NextFrame(lifetime.Cancellation);
                if (OwnsSession(lifetime)) await RequestQuitAsync();
            }
            catch (OperationCanceledException) when (lifetime.Cancellation.IsCancellationRequested) { }
            finally
            {
                if (ReferenceEquals(lifetime, _frameworkLifetime)) _applicationQuitScheduled = false;
            }
        }

        /// <summary>Normal product exit. A failed save keeps the current session for retry/cancel.</summary>
        public async UniTask<bool> RequestQuitAsync()
        {
            if (!FrameworkReady || RunCommandBusy || ReturnPending || RestartConfirmationPending)
                return false;
            if (Active != null)
            {
                if (EndingPending)
                {
                    // An uncommitted ending must retain its explicit retry/cancel transaction.
                    if (!EndingCommitted || EndingBusy) return false;
                }
                else return await RequestReturnAsync(true);
            }
            else if (_transitioning && !EndingCommitted) return false;

            _quitApproved = true;
            GameLauncher.Instance.Quit();
            return true;
        }
    }
}
