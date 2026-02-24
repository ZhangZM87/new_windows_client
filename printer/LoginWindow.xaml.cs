using HandyControl.Controls;
using HandyControl.Tools;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Printer.Config;
using Printer.Library;
using Printer.Service;
using PrinterCommon.Constant;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterUtility.Util;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Settings = Printer.Properties.Settings;
using Window = System.Windows.Window;
namespace Printer;

/// <summary>
///     Login.xaml 的交互逻辑
/// </summary>
public partial class Login : Window
{
    //登录消息token
    public const string GrowlToken = "login";
    private readonly SemaphoreSlim Semaphore = new(1, 1);
    private readonly ILog log = LogManager.GetLogger(typeof(Login));
    private readonly PipeClient pipeClient = PipeClientConfig.Client;


    private int shiftPressCount = 0; // 用于计数连续按下 Shift 键的次数
    private DateTime lastShiftPressTime; // 上次按下 Shift 键的时间
    private const int MaxInterval = 1000; // 最长间隔时间（毫秒），两次按下 Shift 之间的最大时间间隔
    private const int MaxPressCount = 3; // 连续按下 Shift 键的次数

    public Login()
    {
        InitializeComponent();
        btn_Min.Click += Btn_Min_Click;
        btn_Max.Click += Btn_Max_Click;
        btn_Close.Click += Btn_Close_Click;
        log.Info("LoginWindow init");
    }



    public bool IsLoggedIn { get; private set; }

    private async void GetSnCode(object sender, RoutedEventArgs e)
    {
        try
        {
            var user = UserModelService.GetDetail();
            if (user == null)
            {
                var deviceOldSn = Settings.Default.DeviceOldSn;
                if (!string.IsNullOrEmpty(deviceOldSn))
                {
                    UsernameTextBox.Text = deviceOldSn;
                    return;
                }
            }
            else if (!string.IsNullOrEmpty(user.DeviceSn))
            {
                UsernameTextBox.Text = user.DeviceSn;
                return;
            }
            else if (!string.IsNullOrEmpty(user.DeviceOldSn))
            {
                UsernameTextBox.Text = user.DeviceOldSn;
                return;
            }

            var url = "/api/cloud/win/createSn";
            var postData = new { }; // 替换为实际的POST数据对象
            var deviceList = new List<Device>();
            try
            {
                var result = await CurlClient.PostAsync<ResultSuccess>(url, postData);
                if (result is not { code: 200 }) return;
                var sn = result.message;
                log.Info($"生成新 sn 码{sn},旧DeviceOldSn 码{user?.DeviceOldSn},旧DeviceSn{user?.DeviceSn}");
                Settings.Default.DeviceOldSn = sn;
                Settings.Default.Save();
                UsernameTextBox.Text = sn;
            }
            catch (Exception ex)
            {
                log.Info("GetSnCode" + ex.Message);
            }
        }
        catch (Exception ex)
        {
            log.Error($"GetSnCode{ex}");
        }



    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await Semaphore.WaitAsync();
            var username = UsernameTextBox.Text;
            // 在这里验证用户名和密码是否正确，如果正确则设置IsLoggedIn为true
            var isCredentialsValid = await CheckCredentials(username); // 自定义函数，验证用户名和密码

            if (isCredentialsValid)
            {
                // todo 暂时没有退出登录接口
                //bool isLogin = await UserService.IsLogin();
                //if (isLogin)
                //{
                //    Growl.WarningGlobal("该账号已经登录其他设备");
                //    return;
                //}
                IsLoggedIn = true;
                // 登录成功后关闭登录窗口
                Close();
                WindowManager.OpenIndexWindow();
            }
            else
            {
                Growl.Warning(LangHelper.GetLocalizedString("LoginFailure"), Tokens.LoginMessageToken);
            }
        }
        finally
        {
            Semaphore.Release();
        }
    }

    /// <summary>
    ///     自定义函数，用于验证用户名和密码是否正确
    /// </summary>
    /// <param name="deviceSn"></param>
    /// <returns></returns>
    private async Task<bool> CheckCredentials(string deviceSn)
    {
        try
        {
            var url = "/api/cloud/win/login";
            var postData = new { sn = deviceSn };
            var result = await CurlClient.PostAsync<ResultVo<string>>(url, postData);
            if (result is { code: 200, success: true })
            {
                Settings.Default.AccessToken = result.message;
                Settings.Default.DeviceSn = deviceSn;
                Settings.Default.DeviceOldSn = deviceSn;
                // 保存设置
                Settings.Default.Save();
                UserModelService.UpdateSn(deviceSn, deviceSn, result.message);
                return true;
            }
        }
        catch (Exception ex)
        {
            Growl.Warning(LangHelper.GetLocalizedString("LoginFailure"), Tokens.LoginMessageToken);
            log.Error("CheckCredentials" + ex);
        }

        return false;
    }

    private void Btn_Close_Click(object sender, RoutedEventArgs e)
    {
        ShutdownApp();
    }
    private void ShutdownApp()
    {
        var text = UsernameTextBox.Text;
        UserModelService.UpdateSn(text,text,Settings.Default.AccessToken);
        // 核心服务退出
        ProcessUtil.KellProcess("PrinterClient");
        ProcessUtil.KellProcess("PrinterClient.exe");
        ProcessUtil.KellProcess("PrinterService.exe");
        ProcessUtil.KellProcess("PrinterService");
        //this.Close();
        Application.Current.Shutdown();
    }


    private void Btn_Max_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Maximized == WindowState ? WindowState.Normal : WindowState.Maximized;
    }

    private void Btn_Min_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void NotifyIcon_Click(object sender, RoutedEventArgs e)
    {
        // 如果窗口最小化，将其还原并显示
        Show();
        WindowState = WindowState.Normal;
        //notifyIcon.Visibility = Visibility.Collapsed;
        Activate();
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void ComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (sender is not System.Windows.Controls.ComboBox comboBox) return;
        // 获取选中的语言标识符
        var selectedLanguage = comboBox.SelectedItem.ToString();

        // 确保选中的语言不是空值
        if (string.IsNullOrEmpty(selectedLanguage)) return;
        //// 设置新的区域性（例如更新当前的文化）
        //WPFLocalizeExtension.Engine.LocalizeDictionary.Instance.Culture =
        //    System.Globalization.CultureInfo.GetCultureInfo(selectedLanguage);
        ConfigHelper.Instance.SetLang(selectedLanguage);
        // 保存选中的语言到设置中
        Settings.Default.Lang = selectedLanguage;
        // 确保设置保存
        Settings.Default.Save();
        var xmlConfig = new XmlConfig();
        _ = xmlConfig.UpdateAll(SettingConstant.Lang, selectedLanguage);

        pipeClient.SendMessage(PipeNames.Printer, new LangChangedMessage() { Lang = selectedLanguage });
    }

    private void ComboBox_Loaded(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(Settings.Default.Lang)) return;
        if (sender is not System.Windows.Controls.ComboBox comboBox) return;
        foreach (var item in comboBox.Items)
        {
            if (Settings.Default.Lang != item.ToString()) continue;
            comboBox.SelectedItem = item;
            ConfigHelper.Instance.SetLang(Settings.Default.Lang);
            break;
        }
    }

    private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {


        // 检查是否按下了 Shift 键
        if (e.Key == System.Windows.Input.Key.LeftShift || e.Key == System.Windows.Input.Key.RightShift)
        {
            var currentTime = DateTime.Now;

            // 如果上次按下 Shift 键与当前时间的间隔小于 MaxInterval（500 毫秒），则继续计数
            if ((currentTime - lastShiftPressTime).TotalMilliseconds <= MaxInterval)
            {
                shiftPressCount++;
            }
            else
            {
                shiftPressCount = 1; // 如果间隔时间超过 MaxInterval，重置计数为 1
            }

            lastShiftPressTime = currentTime; // 更新上次按下 Shift 键的时间

            // 判断是否连续按下三次 Shift 键
            if (shiftPressCount >= MaxPressCount)
            {
                UsernameTextBox.IsReadOnly = false;
                shiftPressCount = 0; // 重置计数器
            }
        }
        if (e.Key == System.Windows.Input.Key.Escape)
        {
            ShutdownApp();
        }
    }
}