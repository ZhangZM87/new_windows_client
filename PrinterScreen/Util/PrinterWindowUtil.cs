using System;
using System.Diagnostics;
using log4net;

namespace PrinterScreen.Util;

public class PrinterWindowUtil
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterWindowUtil));


    /// <summary>
    /// 打印队列
    /// </summary>
    /// <param name="printerName"></param>
    public static Process OpenPrinterQueue(string printerName)
    {
        try
        {
            string pcName = Environment.MachineName;

            // 构造命令行
            string arguments = $@"printui.dll,PrintUIEntry /o /n\\{pcName}\\" + $"\"{printerName}\"";

            // 启动进程
            var process = new Process();
            process.StartInfo.FileName = "rundll32.exe";
            process.StartInfo.Arguments = arguments;
            process.StartInfo.UseShellExecute = false;  // 禁用外壳执行，允许我们监视输出
            process.Start();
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
}