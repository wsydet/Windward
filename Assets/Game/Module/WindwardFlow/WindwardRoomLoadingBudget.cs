using System;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>Bound background integration work while an interactive room session owns it.
    /// Overlapping chapter owners share the budget; the last owner restores the prior setting.</summary>
    public static class WindwardRoomLoadingBudget
    {
        private static int _owners;
        private static ThreadPriority _previous;
        public static IDisposable Acquire()
        {
            if (_owners++ == 0) { _previous = Application.backgroundLoadingPriority; Application.backgroundLoadingPriority = ThreadPriority.Low; }
            return new Lease();
        }
        private sealed class Lease : IDisposable
        {
            private bool _disposed;
            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                if (--_owners == 0 && Application.backgroundLoadingPriority == ThreadPriority.Low)
                    Application.backgroundLoadingPriority = _previous;
            }
        }
    }
}
