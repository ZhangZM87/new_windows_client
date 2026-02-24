using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using Autofac;
using CommunityToolkit.Mvvm.Messaging;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models.Vo;
using PrinterSmart.Dialog;
using PrinterSmart.Library;
using PrinterSmart.Models;
using PrinterSmart.Properties;
using PrinterSmart.Services;
using DeviceInfo = PrinterSmart.Models.DeviceInfo;

namespace PrinterSmart;

/// <summary>
///     PrintList.xaml 的交互逻辑
/// </summary>
public partial class PrintList : Page
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrintList));
    private readonly DispatcherTimer _dispatcherTimer = new();
    private readonly IMessenger _messenger = App.Container?.Resolve<IMessenger>();
    private DeviceInfo _deviceInfo;
    private HandyControl.Controls.Dialog _dialog;
    private List<WinJobs> _jobsViewList = new();
    private Order _order;
    private string _payPwd;

    public PrintList()
    {
        InitializeComponent();
    }

    /// <summary>
    ///     是否初始化
    /// </summary>
    public bool IsInit { get; set; }

    public event EventHandler GoPayPage;
    public event EventHandler GoUploadPage;
    public event EventHandler GoResult;

    public void Init()
    {
        if (IsInit) return;
        IsInit = true;
        _dispatcherTimer.Interval = TimeSpan.FromMilliseconds(800);
        _dispatcherTimer.Tick += DispatcherTimer_Tick;
        _dispatcherTimer.Start();

        var xmlConfig = new XmlConfig();
        _payPwd = xmlConfig.Read("PayPwd");
        if (!string.IsNullOrEmpty(_payPwd)) pwdPayBtn.Visibility = Visibility.Visible;
    }


    private void DispatcherTimer_Tick(object sender, EventArgs e)
    {
        GetPrinterFiles();
    }

    /// <summary>
    ///     获取打印列表
    /// </summary>
    public void GetPrinterFiles()
    {
        try
        {
            // todo
            // 初始化页面时将打印机已经存在的队列排除掉
            // 任务状态为0的任务马上加入到页面中
            var winJobsList = WinJobs.GetAllWinJobs();
            if (winJobsList.Count == 0)
            {
                jobListView.Visibility = Visibility.Collapsed;
                emptyPanel.Visibility = Visibility.Visible;
                winJobListView.ItemsSource = null;
                GlobalSurcharge.price = 0.00;
                GlobalSurcharge.type = "无";
                return;
            }

            jobListView.Visibility = Visibility.Visible;
            emptyPanel.Visibility = Visibility.Collapsed;
            //winJobListView.Items.Clear();
            //int index = 1;
            for (var i = 0; i < winJobsList.Count; i++) winJobsList[i].Index = i + 1;
            winJobListView.ItemsSource = winJobsList;
            SumOrderPrice();
        }
        catch (Exception ex)
        {
            Log.Error("GetPrinterFiles", ex);
        }
    }

    /// <summary>
    ///     计算总价
    /// </summary>
    private void SumOrderPrice()
    {
        var info = Settings.Default.DeviceInfo;
        _deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(info);
        var winJobsList = WinJobs.GetAllWinJobs();
        var printSettingList = new List<PrintSetting>();
        var pages = new List<int>();
        var amount = GlobalSurcharge.price + _deviceInfo.service_fee;
        var number = 0;
        foreach (var job in winJobsList)
        {
            pages.Add(job.Id);
            number += job.TotalPages * int.Parse(job.dmCopies);
            amount += double.Parse(job.Price);
            if (string.IsNullOrEmpty(job.item2)) continue;
            var printSetting = JsonConvert.DeserializeObject<PrintSetting>(job.item2);
            printSettingList.Add(printSetting);
        }

        orderAmount.Text = "￥" + amount.ToString("0.00");
        _order.amount = amount;
        _order.number = number;
        _order.printSetting = printSettingList;
        _order.pages = pages;
    }

    public void DeleteJob_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        var id = button.Tag.ToString();
        var childDialog = new PrintTip(int.Parse(id));
        WeakEventManager<PrintTip, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        _dialog = HandyControl.Controls.Dialog.Show(childDialog);
        childDialog = null;
    }

    public void Surcharge_Click(object sender, RoutedEventArgs e)
    {
        var childDialog = new SurchargePopup();
        WeakEventManager<SurchargePopup, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        WeakEventManager<SurchargePopup, EventArgs>
            .AddHandler(childDialog, "ConfirmDialog", ConfirmDialog);
        _dialog = HandyControl.Controls.Dialog.Show(childDialog);
    }

    public void PayPwd_Click(object sender, RoutedEventArgs e)
    {
        var childDialog = new PasswordDialog();
        WeakEventManager<PasswordDialog, EventArgs>
            .AddHandler(childDialog, "ChildWindowCancel", CancelDialog);
        WeakEventManager<PasswordDialog, EventArgs>
            .AddHandler(childDialog, "ChildWindowConfirm", ConfirmPay);
        _dialog = HandyControl.Controls.Dialog.Show(childDialog);
    }

    private void ConfirmDialog(object sender, EventArgs e)
    {
        GetPrinterFiles();
        CancelDialog(sender, e);
    }

    /// <summary>
    /// 免支付
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void ConfirmPay(object sender, EventArgs e)
    {
        CancelDialog(sender, e);
        GoResult?.Invoke(this, EventArgs.Empty);
        //WinJobs.ResumeJob(_order.pages);
        _ = WinjobService.ResumePausedPrintJobs(_order.pages);
        _messenger?.Send(new WinJobFinishMessage(_order.pages));

        await Task.Run(async () =>
        {
            _order.filename = "复印打印";
            _order.fee = GlobalSurcharge.price;
            _order.order_amount = _order.amount;
            _order.device_id = _deviceInfo.id;
            _order.type = 3;
            _order.copies = 1;
            _order.product_id = 0;
            _order.no_printing = 1;
            _order.print_setting = "a4,a3,color,double";
            _order.file_ids = new List<int> { 0 };
            // todo
            //orderAmount.Text = _order.amount + "元";
            var url = "/api/windows/freePay";
            var postData = _order;
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<PayAfter>>(url, postData);

                if (result?.code == 200)
                {
                    Log.Info($"{_order.order_id}订单免支付");
                }
                else
                {
                    Log.Error(result?.message);
                }
            }
            catch (Exception ex)
            {
                Log.Error("GoPay", ex);
            }
        });

    }

    private void CancelDialog(object sender, EventArgs e)
    {
        _dialog?.Close();
        _dialog = null;
    }

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        GoPayPage?.Invoke(this, EventArgs.Empty);
    }

    private void AddFile_Click(object sender, RoutedEventArgs e)
    {
        GoUploadPage?.Invoke(this, EventArgs.Empty);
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

    private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
    {
        // 如果是序号列
        if (e.PropertyName != "序号") return;
        var textColumn = new DataGridTextColumn
        {
            Header = "序号",
            Binding = new Binding(""),
            IsReadOnly = true
        };
        // 添加列到 DataGrid
        winJobListView.Columns.Insert(0, textColumn);
        // 为序号列赋值
        for (var i = 0; i < winJobListView.Items.Count; i++)
        {
            var dataGridRow = winJobListView.ItemContainerGenerator.ContainerFromIndex(i) as DataGridRow;
            if (dataGridRow == null) continue;
            var cellContent = textColumn.GetCellContent(dataGridRow);
            if (cellContent == null) continue;
            if (cellContent is TextBlock textBlock) textBlock.Text = (i + 1).ToString();
        }

        // 阻止生成默认列
        e.Cancel = true;
    }
}