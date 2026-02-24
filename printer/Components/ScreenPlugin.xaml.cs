using HandyControl.Controls;
using log4net;
using Printer.Dialog;
using Printer.Event;
using Printer.Library;
using Printer.Tools;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Settings = Printer.Properties.Settings;

namespace Printer.Components;

/// <summary>
///     PrinterList.xaml 的交互逻辑
/// </summary>
public partial class ScreenPlugin : Page
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PluginList));
    private List<Device> _deviceList;
    private HandyControl.Controls.Dialog _dialog;
    private string _qrType;
    private double _lastAspectRatio; // 用于存储上一个宽高比
    public ScreenPlugin()
    {
        InitializeComponent();
        Init();
    }



    public event EventHandler<CustomEventArgs> WindowTitleHandler;

    private async void Init()
    {
        var printerList = new List<DeviceList>();
        var url = "/api/cloud/win/getDeviceList";
        var sn = Settings.Default.DeviceSn;
        var xmlConfig = new XmlConfig();
        var pwd = xmlConfig.Read("Password", "screen.xml");
        var openStatus = xmlConfig.Read("OpenScreen", "screen.xml");
        _qrType = xmlConfig.Read("QrType", "screen.xml");
        if (_qrType == "mp")
            mpRadio.IsChecked = true;
        else
            chatRadio.IsChecked = true;
        checkOpenStatus.IsChecked = openStatus == "1";
        password.Password = string.IsNullOrEmpty(pwd) ? "888" : pwd;
        var postData = new { sn }; // 替换为实际的POST数据对象
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<List<Device>>>(url, postData);
            if (result?.data != null)
            {
                _deviceList = result.data;
                printerList.AddRange(_deviceList.Select(item => new DeviceList { Id = item.Id, printer_name = item.Name }));
            }
        }
        catch (Exception ex)
        {
            Log.Error("GetDeviceList" + ex.Message);
            Growl.Warning("请求接口异常");
        }

        printerComboBox.ItemsSource = printerList;
        if (printerList.Count <= 0) return;
        var deviceId = xmlConfig.Read("DeviceId", "screen.xml");
        if (!string.IsNullOrEmpty(deviceId) && printerList.Exists(device => device.Id == long.Parse(deviceId)))
            printerComboBox.SelectedValue = long.Parse(deviceId);
        else
            printerComboBox.SelectedValue = printerList[0].Id;
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("PluginList"));
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            ConfirmBtn.IsEnabled = false;
            var id = printerComboBox.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(id))
            {
                Growl.Warning(LangHelper.GetLocalizedString("SelectDeviceTip"));
                ConfirmBtn.IsEnabled = true;
                return;
            }
            var xmlConfig = new XmlConfig();
            xmlConfig.UpdateScreen("Password", password.Password);
            xmlConfig.UpdateScreen("QrType", mpRadio.IsChecked == true ? "mp" : "chat");
            xmlConfig.UpdateScreen("DeviceId", id.ToString());
            //if (printerComboBox.SelectedValue is long deviceId)
            //{
            //    var cloudPrinter = App.Container.Resolve<CloudPrinterService>();
            //    var printerName = cloudPrinter.GetPrinterNameByDeviceId(deviceId);
            //    xmlConfig.UpdateScreen("PrinterName", printerName);
            //}
            PrinterScreenStart.InitTask();

        }
        catch (Exception)
        {
            Growl.Warning(LangHelper.GetLocalizedString("SelectDeviceTip"));
        }
        finally {
            ConfirmBtn.IsEnabled = true;
        }
    }


    private void OpenUnchecked(object sender, EventArgs e)
    {
        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateScreen("OpenScreen", "0");
        PrinterScreenStart.KillProcess();
    }

    private void OpenClick(object sender, EventArgs e)
    {
        if (checkOpenStatus.IsChecked == true)
        {
            if (PluginUtil.CheckPluginOpen(out var pluginName))
            {
                Growl.Warning(LangHelper.GetLocalizedString("PluginOpenedTip", formatArgs: pluginName));
                checkOpenStatus.IsChecked = false;
                return;
            }

            var openDialog = new OpenDialog();
            openDialog.ChildWindowCancel += CancelOpenHandler;
            openDialog.ChildWindowConfirm += ConfirmOpenHandler;
            _dialog = HandyControl.Controls.Dialog.Show(openDialog);
        }
        else
        {
            OpenUnchecked(sender, e);
        }
    }


    private void CancelOpenHandler(object sender, EventArgs e)
    {
        checkOpenStatus.IsChecked = false;
        _dialog?.Close();
        _dialog = null;
    }

    private void ConfirmOpenHandler(object sender, EventArgs e)
    {
        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateScreen("OpenScreen", "1");
        _dialog?.Close();
        _dialog = null;
    }

    private void SelectChat_Click(object sender, RoutedEventArgs e)
    {
        chatRadio.IsChecked = true;
        //System.Windows.MessageBox.Show("chat");
    }

    private void SelectMp_Click(object sender, RoutedEventArgs e)
    {
        mpRadio.IsChecked = true;
        //System.Windows.MessageBox.Show("mp");
    }


    private void LoadImage(string imagePath)
    {
        // 创建 BitmapImage
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.UriSource = new Uri(imagePath, UriKind.RelativeOrAbsolute);
        bitmap.CacheOption = BitmapCacheOption.OnLoad; // 确保立即加载图像
        bitmap.EndInit();

        PreView.Source = bitmap;
    }

    private void ScreenPlugin_OnLoaded(object sender, RoutedEventArgs e)
    {
        // 获取当前屏幕的工作区域
        var workingArea = SystemParameters.WorkArea;
        // 计算当前的宽高比
        double currentAspectRatio = workingArea.Width / workingArea.Height;

        // 判断方向是否发生变化
        if (!(Math.Abs(currentAspectRatio - _lastAspectRatio) > 0.01)) return; // 设置一个阈值来避免浮点误差
        // 更新上一个宽高比
        _lastAspectRatio = currentAspectRatio;

        // 判断屏幕的宽高比
        if (workingArea.Width > workingArea.Height)
        {
            // 横屏
            string imagePath = LangHelper.GetLocalizedString("PluginScreenLandAdImagePath");

            PreView.Width = 396;
            PreView.Height = 271;
            LoadImage(imagePath);
        }
        else
        {
            // 竖屏
            PreView.Width = 200;
            PreView.Height = 250;
            string imagePath = LangHelper.GetLocalizedString("PluginScreenPortraitAdImagePath");
            LoadImage(imagePath);
        }
    }
}