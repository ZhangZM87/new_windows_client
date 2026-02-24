using Newtonsoft.Json;
using PrinterCore.Core;
using PrinterCore.Utils;
using PrinterService.Printer;
using PrinterService.Services;
using PrinterUtility.Http;
using PrinterUtility.Library;
using PrinterUtility.Print;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Printing;
using System.Threading;
using System.Threading.Tasks;

namespace testStatus
{
    internal class Program
    {
        private static DateTime lastTime;
        private static int lastCount;
        private static uint lastJobId;
        private static string lastName;

        private static async Task Main(string[] args)
        {
            /// 锁
            LockController lockController = new LockController();
            lockController.InitLock();
            //lockController.OpenAllLocks(0x01);
            //lockController.OpenLock(0x01, 0x01);
            lockController.QuerySingleLockStatus(1, 1);
            //await Task.Delay(1000);
            //lockController.QueryAllLockStatus(1);

            //lockController.OpenMultipleLocks(0x01, new[] { 1 });
            //while (true)
            //{
            //    lockController.OpenLock(0x01, 0x01);
            //    await Task.Delay(5000);
            //}

            //var ips = await PrinterIp.GetDevicesIp();

            //foreach (var item in ips)
            //{
            //    Console.WriteLine($"{item.Key} : {item.Value}");
            //}

            //UCA2 uca2 = new UCA2();
            //uca2.InitUca();

            //DownloaderManager downloader = new DownloaderManager();
            //await downloader.DownloadFileAsync("https://filesamples.com/samples/video/3gp/sample_1280x720_surfing_with_audio.3gp", "C:\\Users\\MC\\Desktop\\testLog\\temp\\surfing_with_audio.3gp");
            //await downloader.DownloadFileByDirAsync("https://filesamples.com/samples/video/3gp/sample_1280x720_surfing_with_audio.3gp", "C:\\Users\\MC\\Desktop\\testLog\\temp");
            //await downloader.DownloadFileByDirAsync("https://filesamples.com/samples/video/3gp/sample_960x540.3gp", "C:\\Users\\MC\\Desktop\\testLog\\temp");
            //await downloader.DownloadFileAsync("https://filesamples.com/samples/video/3gp/sample_1280x720_surfing_with_audio.3gp", "C:\\Users\\MC\\Desktop\\testLog\\temp\\surfing_with_audio.3gp");
            //await downloader.BatchDownloadFileAsync(new System.Collections.Generic.List<string>() { "https://filesamples.com/samples/video/3gp/sample_1280x720_surfing_with_audio.3gp", "https://filesamples.com/samples/video/3gp/sample_960x540.3gp"}, "C:\\Users\\MC\\Desktop\\testLog\\temp");

            //CheckPrinterStatus();
            #region 打印机状态变更

            //string defaultName = "Brother DCP-T820DW Printer";
            //string printerName = "Canon G5080 series-2";
            //while (true)
            //{
            //    PrintServer ps = new PrintServer();
            //    var print = new PrintQueue(ps, printerName);
            //    var defuault = new LocalPrintServer().DefaultPrintQueue;
            //    print.Refresh();
            //    Console.WriteLine($"打印机{printerName}机盖是否打开{print.IsDoorOpened}");
            //    Console.WriteLine($"打印机{printerName}机盖是否卡纸{print.IsPaperJammed}");
            //    Console.WriteLine($"打印机{printerName}机盖是否脱机{print.IsOffline}");

            //    Console.WriteLine($"默认打印机{defaultName}机盖是否打开{defuault.IsDoorOpened}");
            //    Console.WriteLine($"默认打印机{defaultName}是否卡纸{defuault.IsPaperJammed}");
            //    Console.WriteLine($"默认打印机{defaultName}是否脱机{defuault.IsOffline}");

            //    var message = PrinterStatusByWinApi.GetPrinterStatusMessage(PrinterStatusByWinApi.GetPrinterStatusCodeInt());

            //    Console.WriteLine($"winApi : 打印机状态{message}");
            //    Console.WriteLine($"----------------------------------------------------");
            //    var key = Console.ReadKey();
            //    if (key.Key == ConsoleKey.Escape)
            //        break;
            //}

            #endregion

            #region // 检测打印机状态

            //while (true)
            //{
            //    CheckPrinterStatus();
            //    var key = Console.ReadKey();
            //    if (key.Key == ConsoleKey.Escape)
            //        break;
            //}

            #endregion

            #region 获取打印机ip

            //var printerIp = new PrinterIP();
            //var printerIpAndPort = printerIp.GetPrinterIPAndPort("Canon GX4000 series")；

            #endregion

            #region 监听打印机状态

            //PrinterChangeNotifier.Watcher(); 

            #endregion

            Console.ReadLine();
        }

        /// <summary>
        ///     监听打印机队列任务
        /// </summary>
        private static void ListerPrintJob(string name)
        {
            //IntPtr hPrinter;
            //bool result = OpenPrinter("Brother DCP-T820DW Printer1235", out hPrinter, Zero);
            //Console.WriteLine($"打印机：{name}，位置{hPrinter}");

            //if (!result)
            //{
            //    Console.WriteLine("Failed to open printer");

            //    return;
            //}
            //IntPtr pchange = PrinterWatcher.FindFirstPrinterChangeNotification(name, 0x00000002, Zero);

            //if (hPrinter != Zero)
            //{
            //    Console.WriteLine($"获取打印机：{name}成功，位置{hPrinter}");
            //    try
            //    {
            //        PRINTER_NOTIFY_OPTIONS_TYPE type = new PRINTER_NOTIFY_OPTIONS_TYPE();
            //        type.Type = JOB_NOTIFY_FIELD_PRINTER_NAME; // 监视打印作业的打印机名称变化
            //        type.Count = 1;
            //        type.pFields = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * 1);
            //        Marshal.WriteInt32(type.pFields, 0, JOB_NOTIFY_FIELD_PRINTER_NAME);

            //        // 创建 PRINTER_NOTIFY_OPTIONS 结构体
            //        PRINTER_NOTIFY_OPTIONS options = new PRINTER_NOTIFY_OPTIONS();
            //        options.Version = 2;
            //        options.Flags = 0;
            //        options.Count = 1;
            //        options.pTypes = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(PRINTER_NOTIFY_OPTIONS_TYPE)));

            //        Marshal.StructureToPtr(type, options.pTypes, false);
            //        IntPtr pPrinterNotifyInfo;
            //        int pdwChange;
            //        Console.WriteLine($"打印机：{name}等待事件变化，位置{hPrinter}");

            //        IntPtr hChange = FindFirstPrinterChangeNotification(hPrinter, PRINTER_CHANGE_ADD_JOB, 0, Marshal.AllocHGlobal(Marshal.SizeOf(options)));

            //        WaitForSingleObject(hChange, INFINITE);

            //        Console.WriteLine($"打印机：{name}等待事件完成，位置{hPrinter} change{hChange}");
            //        Console.WriteLine($"打印机：{name}名称发生变化，位置{hPrinter}");
            //        bool fcnreturn = FindNextPrinterChangeNotification(hChange, out pdwChange, Marshal.AllocHGlobal(Marshal.SizeOf(options)), out pPrinterNotifyInfo);

            //        if (fcnreturn && pdwChange == PRINTER_CHANGE_ADD_JOB)
            //        {
            //            Console.WriteLine($"打印机：{name}名称发生变化，位置{hPrinter}");
            //        }

            //    }
            //    catch (ThreadInterruptedException)
            //    {
            //        // Handle interruption.
            //    }
            //    finally
            //    {
            //        PrinterWatcher.FindClosePrinterChangeNotification(hPrinter);
            //    }
            //}
        }

        private static void ListerPrintJob1(string name)
        {
            //    IntPtr hPrinter;
            //    bool result = OpenPrinter(name, out hPrinter, Zero);
            //    Console.WriteLine($"打印机：{name}，位置{hPrinter}");

            //    if (!result)
            //    {
            //        Console.WriteLine("Failed to open printer");
            //        return;
            //    }

            //    if (hPrinter != Zero)
            //    {
            //        Console.WriteLine($"获取打印机：{name}成功，位置{hPrinter}");
            //        try
            //        {
            //            // 创建 PRINTER_NOTIFY_OPTIONS_TYPE 结构体
            //            PRINTER_NOTIFY_OPTIONS_TYPE type = new PRINTER_NOTIFY_OPTIONS_TYPE();
            //            type.Type = JOB_NOTIFY_FIELD_PRINTER_NAME; // 监视打印作业的打印机名称变化
            //            type.Count = 1;
            //            type.pFields = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * 1);
            //            Marshal.WriteInt32(type.pFields, 0, JOB_NOTIFY_FIELD_PRINTER_NAME);
            //            // 创建 PRINTER_NOTIFY_OPTIONS 结构体
            //            PRINTER_NOTIFY_OPTIONS options = new PRINTER_NOTIFY_OPTIONS();
            //            options.Version = 2;
            //            options.Flags = 0;
            //            options.Count = 1;
            //            options.pTypes = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(PRINTER_NOTIFY_OPTIONS_TYPE)));
            //            Marshal.StructureToPtr(type, options.pTypes, false);
            //            // 调用 FindFirstPrinterChangeNotification 函数
            //            IntPtr hChange;
            //            hChange = FindFirstPrinterChangeNotification(hPrinter, PRINTER_CHANGE_ADD_JOB, 0, Marshal.AllocHGlobal(Marshal.SizeOf(options)));

            //            Console.WriteLine($"hChange{hChange}");
            //            // 此处应有一个循环或事件处理机制来持续监听变化
            //            while (true)
            //            {
            //                int pdwChange;
            //                IntPtr pPrinterNotifyInfo;
            //                //Console.WriteLine($"hChange：{hChange}， Marshal.AllocHGlobal(Marshal.SizeOf(options)) {Marshal.AllocHGlobal(Marshal.SizeOf(options))}位置{hPrinter}");

            //                Boolean fcnreturn;
            //                fcnreturn = FindNextPrinterChangeNotification(hChange, out pdwChange, Marshal.AllocHGlobal(Marshal.SizeOf(options)), out pPrinterNotifyInfo);
            //                //Console.WriteLine(fcnreturn);
            //                if (fcnreturn)
            //                {
            //                    Console.WriteLine($"打印机：{name}获取变化失败，位置{hPrinter}");
            //                }

            //                if (fcnreturn && (pdwChange & JOB_NOTIFY_FIELD_PRINTER_NAME) != 0)
            //                {
            //                    Console.WriteLine($"打印机：{name}名称发生变化，位置{hPrinter}");
            //                }
            //                else if (fcnreturn && (pdwChange & PRINTER_CHANGE_ADD_JOB) != 0)
            //                {
            //                    Console.WriteLine($"打印机：{name}添加了新的打印作业，位置{hPrinter}");
            //                }
            //                // 处理其他变化类型...
            //            }
            //        }
            //        catch (ThreadInterruptedException)
            //        {
            //            // Handle interruption.
            //        }
            //        finally
            //        {
            //            FindClosePrinterChangeNotification(hPrinter); // 使用正确的句柄关闭通知
            //        }
            //    }
        }

        private static async void CheckPrinterStatus()
        {
            Console.WriteLine("检测开始");

            var ips = await PrinterIp.GetDeviceIpList();
            Console.WriteLine("================================");

            foreach (var ip in ips)
            {
                var mib = PrinterUtility.Mib.MibInfos.GetPrinterMib(ip.Value[0], ip.Key);
                Console.WriteLine($"{JsonConvert.SerializeObject(mib)}");
                Console.WriteLine();
                var tempPrinter = new CloudPrinter { PrinterName = ip.Key };
                PrinterStatusHelper.PrinterMibStatus(mib, tempPrinter);
                Console.WriteLine($"{tempPrinter.PrinterName}:{(tempPrinter.PrinterStatus == 0 ? "打印机故障" : "打印机正常")}" +
                                  $"{(tempPrinter.IsOffline == 1 ? "打印机离线" : string.Empty)} " +
                                  $"{(tempPrinter.IsPaperJammed == 1 ? "打印机卡纸" : string.Empty)} " +
                                  $"{(tempPrinter.IsTonerLow == 1 ? "打印机缺墨" : string.Empty)} " +
                                  $"{(tempPrinter.IsCoverOpen == 1 ? "打印机机盖打开" : string.Empty)} " +
                                  $"{(tempPrinter.IsOutOfPaper == 1 ? "打印机缺纸" : string.Empty)} " +
                                  $"{(tempPrinter.IsDoorOpened == 1 ? "打印机纸盒拉出" : string.Empty)} ");
                Console.WriteLine("");
            }

            Console.WriteLine("检测完成");
        }

        private static void GetLastPrinterFileTime()
        {
            //PauseQueue("Brother DCP-T820DW");
            var directoryPath = @"C:\Windows\System32\spool\PRINTERS"; // 替换为你的目录路径
            var directoryInfo = new DirectoryInfo(directoryPath);
            GetLastPrintJob();
            if (directoryInfo.Exists)
                while (true)
                {
                    // 获取目录下的所有文件
                    var files = directoryInfo.GetFiles();
                    if (files.Length > 0)
                    {
                        // 使用 LINQ 查询获取最新修改时间的文件
                        //Console.WriteLine($"文件个数为：{files.Length}。");
                        var latestFile = files.OrderByDescending(f => f.LastWriteTime).First();
                        var name = latestFile.Name.Substring(0, latestFile.Name.LastIndexOf("."));
                        if (files.Length > lastCount && int.TryParse(name, out _) && name != lastName)
                        {
                            PausePrintJob();
                            //Console.WriteLine($"最新修改时间的文件是：{latestFile.Name}, 修改时间：{latestFile.LastWriteTime}");
                            lastTime = latestFile.LastWriteTime;
                        }

                        lastName = name;
                        lastCount = files.Length;
                    }
                    //Console.WriteLine("目录中没有文件。");
                }

            Console.WriteLine("指定的目录不存在。");
        }

        private static void GetPrinterJobsQueue()
        {
            var query = new WqlEventQuery("__InstanceCreationEvent", new TimeSpan(0, 0, 1),
                "TargetInstance isa 'Win32_PrintJob'");
            var watcher = new ManagementEventWatcher(query);
            watcher.EventArrived += PrintJobCreated;
            watcher.Start();
            Console.WriteLine("正在监听打印队列中的新打印任务。按任意键退出...");
            Console.ReadKey();
            watcher.Stop();
        }

        private static void PrintJobCreated(object sender, EventArrivedEventArgs e)
        {
            var targetInstance = (ManagementBaseObject)e.NewEvent["TargetInstance"];
            var documentName = (string)targetInstance["Document"];
            var printerName = (string)targetInstance["Name"];

            Console.WriteLine("打印任务已创建：文档名称：" + documentName + "，打印机名称：" + printerName);
            // 获取打印任务的句柄
            var jobId = (uint)targetInstance["JobId"];
            // 暂停打印任务
            PauseQueue(printerName.Substring(0, printerName.LastIndexOf(",")));
            //PrinterWinSpool.PausePrinter();
            //PausePrintJob(jobId);
        }

        private static void PauseQueue(string printerName)
        {
            Thread.Sleep(100);
            var PrintS = new PrintServer();
            var PrintQ = new PrintQueue(PrintS, printerName, PrintSystemDesiredAccess.AdministratePrinter);
            Console.WriteLine("打印机开始暂停");
            PrintQ.Pause();
            Console.WriteLine("打印机已暂停");
            PrintQ.Resume();
            //Console.WriteLine("打印任务已启动");
            // 获取本地打印服务器
            //LocalPrintServer printServer = new LocalPrintServer();
            //// 查找指定名称的打印机
            //PrintQueue printerQueue = printServer.GetPrintQueue(printerName);

            //Console.WriteLine($"打印机:{printerName}:{printerQueue}");
            //if (printerQueue != null)
            //{
            //    // 暂停打印任务
            //    Console.WriteLine("打印任务开始暂停");
            //    printerQueue.Pause();
            //    Console.WriteLine("打印任务已暂停");
            //}
            //else
            //{
            //    Console.WriteLine("找不到指定名称的打印机");
            //}
        }

        private static void GetLastPrintJob()
        {
            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob");
            foreach (ManagementObject printJob in searcher.Get())
            {
                var id = printJob["JobId"].ToString();
                lastJobId = uint.Parse(id);
            }

            Console.WriteLine($"打印队列最后ID：{lastJobId}。");
        }

        private static void PausePrintJob()
        {
            var jobId = lastJobId + 1;
            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob WHERE JobId=" + jobId);
            if (searcher.Get().Count == 0)
            {
                Console.WriteLine($"任务ID：{jobId} 不存在。");
                searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob");
            }

            foreach (ManagementObject printJob in searcher.Get())
            {
                var id = printJob["JobId"].ToString();
                var document = printJob["Document"].ToString();
                var status = printJob["JobStatus"].ToString();
                if (status == "已暂停") continue;
                Console.WriteLine($"打印ID:{id};打印任务{document} {status}。");

                printJob.InvokeMethod("Pause", null);
                status = printJob["JobStatus"].ToString();
                Console.WriteLine($"打印ID:{id};打印状态{document} {status}。");
                lastJobId = uint.Parse(id);
                //Thread.Sleep(2000);
                //printJob.InvokeMethod("Resume", null);
                //Console.WriteLine($"打印任务{document}已重启。");
            }
            //GetLastPrintJob();
        }

        private static void GetPrinterStatus()
        {
            // 创建本地打印服务器对象
            using (var printServer = new LocalPrintServer())
            {
                // 获取本地打印机队列集合
                var printQueues = printServer.GetPrintQueues();
                // 遍历打印机队列并获取状态信息
                foreach (var printQueue in printQueues)
                    // 在UI中显示打印机名称和状态信息
                    printQueue.Refresh();
            }
        }

        private static void GetOFFlinePrinterStatus(string printerName)
        {
            var isOffline = PrinterStatusChecker.IsPrinterOffline(printerName);

            if (isOffline)
                Console.WriteLine("The printer is offline.");
            else
                Console.WriteLine("The printer is online.");
        }

        /// <summary>
        ///     重启电脑
        /// </summary>
        public static void RestartSystem()
        {
            // Kill all running applications
            var killProcessInfo = new ProcessStartInfo("taskkill", "/F /IM *");
            killProcessInfo.CreateNoWindow = true;
            killProcessInfo.UseShellExecute = false;
            Process.Start(killProcessInfo).WaitForExit(); // Wait for the process to complete

            var processInfo = new ProcessStartInfo("shutdown", "/r /t 0");
            processInfo.CreateNoWindow = true;
            processInfo.UseShellExecute = false;
            Process.Start(processInfo);
        }
    }
}