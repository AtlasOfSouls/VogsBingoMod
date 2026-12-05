/// author: AtlasOfSouls
/// © 2026 AtlasOfSouls

using System;

namespace VogsBingoMod.Threading
{
    internal class MainThreadGoalEvent : MainThreadEventBase
    {
        Action<int, bool, int> callback;
        int colorID;
        bool shouldRemove;
        int slotIndex;

        internal static void SendNewEvent(Action<int, bool, int> callback, int colorID, bool shouldRemove, int slotIndex)
        {
            MainThreadGoalEvent mainThreadGoalEvent = new(callback, colorID, shouldRemove, slotIndex);
        }

        internal MainThreadGoalEvent(Action<int, bool, int> callback, int colorID, bool shouldRemove, int slotIndex)
        {
            this.callback = callback;
            this.colorID = colorID;
            this.slotIndex = slotIndex;
            this.shouldRemove = shouldRemove;
            base.QueueEventWithTimeout();
        }

        internal override void Invoke()
        {
            callback.Invoke(colorID, shouldRemove, slotIndex);
        }
    }
}
