using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autofac;
using CustomControlLibrary.Library;
using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using PrinterCommon.Models;
using PrinterCommon.Models.Dto;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterScan.Library;
using PrinterScan.Models;
using PrinterScan.Properties;
using PrinterScan.ViewModel;
using PrinterUtility.Util;
using Button = System.Windows.Controls.Button;
using Style = System.Windows.Style;

namespace PrinterScan;

/// <summary>
///     OrderIndex.xaml 的交互逻辑
/// </summary>
public partial class OrderIndex : Page
{
    private readonly ILog log = LogManager.GetLogger(typeof(OrderIndex));
    private List<string> capacity;
    private bool IsClick = true;
    private readonly MediaPlayer mediaPlayer = new();
    public bool _switchFreePrint { get; }
    private readonly MainWindowViewModel _mainWindowViewModel = App.Container.Resolve<MainWindowViewModel>();
    private Order order = new()
    {
        order_id = "",
        title = LangHelper.GetLocalizedString("copy_and_print"),
        productKey = "a4_black_one",
        capacity = new[] { "a4", "black", "one" },
        amount = 0.00,
        number = 1,
        copies = 1,
        start_page = 1,
        end_page = 1,
        order_amount = 0.00,
        device_id = "0",
        product_id = "0",
        pages = new List<int>(),
        file_ids = new List<int>()
    };

    public OrderIndex()
    {
        _switchFreePrint = _mainWindowViewModel.SwitchFreePrint;
        InitializeComponent();
        GetClassify();
        InitPage();
        this.DataContext = this;
    }

    public OrderIndex(string pageFrom) : this()
    {
        PageFrom = pageFrom;

        try
        {
            if (PageFrom == "Copy")
            {
                startPage.IsReadOnly = true;
                endPage.IsReadOnly = true;
            }
        }
        catch (Exception ex)
        {
            log.Error(ex.Message);
        }
    }

    public string PageFrom { get; set; }

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        CloseMedia();
    }

    private void InitPage()
    {
        startPage.Text = "1";
        endPage.Text = "1";
        mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceSelectParams")));
        mediaPlayer.Volume = 1f;
        mediaPlayer.Play();
        switch (Classify.Key)
        {
            case "uDisk" when orderGrid.ColumnDefinitions.Count == 0:
                return;
            // 获取第一列定义
            case "copy_paper":
                {
                    var filePage = GlobalFilePages.FilePages[0];
                    order.number = filePage.Page;
                    order.start_page = filePage.StartPage;
                    order.end_page = filePage.EndPage;
                    order.title = filePage.Filename;
                    fileName.Text = filePage.Filename;
                    startPage.Text = filePage.StartPage.ToString();
                    endPage.Text = filePage.EndPage.ToString();
                    fileCount.Text = "共" + filePage.Page + "页";
                }
                break;
            case "uDisk":
                {
                    var column1 = orderGrid.ColumnDefinitions[0];
                    // 修改第一列的宽度
                    column1.Width = new GridLength(4.6, GridUnitType.Star);
                    var filePage = GlobalFilePages.FilePages[0];
                    order.number = filePage.Page;
                    order.start_page = filePage.StartPage;
                    order.end_page = filePage.EndPage;
                    order.title = filePage.Filename;
                    fileName.Text = filePage.Filename;
                    startPage.Text = filePage.StartPage.ToString();
                    endPage.Text = filePage.EndPage.ToString();
                    fileCount.Text = LangHelper.GetLocalizedString("Total ") + filePage.Page + LangHelper.GetLocalizedString("Page");
                    left.Visibility = Visibility.Visible;
                    if (filePage.Ext.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        PdfViewerControl.LoadPdf(filePage.OldPath);
                        PdfViewerControl.Visibility = Visibility.Visible;
                    }
                    else if (ImageUtil.IsImage(filePage.Ext))
                    {
                        var bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.UriSource = new Uri(filePage.OldPath, UriKind.Absolute);
                        bitmapImage.EndInit();
                        PdfViewerImage.Source = bitmapImage;
                        PdfViewerImage.Visibility = Visibility.Visible;
                        //fileIcon.Source = bitmapImage;
                    }
                    else
                    {
                        var bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.UriSource = new Uri(filePage.Icon, UriKind.Absolute);
                        bitmapImage.EndInit();
                        PdfViewerImage.Source = bitmapImage;
                        PdfViewerImage.Visibility = Visibility.Visible;
                    }

                    break;
                }
            case "scan_document":
            case "read_document":
                order.number = GlobalFilePages.FilePages.Count;
                order.title = LangHelper.GetLocalizedString("PhotoCopy");
                break;
            default:
                {
                    var filePages = GlobalFilePages.FilePages;
                    order.number = GlobalFilePages.FilePages.Count;
                    order.number = filePages.Count;
                    order.start_page = 1;
                    order.end_page = filePages.Count;
                    startPage.Text = order.start_page.ToString();
                    endPage.Text = order.end_page.ToString();
                    fileCount.Text = LangHelper.GetLocalizedString("Total ") + filePages.Count + LangHelper.GetLocalizedString("Page");
                    break;
                }
        }
    }

    private async void GetClassify()
    {
        var url = $"/{Properties.Settings.Default.API_Route}/windows/classify";
        var Id = Classify.Id;
        var postData = new { id = Id };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<ProClassify>>(url, postData);
            if (result.code == 200)
            {
                var proClassify = result.data;
                var deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(Settings.Default.DeviceInfo);
                DeviceName.Text = deviceInfo.Name;

                capacity = proClassify.Capacity.Where(element => deviceInfo.Capacity.Contains(element)).ToList();
                btn1.Visibility = capacity.Contains("a4") ? Visibility.Visible : Visibility.Collapsed;
                btn2.Visibility = capacity.Contains("a3") ? Visibility.Visible : Visibility.Collapsed;
                btn3.Visibility = capacity.Contains("color") ? Visibility.Visible : Visibility.Collapsed;
                btn4.Visibility = capacity.Contains("black") ? Visibility.Visible : Visibility.Collapsed;
                btn5.Visibility = capacity.Contains("one") ? Visibility.Visible : Visibility.Collapsed;
                btn6.Visibility = capacity.Contains("double") ? Visibility.Visible : Visibility.Collapsed;
                btn6.Visibility = int.Parse(endPage.Text) > 1 && btn6.Visibility == Visibility.Visible
                    ? Visibility.Visible
                    : Visibility.Collapsed;
                btn1.Style = capacity.Contains("a4")
                    ? FindResource("ActiveButtonStyle") as Style
                    : FindResource("InactiveButtonStyle") as Style;
                btn2.Style = !capacity.Contains("a4")
                    ? FindResource("ActiveButtonStyle") as Style
                    : FindResource("InactiveButtonStyle") as Style;
                btn3.Style = !capacity.Contains("black")
                    ? FindResource("ActiveButtonStyle") as Style
                    : FindResource("InactiveButtonStyle") as Style;
                btn4.Style = capacity.Contains("black")
                    ? FindResource("ActiveButtonStyle") as Style
                    : FindResource("InactiveButtonStyle") as Style;
                btn5.Style = capacity.Contains("one")
                    ? FindResource("ActiveButtonStyle") as Style
                    : FindResource("InactiveButtonStyle") as Style;
                btn6.Style = !capacity.Contains("one")
                    ? FindResource("ActiveButtonStyle") as Style
                    : FindResource("InactiveButtonStyle") as Style;
                order.capacity = capacity.ToArray();
                GetOrderPrice();
                //Money.Text = "￥" + order.order_amount.ToString("0.00");
            }
        }
        catch (Exception ex)
        {
            log.Error("GetClassify", ex);
        }
    }

    private void ResetButtonStyle(object sender, RoutedEventArgs e)
    {
        try
        {
            if (sender is Button clickedButton)
            {
                // 获取点击的按钮名称
                var buttonName = clickedButton.Name;
                // 在这里可以根据需要处理被点击的按钮
                capacity = capacity.Where(item => item != "a3" && item != "a4").ToList();
                btn1.Style = buttonName.Equals("btn1")
                    ? (Style)FindResource("ActiveButtonStyle")
                    : (Style)FindResource("InactiveButtonStyle");
                btn2.Style = buttonName.Equals("btn2")
                    ? (Style)FindResource("ActiveButtonStyle")
                    : (Style)FindResource("InactiveButtonStyle");
                if (buttonName == "btn1")
                    capacity.Add("a4");
                else
                    capacity.Add("a3");
                GetProductKey();
            }
        }
        catch (Exception ex)
        {
            log.Error("ResetButtonStyle", ex);
        }
    }

    private void ResetButtonStyle2(object sender, RoutedEventArgs e)
    {
        try
        {
            if (sender is Button clickedButton)
            {
                // 获取点击的按钮名称
                var buttonName = clickedButton.Name;
                capacity = capacity.Where(item => item != "color" && item != "black").ToList();
                btn3.Style = buttonName.Equals("btn3")
                    ? (Style)FindResource("ActiveButtonStyle")
                    : (Style)FindResource("InactiveButtonStyle");
                btn4.Style = buttonName.Equals("btn4")
                    ? (Style)FindResource("ActiveButtonStyle")
                    : (Style)FindResource("InactiveButtonStyle");
                if (buttonName == "btn3")
                    capacity.Add("color");
                else
                    capacity.Add("black");
                GetProductKey();
            }
        }
        catch (Exception ex)
        {
            log.Error("ResetButtonStyle", ex);
        }
    }

    private void ResetButtonStyle3(object sender, RoutedEventArgs e)
    {
        try
        {
            if (sender is Button clickedButton)
            {
                // 获取点击的按钮名称
                var buttonName = clickedButton.Name;
                capacity = capacity.Where(item => item != "one" && item != "double").ToList();
                btn5.Style = buttonName.Equals("btn5")
                    ? (Style)FindResource("ActiveButtonStyle")
                    : (Style)FindResource("InactiveButtonStyle");
                btn6.Style = buttonName.Equals("btn6")
                    ? (Style)FindResource("ActiveButtonStyle")
                    : (Style)FindResource("InactiveButtonStyle");
                if (buttonName == "btn5")
                    capacity.Add("one");
                else
                    capacity.Add("double");
                GetProductKey();
            }
        }
        catch (Exception ex)
        {
            log.Error("ResetButtonStyle", ex);
        }
    }

    private void GetProductKey()
    {
        var str = "";
        if (capacity.Contains("image"))
        {
        }
        else
        {
            if (capacity.Contains("a4"))
                str += "a4_";
            else
                str += "a3_";
            if (capacity.Contains("black"))
                str += "black_";
            else
                str += "color_";
            if (capacity.Contains("one"))
                str += "one";
            else
                str += "double";
        }

        order.productKey = str;
        GetOrderPrice();
    }

    private async void GetOrderPrice()
    {
        try
        {
            var priceDto = await GetPrice();
            Dictionary<string, List<PriceConfig>> price;
            List<PriceConfig> arr;
            if (Classify.Key == "copy_paper" || Classify.Key == "uDisk")
                price = priceDto.copy_paper;
            else
                price = priceDto.scan_document;
            arr = price[order.productKey];
            var number = order.number * order.copies;
            for (var i = 0; i < arr.Count; i++)
                if (i + 1 >= arr.Count)
                {
                    order.order_amount = order.number * arr[i].Price;
                    order.product_id = arr[i].ProductId;
                    break;
                }
                else if (number >= arr[i].Number && number < arr[i + 1].Number)
                {
                    order.order_amount = order.number * arr[i].Price;
                    order.product_id = arr[i].ProductId;
                    break;
                }

            if (_switchFreePrint)
            {
                order.order_amount = 0;
            }
            else
            {
                order.order_amount = double.Parse((order.order_amount * order.copies).ToString("0.00"));
            }

            order.amount = order.order_amount;

            Money.Text = LangHelper.GetLocalizedString("SymbolsOfMoney") + order.order_amount.ToString("0.00");
        }
        catch (Exception ex)
        {
            log.Error("GetOrderPrice", ex);
        }
    }

    private void AddCopies(object sender, EventArgs e)
    {
        var number = int.Parse(Copies.Text);
        number++;
        Copies.Text = number.ToString();
        order.copies = number;
        GetOrderPrice();
    }

    private void ReduceCopies(object sender, EventArgs e)
    {
        var number = int.Parse(Copies.Text);
        if (number == 1)
        {
            Growl.Warning(LangHelper.GetLocalizedString("MinimumQuantity"));
            return;
        }

        number--;
        Copies.Text = number.ToString();
        order.copies = number;
        GetOrderPrice();
    }

    public event EventHandler GoOrderIndex;


    //private async Task Pay()
    //{

    //    var url = $"/{Properties.Settings.Default.API_Route}/windows/pay";
    //    var postData = order;
    //    try
    //    {
    //        var result = await CurlClient.PostAsync<ResultVo<PayAfter>>(url, postData);
    //        if (result?.code == 200)
    //        {
    //            var payAfter = result.data;
    //            order.order_id = payAfter.Id;
    //            PayAfterData.Id = payAfter.Id;
    //            PayAfterData.Image = payAfter.Image;
    //            PayAfterData.Amount = order.amount;
    //            PayAfterData.order = order;
    //            IsClick = true;
    //            // 触发操作
    //            GoOrderIndex?.Invoke(this, new MyEventArgs(LangHelper.GetLocalizedString("payment")));
    //        }
    //        else
    //        {
    //            IsClick = true;
    //            Growl.Warning(string.IsNullOrEmpty(result.message) ? LangHelper.GetLocalizedString("PaymentConfigFailed") : result.message);
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        IsClick = true;
    //        log.Error("GoPay", ex);
    //        Growl.Warning(LangHelper.GetLocalizedString("PaymentUnavailable"));
    //    }
    //}

    private async void GoPay(object sender, EventArgs e)
    {
        if (!IsClick)
        {
            Growl.Warning(LangHelper.GetLocalizedString("ProcessingWarning"));
            return;
        }

        PayAfterData.order = null;
        IsClick = false;
        // todo 定义不同支付类型不同
        order.source = "scan";
        order.pages.Clear();
        order.file_ids.Clear();
        order.start_page = int.Parse(startPage.Text);
        order.end_page = int.Parse(endPage.Text);
        var deviceInfo = JsonConvert.DeserializeObject<DeviceInfo>(Settings.Default.DeviceInfo);
        order.device_id = deviceInfo.Id;
        foreach (var item in GlobalFilePages.FilePages)
        {
            order.pages.Add(item.Id);
            order.file_ids.Add(item.FileId);
        }

        if (_switchFreePrint)
        {
            await FreePay();
        }
        else
        {
            PayAfterData.Amount = order.amount;
            PayAfterData.order = order;
            GoOrderIndex?.Invoke(this, new MyEventArgs(LangHelper.GetLocalizedString("payment")));
            IsClick = true;
            //await Pay();
        }

    }

    private async Task FreePay()
    {

        var url = $"/{Properties.Settings.Default.API_Route}/windows/freePay";
        var postData = order;
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<PayAfter>>(url, postData);
            if (result?.code == 200)
            {
                var payAfter = result.data;
                order.order_id = payAfter.Id;
                PayAfterData.Id = payAfter.Id;
                PayAfterData.Image = payAfter.Image;
                PayAfterData.Amount = order.amount;
                PayAfterData.order = order;
                IsClick = true;
                // 触发操作
                GoOrderIndex?.Invoke(this, new MyEventArgs(LangHelper.GetLocalizedString("payment")));
            }
            else
            {
                IsClick = true;
                Growl.Warning(string.IsNullOrEmpty(result.message) ? LangHelper.GetLocalizedString("PaymentConfigFailed") : result.message);
            }
        }
        catch (Exception ex)
        {
            IsClick = true;
            log.Error("GoPay", ex);
            Growl.Warning(LangHelper.GetLocalizedString("PaymentUnavailable"));
        }
    }

    private void StartPageChange(object sender, TextChangedEventArgs e)
    {
        if (endPage == null) return;
        try
        {
            if (startPage.Text != "")
            {
                if (int.Parse(startPage.Text) < 1)
                    startPage.Text = "1";
                else if (int.Parse(startPage.Text) > order.end_page)
                    startPage.Text = order.end_page.ToString();
                else if (int.Parse(startPage.Text) > int.Parse(endPage.Text)) startPage.Text = endPage.Text;
            }

            order.number = int.Parse(endPage.Text) - int.Parse(startPage.Text) + 1;
            GetOrderPrice();
        }
        catch (Exception)
        {
            //System.Windows.MessageBox.Show(ex.Message);
        }
    }

    private void EndPageChange(object sender, TextChangedEventArgs e)
    {
        try
        {
            if (endPage.Text != "")
            {
                if (int.Parse(endPage.Text) < 1)
                    endPage.Text = "1";
                else if (int.Parse(endPage.Text) > order.end_page)
                    endPage.Text = order.end_page.ToString();
                else if (int.Parse(startPage.Text) > int.Parse(endPage.Text)) endPage.Text = startPage.Text;
            }

            order.number = int.Parse(endPage.Text) - int.Parse(startPage.Text) + 1;
            GetOrderPrice();
        }
        catch (Exception)
        {
            //System.Windows.MessageBox.Show(ex.Message);
        }
    }

    private async Task<PriceDTO> GetPrice()
    {
        try
        {
            var data = Settings.Default.Price;
            if (!string.IsNullOrEmpty(data))
            {
                var priceDto = (PriceDTO)JsonConvert.DeserializeObject(Settings.Default.Price, typeof(PriceDTO));
                if (priceDto != null) return priceDto;
            }
        }
        catch (Exception ex)
        {
            log.Error("GetPrice", ex);
        }

        var url = $"/{Properties.Settings.Default.API_Route}/windows/price";
        var deviceId = Settings.Default.DeviceId;
        var postData = new { device_id = deviceId };
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<PriceDTO>>(url, postData);
            postData = null;
            if (result.code == 200)
            {
                var price = result.data;
                Settings.Default.Price = JsonConvert.SerializeObject(price);
                Settings.Default.Save();
                result = null;
                return price;
            }
        }
        catch (Exception ex)
        {
            log.Error("GetPrice", ex);
        }

        return null;
    }

    private void CloseMedia()
    {
        mediaPlayer.Stop();
        mediaPlayer.Close();
    }

    //public event EventHandler GoHome;
    public class MyEventArgs : EventArgs
    {
        public MyEventArgs(string order)
        {
            Order = order;
        }

        public string Order { get; set; }
    }
}