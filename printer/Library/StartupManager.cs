using System;
using System.IO;
using log4net;
using Microsoft.Win32;

namespace Printer.Library;

internal class StartupManager
{
    private const string AppName = "Printer";
    private static readonly ILog Log = LogManager.GetLogger(typeof(MainWindow));

    private static bool IsStartupSet()
    {
        var key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
        if (key == null) return false;
        var value = key.GetValue(AppName) as string;
        if (string.IsNullOrEmpty(value) || value == AppPath()) return !string.IsNullOrEmpty(value);
        RemoveStartup();
        return false;
    }

    public static void SetStartup()
    {
        try
        {
            if (IsStartupSet()) return;
            var key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
            // 设置注册表项
            key?.SetValue(AppName, AppPath());
        }
        catch (Exception ex)
        {
            Log.Error("设置开机自启动时出错：", ex);
        }
    }

    public static void RemoveStartup()
    {
        try
        {
            var key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);
            // 删除注册表项
            key?.DeleteValue(AppName, false);
        }
        catch (Exception ex)
        {
            Log.Error("删除开机自启动时出错：", ex);
        }
    }

    private static string AppPath()
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, AppName) + ".exe";
    }
}