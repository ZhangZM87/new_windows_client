using log4net;
using System;
using System.Diagnostics;

namespace PrinterCore.Utils;

public class PrinterWindowUtil
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterWindowUtil));
    /// <summary>
    /// 打印首选项 
    /// </summary>
    /// <param name="printerName"></param>
    public static void OpenPrinterSetting(string printerName)
    {
        string pcName = System.Environment.MachineName;

        System.Diagnostics.Process.Start("rundll32.exe", $@"printui.dll,PrintUIEntry /e /n\\{pcName}\\" + $"\"{printerName}\"");
    }

    /// <summary>
    /// 打印队列
    /// </summary>
    /// <param name="printerName"></param>
    public static Process OpenPrinterQueue(string printerName)
    {
        try
        {
            string pcName = Environment.MachineName;
 
            var process = System.Diagnostics.Process.Start("rundll32.exe", $@"printui.dll,PrintUIEntry /o /n\\{pcName}\\" + $"\"{printerName}\"");
            //if (process is { HasExited: false })
            //{
            //    return process;
            //}

            //Log.Error("打印队列窗口启动失败，进程已意外退出。");
            return process;
        }
        catch (InvalidOperationException ex)
        {
            Log.Error("启动失败：无效的操作。" + ex.Message);
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            Log.Error("启动失败：系统找不到指定的文件，或没有权限执行该操作。" + ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error("启动失败：发生未知错误。" + ex.Message);
        }

        return null;
    }

    /// <summary>
    /// 打印机属性
    /// </summary>
    /// <param name="printerName"></param>
    public static void OpenPrinterAttribute(string printerName)
    {
        string pcName = System.Environment.MachineName;

        System.Diagnostics.Process.Start("rundll32.exe", $@"printui.dll,PrintUIEntry /p /n\\{pcName}\\" + $"\"{printerName}\"");
    }
}