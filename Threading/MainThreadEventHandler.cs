/// author: AtlasOfSouls
/// © 2026 AtlasOfSouls

using System.Collections.Generic;

namespace VogsBingoMod.Threading
{
    internal static class MainThreadEventHandler
    {
        static bool isLocked = false;
        static Queue<MainThreadEventBase> eventsToRun = new();

        /// Update should always run from the main Unity thread
        internal static void Update()
        {
            if (!isLocked)
            {
                isLocked = true;
                while (eventsToRun.Count > 0)
                {
                    MainThreadEventBase currentEvent = eventsToRun.Dequeue();
                    currentEvent.Invoke();
                }
                isLocked = false;
            }
        }

        /// Queued events should come from non-main threads, but nothing should break if it is for some reason
        internal static bool TryQueueMainThreadEvent(MainThreadEventBase eventToRun)
        {
            if (!isLocked)
            {
                isLocked = true;
                eventsToRun.Enqueue(eventToRun);
                isLocked = false;
                return true;
            } else
            {
                return false;
            }
        }
    }
}
