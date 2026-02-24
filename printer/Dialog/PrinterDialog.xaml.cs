using Autofac;
using HandyControl.Controls;
using log4net;
using Printer.Library;
using Printer.Models;
using Printer.Properties;
using Printer.Service;
using Printer.Tools;
using PrinterCommon.Enum;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterCore.Core.Helper;
using PrinterCore.Utils;
using PrinterUtility.Mib;
using PrinterUtility.Print;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Printing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ComboBox = System.Windows.Controls.ComboBox;
using Settings = Printer.Properties.Settings;

namespace Printer.Dialog;

/// <summary>
///     SettingDialog.xaml 的交互逻辑
/// </summary>
public partial class PrinterDialog
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterDialog));
    private readonly long _deviceId;
    private readonly Dictionary<string, List<string>> _paperMediaTypes = new();
    private readonly LocalPrinterService _printerService =
        App.Container.Resolve<LocalPrinterService>();



    private readonly CloudPrinterService _cloudPrinterService = App.Container.Resolve<CloudPrinterService>();



    //private readonly Dictionary<string, string> _paperTypes =
    //    new()
    //    {
    //        { "AutoSelect", "自动选择" },
    //        { "Archival", "存档" },
    //        { "BackPrintFilm", "背面印刷薄膜" },
    //        { "Bond", "书写纸" },
    //        { "CardStock", "卡纸" },
    //        { "Continuous", "连续纸" },
    //        { "EnvelopePlain", "普通信封" },
    //        { "EnvelopeWindow", "透明窗口信封" },
    //        { "Fabric", "布料" },
    //        { "HighResolution", "高分辨率" },
    //        { "Label", "标签" },
    //        { "MultiLayerForm", "多层表格" },
    //        { "MultiPartForm", "多部分表格" },
    //        { "Photographic", "照片纸" },
    //        { "PhotographicFilm", "照片胶片" },
    //        { "PhotographicGlossy", "光面照片纸" },
    //        { "PhotographicHighGloss", "高光面照片纸" },
    //        { "PhotographicMatte", "哑光照片纸" },
    //        { "PhotographicSatin", "缎面照片纸" },
    //        { "PhotographicSemiGloss", "半光面照片纸" },
    //        { "Plain", "普通纸" },
    //        { "Screen", "屏幕" },
    //        { "ScreenPaged", "分页屏幕" },
    //        { "Stationery", "文具" },
    //        { "TabStockFull", "全尺寸标签纸" },
    //        { "TabStockPreCut", "预切标签纸" },
    //        { "Transparency", "透明胶片" },
    //        { "TShirtTransfer", "T恤转印纸" },
    //        { "Default", "默认纸张" }
    //    };

    private readonly Dictionary<string, string> _paperTypes = new()
    {
        { "AutoSelect", LangHelper.GetLocalizedString("AutoSelect","MediaType") },
        { "Archival", LangHelper.GetLocalizedString("Archival","MediaType")  },
        { "BackPrintFilm", LangHelper.GetLocalizedString("BackPrintFilm","MediaType")  },
        { "Bond", LangHelper.GetLocalizedString("Bond","MediaType")  },
        { "CardStock", LangHelper.GetLocalizedString("CardStock","MediaType") },
        { "Continuous", LangHelper.GetLocalizedString("Continuous","MediaType")  },
        { "EnvelopePlain", LangHelper.GetLocalizedString("EnvelopePlain","MediaType")  },
        { "EnvelopeWindow", LangHelper.GetLocalizedString("EnvelopeWindow","MediaType")  },
        { "Fabric", LangHelper.GetLocalizedString("Fabric","MediaType")  },
        { "HighResolution", LangHelper.GetLocalizedString("HighResolution","MediaType") },
        { "Label", LangHelper.GetLocalizedString("Label","MediaType") },
        { "MultiLayerForm", LangHelper.GetLocalizedString("MultiLayerForm","MediaType")  },
        { "MultiPartForm", LangHelper.GetLocalizedString("MultiPartForm","MediaType")  },
        { "Photographic",LangHelper.GetLocalizedString("Photographic","MediaType") },
        { "PhotographicFilm", LangHelper.GetLocalizedString("PhotographicFilm","MediaType")  },
        { "PhotographicGlossy", LangHelper.GetLocalizedString("PhotographicGlossy","MediaType")  },
        { "PhotographicHighGloss", LangHelper.GetLocalizedString("PhotographicHighGloss","MediaType") },
        { "PhotographicMatte",LangHelper.GetLocalizedString("PhotographicMatte","MediaType")  },
        { "PhotographicSatin",LangHelper.GetLocalizedString("PhotographicSatin","MediaType")  },
        { "PhotographicSemiGloss", LangHelper.GetLocalizedString("PhotographicSemiGloss","MediaType") },
        { "Plain", LangHelper.GetLocalizedString("Plain","MediaType")  },
        { "Screen", LangHelper.GetLocalizedString("Screen","MediaType")  },
        { "ScreenPaged", LangHelper.GetLocalizedString("ScreenPaged","MediaType")  },
        { "Stationery", LangHelper.GetLocalizedString("Stationery","MediaType")  },
        { "TabStockFull", LangHelper.GetLocalizedString("TabStockFull","MediaType")  },
        { "TabStockPreCut", LangHelper.GetLocalizedString("TabStockPreCut","MediaType")  },
        { "Transparency", LangHelper.GetLocalizedString("Transparency","MediaType")  },
        { "TShirtTransfer", LangHelper.GetLocalizedString("TShirtTransfer","MediaType")  },
        { "Default", LangHelper.GetLocalizedString("Default","MediaType")  }
    };

    private CancellationTokenSource _cancellationToken;
    private HandyControl.Controls.Dialog _dialog;
    private DeviceConfig _formData = new();
    private bool printerThreeStatus;

    private bool printerTwoStatus;

    // 启用状态检测绑定控件名称
    public PrinterDialog(long id)
    {
        InitializeComponent();
        _deviceId = id;
    }

    public event EventHandler ChildWindowCancel;




    /// <summary>
    ///     刷新
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void Flush_Click(object sender, RoutedEventArgs e)
    {
        if (!(checkBoxMib.IsChecked ?? false))
            return;
        Growl.Info(LangHelper.GetLocalizedString("StartDtection"));
        comboBox.Items.Clear();
        if (_cancellationToken is { IsCancellationRequested: false })
            return;
        _cancellationToken = new CancellationTokenSource();

        await Task.Run(
            async () =>
            {
                try
                {
                    var ips = await PrinterIp.GetDevicesIp();
                    Debug.WriteLine(" flush_Click ================================");
                    var printers = new List<CloudPrinter>();
                    foreach (var ip in ips)
                    {
                        var mib = MibInfos.GetPrinterMib(ip.Value, ip.Key);
                        var printer = new CloudPrinter { PrinterName = ip.Key };
                        PrinterStatusHelper.PrinterMibStatus(mib, printer);
                        if (printer.IsCoverOpen == 1)
                            printers.Add(printer);
                    }
                    if (printers.Count > 0)
                    {
                        await Dispatcher.InvokeAsync(() =>
                        {
                            foreach (var item in printers)
                                comboBox.Items.Add(item.PrinterName);
                            comboBox.SelectedIndex = 0;
                        });
                    }
                    Debug.WriteLine("检测完成");
                    Growl.Info(LangHelper.GetLocalizedString("DetectionCompleted"));
                }
                catch (Exception ex)
                {
                    Log.Error($"刷新打印机状态异常{ex}");
                }
            },
            _cancellationToken.Token
        );

        _cancellationToken.Cancel();
    }


    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 启动一个后台线程来处理耗时操作
        _ = Task.Run(async () =>
        {
            // 获取设备详情（仍然在后台线程中执行）
            _ = GetDeviceDetail(_deviceId);
            // 耗时操作：获取本地打印机列表
            var localPrinterList = await _printerService.GetAllPrinters();

            //// 使用延迟加载和并行处理
            //IEnumerable<LocalPrinter> localPrinters = LocalPrintUtil.LocalPrints().AsEnumerable()
            //    .AsParallel()
            //    .Select(LocalPrinterService.GetPrinterConfig);
            //List<LocalPrinter> localPrinterList = localPrinters.ToList();
            List<string> mediaTypeList = [LangHelper.GetLocalizedString("AutoSelect", "MediaType"), LangHelper.GetLocalizedString("Plain", "MediaType"), LangHelper.GetLocalizedString("Photographic", "MediaType")];

            var printerList = localPrinterList
                .Select(localPrinter => new PrinterCfg
                {
                    printer_name = localPrinter.Name,
                    bin = localPrinter.PaperSource,
                    paper = localPrinter.PaperSize,
                    media_type = mediaTypeList,
                    PrinterDriver = localPrinter.PrinterDriver
                })
                .ToList();

            // 在 UI 线程上更新控件
            Application.Current.Dispatcher.Invoke(() =>
            {
                printerComboBox.ItemsSource = printerList;
                printerComboBoxOne.ItemsSource = printerList;
                printerComboBoxTwo.ItemsSource = printerList;
                printerComboBoxThree.ItemsSource = printerList;
            });
        });
    }

    /// <summary>
    ///     获取设备详情
    /// </summary>
    /// <param name="deviceId"></param>
    /// <returns></returns>
    private async Task GetDeviceDetail(long deviceId)
    {
        Log.Info($"获取设备详情 deviceId{deviceId}---------->begin");
        var url = "/api/cloud/win/deviceInfo";
        var postData = new { sn = Settings.Default.DeviceSn, device_id = deviceId };

        try
        {
            // 异步请求数据
            var result = await CurlClient.PostAsync<ResultVo<Device>>(url, postData);

            if (result?.data != null)
            {
                var deviceDetail = result.data;

                // 通过 Dispatcher 确保 UI 更新在 UI 线程中进行
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (deviceDetail is { DeviceConfig: not null })
                        _formData = deviceDetail.DeviceConfig;

                    if (_formData.FailStatus != null)
                    {
                        checkIsOffline.IsChecked = _formData.FailStatus.Contains("IsOffline");
                        checkIsPaperJammed.IsChecked = _formData.FailStatus.Contains(
                            "IsPaperJammed"
                        );
                        checkIsTonerLow.IsChecked = _formData.FailStatus.Contains("IsTonerLow");
                        checkIsManualFeedRequired.IsChecked = _formData.FailStatus.Contains(
                            "IsManualFeedRequired"
                        );
                        checkFault.IsChecked = _formData.FailStatus.Contains("Fault");
                    }

                    if (_formData.VirtualDriver)
                        InitConfigPrinter();
                    else
                        InitDefaultPrinter();

                    DataContext = this;
                });
            }
            else
            {
                Growl.Warning(LangHelper.GetLocalizedString("RequestedDeviceNotExist"));
            }

            // 异步获取 MIB 选项状态
            //var mibEnable = await Task.Run(() => MySqLite.GetDeviceMibSetting(deviceId));
            //Log.Info($"获取设备详情----------> 获取mib状态 mib{mibEnable}");

            // 更新 MIB 选项的 UI 状态
            _ = Application.Current.Dispatcher.InvokeAsync(async () =>
            {

                var printer = await _cloudPrinterService.GetById(deviceId);

                checkBoxMib.IsChecked = printer.MibEnable == 1;
                EnableDeviceStatusRecovery.IsChecked = printer.EnableDeviceStatusRecovery;
                FailoverPrinter.IsChecked = printer.EnableFailoverPrinter;
                FailoverPrinterName.SelectedValue = printer.FailoverPrinter;
                IpText.Text = printer.Ip;
                if (string.IsNullOrEmpty(printer.Description))
                    return;
                if (!(bool)checkBoxMib.IsChecked)
                    return;
                comboBox.Items.Clear();
                comboBox.Items.Add(printer.Description);
                comboBox.SelectedIndex = 0;
            });

            Log.Info($"获取设备详情 deviceId{deviceId}----------> end");
        }
        catch (Exception ex)
        {
            Log.Error(ex);
            Growl.Warning(LangHelper.GetLocalizedString("GetDeviceException") + ex.Message);
        }
    }

    private void InitDefaultPrinter()
    {
        virtualDriver.IsChecked = false;
        printerDefault.Visibility = Visibility.Visible;
        printerConfig.Visibility = Visibility.Collapsed;
        printerComboBox.SelectedValue = _formData.PrinterName;
        if (_formData.PrinterBinSetting != null)
        {
            if (
                _formData.PrinterBinSetting.A4 != null
                && !string.IsNullOrEmpty(_formData.PrinterBinSetting.A4.Paper)
            )
            {
                a4BinListBox.SelectedValue = _formData.PrinterBinSetting.A4.Bin;
                a4PaperListBox.SelectedValue = _formData.PrinterBinSetting.A4.Paper;
                a4MediaListBox.SelectedValue = _formData.PrinterBinSetting.A4.MediaType;
                checkDefaultA4.IsChecked = _formData.PrinterBinSetting.A4.DefaultSetting;
            }
            else
            {
                checkDefaultA4.IsChecked = true;
            }

            if (
                _formData.PrinterBinSetting.A3 != null
                && !string.IsNullOrEmpty(_formData.PrinterBinSetting.A3.Paper)
            )
            {
                a3BinListBox.SelectedValue = _formData.PrinterBinSetting.A3.Bin;
                a3PaperListBox.SelectedValue = _formData.PrinterBinSetting.A3.Paper;
                a3MediaListBox.SelectedValue = _formData.PrinterBinSetting.A3.MediaType;
                checkDefaultA3.IsChecked = _formData.PrinterBinSetting.A3.DefaultSetting;
            }
            else
            {
                checkDefaultA3.IsChecked = true;
            }

            if (
                _formData.PrinterBinSetting.Image != null
                && !string.IsNullOrEmpty(_formData.PrinterBinSetting.Image.Paper)
            )
            {
                imgBinListBox.SelectedValue = _formData.PrinterBinSetting.Image.Bin;
                imgPaperListBox.SelectedValue = _formData.PrinterBinSetting.Image.Paper;
                imgMediaListBox.SelectedValue = _formData.PrinterBinSetting.Image.MediaType;
                checkDefaultImg.IsChecked = _formData.PrinterBinSetting.Image.DefaultSetting;
            }
            else
            {
                checkDefaultImg.IsChecked = true;
            }

            if (
                _formData.PrinterBinSetting.SeventImage != null
                    && !string.IsNullOrEmpty(_formData.PrinterBinSetting.SeventImage.Paper)
                )
            {
                ServenImgBinListBox.SelectedValue = _formData.PrinterBinSetting.SeventImage.Bin;
                ServenImgPaperListBox.SelectedValue = _formData.PrinterBinSetting.SeventImage.Paper;
                ServenImgMediaListBox.SelectedValue = _formData.PrinterBinSetting.SeventImage.MediaType;
                ServenCheckDefaultImg.IsChecked = _formData.PrinterBinSetting.SeventImage.DefaultSetting;
            }
            else
            {
                ServenCheckDefaultImg.IsChecked = true;
            }
        }

        if (_formData.Capacity == null)
            return;
        checkBoxA3.IsChecked = _formData.Capacity.Contains("a3");
        checkBoxA4.IsChecked = _formData.Capacity.Contains("a4");
        checkBoxImg.IsChecked = _formData.Capacity.Contains("image");
        checkSevenBoxImg.Visibility = _formData.SeventPrintSwitch ? Visibility.Visible : Visibility.Collapsed;
        checkSevenBoxImg.IsChecked = _formData.Capacity.Contains("siximage");
        checkBoxBlack.IsChecked = _formData.Capacity.Contains("black");
        checkBoxColor.IsChecked = _formData.Capacity.Contains("color");
        checkBoxOne.IsChecked = _formData.Capacity.Contains("one");
        checkBoxDouble.IsChecked = _formData.Capacity.Contains("double");
        a4Content.Visibility = _formData.Capacity.Contains("a4")
            ? Visibility.Visible
            : Visibility.Collapsed;
        a3Content.Visibility = _formData.Capacity.Contains("a3")
            ? Visibility.Visible
            : Visibility.Collapsed;
        if (_formData.Capacity.Contains("a3") || _formData.Capacity.Contains("a4"))
            docTab.IsEnabled = true;
        if (_formData.Capacity.Contains("image"))
            imgTab.IsEnabled = true;
    }

    private void InitConfigPrinter()
    {
        virtualDriver.IsChecked = true;
        printerDefault.Visibility = Visibility.Collapsed;
        printerConfig.Visibility = Visibility.Visible;
        var printerVirtual = _formData.PrinterVirtual;
        if (printerVirtual.Count > 0)
            InitSetupPrinter(
                printerVirtual[0],
                printerComboBoxOne,
                checkBoxA3One,
                checkBoxA4One,
                checkBoxImgOne,
                checkBoxBlackOne,
                checkBoxColorOne,
                checkBoxOneOne,
                checkBoxDoubleOne
            );
        if (printerVirtual.Count > 1)
        {
            printerTwoStatus = true;
            printerTwo.Visibility = Visibility.Visible;
            InitSetupPrinter(
                printerVirtual[1],
                printerComboBoxTwo,
                checkBoxA3Two,
                checkBoxA4Two,
                checkBoxImgTwo,
                checkBoxBlackTwo,
                checkBoxColorTwo,
                checkBoxOneTwo,
                checkBoxDoubleTwo
            );
        }

        if (printerVirtual.Count <= 2) return;
        printerThreeStatus = true;
        printerThree.Visibility = Visibility.Visible;
        addBtn.Visibility = Visibility.Collapsed;
        InitSetupPrinter(
            printerVirtual[2],
            printerComboBoxThree,
            checkBoxA3Three,
            checkBoxA4Three,
            checkBoxImgThree,
            checkBoxBlackThree,
            checkBoxColorThree,
            checkBoxOneThree,
            checkBoxDoubleThree
        );
    }

    private void InitSetupPrinter(
        PrinterVirtual printerVirtual,
        ComboBox printerComboBox,
        CheckBox checkBoxA3,
        CheckBox checkBoxA4,
        CheckBox checkBoxImg,
        CheckBox checkBoxBlack,
        CheckBox checkBoxColor,
        CheckBox checkBoxOne,
        CheckBox checkBoxDouble
    )
    {
        printerComboBox.SelectedValue = printerVirtual.PrinterName;
        var capacity = printerVirtual.Capacity;
        checkBoxA3.IsChecked = capacity.Contains("a3");
        checkBoxA4.IsChecked = capacity.Contains("a4");
        checkBoxImg.IsChecked = capacity.Contains("image");
        checkSevenBoxImg.IsChecked = capacity.Contains("siximage");
        checkBoxBlack.IsChecked = capacity.Contains("black");
        checkBoxColor.IsChecked = capacity.Contains("color");
        checkBoxOne.IsChecked = capacity.Contains("one");
        checkBoxDouble.IsChecked = capacity.Contains("double");
    }

    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        Log.Info("Submit_Click 保存打印机设置");
        var res = _formData.VirtualDriver ? GetPrinterConfig() : GetPrinterDefault();
        if (!res)
            return;
        var failStatus = new List<string>();
        //if (checkIsInError.IsChecked ?? false)
        //{
        //    fail_status.Add("IsInError");
        //}
        if (checkIsOffline.IsChecked ?? false)
            failStatus.Add("IsOffline");
        if (checkIsPaperJammed.IsChecked ?? false)
            failStatus.Add("IsPaperJammed");
        if (checkIsTonerLow.IsChecked ?? false)
            failStatus.Add("IsTonerLow");
        if (checkIsManualFeedRequired.IsChecked ?? false)
            failStatus.Add("IsManualFeedRequired");
        if (checkFault.IsChecked ?? false)
            failStatus.Add("Fault");

        var mibEnable = checkBoxMib.IsChecked == true ? 1 : 0;
        var description = string.Empty;
        if (mibEnable == 1)
            if (comboBox.SelectedValue is string desValue)
                description = desValue;
        _formData.FailStatus = failStatus;
        _formData.Sn = Settings.Default.DeviceSn;
        _formData.WindowVersion = AssemblyUtil.GetCurrentVersion()?.ToString();
        var enableFailoverPrinter = FailoverPrinter.IsChecked.HasValue && FailoverPrinter.IsChecked.Value;
        var failoverPrinter = string.Empty;
        if (FailoverPrinterName.SelectedValue != null)
        {
            failoverPrinter = FailoverPrinterName.SelectedValue.ToString();
        }
        var ip = IpText.Text;

        if (await DeviceConfigService.UpdateDeviceConfig(_deviceId, _formData))
        {
            await DeviceConfigService.SetDeviceToRicoh(_deviceId, RicohStatusHelper.IsRicohSupported(_formData.PrinterName));
            Growl.Warning(LangHelper.GetLocalizedString("StatusUpdateHint"));
            bool enableDeviceStatusRecovery = EnableDeviceStatusRecovery.IsChecked.HasValue && EnableDeviceStatusRecovery.IsChecked.Value;
            if (printerComboBox.SelectionBoxItem is PrinterCfg item)
            {
                var itemPrinterDriver = item.PrinterDriver;
                await _cloudPrinterService.UpdateFailStatus(
                    _deviceId,
                    _formData.PrinterName,
                    failStatus,
                    itemPrinterDriver,
                    enableFailoverPrinter,
                    failoverPrinter,
                    ip,
                    mibEnable,
                    description,
                    enableDeviceStatusRecovery
                );
            }
            // todo 虚拟驱动如何推送状态
            //if (_formData.VirtualDriver)
            //{
            //    foreach (var printerVirtual in _formData.PrinterVirtual)
            //    {

            //    }
            //}
            CloseChildWindow();
        }
        else
        {
            Growl.Error(LangHelper.GetLocalizedString("UpdateFailure"));
        }
    }

    private bool GetPrinterDefault()
    {
        _formData.PrinterName = (string)printerComboBox.SelectedValue;
        if (string.IsNullOrEmpty(_formData.PrinterName))
        {
            Growl.Warning(LangHelper.GetLocalizedString("SelectPrinterHint"));
            return false;
        }

        // 获取CheckBox的选中状态
        var capacity = new List<string>();

        var isA3Checked = checkBoxA3.IsChecked ?? false;
        var isA4Checked = checkBoxA4.IsChecked ?? false;
        var isImgChecked = checkBoxImg.IsChecked ?? false;
        var isServentImgChecked = checkSevenBoxImg.IsChecked ?? false;
        var isBlackChecked = checkBoxBlack.IsChecked ?? false;
        var isColorChecked = checkBoxColor.IsChecked ?? false;
        var isOneChecked = checkBoxOne.IsChecked ?? false;
        var isDoubleChecked = checkBoxDouble.IsChecked ?? false;

        var isDefaultA4Checked = checkDefaultA4.IsChecked ?? false;
        var isDefaultA3Checked = checkDefaultA3.IsChecked ?? false;
        var isDefaultImgChecked = checkDefaultImg.IsChecked ?? false;
        var isServenImgChecked = ServenCheckDefaultImg.IsChecked ?? false;
        // 根据CheckBox的选中状态，获取ComboBox选中的纸盒和纸张尺寸
        _formData.PrinterBinSetting ??= new PrinterBinSetting();
        if (isA3Checked)
            capacity.Add("a3");
        var selectedA3Bin = !isDefaultA3Checked ? (string)a3BinListBox.SelectedValue : "";
        var selectedA3Paper = !isDefaultA3Checked ? (string)a3PaperListBox.SelectedValue : "";
        var selectedA3Media = !isDefaultA3Checked ? (string)a3MediaListBox.SelectedValue : "";
        if (!isDefaultA3Checked && isA3Checked && string.IsNullOrEmpty(selectedA3Paper))
        {
            Growl.Warning(LangHelper.GetLocalizedString("PleaseSelectA3PaperSize"));
            return false;
        }

        _formData.PrinterBinSetting.A3 = new PrinterConfig
        {
            Bin = selectedA3Bin,
            Paper = selectedA3Paper,
            MediaType = selectedA3Media,
            DefaultSetting = isDefaultA3Checked
        };
        if (isA4Checked)
            capacity.Add("a4");
        var selectedA4Bin = !isDefaultA4Checked ? (string)a4BinListBox.SelectedValue : "";
        var selectedA4Paper = !isDefaultA4Checked ? (string)a4PaperListBox.SelectedValue : "";
        var selectedA4Media = !isDefaultA4Checked ? (string)a4MediaListBox.SelectedValue : "";
        if (!isDefaultA4Checked && isA4Checked && string.IsNullOrEmpty(selectedA4Paper))
        {
            Growl.Warning(LangHelper.GetLocalizedString("PleaseSelectA4PaperSize"));
            return false;
        }

        _formData.PrinterBinSetting.A4 = new PrinterConfig
        {
            Bin = selectedA4Bin,
            Paper = selectedA4Paper,
            MediaType = selectedA4Media,
            DefaultSetting = isDefaultA4Checked
        };
        if (isImgChecked)
            capacity.Add("image");
        var selectedImgBin = !isDefaultImgChecked ? (string)imgBinListBox.SelectedValue : "";
        var selectedImgPaper = !isDefaultImgChecked ? (string)imgPaperListBox.SelectedValue : "";
        var selectedImgMedia = !isDefaultImgChecked ? (string)imgMediaListBox.SelectedValue : "";
        if (!isDefaultImgChecked && isImgChecked && string.IsNullOrEmpty(selectedImgPaper))
        {
            Growl.Warning(LangHelper.GetLocalizedString("PleaseSelectPicturePaperSize"));
            return false;
        }
        _formData.PrinterBinSetting.Image = new PrinterConfig
        {
            Bin = selectedImgBin,
            Paper = selectedImgPaper,
            MediaType = selectedImgMedia,
            DefaultSetting = isDefaultImgChecked
        };

        if (isServentImgChecked)
            capacity.Add("siximage");
        var selectedServenImgBin = !isServenImgChecked ? (string)ServenImgBinListBox.SelectedValue : "";
        var selectedServenImgPaper = !isServenImgChecked ? (string)ServenImgPaperListBox.SelectedValue : "";
        var selectedServenImgMedia = !isServenImgChecked ? (string)ServenImgMediaListBox.SelectedValue : "";
        if (!isServenImgChecked && isServentImgChecked && string.IsNullOrEmpty(selectedServenImgPaper))
        {
            Growl.Warning(LangHelper.GetLocalizedString("select_seven_inch_size"));
            return false;
        }
        _formData.PrinterBinSetting.SeventImage = new PrinterConfig
        {
            Bin = selectedServenImgBin,
            Paper = selectedServenImgPaper,
            MediaType = selectedServenImgMedia,
            DefaultSetting = isServenImgChecked
        };


        if (isBlackChecked)
            capacity.Add("black");
        switch (isColorChecked)
        {
            case true:
                capacity.Add("color");
                break;
            case false when isBlackChecked == false:
                Growl.Error(LangHelper.GetLocalizedString(nameof(Lang.MustChooseOne)));
                return false;
        }

        if (isOneChecked)
            capacity.Add("one");
        if (isDoubleChecked)
            capacity.Add("double");
        _formData.Capacity = capacity;
        _formData.PrinterVirtual = null;
        return true;
    }

    private bool GetPrinterConfig()
    {
        var printerVirtual = new List<PrinterVirtual>();
        var printerVirtualOne = new PrinterVirtual();
        SetupPrinter(
            printerVirtualOne,
            printerComboBoxOne,
            checkBoxA3One,
            checkBoxA4One,
            checkBoxImgOne,
            checkBoxBlackOne,
            checkBoxColorOne,
            checkBoxOneOne,
            checkBoxDoubleOne
        );
        if (string.IsNullOrEmpty(printerVirtualOne.PrinterName))
        {
            Growl.Warning(LangHelper.GetLocalizedString("SelectPrinterHint"));
            return false;
        }
        var capacity = printerVirtualOne.Capacity;
        _formData.PrinterName = printerVirtualOne.PrinterName;
        printerVirtual.Add(printerVirtualOne);
        if (printerTwoStatus)
        {
            var printerVirtualTwo = new PrinterVirtual();
            SetupPrinter(
                printerVirtualTwo,
                printerComboBoxTwo,
                checkBoxA3Two,
                checkBoxA4Two,
                checkBoxImgTwo,
                checkBoxBlackTwo,
                checkBoxColorTwo,
                checkBoxOneTwo,
                checkBoxDoubleTwo
            );
            if (string.IsNullOrEmpty(printerVirtualTwo.PrinterName))
            {
                Growl.Warning(LangHelper.GetLocalizedString("SelectPrinterHint"));
                return false;
            }

            capacity = MergeAndRemoveDuplicates(capacity, printerVirtualTwo.Capacity);
            printerVirtual.Add(printerVirtualTwo);
        }

        if (printerThreeStatus)
        {
            var printerVirtualThree = new PrinterVirtual();
            SetupPrinter(
                printerVirtualThree,
                printerComboBoxThree,
                checkBoxA3Three,
                checkBoxA4Three,
                checkBoxImgThree,
                checkBoxBlackThree,
                checkBoxColorThree,
                checkBoxOneThree,
                checkBoxDoubleThree
            );
            if (string.IsNullOrEmpty(printerVirtualThree.PrinterName))
            {
                Growl.Warning(LangHelper.GetLocalizedString("SelectPrinterHint"));
                return false;
            }

            capacity = MergeAndRemoveDuplicates(capacity, printerVirtualThree.Capacity);
            printerVirtual.Add(printerVirtualThree);
        }

        _formData.Capacity = capacity;
        _formData.PrinterVirtual = printerVirtual;
        _formData.PrinterBinSetting = null;
        return true;
    }

    public static List<string> MergeAndRemoveDuplicates(List<string> listOne, List<string> listTwo)
    {
        var set = new HashSet<string>(listOne);
        set.UnionWith(listTwo); // UnionWith adds elements of listTwo and handles duplicates
        return new List<string>(set);
    }

    public void SetupPrinter(
        PrinterVirtual printerVirtual,
        ComboBox printerComboBox,
        CheckBox checkBoxA3,
        CheckBox checkBoxA4,
        CheckBox checkBoxImg,
        CheckBox checkBoxBlack,
        CheckBox checkBoxColor,
        CheckBox checkBoxOne,
        CheckBox checkBoxDouble
    )
    {
        printerVirtual.PrinterName = (string)printerComboBox.SelectedValue;
        if (string.IsNullOrEmpty(printerVirtual.PrinterName))
        {
            Growl.Warning(LangHelper.GetLocalizedString("SelectPrinterHint"));
            return;
        }

        var capacity = new List<string>();
        if (checkBoxA3.IsChecked ?? false)
            capacity.Add("a3");
        if (checkBoxA4.IsChecked ?? false)
            capacity.Add("a4");
        if (checkBoxImg.IsChecked ?? false)
            capacity.Add("image");
        if (checkBoxBlack.IsChecked ?? false)
            capacity.Add("black");
        if (checkBoxColor.IsChecked ?? false)
            capacity.Add("color");
        if (checkBoxOne.IsChecked ?? false)
            capacity.Add("one");
        if (checkBoxDouble.IsChecked ?? false)
            capacity.Add("double");
        printerVirtual.Capacity = capacity;
    }

    private void SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // 在选择改变时，更新 binListBox 和 paperListBox 的数据源
        if (printerComboBox.SelectedItem is not PrinterCfg selectedPrinter)
            return;
        var selectedPrinterPrinterName = selectedPrinter.printer_name;
        // todo
        if (!LocalPrintUtil.IsPrinterDriverInstalled(selectedPrinterPrinterName))
        {
            //驱动未安装
            Growl.Warning(LangHelper.GetLocalizedString("DriverNotInstalled"));
            return;
        }
        ////MessageBox.Show("data：" + selectedPrinter.bin);
        var paperList = GetPageMediaType(selectedPrinterPrinterName);
        a4BinListBox.ItemsSource = selectedPrinter.bin;
        a4PaperListBox.ItemsSource = selectedPrinter.paper;
        a4MediaListBox.ItemsSource = paperList; // selectedPrinter.media_type;
        a3BinListBox.ItemsSource = selectedPrinter.bin;
        a3PaperListBox.ItemsSource = selectedPrinter.paper;
        a3MediaListBox.ItemsSource = paperList; // selectedPrinter.media_type;
        imgBinListBox.ItemsSource = selectedPrinter.bin;
        imgPaperListBox.ItemsSource = selectedPrinter.paper;
        imgMediaListBox.ItemsSource = paperList; // selectedPrinter.media_type;

        ServenImgBinListBox.ItemsSource = selectedPrinter.bin;
        ServenImgPaperListBox.ItemsSource = selectedPrinter.paper;
        ServenImgMediaListBox.ItemsSource = paperList; // selectedPrinter.media_type;
    }

    private void A3_Checked(object sender, RoutedEventArgs e)
    {
        a3BinListBox.IsEnabled = false;
        a3PaperListBox.IsEnabled = false;
        a3MediaListBox.IsEnabled = false;
    }

    private void A3_Unchecked(object sender, RoutedEventArgs e)
    {
        a3BinListBox.IsEnabled = true;
        a3PaperListBox.IsEnabled = true;
        a3MediaListBox.IsEnabled = true;
    }

    private void A4_Checked(object sender, RoutedEventArgs e)
    {
        a4BinListBox.IsEnabled = false;
        a4PaperListBox.IsEnabled = false;
        a4MediaListBox.IsEnabled = false;
    }

    private void A4_Unchecked(object sender, RoutedEventArgs e)
    {
        a4BinListBox.IsEnabled = true;
        a4PaperListBox.IsEnabled = true;
        a4MediaListBox.IsEnabled = true;
    }


    private void ServenImgCheck(object sender, RoutedEventArgs e)
    {
        ServenImgBinListBox.IsEnabled = false;
        ServenImgPaperListBox.IsEnabled = false;
        ServenImgMediaListBox.IsEnabled = false;
    }

    private void ServenUnImgCheck(object sender, RoutedEventArgs e)
    {
        ServenImgBinListBox.IsEnabled = true;
        ServenImgPaperListBox.IsEnabled = true;
        ServenImgMediaListBox.IsEnabled = true;
    }
    private void Img_Checked(object sender, RoutedEventArgs e)
    {
        imgBinListBox.IsEnabled = false;
        imgPaperListBox.IsEnabled = false;
        imgMediaListBox.IsEnabled = false;
    }

    private void Img_Unchecked(object sender, RoutedEventArgs e)
    {
        imgBinListBox.IsEnabled = true;
        imgPaperListBox.IsEnabled = true;
        imgMediaListBox.IsEnabled = true;
    }

    private void VirtualDriver_Click(object sender, RoutedEventArgs e)
    {
        switch (virtualDriver.IsChecked)
        {
            case true:
                {
                    var waringDialog = new WaringDialog("printerWaring");
                    waringDialog.ChildWindowClosed += CancelHandler;
                    waringDialog.ChildWindowConfirm += ConfirmHandler;
                    _dialog = HandyControl.Controls.Dialog.Show(waringDialog);
                    break;
                }
            case false:
                printerDefault.Visibility = Visibility.Visible;
                printerConfig.Visibility = Visibility.Collapsed;
                _formData.VirtualDriver = false;
                docTab.IsEnabled = false;
                imgTab.IsEnabled = false;
                break;
        }
    }

    private void VirtualDriver_Checked(object sender, RoutedEventArgs e)
    {
        var waringDialog = new WaringDialog("printerWaring");
        waringDialog.ChildWindowClosed += CancelHandler;
        waringDialog.ChildWindowConfirm += ConfirmHandler;
        _dialog = HandyControl.Controls.Dialog.Show(waringDialog);
    }

    private void ConfirmHandler(object sender, EventArgs e)
    {
        printerDefault.Visibility = Visibility.Collapsed;
        printerConfig.Visibility = Visibility.Visible;
        _formData.VirtualDriver = true;
        docTab.IsEnabled = false;
        imgTab.IsEnabled = false;
        _dialog.Close();
    }

    private void CancelHandler(object sender, EventArgs e)
    {
        virtualDriver.IsChecked = false;
        _dialog.Close();
    }

    private void VirtualDriver_Unchecked(object sender, RoutedEventArgs e)
    {
        printerDefault.Visibility = Visibility.Visible;
        printerConfig.Visibility = Visibility.Collapsed;
        _formData.VirtualDriver = false;
        if (_formData.Capacity.Contains("a3") || _formData.Capacity.Contains("a4"))
            docTab.IsEnabled = true;
        if (_formData.Capacity.Contains("image"))
            imgTab.IsEnabled = true;
    }

    private void Doc_Checkbox(object sender, RoutedEventArgs e)
    {
        var isA3Checked = checkBoxA3.IsChecked == null ? false : (bool)checkBoxA3.IsChecked;
        var isA4Checked = checkBoxA4.IsChecked == null ? false : (bool)checkBoxA4.IsChecked;
        docTab.IsEnabled = isA3Checked || isA4Checked;
        a4Content.Visibility = isA4Checked ? Visibility.Visible : Visibility.Collapsed;
        a3Content.Visibility = isA3Checked ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Img_Checkbox(object sender, RoutedEventArgs e)
    {
        var isImgChecked = (checkBoxImg.IsChecked == null ? false : (bool)checkBoxImg.IsChecked);
        var isServenImgChecked = (checkSevenBoxImg.IsChecked == null ? false : (bool)checkSevenBoxImg.IsChecked);
        imgTab.IsEnabled = isImgChecked || isServenImgChecked;
        ImageContent.Visibility = isImgChecked ? Visibility.Visible : Visibility.Collapsed;
        ServenImageContent.Visibility = isServenImgChecked ? Visibility.Visible : Visibility.Collapsed;

    }

    private void CloseChildWindow()
    {
        // 在关闭子窗口时触发事件
        ChildWindowCancel?.Invoke(this, EventArgs.Empty);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        CloseChildWindow();
    }

    private void DelPrinterThree(object sender, RoutedEventArgs e)
    {
        printerThree.Visibility = Visibility.Collapsed;
        addBtn.Visibility = Visibility.Visible;
        printerThreeStatus = false;
    }

    private void DelPrinterTwo(object sender, RoutedEventArgs e)
    {
        printerTwo.Visibility = Visibility.Collapsed;
        addBtn.Visibility = Visibility.Visible;
        printerTwoStatus = false;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (printerTwoStatus == false)
        {
            printerTwo.Visibility = Visibility.Visible;
            printerTwoStatus = true;
        }
        else
        {
            printerThree.Visibility = Visibility.Visible;
            printerThreeStatus = true;
        }

        if (printerThreeStatus && printerTwoStatus)
            addBtn.Visibility = Visibility.Collapsed;
    }

    //打印队列
    private List<string> GetPageMediaType(string printerName)
    {
        if (_paperMediaTypes.TryGetValue(printerName, out var type))
            return type;
        var mediaTypeList = new List<string>();
        try
        {
            mediaTypeList.Add(LangHelper.GetLocalizedString("Default", "MediaType"));
            //mediaTypeList.Add("默认纸张");
            using var ps = new PrintServer();
            using var queue = new PrintQueue(ps, printerName);
            var printTicket = queue.DefaultPrintTicket;
            var printCapabilities = queue.GetPrintCapabilities();
            foreach (var kv in _paperTypes)
                if (Enum.TryParse(kv.Key, out PageMediaType mediaType))
                    if (printCapabilities.PageMediaTypeCapability.Contains(mediaType))
                        mediaTypeList.Add(kv.Value);
            _paperMediaTypes.Add(printerName, mediaTypeList);
        }
        catch (Exception e)
        {
            Log.Error("SetPageMediaType", e);
        }

        return mediaTypeList;
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(IpText.Text))
        {
            if (MibInfos.GetPrintedPage(IpText.Text, out var page))
            {
                Growl.Info(LangHelper.GetLocalizedString("PrintedThisSession", formatArgs: page));
                // 激活的是当前默认的浏览器
                //Process.Start(new ProcessStartInfo($"http://{IpText.Text}/"));
            }
            else
            {
                Growl.Warning(LangHelper.GetLocalizedString("PrinterPageCountMessage"));
            }

        }
    }

    private async void Button_Click_1(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }
        button.IsEnabled = false;
        try
        {
            Growl.Warning(LangHelper.GetLocalizedString("GetPrinterIp"));
            string printName = string.Empty;
            if (comboBox.SelectedValue is string print)
            {
                printName = print;
            }
            else
            {
                if (printerComboBox.SelectedValue is string selectPrint)
                {
                    printName = selectPrint;
                }
            }
            if (string.IsNullOrEmpty(printName))
            {
                Growl.Info(LangHelper.GetLocalizedString("SelectPrinterHint"));
                return;
            }


            var ips = await PrinterIp.GetDevicesIp();

            if (ips.TryGetValue(printName, out var ip))
            {
                IpText.Text = ip;
            }
            Growl.Info($"{printName}:{ip}");
        }
        catch (Exception ex)
        {
            Growl.Warning(LangHelper.GetLocalizedString("FailedToGetIP", formatArgs: ex.Message));
        }
        finally
        {
            button.IsEnabled = true;
        }
    }
}


