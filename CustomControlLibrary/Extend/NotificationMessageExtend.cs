using HandyControl.Controls;
using System.Windows;

namespace CustomControlLibrary.Extend
{
    public static class NotificationMessageExtend
    {
        /// <summary>
        ///     将一个通知窗口移动到屏幕中央
        /// </summary>
        /// <param name="notification"></param>
        public static Notification MoveCenter(this Notification notification)
        {
            var desktopWorkingArea = SystemParameters.WorkArea;
            var screenWidth = desktopWorkingArea.Width;
            var screenHeight = desktopWorkingArea.Height;
            var windowWidth = notification.Width;
            var windowHeight = notification.Height;
            notification.Left = screenWidth / 2 - windowWidth / 2;
            notification.Top = screenHeight / 2 - windowHeight / 2;
            return notification;
        }
    }
}
