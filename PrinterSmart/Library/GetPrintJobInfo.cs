using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using Newtonsoft.Json;
using PrinterSmart.Message;
using PrinterSmart.Models;
using PrinterSmart.Properties;
using PrinterUtility.Util;

namespace PrinterSmart.Library;

internal class GetPrintJobInfo
{
    // Constants
    public const int PRINTER_ALL_ACCESS = 0x000F003F;
    public const int IDOK = 1;
    public const int DM_ORIENTATION = 0x00000001;
    public const int DM_IN_BUFFER = 0x00000001;
    public const int DM_OUT_BUFFER = 0x00000002;
    public const int HWND_BROADCAST = 0xFFFF;
    public const int WM_DEVMODECHANGE = 0x0018;
    public const uint SMTO_NORMAL = 0x0000;
    public const int WM_USER = 0x0400;
    private const int ERROR_INSUFFICIENT_BUFFER = 122;
    private static readonly ILog log = LogManager.GetLogger(typeof(GetPrintJobInfo));
    private static readonly IMessenger messenger = App.Container?.Resolve<IMessenger>();


    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool OpenPrinter(string pPrinterName, out IntPtr hPrinter, IntPtr pDefault);

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool GetPrinter(IntPtr hPrinter, int level, IntPtr pPrinter, int cbBuf, out int pcbNeeded);

    [DllImport("winspool.drv", CharSet = CharSet.Ansi, SetLastError = true)]
    private static extern bool UpdatePrinter(
        IntPtr hPrinter,
        IntPtr pPrinter,
        int level,
        IntPtr pDevMode,
        int cbDevMode
    );


    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool SetPrinter(IntPtr hPrinter, int level, IntPtr pPrinter, int cbBuf);


    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", SetLastError = true)]
    private static extern bool EnumJobs(IntPtr hPrinter, int FirstJob, int NoJobs, int Level, IntPtr pJob, int cbBuf,
        out int pcbNeeded, out int pcReturned);

    [DllImport("winspool.drv", SetLastError = true)]
    public static extern bool GetJob(IntPtr hPrinter, uint JobId, uint Level, IntPtr pJob, uint cbBuf,
        out uint pcbNeeded);

    [DllImport("winspool.Drv", CallingConvention = CallingConvention.StdCall, EntryPoint = "DocumentPropertiesA",
        ExactSpelling = true, SetLastError = true)]
    public static extern int DocumentProperties(IntPtr hwnd, IntPtr hPrinter,
        [MarshalAs(UnmanagedType.LPStr)] string pDeviceName, IntPtr pDevModeOutput, IntPtr pDevModeInput, int fMode);

    /// <summary>
    ///     获取打印机支持纸张规格
    /// </summary>
    /// <param name="hPrinter"></param>
    /// <param name="szDeviceName"></param>
    /// <param name="szCapabilityName"></param>
    /// <param name="nDefault"></param>
    /// <param name="nValue"></param>
    /// <returns></returns>
    [DllImport("winspool.Drv", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern int DeviceCapabilities(IntPtr hPrinter, string szDeviceName, string szCapabilityName,
        int nDefault, out int nValue);

    public static int GetPrintJob(string szPrinterName, uint jobId, int type, ManagementObject printJob)
    {
        if (OpenPrinter(szPrinterName, out var hPrinter, IntPtr.Zero))
            try
            {
                return EnumerateJobs(hPrinter, jobId, type, printJob);
            }
            finally
            {
                ClosePrinter(hPrinter);
            }

        var error = Marshal.GetLastWin32Error();
        Debug.WriteLine($"Failed to open printer. Error code: {error}");
        return 0;
    }

    public static string[] DeviceCapabilities(IntPtr hPrinter, string printerName)
    {
        int nValue;
        var result = DeviceCapabilities(hPrinter, printerName, "DC_PAPERNAMES", 0, out nValue);
        if (result == 0)
        {
            log.Error("Failed to query paper names.");
            return null;
        }

        // Get the number of supported paper types
        var paperCount = nValue;

        // Allocate a buffer for the paper names
        var sbPaperNames = new StringBuilder(1024);
        result = DeviceCapabilities(hPrinter, printerName, "DC_PAPERNAMES", paperCount, out nValue);
        if (result == 0)
        {
            log.Error("Failed to get paper names.");
            return null;
        }

        // Get the paper names from the buffer
        var paperNames = sbPaperNames.ToString().Split(new[] { '\0' }, StringSplitOptions.RemoveEmptyEntries);
        return paperNames;
    }

    /// <summary>
    ///     获取打印队列任务添加到 WinJobs任务池中
    /// </summary>
    /// <param name="hPrinter"></param>
    /// <param name="jobId"></param>
    /// <param name="type"></param>
    /// <param name="printJob"></param>
    /// <returns></returns>
    private static int EnumerateJobs(IntPtr hPrinter, uint jobId, int type, ManagementObject printJob)
    {
        uint cbNeeded = 0;
        var success = GetJob(hPrinter, jobId, 2, IntPtr.Zero, 0, out cbNeeded);
        if (!success && Marshal.GetLastWin32Error() == ERROR_INSUFFICIENT_BUFFER)
        {
            // 将IntPtr转换为JOB_INFO_2结构
            var pBuffer = Marshal.AllocHGlobal((int)cbNeeded);
            try
            {
                success = GetJob(hPrinter, jobId, 2, pBuffer, cbNeeded, out cbNeeded);

                if (success)
                {
                    var jobInfo = (JOB_INFO_2)Marshal.PtrToStructure(pBuffer, typeof(JOB_INFO_2));
                    var devMode = new DEVMODE();
                    devMode = (DEVMODE)Marshal.PtrToStructure(jobInfo.pDevMode, typeof(DEVMODE));

                    var paperLength = printJob["PaperLength"].ToString();
                    var paperWidth = printJob["PaperWidth"].ToString();
                    log.Info($"paperLength :{paperLength}");
                    log.Info($"paperWidth :{paperWidth}");
                    devMode.dmPaperLength = short.Parse(paperLength);
                    devMode.dmPaperWidth = short.Parse(paperWidth);
                    // 将打印纸张大小修改为和打印队列中设置的一样
                    Marshal.StructureToPtr(devMode, jobInfo.pDevMode, false);
                    //string name = printJob["Name"].ToString();
                    //string printerName = name.Substring(0, name.LastIndexOf(","));

                    // 获取打印机纸张支持类型 todo
                    //string[] sizes = DeviceCapabilities(hPrinter,printerName);

                    var winJobs = WinJobs.FormatJobInfo(jobInfo, devMode);

                    //if (jobInfo.Size <= 1)
                    //{
                    //    return -1;
                    //}
                    if (winJobs.TotalPages == 0 || int.Parse(winJobs.dmCopies) < 0) return -1;
                    if (int.Parse(winJobs.dmSize) == 0 && winJobs.pDocument.StartsWith("_PreparatoryJob_")) return -1;

                    log.Info($"job: {JsonConvert.SerializeObject(devMode)}");
                    var priceConfig = Settings.Default.PriceConfig;
                    if (string.IsNullOrEmpty(priceConfig))
                    {
                        _ = DeviceInfo.GetDeviceInfo();
                    }
                    else
                    {
                        var price = JsonConvert.DeserializeObject<Price>(priceConfig);
                        //var size = GetSize(winJobs.dmPaperWidth, winJobs.dmPaperLength);
                        var size = GetSize(paperWidth, paperLength);

                        if (string.IsNullOrEmpty(size))
                        {
                            var message = "打印机暂不支持当前纸张尺寸，请调整文档纸张大小后重新打印或联系店员处理！";
                            Debug.WriteLine(message);
                            // 阻塞消息通知，暂时不用阻塞
                            //HandyControl.Controls.MessageBox.Show(message);
                            //ManualResetEventSlim waitHandle = new ManualResetEventSlim(false);
                            //void CallBack()
                            //{
                            //    waitHandle.Set();
                            //}
                            //发送消息通知
                            messenger?.Send(new SizeNotSupportedMessage(message));

                            //waitHandle.Wait();
                            WinJobs.DeleteJob(winJobs.JobId);
                            // todo 修改通知ui,收银台启动删除打印列表
                            return -1;
                        }

                        winJobs.TotalPages = winJobs.TotalPages == 0 ? 1 : winJobs.TotalPages;
                        var pageCount = int.Parse(winJobs.dmCopies) * winJobs.TotalPages;

                        if (size != "图片")
                        {
                            var printSetting = CopyPaper.GetOrderPrice(price.copy_paper, size, winJobs.dmColor,
                                winJobs.dmDuplex, pageCount);
                            winJobs.Price = printSetting.Price.ToString();
                            winJobs.UnitPrice = printSetting.UnitPrice.ToString();
                            printSetting.Number = winJobs.TotalPages;
                            printSetting.Copies = int.Parse(winJobs.dmCopies);
                            winJobs.item2 = JsonConvert.SerializeObject(printSetting);
                        }
                        else
                        {
                            winJobs.Price =
                                (price.photo.FiveInches.FirstOrDefault().price * pageCount).ToString(CultureInfo
                                    .InvariantCulture);
                            winJobs.UnitPrice = price.photo.FiveInches.FirstOrDefault().price
                                .ToString(CultureInfo.InvariantCulture);
                            var printSetting = new PrintSetting
                            {
                                Price = price.photo.FiveInches.FirstOrDefault().price * pageCount,
                                UnitPrice = price.photo.FiveInches.FirstOrDefault().price,
                                Number = winJobs.TotalPages,
                                ProductKey = price.photo.GetType().Name.ToLower(),
                                ProductId = price.photo.FiveInches.FirstOrDefault()?.product_id,
                                Copies = int.Parse(winJobs.dmCopies)
                            };
                            winJobs.item2 += JsonConvert.SerializeObject(printSetting);
                        }
                    }

                    if (WinJobs.AddWinJob(winJobs) > 0)
                    {
                        if (type == 2) WinJobs.UpdateTypeWinJob(winJobs.JobId, winJobs.Submitted, type);
                        return 1;
                    }
                    else
                    {
                        if (type == 2) WinJobs.UpdateTypeWinJob(winJobs.JobId, winJobs.Submitted, type);
                        return WinJobs.UpdateWinJob(winJobs);
                    }
                }
                else
                {
                    var error = Marshal.GetLastWin32Error();
                    log.Error($"EnumJobs failed. Error code: {error}");
                }
            }
            finally
            {
                Marshal.FreeHGlobal(pBuffer);
            }
        }
        else
        {
            var error = Marshal.GetLastWin32Error();
            log.Error($"EnumJobs failed. Error code: {error}  hPrinter {hPrinter} jobId {jobId} type {type}");
        }

        return -1;
    }

    /// <summary>
    ///     函数用于更新打印机设置
    /// </summary>
    /// <param name="pDevMode"></param>
    private static void UpdatePrinterSettings(IntPtr hPrinter, IntPtr devMode)
    {
        try
        {
            if (!SetPrinter(hPrinter, 2, devMode, 0))
                log.Error("Failed to update printer settings: " + Marshal.GetLastWin32Error());
        }
        catch (Exception exception)
        {
            log.Error($"Failed to update printer settings: {Marshal.GetLastWin32Error()},ex: {exception}");
        }
    }

    public static string GetSize(string dmPaperWidth, string dmPaperLength)
    {
        var specificationEnum = PaperSpecificationUtil.ParseSizeByMillimeterString(dmPaperWidth, dmPaperLength);
        switch (specificationEnum)
        {
            case PaperSpecificationEnum.None:
                break;
            case PaperSpecificationEnum.A3:
                return "A3";
                break;
            case PaperSpecificationEnum.A4:
                return "A4";
                break;
            case PaperSpecificationEnum.Image:
                return "图片";
                break;
        }

        return string.Empty;
    }

    public static DEVMODE GetPrinterSettings(IntPtr hPrinter, string printerName)
    {
        var hDevMode = IntPtr.Zero;
        try
        {
            // 调用 DocumentProperties 函数获取打印机的当前设置
            var size = DocumentProperties(IntPtr.Zero, hPrinter, printerName, IntPtr.Zero, IntPtr.Zero, 0);
            if (size <= 0) throw new ApplicationException("Unable to get printer settings.");
            // 分配内存以保存 DEVMODE 结构
            hDevMode = Marshal.AllocHGlobal(size);
            // 获取打印机的当前设置
            var result = DocumentProperties(IntPtr.Zero, hPrinter, printerName, hDevMode, IntPtr.Zero,
                14 /* DM_COPY */);
            if (result != 0) throw new ApplicationException("Unable to get printer settings.");
            // 将 DEVMODE 结构从非托管内存中复制到托管 DEVMODE 对象中
            var devMode = (DEVMODE)Marshal.PtrToStructure(hDevMode, typeof(DEVMODE));
            log.Info($"devMode:{devMode.dmCopies}");
            return devMode;
        }
        finally
        {
            // 释放分配的内存
            if (hDevMode != IntPtr.Zero) Marshal.FreeHGlobal(hDevMode);
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    public struct PRINTER_INFO_2
    {
        public int Flags;
        public IntPtr pDescription;
        public IntPtr pName;
        public IntPtr pDevMode;
        public IntPtr SepFile;
        public IntPtr PrintProcessor;
        public IntPtr pDatatype;
        public IntPtr Parameters;
        public IntPtr SecurityDescriptor;
        public IntPtr pEnviro;
        public IntPtr pDevInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct JOB_INFO_2
    {
        public int JobId;
        public string pPrinterName;
        public string pMachineName;
        public string pUserName;
        public string pDocument;
        public string pNotifyName;
        public string pDatatype;
        public string pPrintProcessor;
        public string pParameters;
        public string pDriverName;
        public IntPtr pDevMode;
        public string pStatus;
        public IntPtr pSecurityDescriptor;
        public int Status;
        public int Priority;
        public int Position;
        public int StartTime;
        public int UntilTime;
        public int TotalPages;
        public int Size;
        public SYSTEMTIME Submitted;
        public int Time;
        public int PagesPrinted;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct SYSTEMTIME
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

    [StructLayout(LayoutKind.Sequential)]
    public struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string dmDeviceName; // 设备名称

        public short dmSpecVersion; // 版本号
        public short dmDriverVersion; // 驱动程序版本
        public short dmSize; // 结构体的大小
        public short dmDriverExtra; // 驱动程序额外数据的字节数
        public int dmFields; // 设置字段的掩码

        public short dmOrientation; // 页面方向（DM_ORIENTATION_PORTRAIT 或 DM_ORIENTATION_LANDSCAPE）
        public short dmPaperSize; // 纸张大小索引
        public short dmPaperLength; // 纸张长度
        public short dmPaperWidth; // 纸张宽度
        public short dmScale; // 缩放比例
        public short dmCopies; // 复印份数
        public short dmDefaultSource; // 默认输入源
        public short dmPrintQuality; // 打印质量

        public short dmColor; // 颜色模式（黑白或彩色）
        public short dmDuplex; // 双面打印模式
        public short dmYResolution; // 水平分辨率
        public short dmTTOption; // 字体选项
        public short dmCollate; // 排序打印

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string dmFormName; // 表格名称

        public short dmLogPixels; // 逻辑像素密度
        public short dmBitsPerPel; // 每像素位数
        public int dmPelsWidth; // 水平像素数
        public int dmPelsHeight; // 垂直像素数

        public int dmDisplayFlags; // 显示标志
        public int dmDisplayFrequency; // 显示频率
        public int dmICMMethod; // 色彩管理方法
        public int dmICMIntent; // 色彩管理意图
        public int dmMediaType; // 媒体类型
        public int dmDitherType; // 颤色类型
        public int dmReserved1; // 保留字段
        public int dmReserved2; // 保留字段
        public int dmPanningWidth; // 水平平移宽度
        public int dmPanningHeight; // 垂直平移高度
    }
}