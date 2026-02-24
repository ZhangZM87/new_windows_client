using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Media;
using CustomControlLibrary.Library;
using HandyControl.Controls;
using log4net;
using WIA;
using Device = WIA.Device;

namespace PrinterScan.Library;

internal class ScannerJob : IDisposable
{
    private static readonly ILog log = LogManager.GetLogger(typeof(ScannerJob));
    private readonly int A4Height = 3507;
    private readonly int A4Width = 2481;
    private readonly DeviceManager deviceManager;
    private readonly string filePath;

    private readonly MediaPlayer mediaPlayer = new();

    public ScannerJob(string path)
    {
        // 创建 WIA 设备管理器
        deviceManager = new DeviceManager();
        filePath = path;
        log.Info("ScannerJob:" + filePath);
        try
        {
            var thread = new Thread(StartScanner);
            thread.Start();
        }
        catch (InvalidOperationException ex)
        {
            log.Info("ScannerJob", ex);
        }
        catch (Exception ex)
        {
            log.Info("ScannerJob", ex);
        }
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public void StartScanner()
    {
        try
        {
            var scanResolutionDPI = 300;
            //Device scannerDevice = GetScannerDevice();
            foreach (DeviceInfo deviceInfo in deviceManager.DeviceInfos)
                if (deviceInfo.Type == WiaDeviceType.ScannerDeviceType)
                {
                    log.Info($"Device: {deviceInfo.Properties["Name"].get_Value()}");
                    try
                    {
                        var device = deviceInfo.Connect();
                        if (device != null)
                        {
                            // 尝试设置水平和垂直DPI
                            var scannnerItem = device.Items[1];
                            const string WIA_HORIZONTAL_SCAN_RESOLUTION_DPI = "6147";
                            const string WIA_VERTICAL_SCAN_RESOLUTION_DPI = "6148";
                            const string WIA_IPS_MAX_HORIZONTAL_SIZE = "6151";
                            const string WIA_IPS_MAX_VERTICAL_SIZE = "6152";
                            SetWIAProperty(scannnerItem.Properties, WIA_HORIZONTAL_SCAN_RESOLUTION_DPI,
                                scanResolutionDPI);
                            SetWIAProperty(scannnerItem.Properties, WIA_VERTICAL_SCAN_RESOLUTION_DPI,
                                scanResolutionDPI);
                            SetWIAProperty(scannnerItem.Properties, WIA_IPS_MAX_HORIZONTAL_SIZE, A4Width);
                            SetWIAProperty(scannnerItem.Properties, WIA_IPS_MAX_VERTICAL_SIZE, A4Height);
                            ScanImage(device);
                            return;
                        }
                    }
                    catch
                    {
                    }
                }
                else
                {
                    Growl.Warning(LangHelper.GetLocalizedString("ScannerNotFound"));
                    GlobalScanStatus.IsScaning = false;
                    log.Info("ScannerJob:未找到扫描仪设备");
                    mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceFailScan")));
                    mediaPlayer.Volume = 1f;
                    mediaPlayer.Play();
                }
        }
        catch (Exception ex)
        {
            Growl.Warning(LangHelper.GetLocalizedString("ScannerConnectionError"));
            log.Error("StartScanner", ex);
        }
    }

    private static void SetWIAProperty(IProperties properties, object propName, object propValue)
    {
        var prop = properties.get_Item(ref propName);
        prop.set_Value(ref propValue);
    }

    private Device GetScannerDevice()
    {
        try
        {
            foreach (DeviceInfo deviceInfo in deviceManager.DeviceInfos)
                if (deviceInfo.Type == WiaDeviceType.ScannerDeviceType)
                {
                    log.Info($"Device: {deviceInfo.Properties["Name"].get_Value()}");
                    try
                    {
                        var device = deviceInfo.Connect();
                        if (device != null) return device;
                    }
                    catch
                    {
                    }
                }
        }
        catch (Exception ex)
        {
            log.Error("GetScannerDevice", ex);
        }

        return null;
    }

    private void ScanImage(Device scannerDevice)
    {
        try
        {
            // 创建 WIA 图像扫描器设备
            var scannerItem = scannerDevice.Items[1];
            // 设置扫描参数
            //SetScanParameters(scannerItem);
            // 获取图像
            var imageFile = (ImageFile)scannerItem.Transfer("{B96B3CAF-0728-11D3-9D7B-0000F81EF32E}");
            // 保存图像
            //imageFile.SaveFile(filePath);
            var width = (int)(8.27 * 300);
            if (imageFile != null)
            {
                log.Info("imageFile:width:" + imageFile.Width + ";height:" + imageFile.Height);
                ResizeImage(imageFile, filePath, width);
                Marshal.ReleaseComObject(scannerDevice);
            }
            else
            {
                mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceFailScan")));
                mediaPlayer.Volume = 1f;
                mediaPlayer.Play();
                Growl.Warning("扫描仪失败！");
            }
        }
        catch (Exception ex)
        {
            log.Info("ScanImage", ex);
        }
    }

    public void ResizeImage(ImageFile imageFile, string filePath, int maxWidth)
    {
        // 将 ImageFile 转换为 Bitmap
        var bitmap = ImageFileToBitmap(imageFile);
        var newWidth = maxWidth;
        var newHeight = bitmap.Height * newWidth / bitmap.Width;
        // 调整图像大小
        //Bitmap resizedBitmap = ResizeBitmap(bitmap, newWidth, newHeight);
        using (var resizedBitmap = ResizeBitmap(bitmap, A4Width, A4Height))
        {
            // 保存调整大小后的图像
            SaveBitmapToFile(resizedBitmap, filePath);
        }
    }

    private Bitmap ImageFileToBitmap(ImageFile imageFile)
    {
        // 获取图像字节数组
        var imageBytes = (byte[])imageFile.FileData.get_BinaryData();
        // 创建 MemoryStream 以加载图像
        using (var memoryStream = new MemoryStream(imageBytes))
        {
            // 从 MemoryStream 创建 Bitmap
            return new Bitmap(memoryStream);
        }
    }

    private Bitmap ResizeBitmap(Bitmap bitmap, int newWidth, int newHeight)
    {
        // 创建一个 Bitmap 用于存储裁剪后的图像
        var croppedBitmap = new Bitmap(newWidth, newHeight);
        using (var g = Graphics.FromImage(croppedBitmap))
        {
            // 设置插值模式以提高图像质量
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            // 计算裁剪后的矩形区域
            var destRect = new Rectangle(0, 0, newWidth, newHeight);
            // 计算裁剪前的源矩形区域
            var sourceRect = new Rectangle(60, 60, bitmap.Width - 110, bitmap.Height - 120);
            // 绘制裁剪后的图像
            g.DrawImage(bitmap, destRect, sourceRect, GraphicsUnit.Pixel);
        }

        return croppedBitmap;
    }

    private void SaveBitmapToFile(Bitmap bitmap, string filePath)
    {
        // 保存 Bitmap 到文件
        using (var fs = new FileStream(filePath, FileMode.Create))
        {
            bitmap.Save(fs, ImageFormat.Jpeg);
        }

        bitmap = null;
        Thread.Sleep(1000);
    }

    ~ScannerJob()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose();
    }
}