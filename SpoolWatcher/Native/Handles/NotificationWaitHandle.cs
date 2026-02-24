using System;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace SpoolerWatcher
{
    internal class NotificationWaitHandle : WaitHandle
    {
        internal NotificationWaitHandle(IntPtr hNotification)
        {
            SafeWaitHandle = new SafeWaitHandle(hNotification, false);
        }
    }
}