/// author: AtlasOfSouls
/// © 2026 AtlasOfSouls

using System;
using System.Threading;

namespace VogsBingoMod.Threading
{
    internal abstract class MainThreadEventBase
    {
        const int maxQueueAttempts = 10;
        const int timeBetweenQueueAttempts = 100;

        internal abstract void Invoke();

        /// Attempts to queue the event onto the main thread where Unity can handle it safely
        protected void QueueEventWithTimeout()
        {
            int queueAttempts = 0;
            while (!MainThreadEventHandler.TryQueueMainThreadEvent(this) && queueAttempts < maxQueueAttempts)
            {
                queueAttempts++;
                Thread.Sleep(timeBetweenQueueAttempts);
            }
            if (queueAttempts == maxQueueAttempts)
            {
                VogsBingoModPlugin.LogError($"Failed to queue an event to the main thread.");
            }
        }
    }
}
