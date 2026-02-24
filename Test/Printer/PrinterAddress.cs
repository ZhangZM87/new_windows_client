using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Test.PrinterTest;

public class PrinterAddress
{
    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool EnumPrinters(EnumPrinterFlags Flags, string Name, int Level, IntPtr pPrinterEnum,
        int cbBuf, out int pcbNeeded, out int pcReturned);

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool GetPrinter(IntPtr hPrinter, int level, IntPtr pPrinter, int cbBuf, out int pcbNeeded);

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool OpenPrinter(string szPrinter, out IntPtr hPrinter, IntPtr pd);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr hObject);

    public static Dictionary<string, string> GetPrinterNamesAndIPAddresses()
    {
        var printerNamesAndIPs = new Dictionary<string, string>();
        const int LEVEL_2 = 2;
        const int LEVEL_4 = 4;

        var hPrinter = IntPtr.Zero;
        var needed = 0;
        var returned = 0;

        // 枚举所有网络打印机
        if (EnumPrinters(EnumPrinterFlags.PRINTER_ENUM_NETWORK, null, LEVEL_2, IntPtr.Zero, 0, out needed,
                out returned))
            if (needed > 0)
            {
                var buffer = Marshal.AllocHGlobal(needed);
                try
                {
                    if (EnumPrinters(EnumPrinterFlags.PRINTER_ENUM_NETWORK, null, LEVEL_2, buffer, needed, out needed,
                            out returned))
                    {
                        var count = returned * Marshal.SizeOf(typeof(PRINTER_INFO_2));
                        var printers = new PRINTER_INFO_2[returned];
                        Marshal.StructureToPtr(printers, buffer, true);

                        foreach (var printer in printers)
                            if (OpenPrinter(Marshal.PtrToStringAuto(printer.pName), out hPrinter, IntPtr.Zero))
                                try
                                {
                                    // 获取打印机详细信息
                                    var needed4 = 0;
                                    if (GetPrinter(hPrinter, LEVEL_4, IntPtr.Zero, 0, out needed4))
                                    {
                                        var printerInfoBuffer = Marshal.AllocHGlobal(needed4);
                                        try
                                        {
                                            if (GetPrinter(hPrinter, LEVEL_4, printerInfoBuffer, needed4, out needed4))
                                            {
                                                var printerInfo =
                                                    (PRINTER_INFO_4)Marshal.PtrToStructure(printerInfoBuffer,
                                                        typeof(PRINTER_INFO_4));
                                                var networkAddress =
                                                    Marshal.PtrToStringAuto(printerInfo.pNetworkAddress);
                                                var printerName = Marshal.PtrToStringAuto(printerInfo.pName);
                                                if (!string.IsNullOrEmpty(networkAddress))
                                                    printerNamesAndIPs[printerName] = networkAddress;
                                            }
                                        }
                                        finally
                                        {
                                            Marshal.FreeHGlobal(printerInfoBuffer);
                                        }
                                    }
                                }
                                finally
                                {
                                    CloseHandle(hPrinter);
                                }
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(buffer);
                }
            }

        return printerNamesAndIPs;
    }
}

public enum EnumPrinterFlags : uint
{
    PRINTER_ENUM_LOCAL = 0x00000001,
    PRINTER_ENUM_CONNECTIONS = 0x00000002,
    PRINTER_ENUM_REMOTE = 0x00000004,
    PRINTER_ENUM_SHARED = 0x00000008,
    PRINTER_ENUM_NETWORK = 0x00000010,
    PRINTER_ENUM_EXPAND = 0x00000020,
    PRINTER_ENUM_CONTAINER = 0x00000040,
    PRINTER_ENUM_FAVORITE = 0x00000080,
    PRINTER_ENUM_ALL = 0x000000FF
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
public struct PRINTER_INFO_2
{
    public int Flags;
    public IntPtr pDescription;
    public IntPtr pName;
    public IntPtr pComment;
    public IntPtr pLocation;
    public int dwDevModeOffset;
    public int dwSepFileOffset;
    public int dwPrintProcessorOffset;
    public int dwDatatypeOffset;
    public int dwParametersOffset;
    public int dwDriverOffset;
    public int dw港Offset;
    public int dwSecurityDescriptorOffset;
    public int Attributes;
    public IntPtr pSecurityDescriptor;
    public IntPtr pDeviceName;
    public short cJobs;
    public short AveragePPM;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
public struct PRINTER_INFO_4
{
    public int Flags;
    public IntPtr pDescription;
    public IntPtr pName;
    public IntPtr pComment;
    public IntPtr pLocation;
    public int dwDevModeOffset;
    public int dwSepFileOffset;
    public int dwPrintProcessorOffset;
    public int dwDatatypeOffset;
    public int dwParametersOffset;
    public int dwDriverOffset;
    public int dw港Offset;
    public int dwSecurityDescriptorOffset;
    public int Attributes;
    public IntPtr pSecurityDescriptor;
    public IntPtr pDeviceName;
    public short cJobs;
    public short AveragePPM;
    public IntPtr pNetworkAddress;
    public IntPtr pPortName;
    public IntPtr pShareName;
    public IntPtr pPrinterPath;
    public IntPtr pSecurityName;
    public IntPtr pServerName;
    public IntPtr pSchemeName;
    public IntPtr pUserName;
    public IntPtr pEnvironment;
    public IntPtr pPrintProcessorDirectory;
    public IntPtr pDriverDirectory;
    public IntPtr pDriverName;
    public IntPtr pDriverData;
    public IntPtr pDriverVersion;
    public IntPtr pDriverDate;
    public IntPtr pDriverAttributes;
    public IntPtr pDriverInfPath;
    public IntPtr pDriverDependentFiles;
    public IntPtr pDriverProviderName;
    public IntPtr pDriverProviderData;
    public IntPtr pDriverProviderVersion;
    public IntPtr pDriverProviderDate;
    public IntPtr pDriverProviderAttributes;
    public IntPtr pDriverProviderInfPath;
    public IntPtr pDriverProviderDependentFiles;
    public IntPtr pDriverProviderSignature;
    public IntPtr pDriverProviderSignatureData;
    public IntPtr pDriverProviderSignatureVersion;
    public IntPtr pDriverProviderSignatureDate;
    public IntPtr pDriverProviderSignatureAttributes;
    public IntPtr pDriverProviderSignatureInfPath;
    public IntPtr pDriverProviderSignatureDependentFiles;
}