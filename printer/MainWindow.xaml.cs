using Autofac;
using log4net;
using Printer.Constant;
using Printer.Library;
using Printer.Service;
using Printer.Tools;
using PrinterCommon.Models.DbModel;
using PrinterUtility.Extend;
using PrinterUtility.Util;
using System;
using System.Threading.Tasks;
using PrinterCommon.Constant;
using Settings = Printer.Properties.Settings;
using Window = System.Windows.Window;

namespace Printer;

/// <summary>
///     MainWindow.xaml 的交互逻辑
/// </summary>
public partial class MainWindow : Window
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(MainWindow));
    private readonly LocalPrinterService _printerService =
        App.Container?.Resolve<LocalPrinterService>();

    public MainWindow()
    {
        InitializeComponent();
    }

    public async void InitMainTask()
    {
        try
        {
            ////默认设置
            await UpdateUserSetting();
            Log.Info("UpdateUserSetting started.");
            //检查是否登录
            CheckLoginStatus();
            Log.Info("CheckLoginStatus started.");
            PlayUpdated();
            _ = Task.Run(StartThread);
        }
        catch (Exception ex)
        {
            Log.Error("MainWindow", ex);
        }
    }

    /// <summary>
    ///     是否更新完成
    /// </summary>
    private void PlayUpdated()
    {
        var oldVersion = SettingService.Read(SettingConstant.VERSION);
        if (!string.IsNullOrEmpty(oldVersion))
            if (Version.TryParse(oldVersion, out var result))
            {
                if (Updater.Updater.IsUpdated(result))
                    VoiceUtil
                        .Play(VoiceUrIs.UPDATE_SUCCESS)
                        .SafeFireAndForget(
                            null,
                            e =>
                            {
                                Log.Info($"音频播放失败{e}");
                            }
                        );
            }

        var currentVersion = AssemblyUtil.GetCurrentVersion().ToString();
        SettingService.Add(SettingConstant.VERSION, currentVersion);
        Log.Info("PlayUpdated ....");
    }

    //开机自启动
    private void AddAutoStartManager()
    {
        try
        {
            StartupManager.SetStartup();
        }
        catch (Exception ex)
        {
            Log.Error("AddAutoStartManager", ex);
        }
    }

    /// <summary>
    ///     开机自启动
    /// </summary>
    private async Task UpdateUserSetting()
    {
        try
        {
            Log.Info("UpdateUserSetting start.");
            var user = UserModelService.GetDetail();
            Log.Info("UpdateUserSetting started.");
            if (user == null || string.IsNullOrEmpty(user.DeviceOldSn))
            {
                user = new User
                {
                    DeviceSn = Settings.Default.DeviceSn,
                    DeviceOldSn = Settings.Default.DeviceOldSn,
                    Password = Settings.Default.Password
                };
                UserModelService.Insert(user);
            }
            else
            {
                Settings.Default.DeviceSn = user.DeviceSn;
                Settings.Default.DeviceOldSn = user.DeviceOldSn;
                Settings.Default.Password = user.Password;
                Settings.Default.AccessToken = user.Item1;
                Settings.Default.Save();
            }

            var xmlConfig = new XmlConfig();
            await xmlConfig.UpdateAll("API_URL", Settings.Default.API_URL);
            await xmlConfig.UpdateAll("DeviceSn", Settings.Default.DeviceSn);
            Log.Info("  await xmlConfig.UpdateAll ; started.");
        }
        catch (Exception ex)
        {
            Log.Error("UpdateUserSetting", ex);
        }
    }

    //检查登录
    private async void CheckLoginStatus()
    {
        try
        {

            Log.Info($" Hide();");
            var isLoggedIn = IsUserLoggedIn();
            Log.Info($"88888888888888888888888{isLoggedIn}");
            if (!isLoggedIn)
            {
                Login();
                Log.Info("10101010");
            }
            else
            {
                //var login = await UserService.IsLogin();
                Log.Info("2020202020");
                //if (login)
                //{
                //    // todo 暂时没有退出登录接口
                //    //Growl.WarningGlobal("软件已在其他地方登录");
                //    //Login();
                //    //return;
                //}

                WindowManager.OpenIndexWindow();
            }
        }
        catch (Exception ex)
        {
            Log.Error($"CheckLoginStatus ex{ex}");
        }

        Log.Info("99999999999999999999");
    }

    private void Login()
    {
        GlobalSurcharge.IsAutoStart = false;
        Log.Info("LoginWindow Open");
        var loginWindow = new Login();

        loginWindow.Show();
        Log.Info("LoginWindow Show");
        //var isLoggedIn = loginWindow.IsLoggedIn;
        //if (!isLoggedIn) Close();

        Log.Info("LoginWindow OpenEnd");
    }

    private bool IsUserLoggedIn()
    {
        var deviceSn = Settings.Default.DeviceSn;
        return !string.IsNullOrEmpty(deviceSn);
    }

    /// <summary>
    ///     获取本地打印机
    /// </summary>
    private async Task GetLocalPrinterAsync()
    {
        try
        {
            await _printerService.GetLocalPrinterSetting();
        }
        catch (Exception ex)
        {
            Log.Error("GetLocalPrinter", ex);
        }
    }


    private async Task StartThread()
    {
        await Task.Run(GetLocalPrinterAsync);
        ////添加自启动
        await Task.Run(AddAutoStartManager);
        Log.Info("StartThread .... AddAutoStartManager");
        //await Task.Run(PrinterServiceStart.InitTask);
        //await Task.Run(PrinterClientStart.InitTask);
    }
}
