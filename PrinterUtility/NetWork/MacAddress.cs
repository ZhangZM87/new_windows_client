using System.Linq;
using System.Net.NetworkInformation;

namespace PrinterUtility.NetWork
{
    public class MacAddress
    {
        /// <summary>
        /// 获取默认网卡
        /// </summary>
        /// <returns></returns>
        public static string GetDefaultMacAddress()
        {
            var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();

            // 获取活动的、非虚拟的网卡
            var defaultInterface = networkInterfaces
                .FirstOrDefault(nic => nic.OperationalStatus == OperationalStatus.Up && !nic.Description.Contains("Virtual"));

            return defaultInterface?.GetPhysicalAddress().ToString();
        }
    }
}
