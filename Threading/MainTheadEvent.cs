/// author: AtlasOfSouls
/// © 2026 AtlasOfSouls

using System;

namespace VogsBingoMod.Threading
{
    internal class MainThreadEvent : MainThreadEventBase
    {
        Action callback;

        internal static void SendNewEvent(Action callback)
        {
            MainThreadEvent mainThreadEvent = new(callback);
        }

        internal MainThreadEvent(Action callback)
        {
            this.callback = callback;
            base.QueueEventWithTimeout();
        }

        internal override void Invoke()
        {
            callback.Invoke();
        }
    }

    internal class MainThreadEvent<T> : MainThreadEventBase
    {
        Action<T> callback;
        T parameter;

        internal static void SendNewEvent(Action<T> callback, T parameter)
        {
            MainThreadEvent<T> mainThreadEvent = new(callback, parameter);
        }

        internal MainThreadEvent(Action<T> callback, T parameter)
        {
            this.callback = callback;
            this.parameter = parameter;
            base.QueueEventWithTimeout();
        }

        internal override void Invoke()
        {
            callback.Invoke(parameter);
        }
    }
}
