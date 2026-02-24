using System;
using System.Globalization;
using System.Windows.Data;
using PrinterSmart.Enum;

namespace PrinterSmart.Converters;

internal class FileReceivingStatusEnumToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not FileReceivingStatus status) return "未知状态";
        return status switch
        {
            FileReceivingStatus.ReceivingFile => "正在接收文件请等待...",
            FileReceivingStatus.ReceivingFail => "接收失败，请扫码重新上传",
            FileReceivingStatus.ReceivingDownLoading => "文件同步下载到本地中...",
            FileReceivingStatus.ReceivingDownLoadFail => "下载到本地失败，请重新扫码上传。",
            FileReceivingStatus.ReceivingDownLoadSuccess => "文件同步下载到本地成功",
            _ => "未知状态"
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}