using System;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;

public class DnsConfigurator
{
    private readonly string _interfaceName;

    public DnsConfigurator()
    {
        // 自动获取网络接口名称
        _interfaceName = GetActiveNetworkInterface();
    }

    public void SetDnsServers(string primaryDns, string secondaryDns)
    {
        if (string.IsNullOrEmpty(_interfaceName))
        {
            Console.WriteLine("未找到活动的网络接口。");
            return;
        }


        try
        {
            // 设置主要 DNS 服务器
            ExecuteCommand($"netsh interface ip set dns name=\"{_interfaceName}\" static {primaryDns}");

            // 设置备用 DNS 服务器
            ExecuteCommand($"netsh interface ip add dns name=\"{_interfaceName}\" {secondaryDns} index=2");

            Console.WriteLine("DNS 服务器设置成功。");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"设置 DNS 服务器失败: {ex.Message}");
        }
    }

    private string GetActiveNetworkInterface()
    {
        try
        {
            var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                .Where(nic => nic.OperationalStatus == OperationalStatus.Up)
                .Select(nic => nic.Name);

            return interfaces.FirstOrDefault(); // 返回第一个活动的网络接口名称
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取网络接口失败: {ex.Message}");
            return null;
        }
    }

    private void ExecuteCommand(string command)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c {command}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using (var process = Process.Start(psi))
        {
            process.WaitForExit();
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();

            if (!string.IsNullOrEmpty(output))
                Console.WriteLine("Output: " + output);
            if (!string.IsNullOrEmpty(error))
                Console.WriteLine("Error: " + error);
        }
    }
}