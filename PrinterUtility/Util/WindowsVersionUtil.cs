using System;
using System.Runtime.InteropServices;
using System.Security;

namespace PrinterUtility.Util;

public class WindowsVersionUtil
{
    [SecurityCritical]
    [DllImport("ntdll.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    internal static extern int RtlGetVersion(ref OSVERSIONINFOEX versionInfo);


    private static Version GetVersion()
    {
        var osVersionInfo = new OSVERSIONINFOEX { OSVersionInfoSize = Marshal.SizeOf(typeof(OSVERSIONINFOEX)) };
        if (RtlGetVersion(ref osVersionInfo) != 0)
        {
            // 错误处理
            Console.WriteLine("RtlGetVersion Error!");
            return new Version();
        }

        return new Version($"{osVersionInfo.MajorVersion}.{osVersionInfo.MinorVersion}.{osVersionInfo.BuildNumber}");
    }


    public static bool IsWindows7()
    {
        var version = GetVersion();
        // Windows 7 主版本号为 6，次版本号为 1
        return version.Major == 6 && version.Minor == 1;
    }

    public static bool IsWindows10()
    {
        var version = GetVersion();
        // Windows 10 主版本号为 10
        return version.Major == 10 && version.Build <= 19044; // Windows 10 最新的内部版本号
    }

    public static bool IsWindows11()
    {
        var version = GetVersion();
        // Windows 11 主版本号为 10，但内部版本号更高
        return version.Major == 10 && version.Build > 19044;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct OSVERSIONINFOEX
    {
        // The OSVersionInfoSize field must be set to Marshal.SizeOf(typeof(OSVERSIONINFOEX))
        internal int OSVersionInfoSize;
        internal int MajorVersion;
        internal int MinorVersion;
        internal int BuildNumber;
        internal int PlatformId;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        internal string CSDVersion;

        internal ushort ServicePackMajor;
        internal ushort ServicePackMinor;
        internal short SuiteMask;
        internal byte ProductType;
        internal byte Reserved;
    }
}