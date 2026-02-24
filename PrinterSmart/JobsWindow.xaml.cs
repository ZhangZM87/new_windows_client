using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using Newtonsoft.Json;
using PrinterSmart.Dialog;
using PrinterSmart.Library;
using PrinterSmart.Message;
using PrinterSmart.Models;
using PrinterSmart.Properties;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PrinterSmart;

/// <summary>
///     JobsWindow.xaml 的交互逻辑
/// </summary>
public partial class JobsWindow : Window
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(JobsWindow));
    private HandyControl.Controls.Dialog _dialog;
    private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();

    public JobsWindow()
    {
        InitializeComponent();
        InitAsync();
        Loaded += MainWindow_Loaded;
    }

    private void InitAsync()
    {
        GetPrinterFiles();
        //while (true)
        //{
        //    GetPrinterFiles();
        //    await Task.Delay(2000);
        //}
    }

    public void GetPrinterFiles()
    {
        try
        {
            var winJobsList = WinJobs.GetAllWinJobs();
            if (winJobsList.Count == 0)
            {
                winJobListView.ItemsSource = null;
                orderAmount.Text = "￥" + "0.00";
                return;
            }

            for (var i = 0; i < winJobsList.Count; i++) winJobsList[i].Index = i + 1;
            winJobListView.ItemsSource = winJobsList;
            SumOrderPrice();
        }
        catch (Exception ex)
        {
            Log.Error("GetPrinterFiles", ex);
        }
    }

    private void SumOrderPrice()
    {
        var winJobsList = WinJobs.GetAllWinJobs();
        var info = Settings.Default.DeviceInfo;
        var _deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(info);
        var amount = GlobalSurcharge.price + _deviceInfo.service_fee;
        foreach (var job in winJobsList) amount += double.Parse(job.Price);
        orderAmount.Text = "￥" + amount.ToString("0.00");
    }

    public void DeleteJob_Click(object sender, RoutedEventArgs e)
    {
        var img = (FrameworkElement)sender;
        var id = img.Tag.ToString();
        var childDialog = new PrintTip(int.Parse(id));
        WeakEventManager<PrintTip, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        _dialog = HandyControl.Controls.Dialog.Show(childDialog);
        childDialog = null;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // 获取屏幕的工作区大小（不包括任务栏）
        var screenWidth = SystemParameters.WorkArea.Width;
        var screenHeight = SystemParameters.WorkArea.Height;
        // 获取任务栏高度
        var taskbarHeight = SystemParameters.PrimaryScreenHeight - SystemParameters.WorkArea.Height;
        // 设置窗口大小和位置
        double windowWidth = 340; // 窗口宽度
        double windowHeight = 280; // 窗口高度
        var windowLeft = screenWidth - windowWidth - 10; // 窗口左边距离屏幕左侧的距离
        var windowTop = screenHeight - windowHeight - 10; // 窗口上边距离屏幕顶部的距离
        // 设置窗口位置和大小
        Left = windowLeft;
        Top = windowTop;
        // 设置窗口始终显示在最上层
        Topmost = true;
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }

    private void Pay_Click(object sender, RoutedEventArgs e)
    {
        WindowManager.OpenSecondWindow();
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        WindowManager.OpenSecondWindow();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        var childDialog = new CancelPopup();
        WeakEventManager<CancelPopup, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        WeakEventManager<CancelPopup, EventArgs>
            .AddHandler(childDialog, "ClearWinJobs", ClearWinJobs);
        _dialog = HandyControl.Controls.Dialog.Show(childDialog);
        childDialog = null;
    }

    private void ClearWinJobs(object sender, EventArgs e)
    {
        if (_dialog != null)
        {
            _dialog.Close();
            _dialog = null;
        }
        WindowManager.CloseJobWindow();
        WindowManager.CloseSecondWindow();
        Log.Info("ClearWinJobs 清空打印任务 取消支付");
        messenger.Send(new CancelPaymentMessage());
    }

    private void CancelDialog(object sender, EventArgs e)
    {
        if (_dialog != null)
        {
            _dialog.Close();
            _dialog = null;
        }

        GetPrinterFiles();
    }

    private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        var scrollViewer = (ScrollViewer)sender;
        var offset = scrollViewer.VerticalOffset - e.Delta;
        // 防止滚动位置超出边界
        if (offset < 0)
            offset = 0;
        else if (offset > scrollViewer.ScrollableHeight) offset = scrollViewer.ScrollableHeight;
        scrollViewer.ScrollToVerticalOffset(offset);
        e.Handled = true;
    }
}