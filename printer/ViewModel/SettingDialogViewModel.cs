using CommunityToolkit.Mvvm.Messaging;
using CustomControlLibrary.Message;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using Printer.Config;
using Printer.Dialog;
using Printer.Library;
using Printer.Properties;
using Printer.Service;
using PrinterCommon.Attributes;
using PrinterCommon.Constant;
using PrinterCommon.Models.Vo;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Shapes;
namespace Printer.ViewModel
{
    [Components]
    public class SettingDialogViewModel : ViewModelBase
    {
        private readonly IMessenger _messenger;
        private static readonly ILog Log = LogManager.GetLogger(typeof(SettingDialogViewModel));

        public SettingDialogViewModel(IMessenger messenger)
        {
            _messenger = messenger;
            Sn = Settings.Default.DeviceSn;
            IsAutoClose = bool.TryParse(SettingService.Read(SettingConstant.IS_AUTO_CLOSE), out var autoClose) && autoClose;
            OperationQueue = bool.TryParse(SettingService.Read(SettingConstant.OPERATION_QUEUE), out var operationQueue) && operationQueue;
            PluginQueueShow = bool.TryParse(SettingService.Read(SettingConstant.PLUGIN_QUEUE_SHOW), out var pluginQueueShow) && pluginQueueShow;
            AutoReboot = bool.TryParse(SettingService.Read(SettingConstant.AUTO_REBOOT), out var autoReboot) && autoReboot;
            UseAdobe = bool.TryParse(SettingService.Read(SettingConstant.UseAdobe), out var useAdobe) && useAdobe;
            var localRecordPath = SettingService.Read(SettingConstant.LocalRecordPath);
            LocalRecordPath = string.IsNullOrEmpty(localRecordPath) ? "C:\\Temp" : localRecordPath;
            var xmlConfig = new XmlConfig();
            var number = xmlConfig.Read("CacheDay", "scan.xml");
            var videoNumber = xmlConfig.Read("VideoCacheDay", "scan.xml");
            CacheDay = string.IsNullOrEmpty(number) ? 3 : int.Parse(number);
            VideoCacheDay = string.IsNullOrEmpty(videoNumber) ? 7 : int.Parse(videoNumber);
            SubmitCommand = new RelayCommand(Submit);
            ChangePathCommand = new RelayCommand(ChangePath);
            OpenSavePathCommand = new RelayCommand(OpenSavePath);
        }

        private void OpenSavePath()
        {
            try
            {
                // 获取当前程序所在目录
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;

                // 拼接Download文件夹路径
                string downloadPath = System.IO.Path.Combine(appDirectory, "Downloads");

                // 如果目录不存在则创建
                if (!Directory.Exists(downloadPath))
                {
                    Directory.CreateDirectory(downloadPath);
                }

                // 使用资源管理器打开目录
                Process.Start(new ProcessStartInfo()
                {
                    FileName = downloadPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                // 错误处理
                Growl.Warning($"无法打开下载目录: {ex.Message}");
            }
        }

        private void ChangePath()
        {
            var folderDialog = new FolderBrowserDialog
            {
                RootFolder = Environment.SpecialFolder.Desktop,  // 起始目录
                ShowNewFolderButton = true  // 显示"新建文件夹"按钮
            };

            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                string folderPath = folderDialog.SelectedPath;
                LocalRecordPath = folderPath;
            }
        }

        private string _sn;
        public string Sn
        {
            get => _sn;
            set => SetProperty(ref _sn, value, nameof(Sn));
        }
        private bool _isAutoClose;
        public bool IsAutoClose
        {
            get => _isAutoClose;
            set => SetProperty(ref _isAutoClose, value, nameof(IsAutoClose));
        }
        private bool _operationQueue;

        public bool OperationQueue { get => _operationQueue; set => SetProperty(ref _operationQueue, value, nameof(OperationQueue)); }
        private bool _pluginQueueShow;

        public bool PluginQueueShow
        {
            get => _pluginQueueShow; set => SetProperty(ref _pluginQueueShow, value, nameof(PluginQueueShow));
        }
        private bool _autoReboot;

        public bool AutoReboot
        {
            get => _autoReboot;
            set => SetProperty(ref _autoReboot, value, nameof(AutoReboot));
        }
        private int _cacheDay;

        public int CacheDay
        {
            get => _cacheDay;
            set => SetProperty(ref _cacheDay, value, nameof(CacheDay));
        }

        private int _videoCacheDay;

        public int VideoCacheDay
        {
            get => _videoCacheDay;
            set => SetProperty(ref _videoCacheDay, value, nameof(VideoCacheDay));
        }



        private bool _useAdobe;
        public bool UseAdobe
        {
            get => _useAdobe;
            set => SetProperty(ref _useAdobe, value, nameof(UseAdobe));
        }


        private string localRecordPath;
        public string LocalRecordPath
        {
            get => localRecordPath;
            set => SetProperty(ref localRecordPath, value, nameof(LocalRecordPath));
        }
        public ICommand SubmitCommand { get; set; }
        public ICommand ChangePathCommand { get; set; }
        public ICommand OpenSavePathCommand { get; set; }


        private void Submit()
        {
            try
            {
                LocalRecordPath = Directory.CreateDirectory(localRecordPath).FullName;
            }
            catch (Exception ex)
            {
                Growl.Warning(ex.Message);
                return;
            }
            var waringDialog = new WaringDialog();
            var dialog = HandyControl.Controls.Dialog.Show(waringDialog);

            waringDialog.ChildWindowClosed += (_, _) => dialog?.Close();
            waringDialog.ChildWindowConfirm += (_, _) =>
            {
                dialog?.Close();
                ConfirmHandler();
                _messenger.Send(new CloseDialogMessage() { Sender = new WeakReference(this) });
            };
        }
        private async void ConfirmHandler()
        {
            try
            {
                var url = "/api/cloud/win/login";
                var postData = new { sn = _sn };
                var result = await CurlClient.PostAsync<ResultVo<string>>(url, postData);
                if (result is { code: 200 })
                {
                    if (Settings.Default.DeviceSn != _sn)
                    {
                        //ClearPrinter(snBox.Text);
                    }

                    Settings.Default.AccessToken = result.message;
                    UserModelService.UpdateSn(_sn, _sn, Settings.Default.AccessToken);
                }
            }
            catch (Exception ex)
            {
                Log.Error("ConfirmHandler" + ex);
            }

            Settings.Default.DeviceSn = _sn;
            Settings.Default.DeviceOldSn = _sn;
            // 保存设置
            Settings.Default.Save();

            SettingService.Add("isAutoClose", IsAutoClose.ToString());
            SettingService.Add(SettingConstant.OPERATION_QUEUE, OperationQueue.ToString());
            SettingService.Add(SettingConstant.PLUGIN_QUEUE_SHOW, PluginQueueShow.ToString());
            SettingService.Add(SettingConstant.AUTO_REBOOT, AutoReboot.ToString());
            SettingService.Add(SettingConstant.UseAdobe, UseAdobe.ToString());
            SettingService.Add(SettingConstant.LocalRecordPath, LocalRecordPath);

            if (!OperationQueue)
                // 启用关闭打印队列窗口
                App.DTimer.Start();
            else
                // 暂停关闭打印队列窗口
                App.DTimer.Stop();
            //await Task.Run(() => SendServerInfo());
            var xmlConfig = new XmlConfig();
            xmlConfig.UpdateFeeder(SettingConstant.PLUGIN_QUEUE_SHOW, PluginQueueShow.ToString());
            xmlConfig.UpdateScan(SettingConstant.PLUGIN_QUEUE_SHOW, PluginQueueShow.ToString());
            xmlConfig.UpdateScreen(SettingConstant.PLUGIN_QUEUE_SHOW, PluginQueueShow.ToString());
            xmlConfig.UpdateService(SettingConstant.AUTO_REBOOT, AutoReboot.ToString());
            xmlConfig.UpdateService(SettingConstant.UseAdobe, _useAdobe.ToString());
            xmlConfig.UpdateService(SettingConstant.LocalRecordPath, LocalRecordPath);
            xmlConfig.UpdateScan(SettingConstant.LocalRecordPath, LocalRecordPath);

            CreateLogSetting(CacheDay,nameof(CacheDay));
            CreateLogSetting(VideoCacheDay,nameof(VideoCacheDay));
            // 发送打印机设置变更消息
            var settingChangeMessage = new SettingChangeMessage
            {
                Sn = _sn,
                IsAutoClose = _isAutoClose,
                AutoReboot = _autoReboot,
                OperationQueue = OperationQueue,
                PluginQueueShow = PluginQueueShow,
                UseAdobe = _useAdobe,
            };
            PipeClientConfig.Client.SendMessage(PipeNames.Printer, settingChangeMessage);
        }
        private void CreateLogSetting(int day,string cache)
        {
            day = day < 0 ? 1 : day;
            var xmlConfig = new XmlConfig();
            xmlConfig.UpdateScan(cache, day.ToString());
        }
    }


}
