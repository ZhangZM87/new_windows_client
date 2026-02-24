using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CustomControlLibrary.Library;
using log4net;
using PrinterCommon.Models.Vo;
using PrinterScan.Library;
using PrinterScan.Properties;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace PrinterScan.Dialog;

/// <summary>
///     LoginOut.xaml 的交互逻辑
/// </summary>
public partial class Pickup : IDisposable
{
    private readonly ILog log = LogManager.GetLogger(typeof(Pickup));

    //弹框默认60秒
    private int _countdownTime = 120;
    private DispatcherTimer _timer;
    private readonly MediaPlayer mediaPlayer = new();
    private readonly List<int> NumbersArray = new() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
    private string password;


    public Pickup()
    {
        InitializeComponent();
        GenerateNumberButtons();
        PopupCountdown.Instance.CountdownFinished += (_, _) => { ClosePopup(this, null); };
        StartCountdown();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler GoOrderIndex;

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoicePickup")));
        mediaPlayer.Volume = 1f;
        mediaPlayer.Play();
    }

    private void StartCountdown()
    {
        PopupCountdown.Instance.Stop();
        PopupCountdown.Instance.ResetTime(_countdownTime);
        PopupCountdown.Instance.Start();
    }

    private void GenerateNumberButtons()
    {
        var customBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f7f7f7"));
        foreach (var number in NumbersArray)
        {
            var button = new Button
            {
                Content = number.ToString(),
                Width = 140,
                Height = 80,
                Margin = new Thickness(2),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                FontSize = 36,
                Background = customBrush
            };
            button.Click += (sender, e) => { BtnClick(number.ToString()); };
            numberGrid.Children.Add(button);
        }

        var button1 = new Button
        {
            Content = LangHelper.GetLocalizedString("backspace"),
            Width = 140,
            Height = 80,
            Margin = new Thickness(2),
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 36,
            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#555DF6")),
            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f7f7f7"))
        };
        button1.Click += Button1_Click;
        numberGrid.Children.Add(button1);
        var button2 = new Button
        {
            Content = LangHelper.GetLocalizedString("Confirm"),
            Width = 140,
            Height = 80,
            Margin = new Thickness(2),
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 36,
            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")),
            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#555DF6")),
            Name = "omfirmText"
        };
        button2.Click += Button2_Click;
        numberGrid.Children.Add(button2);
    }

    private async void Button2_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            button.IsEnabled = false;
            StartCountdown();
            if (string.IsNullOrEmpty(Pword.Text))
                MessageBox.Show(LangHelper.GetLocalizedString("please_re_enter_the_pick_up_code"));
            else
                await CheckCode(Pword.Text);
            await Task.Delay(2000);
            button.IsEnabled = true;
        }

    }

    private void Button1_Click(object sender, RoutedEventArgs e)
    {
        HideError();
        password = Pword.Text;
        if (!string.IsNullOrEmpty(password)) Pword.Text = password.Substring(0, password.Length - 1);
    }

    private void BtnClick(string str)
    {
        try
        {
            HideError();
            Pword.Text += str;
        }
        catch (Exception ex)
        {
            log.Error(ex);
        }
    }

    private async Task CheckCode(string code)
    {
        var is_fixed = 0;
        if (code.Length > 6)
        {
            string pattern = @"^1[3-9]\d{9}$";

            if (!Regex.IsMatch(code, pattern))
            {
                //errorText.Text = LangHelper.GetLocalizedString("please_enter_the_correct_phone_number");
                //boxText.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F04438"));
                //errorText.Visibility = Visibility.Visible;
                //return;
            }
            else
            {
                is_fixed = 1;
            }
        }
        var url = $"/{Properties.Settings.Default.API_Route}/windows/pickup";
        var postData = new { device_id = Settings.Default.DeviceId, code, is_fixed };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<string>>(url, postData);
            if (result.code == 200)
            {
                ClosePopup(null, null);
                PayAfterData.Id = result.message;
                GoOrderIndex?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                if (string.IsNullOrEmpty(result.message))
                {
                    errorText.Text = LangHelper.GetLocalizedString("PickupFailed");

                }
                else
                {
                    switch (result.message)
                    {
                        case "设备不存在":
                            errorText.Text = LangHelper.GetLocalizedString("DeviceNotFound");
                            break;
                        case "取件码不存在":
                            errorText.Text = LangHelper.GetLocalizedString("PickupCodeNotFound");
                            break;
                        case "打印失败，请联系管理员":
                            errorText.Text = LangHelper.GetLocalizedString("PrintFailed");
                            break;
                        case "打印已完成":
                            errorText.Text = LangHelper.GetLocalizedString("PrintCompleted");
                            break;
                        case "本机不支持本次打印":
                            errorText.Text = LangHelper.GetLocalizedString("UnsupportedPrint");
                            break;
                        default:
                            errorText.Text = result.message;
                            break;
                    }
                }
                //errorText.Text = string.IsNullOrEmpty(result.message) ? LangHelper.GetLocalizedString("PickupFailed") : result.message;


                boxText.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F04438"));
                errorText.Visibility = Visibility.Visible;
            }
        }
        catch (Exception ex)
        {
            errorText.Text = ex.Message;
            boxText.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F04438"));
            errorText.Visibility = Visibility.Visible;
        }
    }

    private void ClosePopup(object sender, MouseButtonEventArgs e)
    {
        Pword.Text = "";
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
        mediaPlayer.Stop();
        mediaPlayer.Close();
    }

    private void HideError()
    {
        errorText.Visibility = Visibility.Hidden;
        boxText.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#555DF6"));
    }

    ~Pickup()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose();
    }
}