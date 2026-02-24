using HandyControl.Controls;
using log4net;
using Printer.Library;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Settings = Printer.Properties.Settings;

namespace Printer;

/// <summary>
///     OrderList.xaml 的交互逻辑
/// </summary>
public partial class OrderList : Page
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(CurlClient));
    private readonly FormData _formData = new()
    {
        orderNumber = "",
        startDate = "",
        endDate = ""
    };

    private PageInfo _pageInfo = new()
    {
        Total = 0,
        CurrentPage = 0,
        TotalPage = 1
    };

    public bool ShowMessageBox;

    public OrderList()
    {
        InitializeComponent();
        GetOrderList();
    }
    private async void GetOrderList()
    {


        var url = "/api/cloud/win/getOrderList";
        var postData = new Dictionary<string, string>();
        postData["sn"] = Settings.Default.DeviceSn;
        postData["page"] = _pageInfo.CurrentPage.ToString();
        postData["order_number"] = _formData.orderNumber;
        postData["startDate"] = _formData.startDate;
        postData["endDate"] = _formData.endDate;
        postData["pageSize"] = "5";
        postData["lang"] = LangHelper.GetServiceLang;
        try
        {
            printOrderListView.Items.Clear();
            var result = await CurlClient.GetAsync<ResultVo<DataDTO>>(url, postData);
            if (result?.data == null) return;
            var data = result.data;
            var items = data.Items;
            _pageInfo = data.PageInfo;
            foreach (var item in items)
            {
                item.PagesCount = item.Number * item.Copies;
                printOrderListView.Items.Add(item);
            }

            paginationControl.MaxPageCount = _pageInfo.TotalPage; // 或者设置为您想要的值
            paginationControl.PageIndex = _pageInfo.CurrentPage;
            //paginationControl.IsJumpEnabled = true;

        }
        catch
        {
            if (ShowMessageBox == false)
            {
                ShowMessageBox = true;
                Growl.Warning(LangHelper.GetLocalizedString("RequestException"));
            }
        }
    }

    private void Page_click(object sender, RoutedEventArgs e)
    {
        // 在这里执行分页操作，加载和显示新页的数据
        var newPageNumber = paginationControl.PageIndex;
        _pageInfo.CurrentPage = newPageNumber;
        GetOrderList();
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        _pageInfo.Total = 0;
        _pageInfo.CurrentPage = 0;
        _pageInfo.TotalPage = 1;
        _formData.orderNumber = orderNumber.Text;
        _formData.startDate = startDate.Text;
        _formData.endDate = endDate.Text;
        try
        {
            if (_formData.startDate != null && _formData.endDate != null &&
                DateTime.Compare(DateTime.Parse(_formData.startDate), DateTime.Parse(_formData.endDate)) > 0)
            {
                Growl.Error(LangHelper.GetLocalizedString("SearchTimeTip"));
                return;
            }
        }
        catch
        {
        }

        GetOrderList();
    }

    private void SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
    {
        try
        {
            var info = printOrderListView.SelectedCells.FirstOrDefault();
            var str = ((TextBlock)info.Column.GetCellContent(info.Item))?.Text;
            Growl.Success($"{LangHelper.GetLocalizedString("CopyComplete")}：" + str);
            if (str != null) Clipboard.SetText(str); // 将数据复制到剪贴板
        }
        catch (Exception ex)
        {
            Log.Error("SelectedCellsChanged", ex);
        }
    }

    public class DataDTO
    {
        public List<Order> Items { get; set; }
        public PageInfo PageInfo { get; set; }
    }

    public class PageInfo
    {
        public int Total { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPage { get; set; }
    }

    public class FormData
    {
        public string orderNumber { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
    }

    private void GotoPage(object sender, RoutedEventArgs e)
    {
        paginationControl.PageIndex = (int)GotoPageIndex.Value;
    }
}