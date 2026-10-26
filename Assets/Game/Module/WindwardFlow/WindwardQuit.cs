using Cysharp.Threading.Tasks;
using Ember.Core;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardFlowModule
    {
        // Only normal application exit enters this gate. ScriptReload and forced Play stop
        // keep the framework's no-autosave contract.
        private bool OnApplicationWantsToQuit()
        {
            if (_quitApproved || !FrameworkReady) return true;
            RequestQuitAsync().Forget();
            return false;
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
