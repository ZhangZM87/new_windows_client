using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Newtonsoft.Json.Linq;
using PrinterCommon.Models.DbModel;
using PrinterCore.Library;

namespace PrinterCore.Core.Pantum
{
    /// <summary>
    /// 奔图打印机 绝大部分仅支持 USB 连接方式查询
    /// </summary>
    public class PantumPrinterHelper
    //: IPrinterStatus<byte>
    {

        /// <summary>
        /// 获取可用打印机列表
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static List<string> GetAvailablePrinterList()
        {
            // 1. 创建数组用于接收 JSON 字符串的大小，初始值设置为一个合理的大小
            var size = new int[] { 512 };

            // 2. 创建 StringBuilder 用于接收 JSON 字符串
            var json = new StringBuilder(size[0]);

            // 3. 首次调用获取打印机列表，传入 StringBuilder 和 size
            var result = PantumApi.Device_Printer_GetPrinterList(json, size);

            switch (result)
            {
                // 4. 检查返回结果
                case 0:
                    // 5. 成功获取打印机列表，解析 JSON 并提取打印机名称
                    return ParsePrinterList(json.ToString());
                case -2:
                    {
                        // 6. 如果返回值为 -2，表示内存大小不足，尝试重新调用
                        // 这里可以考虑动态调整 size 的大小，例如将其加倍
                        size[0] *= 2; // 例如将大小加倍
                        json = new StringBuilder(size[0]); // 创建新的 StringBuilder

                        // 7. 再次调用函数获取打印机列表
                        result = PantumApi.Device_Printer_GetPrinterList(json, size);

                        if (result == 0)
                        {
                            return ParsePrinterList(json.ToString());
                        }

                        break;
                    }
            }

            // 8. 处理其他失败情况（如返回 -1 或其他错误代码）
            // 可以抛出异常或记录日志
            // throw new Exception($"Failed to get printer list, error code: {result}");

            // 如果没有返回 JSON，返回空列表
            return [];
        }

        public static byte GetPrinterStatus(IntPtr printerHandle)
        {
            if (printerHandle == IntPtr.Zero)
            {
                throw new ArgumentException("打印机句柄无效", nameof(printerHandle));
            }

            var result = PantumApi.Device_Printer_GetState(printerHandle, out var state);
            if (result != 0) // 0 表示成功
            {
                throw new Exception($"获取打印机状态失败，错误代码: {result}");
            }

            return state; // 返回当前状态
        }


        private static List<string> ParsePrinterList(string json)
        {
            // 解析 JSON 字符串
            var jsonArray = JArray.Parse(json);

            return jsonArray
                .Select(item => item["PrinterName"]?.ToString())
                .Where(printerName => !string.IsNullOrEmpty(printerName))
                .ToList();
        }

        public static bool TryOpenPrinter(string printerName, out IntPtr printerHandle)
        {
            // 第一次调用以获取所需内存大小
            int nNeeded = 0;
            printerHandle = IntPtr.Zero;

            int result = PantumApi.Device_Printer_Open(printerName, IntPtr.Zero, ref nNeeded);
            if (result == -2) // -2表示内存大小不足
            {
                // 为 printerHandle 分配内存
                printerHandle = Marshal.AllocHGlobal(nNeeded);
                try
                {
                    // 第二次调用以获取打印机句柄
                    result = PantumApi.Device_Printer_Open(printerName, printerHandle, ref nNeeded);
                    if (result != 0)
                    {
                        return false;
                    }
                }
                catch (Exception exception)
                {
                    Debug.WriteLine($"无法打开打印机: {printerName}, 错误代码: {result} 异常{exception}");
                    // 发生异常时，确保释放已分配的内存
                    Marshal.FreeHGlobal(printerHandle);
                    return false;
                }
            }
            else if (result != 0)
            {
                Debug.WriteLine($"无法打开打印机: {printerName}, 错误代码: {result}");
                return false;
            }

            return true; // 返回打开的打印机句柄
        }

        public static void ClosePrinter(IntPtr printerHandle)
        {
            if (printerHandle == IntPtr.Zero)
                return;
            PantumApi.Device_Printer_Close(printerHandle);
            // 关闭后释放内存
            Marshal.FreeHGlobal(printerHandle);
        }

        /// <summary>
        /// 奔图打印机状态的描述
        /// </summary>
        /// <param name="state">打印机状态</param>
        /// <returns>状态描述</returns>
        public static string GetPrinterStateDescription(byte state)
        {
            return state switch
            {
                0 => "打印机正常",
                1 => "打印机连接不正常",
                2 => "打印机脱机",
                3 => "打印机缺纸",
                4 => "打印机少纸",
                5 => "打印机卡纸、不匹配等错误",
                6 => "硒鼓或粉盒耗尽",
                8 => "打印机忙",
                9 => "打印机盖打开",
                10 => "纸型不匹配",
                11 => "纸张来源与实际进纸不匹配",
                12 => "纸盒未安装",
                //13 => "无法连接打印机",
                _ => "未知状态"
            };
        }

        public static void ToCloudPrinterStatus(byte state, CloudPrinter cloudPrinter)
        {
            switch (state)
            {
                case 0: // 打印机正常
                    break;
                case 1: // 打印机连接不正常
                    cloudPrinter.IsInError = 1;
                    break;
                case 2: // 打印机脱机
                    cloudPrinter.IsWeaning = 1;
                    break;
                case 3: // 打印机缺纸
                    cloudPrinter.IsOutOfPaper = 1;
                    break;
                case 4: // 打印机少纸
                    //cloudPrinter.IsOutOfPaper = 1;
                    break;
                case 5: // 打印机卡纸、不匹配等错误
                    cloudPrinter.IsPaperJammed = 1;
                    cloudPrinter.IsInError = 1;
                    break;
                case 6: // 硒鼓或粉盒耗尽
                    cloudPrinter.IsTonerLow = 1;
                    break;
                case 8: // 打印机忙
                    cloudPrinter.IsWarmingUp = 1;
                    break;
                case 9: // 打印机盖打开
                    cloudPrinter.IsCoverOpen = 1;
                    break;
                case 10: // 纸型不匹配
                    break;
                case 11: // 纸张来源与实际进纸不匹配
                    break;
                case 12: // 纸盒未安装
                    break;
                default:
                    cloudPrinter.IsInError = 1;
                    break;
            }
        }


        public static bool DevicePrinterDeleteCurrentJob(IntPtr printerHandle)
        {
            if (printerHandle == IntPtr.Zero)
            {
                throw new ArgumentException("打印机句柄无效", nameof(printerHandle));
            }

            var result = PantumApi.Device_Printer_DeleteCurrentJob(printerHandle);

            return result switch
            {
                0 => true,
                -1 => throw new InvalidOperationException($"执行失败{nameof(printerHandle)}"),
                -4 => throw new ArgumentException("参数错误", nameof(printerHandle)),
                -5 => throw new ArgumentException("打印机与 SDK 不匹配", nameof(printerHandle)),
                -6 => throw new ArgumentException("该打印机不支持此接口", nameof(printerHandle)),
                _ => throw new InvalidOperationException($"未知错误码: {result}"),
            };
        }
    }
}
