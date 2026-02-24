using Autofac;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Message;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using Printer.Dialog;
using Printer.Library;
using Printer.Models;
using Printer.Properties;
using Printer.Service;
using Printer.Tools;
using PrinterCommon.Models.DbModel;
using PrinterCommon.Models.Vo;
using PrinterCore.Core.Helper;
using PrinterUtility.Mib;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Printer.ViewModel
{
    internal class PrinterSettingDialogViewModel : ViewModelBase
    {
        private readonly long deviceId;
        private DeviceConfig _formData = new();
        public ObservableCollection<PrinterCfgViewModel> printerCfgViewModels { get; set; } = new ObservableCollection<PrinterCfgViewModel>();
        private readonly LocalPrinterService _printerService = App.Container.Resolve<LocalPrinterService>();
        private readonly CloudPrinterService _cloudPrinterService = App.Container.Resolve<CloudPrinterService>();
        private readonly IMessenger messenger = App.Container.Resolve<IMessenger>();
        private static readonly ILog Log = LogManager.GetLogger(typeof(PrinterSettingDialogViewModel));
        public ObservableCollection<PrinterVirtualViewModel> PrinterVirtualList { get; } = new() {
        new PrinterVirtualViewModel()
        };
        private static readonly HashSet<string> PrinterDependentProperties = new()
        {
            nameof(Printer.IsA3),
            nameof(Printer.IsA4),
            nameof(Printer.IsImage)
        };
        public PrinterViewModelVo Printer { get; } = new()
        {
            A4 = new PrinterConfigVo(),
            A3 = new PrinterConfigVo(),
            Image = new PrinterConfigVo(),
            SeventImage = new PrinterConfigVo(),
        };
        public ICommand InitDataCommand { get; set; }
        public ICommand SubmitCommand { get; set; }
        public ICommand FlushCommand { get; set; }
        public ICommand VirtualDriverEnabledCommand { get; set; }
        public ICommand GetIpCommand { get; set; }
        public ICommand TestIpCommand { get; set; }
        public ICommand CloseCommand { get; set; }
        private CancellationTokenSource _cancellationToken;

        private HandyControl.Controls.Dialog _dialog;

        public ICommand DeleteVirtualPrinterCommand => new RelayCommand<PrinterVirtualViewModel>(printer =>
        {
            PrinterVirtualList.Remove(printer);
        });

        public ICommand AddVirtualPrinterCommand => new RelayCommand<PrinterVirtualViewModel>(printer =>
        {
            if (PrinterVirtualList.Count >= 10)
            {
                return;
            }
            PrinterVirtualList.Add(new PrinterVirtualViewModel());
        });
        public PrinterSettingDialogViewModel(long _deviceId)
        {
            InitDataCommand = new AsyncRelayCommand(InitData);
            SubmitCommand = new AsyncRelayCommand(Submit);
            FlushCommand = new AsyncRelayCommand(Flush);
            VirtualDriverEnabledCommand = new AsyncRelayCommand(VirtualDriverEnabled);
            GetIpCommand = new AsyncRelayCommand(GetIp);
            TestIpCommand = new AsyncRelayCommand(TestIp);
            CloseCommand = new AsyncRelayCommand(ClosePrinterSettingDialog);
            Printer.PropertyChanged += Printer_PropertyChanged;
            deviceId = _deviceId;
        }


        #region Bingdata
        public ObservableCollection<PrinterCfg> PrinterList { get; } = new ObservableCollection<PrinterCfg>();
        public ObservableCollection<string> MibPrinterNames { get; } = new ObservableCollection<string>();


        private string printName;
        public string PrinterName { get => printName; set => SetProperty(ref printName, value, nameof(PrinterName)); }

        private string mibPrintName;
        public string MibPrinterName { get => mibPrintName; set => SetProperty(ref mibPrintName, value, nameof(MibPrinterName)); }



        private PrinterCfg selectedPrinterCfg;
        public PrinterCfg SelectedPrinterCfg
        {
            get => selectedPrinterCfg; set => SetProperty(ref selectedPrinterCfg, value, nameof(SelectedPrinterCfg));
        }

        private bool isOffline;
        public bool IsOffline { get => isOffline; set => SetProperty(ref isOffline, value, nameof(IsOffline)); }

        private bool isPaperJammed;
        public bool IsPaperJammed { get => isPaperJammed; set => SetProperty(ref isPaperJammed, value, nameof(IsPaperJammed)); }

        private bool isTonerLow;
        public bool IsTonerLow { get => isTonerLow; set => SetProperty(ref isTonerLow, value, nameof(IsTonerLow)); }

        private bool isManualFeedRequired;
        public bool IsManualFeedRequired { get => isManualFeedRequired; set => SetProperty(ref isManualFeedRequired, value, nameof(IsManualFeedRequired)); }

        private bool isFault;
        public bool IsFault { get => isFault; set => SetProperty(ref isFault, value, nameof(IsFault)); }


        private bool isMibEnabled;
        public bool IsMibEnabled { get => isMibEnabled; set => SetProperty(ref isMibEnabled, value, nameof(IsMibEnabled)); }

        private bool enableDeviceStatusRecovery;
        public bool EnableDeviceStatusRecovery { get => enableDeviceStatusRecovery; set => SetProperty(ref enableDeviceStatusRecovery, value, nameof(EnableDeviceStatusRecovery)); }

        private bool enableFailoverPrinter;
        public bool EnableFailoverPrinter { get => enableFailoverPrinter; set => SetProperty(ref enableFailoverPrinter, value, nameof(EnableFailoverPrinter)); }

        private string failoverPrinterName;
        public string FailoverPrinterName { get => failoverPrinterName; set => SetProperty(ref failoverPrinterName, value, nameof(FailoverPrinterName)); }

        private string printerIp;
        public string PrinterIp { get => printerIp; set => SetProperty(ref printerIp, value, nameof(PrinterIp)); }




        private bool isVirtualDriverChecked = false;
        public bool IsVirtualDriverChecked
        {
            get => isVirtualDriverChecked;
            set
            {
                SetProperty(ref isVirtualDriverChecked, value, nameof(IsVirtualDriverChecked));
                OnPropertyChanged(nameof(IsDocEnabled));
                OnPropertyChanged(nameof(IsImageEnabled));
            }
        }
        public bool IsDocEnabled
        {
            get => !isVirtualDriverChecked && (Printer.IsA3 || Printer.IsA4);
        }

        public bool IsImageEnabled
        {
            get => !isVirtualDriverChecked && Printer.IsImage;
        }
        private readonly Dictionary<string, List<string>> _paperMediaTypes = new();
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
        #endregion


        private void Printer_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (PrinterDependentProperties.Contains(e.PropertyName))
            {
                OnPropertyChanged(nameof(IsDocEnabled));
                OnPropertyChanged(nameof(IsImageEnabled));
            }
        }

        private async Task ClosePrinterSettingDialog()
        {
            messenger?.Send(new CloseDialogMessage() { Sender = new WeakReference(this) });
        }

        private async Task TestIp()
        {
            if (!string.IsNullOrEmpty(PrinterIp))
            {
                if (MibInfos.GetPrintedPage(PrinterIp, out var page))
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

        private async Task GetIp()
        {
            try
            {
                Growl.Warning(LangHelper.GetLocalizedString("GetPrinterIp"));

                if (string.IsNullOrEmpty(printName))
                {
                    Growl.Info(LangHelper.GetLocalizedString("SelectPrinterHint"));
                    return;
                }

                var ips = await PrinterUtility.Print.PrinterIp.GetDevicesIp();

                if (ips.TryGetValue(printName, out var ip))
                {
                    PrinterIp = ip;
                }
                Growl.Info($"{printName}:{ip}");
            }
            catch (Exception ex)
            {
                Growl.Warning(LangHelper.GetLocalizedString("FailedToGetIP", formatArgs: ex.Message));
            }
        }

        private async Task VirtualDriverEnabled()
        {
            switch (IsVirtualDriverChecked)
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
                    _formData.VirtualDriver = false;
                    break;
            }
        }



        private void ConfirmHandler(object sender, EventArgs e)
        {
            _formData.VirtualDriver = true;
            _dialog.Close();
        }

        private void CancelHandler(object sender, EventArgs e)
        {
            _dialog.Close();
        }

        private async Task Flush()
        {
            if (!isMibEnabled)
                return;
            Growl.Info(LangHelper.GetLocalizedString("StartDtection"));
            MibPrinterNames.Clear();
            try
            {
                var ips = await PrinterUtility.Print.PrinterIp.GetDevicesIp();
                Debug.WriteLine(" flush_Click ================================");
                var printers = new List<CloudPrinter>();
                foreach (var ip in ips)
                {
                    var mib = await Task.Run(() => MibInfos.GetPrinterMibWithTimeout(ip.Value, ip.Key));
                    var printer = new CloudPrinter { PrinterName = ip.Key };
                    PrinterStatusHelper.PrinterMibStatus(mib, printer);
                    if (printer.IsCoverOpen == 1)
                        printers.Add(printer);
                }
                if (printers.Count > 0)
                {
                    foreach (var item in printers)
                        MibPrinterNames.Add(item.PrinterName);
                    MibPrinterName = MibPrinterNames.First();
                }
                Debug.WriteLine("检测完成");
                Growl.Info(LangHelper.GetLocalizedString("DetectionCompleted"));
            }
            catch (Exception ex)
            {
                Log.Error($"刷新打印机状态异常{ex}");
            }
        }



        private async Task Submit()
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
            if (IsOffline)
                failStatus.Add("IsOffline");
            if (isPaperJammed)
                failStatus.Add("IsPaperJammed");
            if (IsTonerLow)
                failStatus.Add("IsTonerLow");
            if (IsManualFeedRequired)
                failStatus.Add("IsManualFeedRequired");
            if (IsFault)
                failStatus.Add("Fault");

            var mibEnable = IsMibEnabled == true ? 1 : 0;
            var description = string.Empty;
            if (IsMibEnabled)
                description = MibPrinterName;
            _formData.FailStatus = failStatus;
            _formData.Sn = Properties.Settings.Default.DeviceSn;
            _formData.WindowVersion = AssemblyUtil.GetCurrentVersion()?.ToString();
            var enableFailoverPrinter = EnableFailoverPrinter;
            var failoverPrinter = string.Empty;
            failoverPrinter = FailoverPrinterName;
            var ip = PrinterIp;

            if (await DeviceConfigService.UpdateDeviceConfig(deviceId, _formData))
            {
                await DeviceConfigService.SetDeviceToRicoh(deviceId, RicohStatusHelper.IsRicohSupported(_formData.PrinterName));
                Growl.Warning(LangHelper.GetLocalizedString("StatusUpdateHint"));
                bool enableDeviceStatusRecovery = EnableDeviceStatusRecovery;
                if (SelectedPrinterCfg is PrinterCfg item)
                {
                    var itemPrinterDriver = item.PrinterDriver;
                    await _cloudPrinterService.UpdateFailStatus(
                        deviceId,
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
                await ClosePrinterSettingDialog();
            }
            else
            {
                Growl.Error(LangHelper.GetLocalizedString("UpdateFailure"));
            }
        }

        public void SetupPrinter(PrinterVirtualViewModel printer, PrinterVirtual printerVirtual)
        {
            printerVirtual.PrinterName = printer.PrinterName;
            if (string.IsNullOrEmpty(printerVirtual.PrinterName))
            {
                Growl.Warning(LangHelper.GetLocalizedString("SelectPrinterHint"));
                return;
            }
            var capacity = new List<string>();
            // 统一从 ViewModel 的 Printer 属性中取值，避免访问 UI 控件
            if (printer.IsA3) capacity.Add("a3");
            if (printer.IsA4) capacity.Add("a4");
            if (printer.IsImage) capacity.Add("image");
            if (printer.IsBlack) capacity.Add("black");
            if (printer.IsColor) capacity.Add("color");
            if (printer.IsOne) capacity.Add("one");
            if (printer.IsDouble) capacity.Add("double");
            printerVirtual.Capacity = capacity;
        }

        private bool GetPrinterConfig()
        {
            if (PrinterVirtualList == null || PrinterVirtualList.Count == 0)
            {
                Growl.Warning(LangHelper.GetLocalizedString("NoVirtualPrinterConfigured"));
                return false;
            }

            var printerVirtuals = new List<PrinterVirtual>();
            var capacitySet = new HashSet<string>();

            foreach (var vm in PrinterVirtualList)
            {
                if (string.IsNullOrWhiteSpace(vm.PrinterName))
                {
                    Growl.Warning(LangHelper.GetLocalizedString("SelectPrinterHint"));
                    return false;
                }
                // 提取配置
                var printer = new PrinterVirtual();
                SetupPrinter(vm, printer);
                foreach (var cap in printer.Capacity)
                    capacitySet.Add(cap);

                printerVirtuals.Add(printer);
            }

            _formData.PrinterName = printerVirtuals.First().PrinterName;
            _formData.Capacity = capacitySet.ToList();
            _formData.PrinterVirtual = printerVirtuals;
            _formData.PrinterBinSetting = null;

            return true;
        }

        private bool GetPrinterDefault()
        {
            _formData.PrinterName = PrinterName;
            if (string.IsNullOrEmpty(_formData.PrinterName))
            {
                Growl.Warning(LangHelper.GetLocalizedString("SelectPrinterHint"));
                return false;
            }

            _formData.PrinterBinSetting ??= new PrinterBinSetting();
            var capacity = new List<string>();

            // 辅助方法：设置某一纸张类型的配置（如 A4/A3/Image）
            bool SetPaperConfig(
                bool isUsed,
                PrinterConfigVo source,
                string label,
                out PrinterConfig result)
            {
                result = new PrinterConfig();

                if (isUsed)
                    capacity.Add(label);

                if (isUsed && !source.DefaultSetting && string.IsNullOrEmpty(source.Paper))
                {
                    Growl.Warning(LangHelper.GetLocalizedString("PleaseSelectPaperSize", formatArgs: label.ToUpper()));
                    return false;
                }

                result.Bin = source.DefaultSetting ? "" : source.Bin;
                result.Paper = source.DefaultSetting ? "" : source.Paper;
                result.MediaType = source.DefaultSetting ? "" : source.MediaType;
                result.DefaultSetting = source.DefaultSetting;

                return true;
            }

            // 设置 A3
            if (!SetPaperConfig(Printer.IsA3, Printer.A3, "a3", out var a3Config)) return false;
            _formData.PrinterBinSetting.A3 = a3Config;

            // 设置 A4
            if (!SetPaperConfig(Printer.IsA4, Printer.A4, "a4", out var a4Config)) return false;
            _formData.PrinterBinSetting.A4 = a4Config;

            // 设置 Image
            if (!SetPaperConfig(Printer.IsImage, Printer.Image, "image", out var imgConfig)) return false;
            _formData.PrinterBinSetting.Image = imgConfig;

            // 设置 7寸图（siximage）
            if (!SetPaperConfig(Printer.IsSixImage, Printer.SeventImage, "sixImage", out var sevConfig)) return false;
            _formData.PrinterBinSetting.SeventImage = sevConfig;

            // 黑白 / 彩色（必须至少一个）
            if (Printer.IsBlack)
                capacity.Add("black");
            if (Printer.IsColor)
                capacity.Add("color");

            if (!Printer.IsBlack && !Printer.IsColor)
            {
                Growl.Error(LangHelper.GetLocalizedString(nameof(Lang.MustChooseOne)));
                return false;
            }

            // 单面 / 双面
            if (Printer.IsOne)
                capacity.Add("one");
            if (Printer.IsDouble)
                capacity.Add("double");

            _formData.Capacity = capacity;
            _formData.PrinterVirtual = null; // 表示当前是默认打印机配置
            return true;
        }


        private async Task InitData()
        {
            var localPrinterList = await _printerService.GetAllPrinters();
            var printerList = localPrinterList
                .Select(localPrinter =>
                {
                    var mediaTypeSet = new HashSet<string>
                    {
                        LangHelper.GetLocalizedString("Default", "MediaType")
                    };

                    foreach (var kv in _paperTypes)
                    {
                        if (localPrinter.MediaTypes.Contains(kv.Key))
                        {
                            mediaTypeSet.Add(kv.Value); // HashSet 自动去重
                        }
                    }

                    var mediaTypeList = mediaTypeSet.ToList();
                    var printer = new PrinterCfg
                    {
                        printer_name = localPrinter.Name,
                        bin = localPrinter.PaperSource,
                        paper = localPrinter.PaperSize,
                        media_type = mediaTypeList,
                        PrinterDriver = localPrinter.PrinterDriver
                    };
                    PrinterList.Add(printer);
                    return printer;
                }
                )
                .ToList();
            _ = GetDeviceDetail(deviceId);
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
            var postData = new { sn = Properties.Settings.Default.DeviceSn, device_id = deviceId };

            try
            {
                // 异步请求数据
                var result = await CurlClient.PostAsync<ResultVo<Device>>(url, postData);

                if (result?.data != null)
                {
                    var deviceDetail = result.data;

                    if (deviceDetail is { DeviceConfig: not null })
                        _formData = deviceDetail.DeviceConfig;

                    if (_formData.FailStatus != null)
                    {
                        IsOffline = _formData.FailStatus.Contains("IsOffline");
                        IsPaperJammed = _formData.FailStatus.Contains("IsPaperJammed");
                        IsTonerLow = _formData.FailStatus.Contains("IsTonerLow");
                        IsManualFeedRequired = _formData.FailStatus.Contains("IsManualFeedRequired");
                        IsFault = _formData.FailStatus.Contains("Fault");
                    }

                    if (_formData.VirtualDriver)
                        InitConfigPrinter();
                    else
                        InitDefaultPrinter();
                }
                else
                {
                    Growl.Warning(LangHelper.GetLocalizedString("RequestedDeviceNotExist"));
                }

                // 异步获取 MIB 选项状态
                //var mibEnable = await Task.Run(() => MySqLite.GetDeviceMibSetting(deviceId));
                //Log.Info($"获取设备详情----------> 获取mib状态 mib{mibEnable}");

                // 更新 MIB 选项的 UI 状态
                var printer = await _cloudPrinterService.GetById(deviceId);

                IsMibEnabled = printer.MibEnable == 1;
                EnableDeviceStatusRecovery = printer.EnableDeviceStatusRecovery;
                EnableFailoverPrinter = printer.EnableFailoverPrinter;
                FailoverPrinterName = printer.FailoverPrinter;
                PrinterIp = printer.Ip;
                // 如果 MIB 未启用或 Description 为空，则不处理 ComboBox
                if (string.IsNullOrEmpty(printer.Description) || !IsMibEnabled)
                    return;
                MibPrinterNames.Clear();
                MibPrinterNames.Add(printer.Description);
                MibPrinterName = printer.Description;
                Log.Info($"获取设备详情 deviceId{deviceId}----------> end");
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                Growl.Warning(LangHelper.GetLocalizedString("GetDeviceException") + ex.Message);
            }
        }


        private void InitConfigPrinter()
        {
            IsVirtualDriverChecked = true; // 已绑定 UI

            PrinterVirtualList.Clear();

            foreach (var printer in _formData.PrinterVirtual)
            {
                PrinterVirtualList.Add(new PrinterVirtualViewModel
                {
                    PrinterName = printer.PrinterName,
                    IsA3 = printer.Capacity.Contains("a3"),
                    IsA4 = printer.Capacity.Contains("a4"),
                    IsImage = printer.Capacity.Contains("image"),
                    IsBlack = printer.Capacity.Contains("black"),
                    IsColor = printer.Capacity.Contains("color"),
                    IsOne = printer.Capacity.Contains("one"),
                    IsDouble = printer.Capacity.Contains("double")
                });
            }
        }

        private void InitDefaultPrinter()
        {
            IsVirtualDriverChecked = false; // 已绑定 UI
            SelectedPrinterCfg = PrinterList.FirstOrDefault(x => x.printer_name == _formData.PrinterName);
            PrinterName = _formData.PrinterName;

            var binSetting = _formData.PrinterBinSetting;
            if (binSetting != null)
            {
                ApplyBinSetting(binSetting.A4, Printer.A4);
                ApplyBinSetting(binSetting.A3, Printer.A3);
                ApplyBinSetting(binSetting.Image, Printer.Image);
                ApplyBinSetting(binSetting.SeventImage, Printer.SeventImage);
            }

            if (_formData.Capacity == null)
                return;
            Printer.IsA3 = _formData.Capacity.Contains("a3");
            Printer.IsA4 = _formData.Capacity.Contains("a4");
            Printer.IsImage = _formData.Capacity.Contains("image");
            //checkSevenBoxImg.Visibility = _formData.SeventPrintSwitch ? Visibility.Visible : Visibility.Collapsed;
            Printer.IsSixImage = _formData.SeventPrintSwitch;
            Printer.IsBlack = _formData.Capacity.Contains("black");
            Printer.IsColor = _formData.Capacity.Contains("color");
            Printer.IsOne = _formData.Capacity.Contains("one");
            Printer.IsDouble = _formData.Capacity.Contains("double");
        }

        private void ApplyBinSetting(PrinterConfig source, PrinterConfigVo target)
        {
            if (source != null && !string.IsNullOrEmpty(source.Paper))
            {
                target.Bin = source.Bin;
                target.Paper = source.Paper;
                target.MediaType = source.MediaType;
                target.DefaultSetting = source.DefaultSetting;
            }
            else
            {
                target.DefaultSetting = true;
            }
        }
    }


}