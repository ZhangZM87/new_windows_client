using System;
using System.Windows;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using Newtonsoft.Json;
using PrinterSmart.Dialog;
using PrinterSmart.Message;
using PrinterSmart.Models;
using PrinterSmart.Properties;

namespace PrinterSmart;

/// <summary>
///     PrintList.xaml 的交互逻辑
/// </summary>
public partial class SecondWindow : Window
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(SecondWindow));
    private HandyControl.Controls.Dialog _dialog;
    private string _pageTitle;
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
    public SecondWindow()
    {
        InitializeComponent();
        Init();
        Show();
    }

    private async void Init()
    {
        DeviceInfo deviceInfo = null;
        var info = Settings.Default.DeviceInfo;
        if (string.IsNullOrEmpty(info))
            deviceInfo = await DeviceInfo.GetDeviceInfo();
        else
            deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(info);
        if (!string.IsNullOrEmpty(deviceInfo.notice)) deviceNotice.Text = deviceInfo.notice;
        if (!string.IsNullOrEmpty(deviceInfo.app_name))
        {
            appName.Text = deviceInfo.app_name;
            Title = deviceInfo.app_name;
        }
    }

    public new void Show()
    {
        if (_pageTitle != "PrintList")
        {
            Window_Nav("PrintList");
        }
        base.Show();
    }

    public void Window_Nav(string pageName)
    {
        while (MainFrame.CanGoBack) MainFrame.RemoveBackEntry();

        switch (pageName)
        {
            case "PayMoney":
                {
                    var payMoney = App.Container.Resolve<PayMoney>();
                    payMoney.GoJobList += GoJobList;
                    payMoney.GoResult += GoResult;
                    _pageTitle = pageName;
                    MainFrame.Navigate(payMoney);
                    _ = payMoney.InitOrder();
                    break;
                }
            case "Result":
                {
                    var resultPage = new ResultPage();
                    _pageTitle = pageName;
                    MainFrame.Navigate(resultPage);
                    break;
                }
            default:
                {
                    var printList = new PrintList();
                    printList.Init();
                    printList.GoPayPage += GoPayPage;
                    printList.GoUploadPage += GoUploadPage;
                    printList.GoResult += GoResult;
                    _pageTitle = pageName;
                    MainFrame.Navigate(printList);
                    break;
                }
        }
    }

    private void GoPayPage(object sender, EventArgs e)
    {
        Window_Nav("PayMoney");
    }

    private static void GoUploadPage(object sender, EventArgs e)
    {
        WindowManager.OpenJobWindow();
        WindowManager.OpenIndexWindow();
    }

    private void GoJobList(object sender, EventArgs e)
    {
        Window_Nav("PrintList");
    }

    private void GoResult(object sender, EventArgs e)
    {
        Window_Nav("Result");
    }

    public void Min_Click(object sender, RoutedEventArgs e)
    {
        //WindowManager.CloseSecondWindow();
        // 缩小框
        WindowManager.OpenJobWindow();
    }

    public void Close_Click(object sender, RoutedEventArgs e)
    {
        var winJobsList = WinJobs.GetAllWinJobs();
        if (winJobsList.Count > 0)
        {
            var childDialog = new CancelPopup();
            WeakEventManager<CancelPopup, EventArgs>
                .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
            WeakEventManager<CancelPopup, EventArgs>
                .AddHandler(childDialog, "ClearWinJobs", ClearWinJobs);
            _dialog = HandyControl.Controls.Dialog.Show(childDialog);
        }
        else
        {
            WindowManager.CloseSecondWindow();
        }
    }

    public void Notice_Click(object sender, RoutedEventArgs e)
    {
        var childDialog = new NoticePopup();
        WeakEventManager<NoticePopup, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        _dialog = HandyControl.Controls.Dialog.Show(childDialog);
    }

    private void ClearWinJobs(object sender, EventArgs e)
    {
        _dialog?.Close();
        _dialog = null;
        WindowManager.CloseSecondWindow();
        Log.Info("ClearWinJobs 关闭窗口。。。。取消支付");
        messenger.Send(new CancelPaymentMessage());
    }

    private void CancelDialog(object sender, EventArgs e)
    {
        _dialog?.Close();
        _dialog = null;
    }
}