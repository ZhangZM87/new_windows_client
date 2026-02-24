using HtmlAgilityPack;
using log4net;
using PrinterCommon.Models.DbModel;
using System;

namespace PrinterService.Helper
{
    internal class SharpStatusParseHelper
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(SharpStatusParseHelper));
        internal static void ParseStatus(CloudPrinter printer, string ip)
        {
            try
            {
                var web = new HtmlWeb();
                web.Timeout = 4000;
                var doc = web.Load($"http://{ip}/main.html");
                var table = doc.DocumentNode.SelectSingleNode("//table[@class='mimicTable']");
                foreach (var row in table.SelectNodes(".//tr[6]"))
                {
                    var cells = row.SelectNodes(".//td");
                    if (cells != null && cells.Count >= 2)
                    {
                        var currentStatus = cells[1].InnerText;
                        Console.WriteLine($"当前状态: {cells[1].InnerText}");
                        if (string.IsNullOrEmpty(currentStatus))
                        {
                            continue;
                        }
                        switch (currentStatus)
                        {
                            case "在线":
                            case "忙碌":
                                break;
                            case "指定纸盒纸张用尽":
                                printer.ErrorMsg = currentStatus;
                                printer.IsOutOfPaper = 1;
                                break;
                            case "盖板打开":
                                printer.IsCoverOpen = 1;
                                break;
                            case "卡纸":
                                printer.IsPaperJammed = 1;
                                break;
                            case "墨粉较少":
                                printer.IsTonerLow = 1;
                                break;
                            case "纸盒已被打开":
                                printer.IsDoorOpened = 1;
                                break;
                            default:
                                break;
                        }
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
            }
        }
    }
}
