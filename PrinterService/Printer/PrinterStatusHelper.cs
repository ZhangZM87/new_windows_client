using System;
using System.Collections.Generic;
using System.Linq;
using log4net;
using PrinterCommon.Models.DbModel;
namespace PrinterService.Printer;
/// <summary>
/// 打印机状态帮助类
/// </summary>
public class PrinterStatusHelper
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterStatusHelper));

    public static void PrinterMibStatus(Dictionary<string, string> mibs, CloudPrinter printer)
    {
        try
        {

            if (mibs.Count <= 0)
            {
                //printer.IsOffline = 1;
                printer.PrinterStatus = 0;
                return;
            }

            if (mibs.TryGetValue("printer_status_code", out var printerStatusCode))
            {
                switch (printerStatusCode)
                {
                    //机盖未关闭
                    case "3":
                        printer.IsCoverOpen = 1;
                        break;
                    //卡纸
                    case "8":
                        printer.IsPaperJammed = 1;
                        break;
                    //缺纸
                    case "808":
                    case "1":
                        printer.IsOutOfPaper = 1;
                        break;
                    // 机盖被打开
                    case "801":
                        printer.IsDoorOpened = 1;
                        break;
                    //需更换墨水
                    case "1102":
                        printer.IsTonerLow = 1;
                        break;
                    default:
                        printer.IsCoverOpen = 0;
                        break;
                }

                printer.IsInError = 1;
                var msg = string.Empty;
                mibs.TryGetValue("printer_status_text", out msg);
                printer.ErrorMsg = msg;
                printer.PrinterStatus = 0;
            }


            if (mibs.ContainsKey("printer_status"))
            {
                if (mibs["printer_status"].ToLower() == "Ready to print.".ToLower()) printer.PrinterStatus = 1;
                if (mibs["printer_status"].ToLower() == "paper is out".ToLower()) printer.IsOutOfPaper = 1;
                if (mibs["printer_status"].ToLower() == "Printer is not ready.".ToLower()) printer.PrinterStatus = 2;
                if (mibs["printer_status"].ToLower() == "Check the printer.".ToLower()) printer.PrinterStatus = 0;
                if (mibs.ContainsKey("printer_status_text"))
                    if (mibs["printer_status_text"].ToLower() == "Sleep".ToLower() ||
                        mibs["printer_status_text"].ToLower() == "Ready".ToLower())
                        printer.PrinterStatus = 1;
            }

            if (mibs.ContainsKey("printer_status_text") && !mibs.ContainsKey("printer_status_code") &&
                !mibs.ContainsKey("printer_status"))
            {
                var status_text = mibs["printer_status_text"];
                if (status_text.ToLower().Contains("Paper Tray 1 not detected")) printer.IsOutOfPaper = 1;
            }

            if (mibs.ContainsKey("printer_name") && mibs["printer_name"].ToLower().Contains("epson"))
                if (mibs.ContainsKey("printer_status"))
                {
                    if (mibs["printer_status"].ToLower() == "Ready".ToLower())
                    {
                        printer.IsInError = 0;
                        printer.IsCoverOpen = 0;
                        printer.IsPaperJammed = 0;
                        printer.IsOutOfPaper = 0;
                        printer.IsTonerLow = 0;
                        printer.ErrorMsg = string.Empty;
                        printer.PrinterStatus = 1;
                        printer.IsDoorOpened = 0;
                        printer.IsBidiEnabled = 0;
                    }
                    else if (mibs["printer_status"].ToLower() == "E7 9B 96 E5 B7 B2 E6 89 93 E5 BC 80".ToLower())
                    {
                        printer.IsCoverOpen = 1;
                        //printer.ErrorMsg = "机盖未关闭";
                    }
                    else if (mibs["printer_status"].ToLower() == "E7 BC BA E7 BA B8".ToLower())
                    {
                        printer.IsOutOfPaper = 1;
                        //printer.ErrorMsg = "缺纸";
                    }
                    else if (mibs["printer_status"].ToLower() == "E5 A4 B9 E7 BA B8".ToLower())
                    {
                        printer.IsPaperJammed = 1;
                    }
                    else
                    {
                        printer.PrinterStatus = 0;
                        //printer.ErrorMsg = "打印机故障,请检查打印机";
                    }
                }

            if (!mibs.ContainsKey("printer_brand") || !mibs["printer_brand"].ToLower().Contains("canon")) return;
            if (mibs.TryGetValue("g5080_printer_errmsg", out var g5080PrinterErrmsg))
            {
                string errorMsg = g5080PrinterErrmsg.ToLower();
                // 定义错误关键词与对应的处理逻辑
                var errorMappings = new Dictionary<string[], Action>
                {
                    // 机盖未关闭
                    { new[] { "cover open" }, () => printer.IsCoverOpen = 1 },
    
                    // 缺纸
                    { new[] { "input media supply empty 1003", "paper is out" }, () => printer.IsOutOfPaper = 1 },
    
                    // 纸盒被拉出
                    { new[] { "input media tray missing 1871", "input media supply empty 1000" }, () => printer.IsDoorOpened = 1 },
    
                    // 卡纸
                    { new[] { "paper jam 1304" }, () => printer.IsPaperJammed = 1 },

                    // 纸盒抽屉打开
                    { new[] { "drawer 1 is open", "drawer 2 is open", "drawer 3 is open", "drawer 4 is open" }, () => printer.IsDoorOpened = 1 }
                };

                // 遍历字典，匹配错误信息
                bool matched = false;
                foreach (var kvp in errorMappings)
                {
                    if (kvp.Key.Any(errorMsg.Contains))
                    {
                        kvp.Value(); // 执行对应的 Action
                        matched = true;
                        break; // 匹配成功后直接跳出循环，提高性能
                    }
                }

                // 如果没有匹配的错误，则记录原始错误信息
                if (!matched)
                {
                    printer.ErrorMsg = g5080PrinterErrmsg;
                    printer.IsInError = 1;
                }

                // 统一设置打印机状态
                printer.PrinterStatus = 0;

                //if (g5080PrinterErrmsg.ToLower().Contains("Cover open".ToLower()))
                //{
                //    printer.IsCoverOpen = 1;
                //    //printer.ErrorMsg = "机盖未关闭";
                //}
                //else if (g5080PrinterErrmsg.ToLower().Contains("Input media supply empty 1003".ToLower()))
                //{
                //    printer.IsOutOfPaper = 1;
                //    //printer.ErrorMsg = "缺纸";
                //}
                //else if (g5080PrinterErrmsg.ToLower().Contains("Input media tray missing 1871".ToLower()) ||
                //         g5080PrinterErrmsg.ToLower().Contains("Input media supply empty 1000".ToLower()))
                //{
                //    printer.IsDoorOpened = 1;
                //    //printer.ErrorMsg = "纸盒被拉出"; Input media supply empty 1000
                //}
                //else if (g5080PrinterErrmsg.ToLower().Contains("paper is out".ToLower()))
                //{
                //    printer.IsOutOfPaper = 1;
                //}
                //else if (g5080PrinterErrmsg.ToLower().Contains("Paper jam 1304".ToLower()))
                //{
                //    printer.IsPaperJammed = 1;
                //    //printer.ErrorMsg = "卡纸";
                //}
                //else if (g5080PrinterErrmsg.ToLower().Contains("drawer 1 is open".ToLower()))
                //{
                //    printer.IsDoorOpened = 1;
                //}
                //else if (g5080PrinterErrmsg.ToLower().Contains("drawer 2 is open".ToLower()))
                //{
                //    printer.IsDoorOpened = 1;
                //}
                //else if (g5080PrinterErrmsg.ToLower().Contains("drawer 3 is open".ToLower()))
                //{
                //    printer.IsDoorOpened = 1;
                //}
                //else if (g5080PrinterErrmsg.ToLower().Contains("drawer 4 is open".ToLower()))
                //{
                //    printer.IsDoorOpened = 1;
                //}
                //else
                //{
                //    printer.ErrorMsg = g5080PrinterErrmsg;
                //    printer.IsInError = 1;
                //}

                printer.PrinterStatus = 0;
            }
            else
            {
                printer.IsInError = 0;
                printer.IsCoverOpen = 0;
                printer.IsPaperJammed = 0;
                printer.IsOutOfPaper = 0;
                printer.IsTonerLow = 0;
                printer.ErrorMsg = string.Empty;
                printer.PrinterStatus = 1;
                printer.IsDoorOpened = 0;
                printer.IsBidiEnabled = 0;
            }
        }
        catch (Exception ex)
        {
            Log.Error($"PrinterMibStatus {ex}");
        }
    }


    public static void ResetPrinterFaultStatus(CloudPrinter cloudPrinter)
    {
        cloudPrinter.IsCoverOpen = 0;
        cloudPrinter.IsInError = 0;
        cloudPrinter.IsWeaning = 0;
        cloudPrinter.IsPaperJammed = 0;
        cloudPrinter.IsTonerLow = 0;
        cloudPrinter.IsOutOfPaper = 0;
        cloudPrinter.IsManualFeedRequired = 0;
        cloudPrinter.PrinterStatus = 1;
        cloudPrinter.IsDoorOpened = 0;
        cloudPrinter.IsBidiEnabled = 0;
        cloudPrinter.ErrorMsg = string.Empty;
    }

    public static void CalculatePrinterStatus(CloudPrinter cloudPrinter)
    {
        // 计算 PrinterStatus
        var statusSum =
            cloudPrinter.IsCoverOpen +
            cloudPrinter.IsTonerLow +
            cloudPrinter.IsDoorOpened +
            cloudPrinter.IsInError +
            cloudPrinter.IsIoActive +
            cloudPrinter.IsOutOfPaper +
            cloudPrinter.IsPaperJammed +
            cloudPrinter.IsPaused +
            cloudPrinter.IsManualFeedRequired;
        cloudPrinter.PrinterStatus = statusSum > 0 ? 0 : 1;
    }
}