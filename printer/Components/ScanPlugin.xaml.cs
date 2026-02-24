using CustomControlLibrary.Grids;
using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using Printer.Dialog;
using Printer.Event;
using Printer.Library;
using Printer.Properties;
using Printer.Tools;
using Printer.ViewModel;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Dto;
using PrinterCommon.Models.Vo;
using Scaner;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Settings = Printer.Properties.Settings;
using XmlConfig = Printer.Library.XmlConfig;

namespace Printer.Components;

/// <summary>
///     PrinterList.xaml 的交互逻辑
/// </summary>
public partial class ScanPlugin : Page
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PluginList));
    private List<Device> deviceList;
    private HandyControl.Controls.Dialog dialog;
    private List<Product> productList = new();
    private string qrType;
    private List<Scanner> scannerList;
    // 定义颜色
    private PluginViewModel viewModel = new PluginViewModel() { PluginScreenImagePath = LangHelper.GetLocalizedString("PluginScreenImagePath"), XmlConfigName = "scan.xml" };
    public ScanPlugin()
    {
        InitializeComponent();
        Init();
        InitScanners();
        InitCard();
        viewModel.InitPayModes();
        this.DataContext = viewModel;
    }

    public event EventHandler<CustomEventArgs> WindowTitleHandler;

    private void printerComboBox_Selected(object sender, RoutedEventArgs e)
    {
        if (checkOpenStatus.IsChecked == true) Growl.Warning(LangHelper.GetLocalizedString("TurnOffKeepOn"));
    }

    private async void Init()
    {
        var printerList = new List<DeviceList>();
        var url = "/api/cloud/win/getDeviceList";
        var sn = Settings.Default.DeviceSn;
        var xmlConfig = new XmlConfig();
        var pwd = xmlConfig.Read("Password", "scan.xml");
        var openStatus = xmlConfig.Read("OpenScan", "scan.xml");
        qrType = xmlConfig.Read("QrType", "scan.xml");
        RemoveAsh.IsChecked = xmlConfig.Read<bool>("RemoveAsh", "scan.xml");
        if (qrType == "mp")
            mpRadio.IsChecked = true;
        else
            chatRadio.IsChecked = true;
        checkOpenStatus.IsChecked = openStatus == "1";


        password.Password = string.IsNullOrEmpty(pwd) ? "888" : pwd;
        var postData = new { sn }; // 替换为实际的POST数据对象
        try
        {
            var result = await CurlClient.PostAsync<ResultVo<List<Device>>>(
                url,
                postData
            );
            if (result?.data != null)
            {
                deviceList = result.data;
                foreach (var item in deviceList)
                    printerList.Add(new DeviceList { Id = item.Id, printer_name = item.Name });
            }
        }
        catch (Exception ex)
        {
            Log.Error("GetDeviceList" + ex.Message);
            Growl.Warning(LangHelper.GetLocalizedString(nameof(Lang.RequestException)));
        }

        printerComboBox.ItemsSource = printerList;
        if (printerList.Count > 0)
        {
            var DeviceId = xmlConfig.Read("DeviceId", "scan.xml");
            if (
                !string.IsNullOrEmpty(DeviceId)
                && printerList.Exists(device => device.Id == long.Parse(DeviceId))
            )
                printerComboBox.SelectedValue = long.Parse(DeviceId);
            else
                printerComboBox.SelectedValue = printerList[0].Id;
            if (!IsActive()) checkOpenStatus.IsChecked = false;
        }
    }

    private async void InitScanners()
    {
        var xmlConfig = new XmlConfig();
        var scanners = xmlConfig.Read("Scanners", "scan.xml");
        if (string.IsNullOrEmpty(scanners))
        {
            scannerList = await ScannerUtil.GetAllScanner();
            var serializeObject = JsonConvert.SerializeObject(scannerList);
            xmlConfig.Update("scan.xml", "Scanners", serializeObject);
        }
        else
        {
            scannerList = JsonConvert.DeserializeObject<List<Scanner>>(scanners);
        }

        scannerComboBox.ItemsSource = scannerList;
        if (scannerList.Count <= 0) return;
        var scannerId = xmlConfig.Read("ScannerId", "scan.xml");
        var resolution = xmlConfig.Read("Resolution", "scan.xml");
        if (string.IsNullOrEmpty(scannerId)) return;
        var device = scannerList.FirstOrDefault(scanner =>
            scanner.Id == scannerId
        );
        if (device == null) return;
        scannerComboBox.SelectedValue = scannerId;
        resolutionComboBox.ItemsSource = device.DpiCaps;
        if (int.TryParse(resolution, out var dpi))
        {
            resolutionComboBox.SelectedItem = dpi;
        }

    }

    private void InitCard()
    {
        var xmlConfig = new XmlConfig();
        var card = xmlConfig.Read("ScanCard", "scan.xml");
        var list = new List<Product>();
        if (string.IsNullOrEmpty(card))
        {
            list.Add(
                new Product
                {
                    Code = "Copy"

                }
            );
            list.Add(
                new Product
                {
                    Code = "Scan"
                }
            );
            list.Add(
                new Product
                {
                    Code = "Udisk"
                }
            );
            list.Add(
                new Product
                {
                    Code = "ID"
                }
            );
            xmlConfig.UpdateScan("ScanCard", JsonConvert.SerializeObject(list));
        }
        else
        {
            list = JsonConvert.DeserializeObject<List<Product>>(card);
        }

        ResetButtonStyle();
        foreach (var item in list)
        {
            productList.Add(ProductHelper.InitCardLang(item.Code));
            FindButtonByTag(item.Code);
        }
        ShowProduct();
    }

    private void FindButtonByTag(string tag)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(scanCard); i++)
        {
            var child = VisualTreeHelper.GetChild(scanCard, i);
            if (child is ToggleButton button && button.Tag != null && button.Tag.ToString() == tag)
            {
                //button.Background = new SolidColorBrush(
                //    (Color)ColorConverter.ConvertFromString("#555DF6")
                //);
                //button.Foreground = new SolidColorBrush(
                //    (Color)ColorConverter.ConvertFromString("#FFFFFF")
                //);
                button.IsChecked = true;
            }
        }
    }

    private void ResetButtonStyle()
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(scanCard); i++)
        {
            var child = VisualTreeHelper.GetChild(scanCard, i);
            if (child is ToggleButton button)
            {
                //button.Background = new SolidColorBrush(
                //    (Color)ColorConverter.ConvertFromString("#FFFFFF")
                //);
                //button.Foreground = new SolidColorBrush(
                //    (Color)ColorConverter.ConvertFromString("#555DF6")
                //);
                button.IsChecked = false;
            }
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        WindowTitleHandler?.Invoke(this, new CustomEventArgs("PluginList"));
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var activeDialog = new LoadingDialog();
            HandyControl.Controls.Dialog.Show(activeDialog, "DialogInWindow");
            await RefreshScanners();
        }
        catch (Exception ex)
        {
            Growl.Error(ex.Message);
            Log.Error("Refresh_Click", ex);
        }
        finally
        {
            Dispatcher.Invoke(() =>
            {
                HandyControl.Controls.Dialog.Close("DialogInWindow");
            });
        }
    }

    private void Selection_Changed(object sender, SelectionChangedEventArgs e)
    {
        // 在选择改变时，更新 binListBox 和 paperListBox 的数据源
        if (scannerComboBox.SelectedItem is not Scanner selectedItem) return;
        //MessageBox.Show("data：" + selectedPrinter.bin);
        var device = scannerList.FirstOrDefault(scanner =>
            scanner.Id == selectedItem.Id
        );
        if (device != null) resolutionComboBox.ItemsSource = device.DpiCaps;
    }

    private async Task RefreshScanners()
    {
        var xmlConfig = new XmlConfig();
        scannerList = await ScannerUtil.GetAllScanner();
        var serializeObject = JsonConvert.SerializeObject(scannerList);
        xmlConfig.Update("scan.xml", "Scanners", serializeObject);
        scannerComboBox.ItemsSource = scannerList;
        if (scannerList.Count <= 0) return;
        var scannerId = scannerList.First().Id;
        //var resolution = xmlConfig.Read("Resolution", "feeder.xml");
        if (string.IsNullOrEmpty(scannerId)) return;
        var device = scannerList.FirstOrDefault(scanner =>
            scanner.Id == scannerId
        );
        if (device == null) return;
        scannerComboBox.SelectedValue = scannerId;
        resolutionComboBox.ItemsSource = device.DpiCaps;

        await PushScanDevice();
    }

    private async Task PushScanDevice()
    {
        var sn = Properties.Settings.Default.DeviceSn;
        var url = $"/api/cloud/v1/PushScanDevice?sn={sn}";
        var data = new ScanDeviceDto();
        data.Sn = sn;
        data.ScanDevice = scannerList.Select(x => new DeviceDto() { Ext = x.Driver.ToString(), Scan = x.Name, Url = x.Id }).ToList();
        var result = await CurlClient.PostAsync<ResultVo<object>>(url, data);
        if (result != null && result.success is true)
        {
            Log.Info("推送扫描仪驱动完成");
        }
        else
        {
            Log.Error($"推送扫描仪失败{result?.message}");
        }
    }
    private void Open_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            ConfirmBtn.IsEnabled = false;
            var Id = printerComboBox.SelectedValue.ToString();
            var scannerId =
                scannerComboBox.SelectedValue == null
                    ? ""
        : scannerComboBox.SelectedValue.ToString();
            var resolution =
                resolutionComboBox.SelectedItem != null
                    ? resolutionComboBox.SelectedItem.ToString()
                    : "100";
            var xmlConfig = new XmlConfig();
            xmlConfig.UpdateScan("Password", password.Password);
            xmlConfig.UpdateScan("QrType", mpRadio.IsChecked == true ? "mp" : "chat");
            xmlConfig.UpdateScan("ScannerId", scannerId);
            xmlConfig.UpdateScan("RemoveAsh", (RemoveAsh.IsChecked == true).ToString().ToLower());

            xmlConfig.UpdateScan("Resolution", resolution);
            if (string.IsNullOrEmpty(Id))
            {
                Growl.Error(LangHelper.GetLocalizedString("SelectDeviceTip"));
                ConfirmBtn.IsEnabled = true;
                return;
            }

            if (IsActive())
            {
                PrinterScanStart.InitTask(long.Parse(Id));
            }
            else
            {
                var activelDialog = new ActivelDialog(long.Parse(Id));
                activelDialog.ChildWindowClosed += CancelHandler;
                activelDialog.OpenTerminalWindow += OpenTerminalWindow;
                dialog = HandyControl.Controls.Dialog.Show(activelDialog);
            }

            ConfirmBtn.IsEnabled = true;
        }
        catch (Exception)
        {
            ConfirmBtn.IsEnabled = true;
            Growl.Error(LangHelper.GetLocalizedString("SelectDeviceTip"));
        }
    }

    private void OpenTerminalWindow(object sender, EventArgsWithCustomData e)
    {
        dialog.Close();
        dialog = null;
        var id = long.Parse(e.CustomData);
        PrinterScanStart.InitTask(id);
    }

    private void CancelHandler(object sender, EventArgs e)
    {
        dialog.Close();
        dialog = null;
    }

    private void OpenChecked(object sender, EventArgs e)
    {
        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateScan("OpenScan", "1");
    }

    private void OpenUnchecked(object sender, EventArgs e)
    {
        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateScan("OpenScan", "0");
        PrinterScanStart.KillProcess();
    }

    /// <summary>
    ///     设备是否激活
    /// </summary>
    /// <returns></returns>
    private bool IsActive()
    {
        var Id = printerComboBox.SelectedValue.ToString();
        var activeStatus = 0;
        foreach (var item in deviceList)
            if (item.Id == long.Parse(Id))
            {
                activeStatus = item.ActiveStatus;
                break;
            }

        return activeStatus > 0;
    }

    private void OpenClick(object sender, EventArgs e)
    {

        if (checkOpenStatus.IsChecked == true)
        {
            if (!IsActive())
            {
                checkOpenStatus.IsChecked = false;
                Growl.Warning(LangHelper.GetLocalizedString("DeviceNotActivated"));
                return;
            }
            if (PluginUtil.CheckPluginOpen(out var pluginName))
            {
                Growl.Warning(LangHelper.GetLocalizedString("PluginOpenedTip", formatArgs: pluginName));
                checkOpenStatus.IsChecked = false;
                return;
            }

            var openDialog = new OpenDialog();
            openDialog.ChildWindowCancel += CancelOpenHandler;
            openDialog.ChildWindowConfirm += ConfirmOpenHandler;
            dialog = HandyControl.Controls.Dialog.Show(openDialog);
        }
        else
        {
            OpenUnchecked(sender, e);
        }
    }

    private void CancelOpenHandler(object sender, EventArgs e)
    {
        checkOpenStatus.IsChecked = false;
        dialog?.Close();
        dialog = null;
    }

    private void ConfirmOpenHandler(object sender, EventArgs e)
    {
        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateScan("OpenScan", "1");
        dialog?.Close();
        dialog = null;
        var Id = printerComboBox.SelectedValue.ToString();
        var device = deviceList.FirstOrDefault(item => item.Id.ToString() == Id);
        if (device != null) device.ActiveStatus = 1;
    }

    private void ShowProduct()
    {
        var itemControls = new List<UserControl>();
        productList.ForEach(x =>
        {
            var itemControl = new ItemControl(x);
            itemControls.Add(itemControl);
        });
        GridUtli.SelfAdaptionByGrid(grid, itemControls);
    }

    /// <summary>
    ///     选择卡片实时保存
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Select_Click(object sender, RoutedEventArgs e)
    {
        var button = (ToggleButton)sender;
        var code = button.Tag.ToString();

        // 查找商品并更新 UI
        var productToRemove = productList.FirstOrDefault(p => p.Code == code);
        if (productToRemove != null)
        {
            if (productList.Count == 1)
            {
                button.IsChecked = true;
                Growl.Warning(LangHelper.GetLocalizedString("SelectCardTip"));
                return;
            }

            // 如果已选中，取消选择并移除
            //button.Background = defaultBackground;
            //button.Foreground = defaultForeground;
            productList.Remove(productToRemove);
        }
        else
        {
            // 如果未选中，则从默认列表中添加
            var productToAdd = ProductHelper.InitCardLang(code);
            if (productToAdd != null)
            {
                //button.Background = selectedBackground;
                //button.Foreground = selectedForeground;
                productList.Add(productToAdd);
            }
        }

        // 显示更新后的商品列表
        ShowProduct();

        // 更新 XML 配置
        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateScan("ScanCard", JsonConvert.SerializeObject(productList));
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        InitCard();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (productList.Count == 0)
        {
            Growl.Warning(LangHelper.GetLocalizedString("SelectCardTip2"));
            return;
        }

        var xmlConfig = new XmlConfig();
        xmlConfig.UpdateScan("ScanCard", JsonConvert.SerializeObject(productList));
        Growl.Success(LangHelper.GetLocalizedString("SaveSuccessful"));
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

    private void printerComboBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (checkOpenStatus.IsChecked == true)
        {
            // 阻止切换
            e.Handled = true;
            Growl.Warning(LangHelper.GetLocalizedString("TurnOffKeepOn"));
        }
    }
}

public class DeviceList
{
    public string printer_name { get; set; }
    public long Id { get; set; }
}
