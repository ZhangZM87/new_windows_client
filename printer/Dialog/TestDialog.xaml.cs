using System;
using System.Collections.Generic;
using System.Windows;
using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using Printer.Library;
using Printer.Properties;
using PrinterCommon.Models.Vo;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class TestDialog
{
    private static readonly ILog log = LogManager.GetLogger(typeof(TestDialog));
    private bool _isButtonClickable = true;
    private readonly long deviceId;
    private string type = "a4";

    public TestDialog(long Id)
    {
        InitializeComponent();
        deviceId = Id;
    }

    public event EventHandler ChildWindowCancel;

    /// <summary>
    ///     测试打印机
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        if (!_isButtonClickable) return;
        _isButtonClickable = false;

        // 从设置中获取设备测试日志
        var deviceTestLog = Settings.Default.DeviceTestLog;
        var valuePairs = string.IsNullOrEmpty(deviceTestLog)
            ? new Dictionary<long, long>()
            : JsonConvert.DeserializeObject<Dictionary<long, long>>(deviceTestLog);

        // 检查上次提交的时间
        if (valuePairs.TryGetValue(deviceId, out var lastSubmission))
        {
            var currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var diff = currentTimestamp - lastSubmission;

            // todo 间隔时间改为10秒
            if (diff is < 60 and > 0)
            {
                ChildWindowCancel?.Invoke(this, EventArgs.Empty);
                var diffTime = 60 - diff;
                Growl.Warning(LangHelper.GetLocalizedString("TestLatency", formatArgs: diffTime));
                _isButtonClickable = true;
                return;
            }
        }

        var url = "/api/cloud/win/test?lang=" + LangHelper.GetServiceLang;
        var sn = Settings.Default.DeviceSn;
        var postData = new { sn, id = deviceId, type }; // 使用简化的对象初始化

        try
        {
            // 更新提交时间
            valuePairs[deviceId] = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            ChildWindowCancel?.Invoke(this, EventArgs.Empty);
            Growl.Success(LangHelper.GetLocalizedString("SubmitSuccess"));
            // 发送POST请求
            var result = await CurlClient.PostAsync<ResultSuccess>(url, postData);
            if (result?.code == 200)
            {
                // 保存更新后的日志
                Settings.Default.DeviceTestLog = JsonConvert.SerializeObject(valuePairs);
                Settings.Default.Save();
            }
            else
            {
                Growl.Error(result?.message);
            }
        }
        catch (Exception ex)
        {
            Growl.Error(LangHelper.GetLocalizedString("TestErr"));
            log.Error(ex);
        }
        finally
        {
            _isButtonClickable = true;
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void A4_Checked(object sender, RoutedEventArgs e)
    {
        a4Radio.IsChecked = true;
        //imgRadio.IsChecked = false;
        //a3Radio.IsChecked = false;
        type = "a4";
    }

    private void A3_Checked(object sender, RoutedEventArgs e)
    {
        a4Radio.IsChecked = false;
        imgRadio.IsChecked = false;
        a3Radio.IsChecked = true;
        type = "a3";
    }

    private void img_Checked(object sender, RoutedEventArgs e)
    {
        a4Radio.IsChecked = false;
        imgRadio.IsChecked = true;
        a3Radio.IsChecked = false;
        type = "image";
    }
}