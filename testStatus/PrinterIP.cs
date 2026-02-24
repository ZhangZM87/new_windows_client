using System.Collections.Generic;
using System.Management;
using System.Security.AccessControl;
using Microsoft.Win32;

namespace testStatus
{
    internal class PrinterIP
    {
        /// <summary>
        ///     获取打印机的IP地址和端口号
        /// </summary>
        /// <param name="printerName">打印机名称</param>
        public KeyValuePair<string, int> GetPrinterIPAndPort(string printerName)
        {
            var port = GetPrinterPropertyValue(printerName, "PortName");
            //Query portName's property from regedit
            var portQuerys = GetPortQuerys(port);
            foreach (var portQuery in portQuerys)
            {
                var portKey = Registry.LocalMachine.OpenSubKey(portQuery, RegistryKeyPermissionCheck.Default,
                    RegistryRights.QueryValues);
                if (portKey != null)
                {
                    /*
                     * 取IP的时候要特别注意，如果端口类型为"Advanced Port Monitor"，那么IP地址会保存到IPAddress属性中
                     * 如果端口类型为"Standard Tcp/Ip Port",那么IP地址会保存到HostName属性中。
                     */
                    var IPValue = portKey.GetValue("IPAddress", string.Empty,
                        RegistryValueOptions.DoNotExpandEnvironmentNames);
                    var portValue = portKey.GetValue("PortNumber", string.Empty,
                        RegistryValueOptions.DoNotExpandEnvironmentNames);
                    if (IPValue != null && portValue != null)
                        return new KeyValuePair<string, int>(IPValue.ToString(), (int)portValue);
                }
            }

            return new KeyValuePair<string, int>();
        }

        private string[] GetPortQuerys(string portName)
        {
            return new[]
            {
                @"System\CurrentControlSet\Control\Print\Monitors\Advanced Port Monitor\Ports\" + portName,
                @"System\CurrentControlSet\Control\Print\Monitors\Local Port\Ports\" + portName,
                @"System\CurrentControlSet\Control\Print\Monitors\Standard TCP/IP Port\Ports\" + portName,
                @"System\CurrentControlSet\Control\Print\Monitors\USB Monitor\Ports\" + portName,
                @"System\CurrentControlSet\Control\Print\Monitors\WSD Port\Ports\" + portName
            };
        }


        /// <summary>
        ///     get printer property value
        ///     使用WMI查询打印机的信息，需要打开windows management instrumentation服务
        /// </summary>
        public string GetPrinterPropertyValue(string printerName, string propertyName)
        {
            var propertyValue = string.Empty;
            //Query printer's portName from WIN32_Printer
            var query = string.Format("SELECT * from Win32_Printer WHERE Name = '{0}'", printerName);
            var searcher = new ManagementObjectSearcher(query);
            var managementObjects = searcher.Get();
            foreach (ManagementObject managementObject in managementObjects)
            {
                var propertyData = managementObject.Properties[propertyName];
                if (propertyData != null) propertyValue = propertyData.Value.ToString();
            }

            return propertyValue;
        }
    }
}