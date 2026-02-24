using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using log4net;

namespace Printer.Script;

internal class ScannerScript
{
    private const int KEYEVENTF_KEYDOWN = 0x0000; // Key down flag
    private const int KEYEVENTF_KEYUP = 0x0002; // Key up flag
    private const int VK_ESCAPE = 0x1B; // ESC key code
    private readonly ILog log = LogManager.GetLogger(typeof(CurlClient));
    private bool disposedValue;

    public async void StartScanner(string filename)
    {
        // 处理 JavaScript 调用
        log.Info("C# function called from JavaScript");
        await Task.Run(() =>
        {
            var rootFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Downloads");
            var todayFolder = Path.Combine(rootFolder, DateTime.Now.ToString("yyyyMMdd"));
            if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
            var path = Path.Combine(todayFolder, filename + ".jpg");
            //using(ScannerJob scannerJob = new ScannerJob(path))
            //{
            //scannerJob.StartScanner();
            //}
        });
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    private static void SimulateKeyPress(byte keyCode)
    {
        keybd_event(keyCode, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
    }

    private static void SimulateKeyRelease(byte keyCode)
    {
        keybd_event(keyCode, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
    }

    public void CancelFullScreen()
    {
        SimulateKeyPress(VK_ESCAPE);
        // Add a delay to observe the effect (optional)
        Thread.Sleep(1000);
        SimulateKeyRelease(VK_ESCAPE);
    }
}