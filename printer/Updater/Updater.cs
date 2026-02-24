using AutoUpdaterDotNET;
using log4net;
using Printer.Constant;
using Printer.Dialog;
using Printer.DTO;
using Printer.Library;
using Printer.Properties;
using Printer.Tools;
using PrinterCommon.Models.Vo;
using PrinterUtility.Http;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;

namespace Printer.Updater;

public class Updater
{
    /// <summary>
    ///     更新状态
    /// </summary>
    private static volatile bool _updating;

    private static readonly ILog Log = LogManager.GetLogger(typeof(Updater));
    private static bool _autoUpdate;
    public static event Action<string> UpdateFailEvent;

    public static bool Updating()
    {
        return _updating;
    }

    public static async Task UpdateStart(bool auto = false, ProgressBarWindow progressBarWindow = null)
    {
        if (_updating)
        {
            Log.Info("正在更新。。。无需重复更新");
            return;
        }

        _autoUpdate = auto;
        if (!_autoUpdate) _ = VoiceUtil.Play(VoiceUrIs.UPDATING);

        _updating = true;
        // 获取版本信息
        var sn = Settings.Default.DeviceSn;
        var url = $"/api/cloud/winVersion/index?sn={sn}";

        var async = await CurlClient.GetAsync<ResultVo<VersionsDto>>(url);

        if (async is { code: 200 })
        {
            var max = async.data.Items.OrderByDescending(x => new Version(x.Version)).FirstOrDefault();

            if (max != null)
            {
                Version currentVersion = AssemblyUtil.GetCurrentVersion();
                Version maxVersion = new Version(max.Version);

                if (maxVersion <= currentVersion)
                {
                    Log.Error($"当前版本 ({currentVersion}) 高于或等于线上版本 ({maxVersion})，不进行更新");
                    return;
                }

                var combine = @"C:\Temp\";
                if (!Directory.Exists(combine)) Directory.CreateDirectory(combine);
                var apiUrl = Settings.Default.API_URL + "/api";
                var configPath = Path.Combine(combine, "version.xml");
                var elfFilePath = Path.Combine(combine, "UpdatePackage.zip");

                if (Uri.TryCreate(max.ElfFile, UriKind.Absolute, out var maxVersionUrl) &&
                    Uri.TryCreate(max.ConfigFile, UriKind.Absolute, out var configUrl))
                {
                }
                else
                {
                    if (Uri.TryCreate(apiUrl + max.ElfFile, UriKind.Absolute, out maxVersionUrl) &&
                        Uri.TryCreate(apiUrl + max.ConfigFile, UriKind.Absolute, out configUrl))
                    {
                    }
                    else
                    {
                        var message = LangHelper.GetLocalizedString("InvalidDownloadPath");
                        PlayFailVoice(message);
                        return;
                    }
                }
                var downLoader = new DownloaderManager();
                if (!await downLoader.DownloadFileAsync(configUrl.AbsoluteUri, configPath))
                {
                    var message = LangHelper.GetLocalizedString("UpdateFileDownloadFailed");
                    Log.Error(message);
                    PlayFailVoice(message);
                    return;
                }


                if (progressBarWindow != null) downLoader.DownloadProgressEvent += progressBarWindow.SetProgress;
                downLoader.DownloadErrorEvent += PlayFailVoice;
                if (File.Exists(elfFilePath)) File.Delete(elfFilePath);
                if (await downLoader.DownloadFileAsync(maxVersionUrl.AbsoluteUri, elfFilePath))
                {
                    if (!File.Exists(elfFilePath))
                    {
                        string message = LangHelper.GetLocalizedString("InstallPackageDownloadFailed");
                        Log.Warn(message);
                        PlayFailVoice(message);
                    }
                    else
                    {
                        ApplyUpdate(configPath, auto);
                    }
                }
                else
                {
                    var message = LangHelper.GetLocalizedString("InstallPackageDownloadFailed");
                    Log.Error(message);
                    PlayFailVoice(message);
                }
            }
        }
        else
        {
            PlayFailVoice(LangHelper.GetLocalizedString("UpdateApiRequestFailed"));
        }

    }

    private static void PlayFailVoice(string errMessage)
    {
        _updating = false;
        if (!_autoUpdate) _ = VoiceUtil.Play(VoiceUrIs.UPDATE_FAILURE);
        UpdateFailEvent?.Invoke(errMessage);
    }

    /// <summary>
    ///     更新程序
    /// </summary>
    /// <param name="configPath">下载号的新版本安装程序路径</param>
    /// <param name="auto"></param>
    public static void ApplyUpdate(string configPath, bool auto)
    {
        // 这里应该调用一个方法来解压并替换旧文件，然后重启应用程序
        // 这个过程可能需要在另一个进程中运行以避免锁定正在运行的应用程序文件
        // 退出当前进程，实际应用中应在此处重启程序
        // 启用另一个程序执行更新

        //PrinterSmartStart.KillProcess();
        //Application.Current.Shutdown();
        //Environment.Exit(0);

        var installDir = AppDomain.CurrentDomain.BaseDirectory;

        var processList = new List<Process>();
        processList.AddRange(Process.GetProcessesByName("PrinterClient"));
        processList.AddRange(Process.GetProcessesByName("PrinterClient.exe"));
        processList.AddRange(Process.GetProcessesByName("PrinterService"));
        processList.AddRange(Process.GetProcessesByName("PrinterService.exe"));
        processList.AddRange(Process.GetProcessesByName("PrinterSmart"));
        processList.AddRange(Process.GetProcessesByName("PrinterSmart.exe"));
        processList.AddRange(Process.GetProcessesByName("PrinterScan"));
        processList.AddRange(Process.GetProcessesByName("PrinterScan.exe"));
        processList.AddRange(Process.GetProcessesByName("PrinterScreen"));
        processList.AddRange(Process.GetProcessesByName("PrinterScreen.exe"));
        processList.AddRange(Process.GetProcessesByName("PrinterTwain"));
        processList.AddRange(Process.GetProcessesByName("PrinterTwain.exe"));
        processList.AddRange(Process.GetProcessesByName("PrinterFeeder"));
        processList.AddRange(Process.GetProcessesByName("PrinterFeeder.exe"));
        processList.AddRange(Process.GetProcessesByName("rundll32"));
        processList.AddRange(Process.GetProcessesByName("aria2c"));


        foreach (var process in processList.Where(process => !process.HasExited))
            try
            {
                // 终止进程
                process.Kill();
                process.WaitForExit();
                Log.Info($"更新程序版本 终止进程 {process.Id} ==> {process.ProcessName}开始");
            }
            catch (Exception ex)
            {
                //var errMessage = $"更新程序版本 终止进程 {process.Id} ==> {process.ProcessName}失败";
                var errMessage = LangHelper.GetLocalizedString("UpdateProgramVersionTerminateProcessFailed", formatArgs: [process.Id, process.ProcessName]);
                // 可能会抛出异常，例如权限不足
                Log.Error(errMessage);
                PlayFailVoice(errMessage);
            }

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
        // 禁用跳过按钮
        AutoUpdater.ShowSkipButton = false;
        // todo 重写更新方法
        //AutoUpdater.CheckForUpdateEvent += AutoUpdaterOnCheckForUpdateEvent;
        //程序退出播放语音
        //AutoUpdater.ApplicationExitEvent += AutoUpdater_ApplicationExitEvent;
        AutoUpdater.Mandatory = true;
        AutoUpdater.UpdateMode = Mode.ForcedDownload;
        AutoUpdater.Start(xmlUrl);
    }

    /// <summary>
    ///     是否更新完成
    /// </summary>
    /// <returns></returns>
    public static bool IsUpdated(Version oldVersion)
    {
        var currentVersion = AssemblyUtil.GetCurrentVersion();
        return currentVersion.CompareTo(oldVersion) > 0;
    }
}