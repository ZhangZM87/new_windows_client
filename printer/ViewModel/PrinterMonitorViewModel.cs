using CommunityToolkit.Mvvm.Input;
using CustomControlLibrary.ViewModel;
using FreeSql;
using HandyControl.Controls;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Printer.Config;
using Printer.DTO;
using Printer.Properties;
using PrinterCommon.Models.Vo;
using PrinterUtility.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace Printer.ViewModel;
[PrinterCommon.Attributes.Components(PrinterCommon.Attributes.ServiceLifetime.Singleton)]
internal class PrinterMonitorViewModel : ViewModelBase, IMessageHandler<PrinterMonitorStatusMessage>
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterMonitorViewModel));


    public ICommand UpdateCommand { get; }

    public ICommand DownloadCommand { get; }

    private bool monitorStarted;
    private string _lastVersion;
    private bool _isUpdate;

    private string _version;

    private string _desc;

    public Version VersionNumber { get; set; } = new Version("0.0.0.0");

    /// <summary>
    ///     最新版本号
    /// </summary>
    public string LastVersion
    {
        get => _lastVersion;
        set
        {
            SetProperty(ref _lastVersion, value, nameof(LastVersion));
        }
    }
    /// <summary>
    ///     当前版本号
    /// </summary>
    public string Version
    {
        get => _version;
        set
        {
            SetProperty(ref _version, value, nameof(Version));
        }
    }

    /// <summary>
    ///    更新包地址
    /// </summary>
    public string ElfFile
    {
        get; set;
    }

    /// <summary>
    ///     配置文件地址
    /// </summary>
    public string ConfigFile
    {
        get; set;
    }

    /// <summary>
    ///     是否需要更新
    /// </summary>
    public bool IsUpdate
    {
        get => _isUpdate;
        set
        {
            SetProperty(ref _isUpdate, value, nameof(IsUpdate));
        }
    }

    /// <summary>
    ///     是否需要更新
    /// </summary>
    public string Desc
    {
        get => _desc;
        set
        {
            SetProperty(ref _desc, value, nameof(Desc));
        }
    }


    public PrinterMonitorViewModel()
    {
        UpdateCommand = new AsyncRelayCommand(Update);
        DownloadCommand = new AsyncRelayCommand(Download);

    }

    public async void InitVersion()
    {
        PipeClientConfig.Client.SendMessage(PipeNames.Printer, new PrinterMonitorMessage());
        await MonitorLastVersion();
    }


    private async Task Update()
    {

        if (!monitorStarted)
        {
            Growl.Warning("监控未启动");
            return;
        }
        if (!IsUpdate)
        {
            Growl.Warning("无需更新");
            return;
        }
        if (string.IsNullOrEmpty(ElfFile))
        {
            Growl.Warning("更新包文件不存在");
            return;
        }
        if (string.IsNullOrEmpty(ConfigFile))
        {
            Growl.Warning("更新配置文件为空");
            return;
        }
        DownloaderManager downloadManager = new DownloaderManager();
        downloadManager.DownloadErrorEvent += DownloadManager_DownloadErrorEvent;

        if (!await downloadManager.DownloadFileAsync(ElfFile, "C://Temp//MonitorUpdatePackage.zip") || !await downloadManager.DownloadFileAsync(ConfigFile, "C://Temp//monitorUpdate.xml" ))
        {
            Growl.Warning("更新包文件下载失败");
        }
        else
        {
            PipeClientConfig.Client.SendMessage(PipeNames.PrinterService, new PrinterMonitorUpdateMessage() { AutoUpdate = false, ConfigFile = "C://Temp//monitorUpdate.xml" });
        }
    }

    private void DownloadManager_DownloadErrorEvent(string obj)
    {
        Log.Error(obj);
    }

    private async Task Download()
    {
        var url = "https://www.jingzaowu.com/download/PrinterMonitor.exe";
        var folderDialog = new FolderBrowserDialog
        {
            RootFolder = Environment.SpecialFolder.Desktop,  // 起始目录
            ShowNewFolderButton = true  // 显示"新建文件夹"按钮
        };

        if (folderDialog.ShowDialog() == DialogResult.OK)
        {
            string folderPath = folderDialog.SelectedPath;
            DownloaderManager downloadManager = new DownloaderManager();
            var fileName = Path.Combine(folderPath, "PrinterMonitor.exe");
            downloadManager.DownloadErrorEvent += DownloadManager_DownloadErrorEvent1;
            if (await downloadManager.DownloadFileAsync(url, fileName))
            {
                Growl.Info("文件下载完成");
            }

        }


    }

    private void DownloadManager_DownloadErrorEvent1(string obj)
    {
        Log.Error($"{obj}");
        Growl.Warning(obj);
    }

    public void Handle(PrinterMonitorStatusMessage message)
    {
        try
        {
            if (message.HasError)
            {
                Growl.Warning(message.ErrMessage);
            }
            else
            {
                monitorStarted = true;
                Version = message.MonitorVersion;
                if (System.Version.TryParse(Version, out var currentVersion) &&
                    System.Version.TryParse(LastVersion, out var lastVersion))
                {
                    IsUpdate = currentVersion < lastVersion;
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            Growl.Warning(message.ErrMessage);
        }
    }
    public async Task MonitorLastVersion()
    {
        var sn = Properties.Settings.Default.DeviceSn;
        var url = $"/api/cloud/monitorVersion/list?sn={sn}";

        try
        {
            var result = await CurlClient.GetAsync<ResultVo<List<VersionItemDto>>>(url).ConfigureAwait(false);

            if (result is not { code: 200, data.Count: > 0 })
                return;

            // 获取最大版本项
            var maxVersionInfo = result.data
                .Where(x => (System.Version.TryParse(x.Version, out var v) ? v : null) != null)
                .OrderByDescending(x => (System.Version.TryParse(x.Version, out var v) ? v : null))
                .FirstOrDefault();

            if (maxVersionInfo is not null)
            {
                ConfigFile = Settings.Default.API_URL + "/api" + maxVersionInfo.ConfigFile;
                ElfFile = Settings.Default.API_URL + "/api" +  maxVersionInfo.ElfFile;
                LastVersion = maxVersionInfo.Version;
                Desc =
                    $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='UTF-8'>
                    </head>
                    <body>
                        {maxVersionInfo.Desc}
                    </body>
                    </html>";
            }
        }
        catch (Exception ex)
        {
            Log.Error($"MonitorLastVersion 异常: {ex}");
        }
    }


}
