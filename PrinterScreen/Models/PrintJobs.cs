using log4net;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Management;
using System.Text.RegularExpressions;

namespace PrinterScreen.Models
{
    public class PrintJobs
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PrintJobs));

        public static List<PrintJobInfo> GetWin32JobList()
        {

            var printJobInfoList = new List<PrintJobInfo>();
            var printJobErrorList = new List<PrintJobInfo>();

            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob"))
                {
                    var printJobs = searcher.Get();
                    if (printJobs.Count <= 0) return printJobInfoList;

                    foreach (ManagementObject printJob in printJobs)
                    {
                        // 检查 Document 属性是否存在，并且不是 null
                        if (printJob["Document"] != null)
                        {
                            // 检查 Document 是否为数字类型
                            if (!IsNumeric(printJob["Document"].ToString())) continue;

                            try
                            {
                                // 尝试解析打印作业信息
                                var printJobInfo = PrintJobInfo.Parse(printJob);

                                // 根据状态分类打印作业信息
                                if (printJobInfo.IsCompleted || printJobInfo.IsPrinted || printJobInfo.IsPrinting)
                                {
                                    printJobInfoList.Add(printJobInfo);
                                }
                                else if (printJobInfo.IsDeleting || printJobInfo.IsDeleted)
                                {
                                    printJobErrorList.Add(printJobInfo);
                                }
                                else
                                {
                                    log.Info("GetWinJobsStatus:Wait:" + JsonConvert.SerializeObject(printJobInfo));
                                }
                            }
                            catch (Exception ex)
                            {
                                // 捕获解析过程中的异常，并记录日志
                                log.Error($"Failed to parse PrintJobInfo: {ex.Message}");
                            }
                        }
                        else
                        {
                            // 如果 Document 属性不存在或为空，记录日志
                            log.Warn("Print job missing Document property.");
                        }
                    }
                }
            }
            catch (ManagementException mex)
            {
                log.Error($"WMI query failed: {mex.Message}");
            }
            catch (Exception ex)
            {
                log.Error($"Unexpected error in GetWin32JobList: {ex.Message}");
            }

            return printJobInfoList;
        }

        private static bool IsNumeric(string input)
        {
            // 使用正则表达式判断是否是数字字符串
            var regex = new Regex(@"^\d+$");

            return regex.IsMatch(input);
        }
    }
}