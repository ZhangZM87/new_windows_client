using System;
using System.Runtime.InteropServices;
using System.Text;

namespace PrinterCore.Library
{
    internal class PantumApi
    {
        /// <summary>
        ///  获取设备句柄
        /// </summary>
        /// <param name="printername"></param>
        /// <param name="printer_handle"></param>
        /// <param name="nNeeded"></param>
        /// <returns></returns>
        [DllImport("device_pantum.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        internal static extern int Device_Printer_Open(string printername, IntPtr printer_handle, ref int nNeeded);
        /// <summary>
        /// 关闭设备句柄
        /// </summary>
        /// <param name="printer_handle"></param>
        [DllImport("device_pantum.dll", CallingConvention = CallingConvention.StdCall)]
        internal static extern void Device_Printer_Close(IntPtr printer_handle);

        /// <summary>
        /// 获取设备已打印的页数。
        /// </summary>
        /// <param name="printerHandle">打印机句柄（已初始化）。</param>
        /// <param name="page">返回已打印的页数。</param>
        /// <returns>0 表示成功，-1 表示失败。 -5 打印机与 SDK 不匹配
        ///  1. 如果要获取打印机一份作业的实际打印页数，需要在下发作业前先查询设备已打印页数，后续打
        ///  印作业实际打印页数为获取到的设备已打印页数，减去作业下发前获取到的已打印页数。
        ///  2. BP5128DN、BP5102DN 型号打印机不支持此接口
        /// </returns>
        [DllImport("device_pantum.dll", CallingConvention = CallingConvention.StdCall)]
        internal static extern int Device_Printer_GetPageNum(IntPtr printerHandle, ref uint page);

        /// <summary>
        /// 获取设备版本号。
        /// </summary>
        /// <param name="printerHandle">打印机句柄（已初始化）。</param>
        /// <param name="version">返回设备版本号。</param>
        /// <returns>0 表示成功，-1 表示失败，-5 表示打印机与 SDK 不匹配，-4 表示参数错误。</returns>
        [DllImport("device_pantum.dll", CallingConvention = CallingConvention.StdCall)]
        internal static extern int Device_Printer_GetVersion(IntPtr printerHandle, StringBuilder version);



        /// <summary>
        /// 获取设备序列号。
        /// </summary>
        /// <param name="printerHandle">打印机句柄（已初始化）。</param>
        /// <param name="serial">返回设备序列号。</param>
        /// <returns>0 表示成功，-1 表示失败，-5 表示打印机与 SDK 不匹配，-4 表示参数错误。</returns>
        [DllImport("device_pantum.dll", CallingConvention = CallingConvention.StdCall)]
        internal static extern int Device_Printer_GetSerialNumber(IntPtr printerHandle, StringBuilder serial);


        /// <summary>
        /// 获取设备状态。
        /// </summary>
        /// <param name="printerHandle">打印机句柄（已初始化）。</param>
        /// <param name="state">返回打印机当前状态。</param>
        /// <returns>0 表示成功，-1 表示失败，-5 表示打印机与 SDK 不匹配，-4 表示参数错误。
        /// 非打印状态下，对于 P3507DN 和 BP51256DN，当有除多功能进纸盒外的纸盒缺纸时，返回打印机缺纸状
        /// 态码，其他机型在所有纸盒均缺纸时返回缺纸状态码。
        /// </returns>
        [DllImport("device_pantum.dll", CallingConvention = CallingConvention.StdCall)]
        internal static extern int Device_Printer_GetState(IntPtr printerHandle, out byte state);


        // <summary>
        /// 获取设备信息。
        /// </summary>
        /// <param name="printerHandle">打印机句柄（已初始化）。</param>
        /// <param name="json">返回设备信息的 JSON 字符串。</param>
        /// <returns>0 表示成功，-1 表示失败，-5 表示打印机与 SDK 不匹配，-4 表示参数错误。</returns>
        [DllImport("device_pantum.dll", CallingConvention = CallingConvention.StdCall)]
        internal static extern int Device_Printer_GetDeviceInfo(IntPtr printerHandle, StringBuilder json);


        /// <summary>
        /// 获取设备状态描述信息。
        /// </summary>
        /// <param name="printerHandle">打印机句柄（已初始化）。</param>
        /// <param name="errinfo">返回设备状态的描述信息。</param>
        /// <returns>0 表示成功，-1 表示失败，-5 表示打印机与 SDK 不匹配，-4 表示参数错误。</returns>
        [DllImport("device_pantum.dll", CallingConvention = CallingConvention.StdCall)]
        internal static extern int Device_Printer_GetErrmsg(IntPtr printerHandle, StringBuilder errinfo);

        /// <summary>
        /// 获取支持的打印机列表。
        /// </summary>
        /// <param name="json">返回打印机设备信息的 JSON 字符串。</param>
        /// <param name="size">JSON 字符串的内存大小，传入 NULL 以获取所需内存大小。</param>
        /// <returns>0 表示成功，-2 表示内存大小不足。</returns>
        [DllImport("device_pantum.dll", CallingConvention = CallingConvention.StdCall)]
        internal static extern int Device_Printer_GetPrinterList(StringBuilder json, int[] size);

        /// <summary>
        /// 删除当前打印任务
        /// </summary>
        /// <param name="printer_handle"></param>
        /// <returns></returns>
        [DllImport("device_pantum.dll", CallingConvention = CallingConvention.StdCall)]
        internal static extern int Device_Printer_DeleteCurrentJob(IntPtr printer_handle);
    }
}
