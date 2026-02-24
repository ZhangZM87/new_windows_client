using CommunityToolkit.Mvvm.Input;
using CustomControlLibrary.ViewModel;
using HandyControl.Controls;
using log4net;
using Newtonsoft.Json;
using PrinterUtility.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PrinterScreen.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(MainViewModel));
        private DeviceInfoVo device;
        public ICommand RefreshCommand { get; set; }
        public DeviceInfoVo Device { get => device; set => SetProperty(ref device, value, nameof(Device)); }

        public MainViewModel()
        {
            Device = new DeviceInfoVo
            {
                IsRun = true
            };
            RefreshCommand = new AsyncRelayCommand(RefreshQr);
        }


        private async Task BindingImageData()
        {
            var deviceInfo = await GetDeviceInfoSync();
            var qrType = Properties.Settings.Default.QrType;
            var qr =
                qrType == "mp" && !string.IsNullOrEmpty(device.Qrcode)
                    ? deviceInfo.Qrcode
                    : deviceInfo.Qr;
            var filePath = CarouselsView.GetFilePath(qr);

            if (await FlurlClient.ExistAsync(qr, filePath))
            {
                Device.Qrcode = null;
                Device.Qrcode = filePath;
                Growl.Info("二维码刷新成功");
                return;
            }
            if (!string.IsNullOrEmpty(qr))
            {
                var downloader = new DownloaderManager();
                var download = await downloader.DownloadFileAsync(qr, filePath);
                if (download)
                {
                    Device.Qrcode = null;
                    Device.Qrcode = filePath;
                    Growl.Info("二维码刷新成功");
                }
            }
            else
            {
                Growl.Warning("二维码为空");
            }

        }

        private async Task RefreshQr()
        {
            try
            {
                var url = $"/{Properties.Settings.Default.API_Route}/windows/refreshQrcode";
                var deviceId = Properties.Settings.Default.DeviceId;
                var postData = new { device_id = deviceId };
                var result = await CurlClient.PostAsync<ResultVo<object>>(url, postData);
                if (result?.code == 200)
                {
                    await BindingImageData();

                }
                else
                {
                    Growl.Info("刷新失败,请检查网络状态");
                }
            }
            catch (Exception ex)
            {
                Log.Error("RefreshQrcode", ex);
            }
        }

        private async Task<DeviceInfo> GetDeviceInfoSync()
        {
            var url = $"/{Properties.Settings.Default.API_Route}/windows/getDeviceInfo";
            var deviceId = Properties.Settings.Default.DeviceId;
            var postData = new { device_id = deviceId };
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<DeviceInfo>>(url, postData);
                if (result?.code == 200)
                {
                    var deviceInfo = result.data;
                    Properties.Settings.Default.DeviceInfo = JsonConvert.SerializeObject(deviceInfo);
                    Properties.Settings.Default.Save();
                    return deviceInfo;
                }
            }
            catch (Exception ex)
            {
                Log.Error("GetDeviceInfo", ex);
            }

            return null;
        }

    }
}
