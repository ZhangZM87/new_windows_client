using PrinterUtility.Config;
using System.ServiceProcess;
using System;

namespace PrinterService.Config
{
    internal class SpoolerConfig : IInitialize
    {
        public void Initialize()
        {
            string serviceName = "Spooler"; // Print Spooler 服务名称
            try
            {
                using (ServiceController service = new ServiceController(serviceName))
                {
                    if (service.Status == ServiceControllerStatus.Running)
                    {
                        Console.WriteLine("Print Spooler 已经运行，无需操作。");
                    }
                    else
                    {
                        Console.WriteLine("Print Spooler 未运行，正在启动...");
                        service.Start();
                        service.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                        Console.WriteLine("Print Spooler 启动成功！");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"操作失败: {ex.Message}");
            }
        }

        public int Order()
        {
            return 0;
        }
    }
}
