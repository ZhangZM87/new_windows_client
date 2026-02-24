using PrinterCommon.Models.DbModel;
using System;
using System.Management;

namespace PrinterService.Services;

[Serializable]
public class PrintJobInfoService
{
    public static PrintJobInfo Parse(ManagementObject data)
    {
        var result = new PrintJobInfo
        {
            Document = (string)data.Properties["Document"].Value,
            JobId = (uint)data.Properties["JobId"].Value,
            JobStatus = (string)data.Properties["JobStatus"].Value,
            PagesPrinted = (uint)data.Properties["PagesPrinted"].Value,
            PaperSize = (string)data.Properties["PaperSize"].Value,
            Priority = (uint)data.Properties["Priority"].Value,
            TotalPages = (uint)data.Properties["TotalPages"].Value,
            TimeSubmitted = (string)data.Properties["TimeSubmitted"].Value,
            Status = (string)data.Properties["Status"].Value,
            StatusMask = (uint)data.Properties["StatusMask"].Value
        };
        return result;
    }
}