//using System;
//using System.Runtime.InteropServices;

//namespace CustomControlLibrary.Util
//{
//    public class NativeWindowMethods
//    {
//        private const int SW_SHOWMAXIMIZED = 3;
//        private const int SW_HIDE = 0;
//        private const int SW_SHOW = 1;
//        private const uint SWP_NOSIZE = 0x0001;
//        private const uint SWP_NOMOVE = 0x0002;
//        private const uint SWP_NOZORDER = 0x0004;
//        private const uint SWP_FRAMECHANGED = 0x0020;
//        private const uint SWP_NOOWNERZORDER = 0x0200;
//        private const uint SWP_HIDEWINDOW = 0x0080;
//        private const uint SWP_SHOWWINDOW = 0x0040;
//        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
//        private static readonly IntPtr HWND_TOP = new(0);
//        private const int WM_CLOSE = 0x0010;
//        const int GWL_EXSTYLE = -20;
//        const uint WS_EX_TOPMOST = 0x00000008;
//        private const uint WS_EX_TRANSPARENT = 0x00000020;
//        const uint WS_EX_LAYERED = 0x00080000;
//        const uint LWA_ALPHA = 0x00000002;
//        [DllImport("user32.dll")]
//        private static extern int FindWindow(string lpClassName, string lpWindowName);

//        [DllImport("user32.dll")]
//        private static extern int ShowWindow(int hWnd, int nCmdShow);

//        [DllImport("user32.dll")]
//        private static extern bool SetWindowPos(
//            IntPtr hWnd,
//            IntPtr hWndInsertAfter,
//            int X,
//            int Y,
//            int cx,
//            int cy,
//            uint uFlags
//        );

//        [DllImport("user32.dll")]
//        static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

//        [DllImport("user32.dll", SetLastError = true)]
//        static extern uint GetWindowLong(IntPtr hWnd, int nIndex);

//        [DllImport("user32.dll", SetLastError = true)]
//        public static extern bool MoveWindow(
//            IntPtr hWnd,
//            int X,
//            int Y,
//            int nWidth,
//            int nHeight,
//            bool bRepaint
//        );

//        [DllImport("user32.dll", SetLastError = true)]
//        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

//        [DllImport("user32.dll", SetLastError = true)]
//        public static extern bool SetLayeredWindowAttributes(
//            IntPtr hwnd,      // 窗口句柄
//            uint crKey,       // 透明颜色键（RGB），0 表示禁用颜色键
//            byte bAlpha,      // 透明度（0 表示完全透明，255 表示完全不透明）
//            uint dwFlags      // 属性标志，可以是 LWA_COLORKEY 或 LWA_ALPHA
//        );

//        public static void ShowWindowsPosTop(
//            IntPtr hWnd,
//            int posX,
//            int posY,
//            int externalAppWidth,
//            int externalAppHeight
//        )
//        {
//            //// 设置窗口扩展样式为“始终在顶层”
//            //SetWindowLong(hWnd, GWL_EXSTYLE, GetWindowLong(hWnd, GWL_EXSTYLE) | WS_EX_TOPMOST);
//            // 将外部程序窗口移动到 WPF 窗口中心并置顶
//            SetWindowPos(
//                hWnd,
//                HWND_TOPMOST,
//                posX,
//                posY,
//                externalAppWidth,
//                externalAppHeight,
//                SWP_NOSIZE | SWP_NOMOVE
//            );
//        }

//        public static void DisableWindowClicks(IntPtr hWnd)
//        {
//            // 获取窗口当前的扩展样式
//            uint exStyle = GetWindowLong(hWnd, GWL_EXSTYLE);

//            // 添加 WS_EX_LAYERED 和 WS_EX_TRANSPARENT 样式
//            SetWindowLong(hWnd, GWL_EXSTYLE, exStyle | WS_EX_LAYERED | WS_EX_TRANSPARENT);

//            // 将窗口不透明度设置为 100%（完全不透明）
//            SetLayeredWindowAttributes(hWnd, 0, 255, LWA_ALPHA);
//        }

//        public static void EnableWindowClicks(IntPtr hWnd)
//        {
//            // 恢复原来的扩展样式，移除 WS_EX_TRANSPARENT
//            uint exStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
//            SetWindowLong(hWnd, GWL_EXSTYLE, exStyle & ~WS_EX_TRANSPARENT);
//        }

//        public static void MoveExternalWindow(
//            IntPtr hWnd,
//            int posX,
//            int posY,
//            int width,
//            int height
//        )
//        {
//            if (hWnd == IntPtr.Zero)
//            {
//                return;
//            }

//            MoveWindow(hWnd, posX, posY, width, height, true);
//        }

//        public static void CloseWindowByHandle(IntPtr windowHandle)
//        {
//            if (windowHandle == IntPtr.Zero)
//            {
//                return;
//            }
//            // 发送关闭消息到指定的窗口句柄
//            PostMessage(windowHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
//        }

//        //隐藏任务栏
//        public static void HideTaskbar()
//        {
//            var taskbarHandle = NativeWindowMethods.FindWindow("Shell_TrayWnd", null);
//            if (taskbarHandle != 0)
//                NativeWindowMethods.ShowWindow(taskbarHandle, NativeWindowMethods.SW_HIDE);
//        }

//        //显示任务栏
//        public static void ShowTaskbar()
//        {
//            var taskbarHandle = NativeWindowMethods.FindWindow("Shell_TrayWnd", null);
//            if (taskbarHandle != 0)
//                NativeWindowMethods.ShowWindow(taskbarHandle, NativeWindowMethods.SW_SHOW);
//        }
//    }
//}
