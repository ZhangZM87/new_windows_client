using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CustomControlLibrary.ViewModel;
using log4net;
using PrinterCommon.Models.Vo;
using PrinterFeeder.Library;
using PrinterFeeder.Properties;
using Button = System.Windows.Controls.Button;
using MessageBox = System.Windows.MessageBox;

namespace PrinterFeeder.Dialog;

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
    private List<string> SetBtns = new() { "退格", "确定" };
    public Pickup()
    {
        InitializeComponent();
        GenerateNumberButtons();
        StartCountdown();
        PopupCountdown.Instance.CountdownFinished += (_, _) => { ClosePopup(this, null); };
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public event EventHandler ChildWindowCancel;
    public event EventHandler GoOrderIndex;

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 指定视频文件的路径
        var currentDirectory = Directory.GetCurrentDirectory();
        var videoFilePath = Path.Combine(currentDirectory, "Resource", "Pickup.mp3");
        mediaPlayer.Open(new Uri("pack://siteoforigin:,,,/Resource/Pickup.MP3"));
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
        foreach (var number in NumbersArray)
        {
            var customBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f7f7f7"));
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
            Content = "退格",
            Width = 140,
            Height = 80,
            Margin = new Thickness(2),
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 36,
            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#555DF6")),
            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f7f7f7"))
        };
        button1.Click += (sender, e) => { BtnClick("退格"); };
        numberGrid.Children.Add(button1);
        var button2 = new Button
        {
            Content = "确定",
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
        button2.Click += (sender, e) =>
        {
            button2.IsEnabled = false;
            BtnClick("确定");
            Task.Delay(2000).ContinueWith(_ => { Dispatcher.Invoke(() => { button2.IsEnabled = true; }); });
        };
        numberGrid.Children.Add(button2);
    }

    private void BtnClick(string str)
    {
        try
        {
            switch (str)
            {
                case "退格":
                    HideError();
                    password = Pword.Text;
                    if (!string.IsNullOrEmpty(password)) Pword.Text = password.Substring(0, password.Length - 1);
                    break;
                case "确定":
                    StartCountdown();
                    if (string.IsNullOrEmpty(Pword.Text))
                        MessageBox.Show("请重输入取件码");
                    else
                        CheckCode(Pword.Text);
                    break;
                default:
                    HideError();
                    Pword.Text += str;
                    break;
            }
        }
        catch (Exception ex)
        {
            log.Error(ex);
        }
    }

    private async void CheckCode(string code)
    {
        var is_fixed = 0;
        if (code.Length > 6)
        {
            string pattern = @"^1[3-9]\d{9}$";

            if (!Regex.IsMatch(code, pattern))
            {
                //errorText.Text = "请输入正确的手机号";
                //boxText.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F04438"));
                //errorText.Visibility = Visibility.Visible;
                //return;
            }
            else
            {
                is_fixed = 1;
            }
        }
        var url = $"/{Properties.Settings.Default.API_Route}/windows/pickup?lang=" + Properties.Settings.Default.Lang;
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
                errorText.Text = string.IsNullOrEmpty(result.message) ? "取件失败请重试" : result.message;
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
        errorText.Visibility = Visibility.Collapsed;
        boxText.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#555DF6"));
    }

    ~Pickup()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose();
    }
}