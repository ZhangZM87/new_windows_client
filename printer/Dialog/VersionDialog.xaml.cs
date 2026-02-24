using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using Printer.Properties;
using Printer.Service;
using Printer.Tools;
using PrinterCommon.Models.Vo;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class VersionDialog
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(VersionDialog));
    private static ProgressBarWindow _progressBarWindow;


    public VersionDialog()
    {
        InitializeComponent();
        DataContext = this;
        //GetAppVersion();

        VersionInfo = new VersionInfo();
    }

    public VersionInfo VersionInfo { get; set; }

    public HandyControl.Controls.Dialog Dialog { get; set; }
    public event EventHandler ChildWindowCancel;

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        if (_progressBarWindow != null)
        {
            Dispatcher.InvokeAsync(() =>
            {
                ChildWindowCancel?.Invoke(this, EventArgs.Empty);
                _progressBarWindow.WindowState = WindowState.Normal;
            });
        }
        else
        {
            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
            Log.Info($"更新程序版本{VersionInfo.Version} ==> {VersionInfo.LastVersion}开始");
            _progressBarWindow = new ProgressBarWindow();
            _progressBarWindow.Closed += (s, e) => { _progressBarWindow = null; };

            Action<string> close = m =>
            {
                _progressBarWindow?.Dispatcher.Invoke(() =>
                {
                    Growl.Warning(m);
                    _progressBarWindow?.Close();
                });
            };
            Updater.Updater.UpdateFailEvent -= close;

            Updater.Updater.UpdateFailEvent += close;

            _progressBarWindow.Dispatcher.InvokeAsync(() =>
            {
                _progressBarWindow.Show();
                _progressBarWindow.Activate();
            });

            Task.Run(() => { _ = Updater.Updater.UpdateStart(false, _progressBarWindow); });
        }
    }


    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private async void GetAppVersion()
    {
        var versionString = Settings.Default.Version;
        versionText.Text = "软件已经是最新版本，版本号为：" + versionString;
        versionUpdate.Visibility = Visibility.Collapsed;
        versionNumber.Visibility = Visibility.Visible;
        try
        {
            var url = "/api/cloud/win/checkStatus";
            var postData = new
            {
                sn = Settings.Default.DeviceSn,
                access_token = Settings.Default.AccessToken,
                version = versionString
            };
            var result = await CurlClient.PostAsync<ResultVo<AppStatus>>(url, postData);
            if (result is not { code: 200 }) return;
            var appStatus = result.data;
            if (!appStatus.VersionStatus) return;
            versionUpdate.Visibility = Visibility.Visible;
            versionNumber.Visibility = Visibility.Collapsed;
        }
        catch
        {
        }
    }

    public async void CheckVersion()
    {
        try
        {
            try
            {
                // 获取程序集的版本号
                var version = AssemblyUtil.GetCurrentVersion();
                VersionInfo.Version = VersionInfo.LastVersion = version.ToString();
                var lastVersion = await SystemService.LastVersion();
                if (lastVersion.VersionNumber.CompareTo(version) <= 0) return;
                VersionInfo.LastVersion = lastVersion.VersionNumber.ToString();
                string htmlContent = $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='UTF-8'>
                    </head>
                    <body>
                        {lastVersion.Desc}
                    </body>
                    </html>";
                webBrowser.NavigateToString(htmlContent);
                // 需要更新版本
                versionUpdate.Visibility = Visibility.Visible;
                versionNumber.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                Log.Error($"CheckVersion获取版本信息失败{ex}");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"获取最新版本失败 ex{ex}");
        }
    }

}

public class AppStatus
{
    public bool LoginStatus { get; set; }
    public bool VersionStatus { get; set; }
}

public class VersionInfo : ViewModelBase
{
    private string _lastVersion;
    private bool _update;

    private string _version;

    private string _desc;

    //public FlowDocument Document { get => _document; set => SetProperty(ref _document, value, nameof(Document)); }
    //public FlowDocument _document;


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
    ///     是否需要更新
    /// </summary>
    public bool Update
    {
        get => _update;
        set
        {
            SetProperty(ref _update, value, nameof(Update));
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
}