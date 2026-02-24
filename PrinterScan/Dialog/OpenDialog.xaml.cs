using System;
using System.Windows;
using System.Windows.Media;
using CustomControlLibrary.Library;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterScan.Library;
using PrinterScan.Properties;

namespace PrinterScan.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class OpenDialog
{
    private static readonly ILog log = LogManager.GetLogger(typeof(OpenDialog));

    public OpenDialog()
    {
        InitializeComponent();
    }

    public event EventHandler ChildWindowClosed;

    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        errorText.Visibility = Visibility.Collapsed;
        ActiveCode.Background = null;
        var code = ActiveCode.Text;
        if (code == "")
        {
            errorText.Text = LangHelper.GetLocalizedString("ActivationCodeEmpty");
            errorText.Visibility = Visibility.Visible;
            return;
        }

        var url = $"/{Properties.Settings.Default.API_Route}/cloud/win/activate";
        var postData = new { device_id = Settings.Default.DeviceId, code, type = 2 };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<DeviceCode>>(url, postData);
            if (result.code == 200)
            {
                var deviceCode = result.data;
                activePanel.Visibility = Visibility.Collapsed;
                confirmPanel.Visibility = Visibility.Visible;
            }
            else
            {
                errorText.Text = string.IsNullOrEmpty(result.message) ? LangHelper.GetLocalizedString("VerificationFailed") : result.message;
                ActiveCode.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEE8E7"));
                errorText.Visibility = Visibility.Visible;
            }
        }
        catch
        {
            errorText.Text = LangHelper.GetLocalizedString("VerificationFailed");
            ActiveCode.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEE8E7"));
            errorText.Visibility = Visibility.Visible;
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        ChildWindowClosed?.Invoke(this, EventArgs.Empty);
    }
}

public class DeviceCode
{
    public long Id { get; set; }

    [JsonProperty("app_id")] public long? AppId { get; set; }

    [JsonProperty("device_id")] public long? DeviceId { get; set; }

    public string Code { get; set; }
    public string Qr { get; set; }
    public int? Day { get; set; }

    [JsonProperty("use_date")] public DateTime? UseDate { get; set; }

    [JsonProperty("past_date")] public DateTime? PastDate { get; set; }

    public byte Status { get; set; }
}