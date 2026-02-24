using log4net;
using NamedPipe.Messages;
using Printer.Library;
using PrinterCommon.Models.DbModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Printer.Tools;

public class PrinterStatusHelper
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterStatusHelper));

    public static void PrinterMibStatus(Dictionary<string, string> mibs, CloudPrinter printer)
    {
        try
        {
            if (mibs.Count <= 0)
            {
                printer.IsOffline = 1;
                printer.PrinterStatus = 0;
                return;
            }

            if (mibs.TryGetValue("printer_status_code", out var printerStatusCode))
            {
                //机盖未关闭
                if (printerStatusCode == "3")
                {
                    printer.IsCoverOpen = 1;
                    //printer.ErrorMsg = "机盖未关闭";
                }
                else
                {
                    printer.IsCoverOpen = 0;
                    printer.ErrorMsg = string.Empty;
                }

                //卡纸
                if (printerStatusCode == "8")
                {
                    printer.IsPaperJammed = 1;
                    //printer.ErrorMsg = "卡纸";
                }
                else
                {
                    printer.IsPaperJammed = 0;
                    printer.ErrorMsg = string.Empty;
                }

                //缺纸
                if (printerStatusCode == "808" || printerStatusCode == "1")
                {
                    printer.IsOutOfPaper = 1;
                    //printer.ErrorMsg = "缺纸";
                }
                else
                {
                    printer.IsOutOfPaper = 0;
                    printer.ErrorMsg = string.Empty;
                }

                printer.IsDoorOpened = printerStatusCode == "801" ? 1 : 0;

                //需更换墨水
                if (printerStatusCode == "1102")
                {
                    printer.IsTonerLow = 1;
                    //printer.ErrorMsg = "需更换墨水";
                }
                else
                {
                    printer.IsTonerLow = 0;
                    printer.ErrorMsg = string.Empty;
                }

                printer.IsInError = 1;
                var msg = string.Empty;
                mibs.TryGetValue("printer_status_text", out msg);
                printer.ErrorMsg = msg;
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

            if (mibs.ContainsKey("printer_status"))
            {
                if (string.Equals(mibs["printer_status"], "Ready to print.", StringComparison.CurrentCultureIgnoreCase))
                    printer.PrinterStatus = 1;
                if (string.Equals(mibs["printer_status"], "Printer is not ready.",
                        StringComparison.CurrentCultureIgnoreCase)) printer.PrinterStatus = 2;
                if (string.Equals(mibs["printer_status"], "Check the printer.",
                        StringComparison.CurrentCultureIgnoreCase)) printer.PrinterStatus = 0;
                if (mibs.ContainsKey("printer_status_text"))
                    if (string.Equals(mibs["printer_status_text"], "Sleep",
                            StringComparison.CurrentCultureIgnoreCase) || string.Equals(mibs["printer_status_text"],
                            "Ready", StringComparison.CurrentCultureIgnoreCase))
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
                    if (string.Equals(mibs["printer_status"], "Ready", StringComparison.CurrentCultureIgnoreCase))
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
                    else if (string.Equals(mibs["printer_status"], "E7 9B 96 E5 B7 B2 E6 89 93 E5 BC 80",
                                 StringComparison.CurrentCultureIgnoreCase))
                    {
                        printer.IsCoverOpen = 1;
                        //printer.ErrorMsg = "机盖未关闭";
                    }
                    else if (string.Equals(mibs["printer_status"], "E7 BC BA E7 BA B8",
                                 StringComparison.CurrentCultureIgnoreCase))
                    {
                        printer.IsOutOfPaper = 1;
                        //printer.ErrorMsg = "缺纸";
                    }
                    else if (string.Equals(mibs["printer_status"], "E5 A4 B9 E7 BA B8",
                                 StringComparison.CurrentCultureIgnoreCase))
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
                if (g5080PrinterErrmsg.ToLower().Contains("Cover open".ToLower()))
                {
                    printer.IsCoverOpen = 1;
                    //printer.ErrorMsg = "机盖未关闭";
                }
                else if (g5080PrinterErrmsg.ToLower().Contains("Input media supply empty 1003".ToLower()))
                {
                    printer.IsOutOfPaper = 1;
                    //printer.ErrorMsg = "缺纸";
                }
                else if (g5080PrinterErrmsg.ToLower().Contains("Input media tray missing 1871".ToLower()) ||
                         g5080PrinterErrmsg.ToLower().Contains("Input media supply empty 1000".ToLower()))
                {
                    printer.IsDoorOpened = 1;
                    //printer.ErrorMsg = "纸盒被拉出"; Input media supply empty 1000
                }
                else if (g5080PrinterErrmsg.ToLower().Contains("paper is out".ToLower()))
                {
                    printer.IsOutOfPaper = 1;
                }
                else if (g5080PrinterErrmsg.ToLower().Contains("Paper jam 1304".ToLower()))
                {
                    printer.IsPaperJammed = 1;
                    //printer.ErrorMsg = "卡纸";
                }
                else
                {
                    printer.ErrorMsg = g5080PrinterErrmsg;
                    printer.IsInError = 1;
                }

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
            Log.Error(ex);
        }
    }


    public static string GeneratePrinterStatus(PrinterStatusMessage printer)
    {
        if (printer == null) throw new ArgumentNullException(nameof(printer));

        // 异常状态对应的描述
        var statusList = new List<string>();

        if (printer.IsPaperJammed) statusList.Add(LangHelper.GetLocalizedString("PaperJammed"));
        if (printer.IsCoverOpen) statusList.Add(LangHelper.GetLocalizedString("CoverOpen"));
        if (printer.IsDoorOpened) statusList.Add(LangHelper.GetLocalizedString("DoorOpened"));
        if (printer.IsOutOfPaper) statusList.Add(LangHelper.GetLocalizedString("OutOfPaper"));

        if (printer.IsTonerLow) statusList.Add(LangHelper.GetLocalizedString("TonerLow"));
        if (printer.IsInError) statusList.Add(LangHelper.GetLocalizedString("InError"));

        if (printer.IsWarmingUp) statusList.Add(LangHelper.GetLocalizedString("WarmingUp"));
        if (printer.IsManualFeedRequired) statusList.Add(LangHelper.GetLocalizedString("ManualFeedRequired"));
        if (printer.IsServerUnknown) statusList.Add(LangHelper.GetLocalizedString("ServerUnknown"));
        if (printer.IsWeaning) statusList.Add(LangHelper.GetLocalizedString("Weaning"));

        // 如果没有异常状态
        return !statusList.Any() ? $"{printer.DeviceName} {LangHelper.GetLocalizedString("Normal")}" :
            // 拼接结果字符串
            $"{printer.DeviceName} {string.Join("|", statusList)}";
    }
}