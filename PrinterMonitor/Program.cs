using MonitorFromClient;
using MonitorFromClient.Common;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using TRTCCSharpDemo.Common;

namespace TRTCCSharpDemo
{
    static class Program
    {
        // External function declaration
        [DllImport("User32.dll")]
        private static extern Int32 SetProcessDPIAware();

        public static EventWaitHandle ProgramStarted;

        public static Form1 form;
        private static readonly Mutex Mutex = new Mutex(true, @"Global\PrinterVideo");

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (!Mutex.WaitOne(TimeSpan.Zero, true))
            {
                return;
            }
            ManageLiteAV.CrashDump dump = new ManageLiteAV.CrashDump();
            dump.open();

            // Try to create a named event
            bool createNew;
            ProgramStarted = new EventWaitHandle(false, EventResetMode.AutoReset, "TRTCStartEvent", out createNew);
            PipeClientConfig.Init();
            // If the named event already exists (there is a previous running instance),
            // it is notified of the event and exits
            if (!createNew)
            {
                ProgramStarted.Set();
                return;
            }

            SetProcessDPIAware();   // High DPI is disabled by default to prevent SDK recording errors

            Log.Open();
            // Initialize the Local configuration of the SDK
            DataManager.GetInstance().InitConfig();

            Process processes = Process.GetCurrentProcess();
            Log.I(String.Format("Progress <{0}, {1}>", processes.ProcessName, processes.Id));

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            form = new Form1();
            form.ShowInTaskbar = false; // 不在任务栏显示
            form.Visible = false;
            Application.Run(form);

            // Write the latest Local configuration information before exiting the program.
            DataManager.GetInstance().Uninit();
            DataManager.GetInstance().Dispose();

            Log.Close();

            dump.close();
        }
    }
}
