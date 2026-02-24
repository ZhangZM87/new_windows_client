using AutoUpdaterDotNET;
using System;
using TRTCCSharpDemo.Common;

namespace PrinterMonitor;

internal class Updater
{
    private static bool isUpdate;
    public static void Update(string configFile, bool auto)
    {
        if (isUpdate)
        {
            return;
        }
        isUpdate = true;
        try
        {
            ApplyUpdate(configFile, auto);
        }
        catch (System.Exception ex)
        {
            Log.E(ex.ToString());
        }
        finally
        {
            isUpdate = false;
        }
    }

    /// <summary>
    ///     更新程序
    /// </summary>
    /// <param name="configPath">下载号的新版本安装程序路径</param>
    /// <param name="auto"></param>
    public static void ApplyUpdate(string configPath, bool auto)
    {
        var installDir = AppDomain.CurrentDomain.BaseDirectory;
        // 更新程序
        UpdateStart(configPath, installDir, auto);
    }


    /// <summary>
    ///     主动更新应用程序
    /// </summary>
    /// <param name="xmlUrl"></param>
    /// <param name="installPath"></param>
    /// <param name="auto"></param>
    private static void UpdateStart(string xmlUrl, string installPath, bool auto)
    {
        AutoUpdater.InstallationPath = installPath;
        AutoUpdater.ShowSkipButton = false;
        AutoUpdater.Mandatory = true;
        AutoUpdater.UpdateMode = Mode.ForcedDownload;
        AutoUpdater.Start(xmlUrl);
    }
}
