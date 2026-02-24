using System;
using System.Configuration.Install;
using System.Diagnostics;
using System.IO;
using System.ServiceProcess;
using System.Threading;

namespace UnInstall
{
    internal class Program
    {
        private static readonly string serviceName = "PrinterService";
        private static readonly string dbName = "PrinterDb.db";
        private static readonly string clientName = "PrinterClient";
        private static readonly string appName = "无人自助打印";

        private static void Main(string[] args)
        {
            StopService();
            StopClient(clientName);
            StopClient(appName);
            RemoveDatabase();
            Thread.Sleep(6000);
        }

        /// <summary>
        ///     停止服务
        /// </summary>
        /// <returns>是否停止服务成功，如果服务启动后不可以停止，则抛异常</returns>
        public static void StopService()
        {
            var sc = new ServiceController(serviceName);
            if (sc.CanStop && sc.Status != ServiceControllerStatus.Stopped)
                try
                {
                    sc.Stop();
                    sc.WaitForStatus(ServiceControllerStatus.Stopped); // 等待执行完成
                }
                catch
                {
                }

            UnInstall();
        }

        /// <summary>
        ///     卸载服务
        /// </summary>
        public static void UnInstall()
        {
            try
            {
                var args = new string[2];
                args[0] = "/u";
                args[1] = GetServerPath();
                Console.WriteLine($"UnInstall Success PrinterService '{args[1]}'.");
                ManagedInstallerClass.InstallHelper(args);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UnInstall Success PrinterService '{GetServerPath()}'.");
                Console.WriteLine($"UnInstall Error PrinterService '{ex.Message}'.");
            }
        }

        public static void StopClient(string processName)
        {
            // 根据软件名称获取进程数组
            var processes = Process.GetProcessesByName(processName);
            if (processes.Length > 0)
                foreach (var process in processes)
                    try
                    {
                        process.Kill();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error killing process: {ex.Message}");
                    }
            else
                Console.WriteLine($"No processes found with the name '{processName}'.");
        }

        private static string GetServerPath()
        {
            var currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var parentDirectory = Path.GetDirectoryName(currentDirectory);
            var workingDirectory = Path.Combine(parentDirectory, "Service");
            return Path.Combine(workingDirectory, serviceName + ".exe");
        }

        private static void RemoveDatabase()
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var DbPath = Path.Combine(localAppData, @"Printer", @"Database");
            var dbFilePath = Path.Combine(DbPath, dbName);
            File.Delete(dbFilePath);
            Console.WriteLine($"Delete databse '{dbFilePath}'.");
        }
    }
}