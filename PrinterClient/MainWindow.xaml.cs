using log4net;
using System;
using System.Configuration.Install;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows;

namespace PrinterClient
{
    /// <summary>
    ///     MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string ServiceName = "PrinterService";
        private static readonly ILog Log = LogManager.GetLogger(typeof(MainWindow));
        public static int catchDay;
        public static int videoCacheDay;
        public MainWindow()
        {
            Log.Info("Start:PrinterClient.exe");
            Log.Info("GetParentDirectory：" + GetParentDirectory());
            InitializeComponent();
            Task.Run(async () =>
            {
                _ = StartListening(true);
                while (true)
                {
                    ReadSettings();
                    _ = Cleaner.StartClear();
                    await Task.Delay(TimeSpan.FromDays(1));
                }
            });
            Hide();
        }

        private static void SetAccessControl(string folderPath)
        {
            try
            {
                // 获取文件夹的访问控制列表
                var directoryInfo = new DirectoryInfo(folderPath);
                var directorySecurity = directoryInfo.GetAccessControl();
                // 添加完全控制权限给当前用户
                directorySecurity.AddAccessRule(new FileSystemAccessRule(Environment.UserName,
                    FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                    PropagationFlags.None, AccessControlType.Allow));
                // 设置文件夹的访问控制列表
                directoryInfo.SetAccessControl(directorySecurity);
            }
            catch (Exception ex)
            {
                Log.Error("SetAccessControl", ex);
            }
        }

        public static async Task StartListening(bool isRunning)
        {
            try
            {
                int delayTime = 9880 * 3;
                while (isRunning)
                {
                    var config = new XmlConfig();
                    var deviceSn = config.Read("DeviceSn", "config.xml");
                    if (string.IsNullOrEmpty(deviceSn))
                    {
                        Log.Warn("StartListening 客户端未登录。。。。");
                        await Task.Delay(delayTime);
                        continue;
                    }

                    //log.Info("StartListening");
                    await Task.Run(StartService);
                    await Task.Run(OpenScan);
                    await Task.Run(OpenScreen);
                    await Task.Run(OpenSmart);
                    await Task.Run(OpenFeeder);
                    await Task.Run(DeleteDownload);
                    await Task.Run(StartSpooler);
                    await Task.Delay(delayTime);
                }
            }
            catch (Exception exception)
            {
                Log.Error($"项目启动异常 {exception}");
            }
        }

        public static void StartSpooler()
        {
            try
            {
                var sc = new ServiceController("Spooler");
                if (sc.Status == ServiceControllerStatus.Running) return;
                sc.Start();
                sc.WaitForStatus(ServiceControllerStatus.Running); // 等待执行完成
            }
            catch (Exception ex)
            {
                Log.Error("StartSpooler", ex);
            }
        }

        /// <summary>
        ///     启动服务
        /// </summary>
        /// <returns>是否启动成功</returns>
        public static void StartService()
        {
            try
            {
                //ServiceController sc = new ServiceController(serviceName);
                ////log.Info("sc.Status" + (sc.Status != ServiceControllerStatus.Running));
                //if (sc.Status != ServiceControllerStatus.Running)
                //{
                //    sc.Start();
                //    sc.WaitForStatus(ServiceControllerStatus.Running);  // 等待执行完成
                //}
                if (IsExisted()) UnInstall();
                var processes = Process.GetProcessesByName("PrinterService");
                if (processes.Length > 0)
                {
                    KillProcess(processes);
                    return;
                }

                var process = Process.GetProcessesByName("PrinterService.exe");
                if (process.Length > 0)
                {
                    KillProcess(process);
                    return;
                }

                Cleaner.ClearUserCache("PrinterService");
                var parentDirectory = GetParentDirectory();
                var workingDirectory = Path.Combine(parentDirectory, "Service");
                var executablePath = Path.Combine(GetUserDirectory(), "RestartService.bat");
                var batFileContent = "@echo off\r\n";
                batFileContent += "cd \"" + workingDirectory + "\"\r\n";
                batFileContent += "start \"\" \"..\\Service\\PrinterService.exe\"";
                File.WriteAllText(executablePath, batFileContent);
                Log.Info($"batFileContent:{batFileContent}");
                var startInfo = new ProcessStartInfo
                {
                    FileName = executablePath,
                    WorkingDirectory = workingDirectory, // 设置工作目录
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(startInfo);
                //string fileDirectory = Path.Combine(parentDirectory, "Service");
                //string executablePath = Path.Combine(fileDirectory, "PrinterService.exe");
                //ProcessStartInfo startInfo = new ProcessStartInfo
                //{
                //    FileName = executablePath,
                //    WorkingDirectory = fileDirectory, // 设置工作目录
                //    UseShellExecute = false,
                //    CreateNoWindow = true
                //};
                //Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                Log.Error("StartService", ex);
                //UnInstall();
            }
        }

        /// <summary>
        ///     停止服务
        /// </summary>
        /// <returns>是否停止服务成功，如果服务启动后不可以停止，则抛异常</returns>
        public static bool StopService()
        {
            var sc = new ServiceController(ServiceName);
            if (!sc.CanStop) return false;
            if (sc.Status == ServiceControllerStatus.Stopped) return true;
            try
            {
                sc.Stop();
                sc.WaitForStatus(ServiceControllerStatus.Stopped); // 等待执行完成
            }
            catch
            {
                return false;
            }

            return true;
        }

        /// <summary>
        ///     安装服务
        /// </summary>
        public static void Install()
        {
            if (IsExisted() == false)
            {
                var args = new string[1];
                args[0] = GetServerPath();
                Log.Info("GetServerPath" + args[0]);
                try
                {
                    ManagedInstallerClass.InstallHelper(args);
                }
                catch (Exception ex)
                {
                    Log.Error("Install", ex);
                }
            }

            // 获取当前时间
            var now = DateTime.Now;
            if (now.ToString("HH:mm") == "02:11") StopService();
            StartService();
        }

        /// <summary>
        ///     卸载服务
        /// </summary>
        public static void UnInstall()
        {
            try
            {
                StopService();
                var args = new string[2];
                args[0] = "/u";
                args[1] = GetServerPath();
                ManagedInstallerClass.InstallHelper(args);
            }
            catch (Exception ex)
            {
                //不再抛异常 此处抛异常导致程序无法运行
                //throw ex; 
                Log.Error($"Uninstall: {ex}");
            }
        }

        /// <summary>
        ///     检查服务是否存在
        /// </summary>
        /// <returns></returns>
        public static bool IsExisted()
        {
            var services = ServiceController.GetServices();
            return services.Any(s => s.ServiceName == ServiceName);
        }

        private static string GetServerPath()
        {
            var parentDirectory = GetParentDirectory();
            var workingDirectory = Path.Combine(parentDirectory, "Service");
            return Path.Combine(workingDirectory, ServiceName + ".exe");
        }

        public static string GetParentDirectory()
        {
            var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var parentDirectory = Path.GetDirectoryName(currentDirectory);
            return Path.GetDirectoryName(parentDirectory);
        }

        private static string GetUserDirectory()
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var userDirectory = Path.Combine(localAppData, @"Printer", @"Script");
            if (!Directory.Exists(userDirectory)) Directory.CreateDirectory(userDirectory);
            return userDirectory;
        }



        private static void ReadSettings()
        {
            try
            {
                var xmlConfig = new XmlConfig();
                var number = xmlConfig.Read("CacheDay");
                catchDay = string.IsNullOrEmpty(number) ? 3 : int.Parse(number);
                var videoNumber = xmlConfig.Read("VideoCacheDay");
                videoCacheDay = string.IsNullOrEmpty(videoNumber) ? 7 : int.Parse(videoNumber);
                return;
            }
            catch (Exception)
            {
                // log.Error("ReadSettings", ex);
            }
            catchDay = 3;
            videoCacheDay = 7;
        }

        private static void DeleteDownload()
        {
            var parentDirectory = GetParentDirectory();
            var fileDirectory = Path.Combine(parentDirectory, "Downloads");
            if (!Directory.Exists(fileDirectory))
            {
                Directory.CreateDirectory(fileDirectory);
                return;
            }

            var directories = Directory.GetDirectories(fileDirectory);
            var count = directories.Length;
            // 获取当前日期和时间
            var currentDate = DateTime.Now;
            // 列出过去7天的日期
            var n = catchDay;
            try
            {
                for (var i = n; i < n + count; i++)
                {
                    var pastDate = currentDate.AddDays(-i - 1);
                    var day = pastDate.ToString("yyyyMMdd");
                    var appDir = Path.Combine(fileDirectory, day);
                    if (Directory.Exists(appDir)) Directory.Delete(appDir, true);
                }
            }
            catch (Exception ex)
            {
                Log.Error("DeleteDownload", ex);
            }
        }

        //推送打印队列
        private static void OpenScan()
        {
            try
            {
                var xmlConfig = new XmlConfig();
                var id = xmlConfig.Read("DeviceId");
                var openStatus = xmlConfig.Read("OpenScan");
                if (string.IsNullOrEmpty(id) || id == "0" || string.IsNullOrEmpty(openStatus) ||
                    openStatus == "0") return;
                var processes = Process.GetProcessesByName("PrinterScan");
                if (processes.Length > 0)
                {
                    KillProcess(processes);
                    return;
                }

                var processe = Process.GetProcessesByName("PrinterScan.exe");
                if (processe.Length > 0)
                {
                    KillProcess(processes);
                    return;
                }

                Cleaner.ClearUserCache("PrinterScan");
                var parentDirectory = GetParentDirectory();
                var workingDirectory = Path.Combine(parentDirectory, "plugins");
                var executablePath = Path.Combine(GetUserDirectory(), "RestartScan.bat");
                var batFileContent = "@echo off\r\n";
                batFileContent += "cd \"" + workingDirectory + "\"\r\n";
                batFileContent += "start \"\" \"..\\plugins\\PrinterScan.exe\"";
                File.WriteAllText(executablePath, batFileContent);
                Log.Info($"batFileContent:{batFileContent}");
                var startInfo = new ProcessStartInfo
                {
                    FileName = executablePath,
                    WorkingDirectory = workingDirectory, // 设置工作目录
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                Log.Error("OpenPlugins", ex);
            }
        }

        //推送打印队列
        private static void OpenFeeder()
        {
            try
            {
                var xmlConfig = new XmlConfig();
                var id = xmlConfig.Read("DeviceId", "feeder.xml");
                var openStatus = xmlConfig.Read("OpenFeeder", "feeder.xml");
                if (string.IsNullOrEmpty(id) || id == "0" || string.IsNullOrEmpty(openStatus) ||
                    openStatus == "0") return;
                var processes = Process.GetProcessesByName("PrinterFeeder");
                if (processes.Length > 0)
                {
                    KillProcess(processes);
                    return;
                }

                var process = Process.GetProcessesByName("PrinterFeeder.exe");
                if (process.Length > 0)
                {
                    KillProcess(processes);
                    return;
                }

                Cleaner.ClearUserCache("PrinterFeeder");
                var parentDirectory = GetParentDirectory();
                var workingDirectory = Path.Combine(parentDirectory, "plugins");
                var executablePath = Path.Combine(GetUserDirectory(), "RestartFeeder.bat");
                var batFileContent = "@echo off\r\n";
                batFileContent += "cd \"" + workingDirectory + "\"\r\n";
                batFileContent += "start \"\" \"..\\plugins\\PrinterFeeder.exe\"";
                File.WriteAllText(executablePath, batFileContent);
                Log.Info($"batFileContent:{batFileContent}");
                var startInfo = new ProcessStartInfo
                {
                    FileName = executablePath,
                    WorkingDirectory = workingDirectory, // 设置工作目录
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                Log.Error("OpenFeederPlugins", ex);
            }
        }

        private static void OpenScreen()
        {
            try
            {
                var xmlConfig = new XmlConfig();
                var id = xmlConfig.Read("DeviceId", "screen.xml");
                var openStatus = xmlConfig.Read("OpenScreen", "screen.xml");
                if (string.IsNullOrEmpty(id) || id == "0" || string.IsNullOrEmpty(openStatus) ||
                    openStatus == "0") return;
                var processes = Process.GetProcessesByName("PrinterScreen");
                if (processes.Length > 0)
                {
                    KillProcess(processes);
                    return;
                }

                var process = Process.GetProcessesByName("PrinterScreen.exe");
                if (process.Length > 0)
                {
                    KillProcess(processes);
                    return;
                }

                Cleaner.ClearUserCache("PrinterScreen");
                var parentDirectory = GetParentDirectory();
                var workingDirectory = Path.Combine(parentDirectory, "plugins");
                var executablePath = Path.Combine(GetUserDirectory(), "RestartScreen.bat");
                var batFileContent = "@echo off\r\n";
                batFileContent += "cd \"" + workingDirectory + "\"\r\n";
                batFileContent += "start \"\" \"..\\plugins\\PrinterScreen.exe\"";
                File.WriteAllText(executablePath, batFileContent);
                Log.Info($"batFileContent:{batFileContent}");
                var startInfo = new ProcessStartInfo
                {
                    FileName = executablePath,
                    WorkingDirectory = workingDirectory, // 设置工作目录
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                Log.Error("OpenScreen", ex);
            }
        }

        /// <summary>
        ///     每天凌晨3点杀死进程
        /// </summary>
        /// <param name="processes"></param>
        private static void KillProcess(Process[] processes)
        {
            var currentTime = DateTime.Now;
            if (currentTime.Hour != 3 || currentTime.Minute != 0) return;
            foreach (var process in processes)
            {
                process.Kill();
                process.WaitForExit();
            }

            Console.WriteLine($"软件重启时间:{currentTime}");
        }

        private static void OpenSmart()
        {
            try
            {
                var xmlConfig = new XmlConfig();
                var openStatus = xmlConfig.Read("OpenSmart", "smart.xml");
                if (string.IsNullOrEmpty(openStatus) || openStatus == "0") return;
                var processes = Process.GetProcessesByName("PrinterSmart");
                if (processes.Length > 0) return;
                var process = Process.GetProcessesByName("PrinterSmart.exe");
                if (process.Length > 0) return;
                Cleaner.ClearUserCache("PrinterSmart");
                var parentDirectory = GetParentDirectory();
                var workingDirectory = Path.Combine(parentDirectory, "plugins/smart");
                var executablePath = Path.Combine(GetUserDirectory(), "RestartSmart.bat");
                var batFileContent = "@echo off\r\n";
                batFileContent += "cd \"" + workingDirectory + "\"\r\n";
                batFileContent += "start \"\" \"PrinterSmart.exe\"";
                File.WriteAllText(executablePath, batFileContent);
                Log.Info($"batFileContent:{batFileContent}");
                var startInfo = new ProcessStartInfo
                {
                    FileName = executablePath,
                    WorkingDirectory = workingDirectory, // 设置工作目录
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                Log.Error("OpenSmart", ex);
            }
        }


    }
}