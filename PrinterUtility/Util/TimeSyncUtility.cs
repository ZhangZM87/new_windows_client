using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace PrinterUtility.Util;

public class TimeSyncUtility
{
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetSystemTime(ref SYSTEMTIME st);

    public static async Task SyncTimeAsync()
    {
        try
        {
            // 从 NTP 服务器获取当前 UTC 时间
            var utcTime = await GetNetworkTimeAsync("time.windows.com");

            // 设置系统时间
            SetSystemDateTime(utcTime);
            Console.WriteLine($"时间已同步为：{utcTime}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"时间同步失败：{ex.Message}");
        }
    }

    private static void SetSystemDateTime(DateTime utcDateTime)
    {
        var st = new SYSTEMTIME
        {
            wYear = (ushort)utcDateTime.Year,
            wMonth = (ushort)utcDateTime.Month,
            wDay = (ushort)utcDateTime.Day,
            wHour = (ushort)utcDateTime.Hour,
            wMinute = (ushort)utcDateTime.Minute,
            wSecond = (ushort)utcDateTime.Second,
            wMilliseconds = (ushort)utcDateTime.Millisecond
        };

        // 调用 Windows API 将 UTC 时间设置为系统时间
        if (!SetSystemTime(ref st)) throw new InvalidOperationException("无法设置系统时间");
    }

    private static async Task<DateTime> GetNetworkTimeAsync(string ntpServer)
    {
        // 使用 UDP 协议从 NTP 服务器获取时间
        const int NTPDataLength = 48;
        var ntpData = new byte[NTPDataLength];
        ntpData[0] = 0x1B; // NTP 请求的设置

        var addresses = await Dns.GetHostAddressesAsync(ntpServer);
        var ipEndPoint = new IPEndPoint(addresses[0], 123); // NTP 使用 123 端口
        using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
        {
            socket.Connect(ipEndPoint);
            socket.Send(ntpData);
            socket.Receive(ntpData);
        }

        // 从返回的 NTP 数据中解析 UTC 时间
        ulong intPart = BitConverter.ToUInt32(ntpData, 40);
        ulong fractPart = BitConverter.ToUInt32(ntpData, 44);
        intPart = SwapEndianness(intPart);
        fractPart = SwapEndianness(fractPart);
        var milliseconds = intPart * 1000 + fractPart * 1000 / 0x100000000L;

        var networkDateTime = new DateTime(1900, 1, 1).AddMilliseconds((long)milliseconds);
        return networkDateTime;
    }

    private static uint SwapEndianness(ulong x)
    {
        return (uint)(((x & 0x000000ff) << 24) +
                      ((x & 0x0000ff00) << 8) +
                      ((x & 0x00ff0000) >> 8) +
                      ((x & 0xff000000) >> 24));
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SYSTEMTIME
    {
        public ushort wYear;
        public ushort wMonth;
        public ushort wDayOfWeek;
        public ushort wDay;
        public ushort wHour;
        public ushort wMinute;
        public ushort wSecond;
        public ushort wMilliseconds;
    }
}