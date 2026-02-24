using log4net;
using NAPS2.Images;
using NAPS2.Images.Gdi;
using NAPS2.Pdf;
using NAPS2.Scan;
using NAPS2.Scan.Exceptions;
using PrinterCommon.Enum;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ILog = log4net.ILog;

namespace Scaner;

public class Naps2Scanner : IScan
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(Naps2Scanner));

    private readonly ScanDriver _driver;

    // 配置文件中，所选扫描仪分辨率
    private readonly string _resolution;

    /// <summary>
    ///     扫描仪名称
    /// </summary>
    private readonly string _scannerName;

    private ScanDevice _device;

    // 查询所有扫描仪器设备，
    private List<ScanDevice> _devices;
    private readonly int A4Height = 3507;
    private readonly int A4Width = 2481;
    private CancellationToken token;

    private CancellationTokenSource tokenSource = new();

    public Naps2Scanner(string resolution, string scannerName = null, ScanDriver driver = default)
    {
        //if (string.IsNullOrEmpty(scannerName) && string.IsNullOrEmpty(deviceName))
        //{
        //    throw new ArgumentNullException("必须选择一个设备或者扫描仪");
        //}
        _scannerName = scannerName;
        _resolution = resolution;
        _driver = driver;
    }

    private int Dpi { get; set; }

    public static bool Scaning { get; private set; }
    public event EventHandler ScannerEnd;
    public event EventHandler<ScannerFailEventArgs> ScannerFail;
    public event EventHandler<ScanEventArgs> ScanFileEnd;

    /// <summary>
    ///     开始扫描
    /// </summary>
    /// <param name="feederEnabled">是否启用梳稿器</param>
    public async Task<bool> StartConsoleScan(bool feederEnabled, bool pdf = false, bool isA3 = false, bool removeAsh = false)
    {
        tokenSource = new CancellationTokenSource();
        token = tokenSource.Token;
        Dpi = string.IsNullOrEmpty(_resolution) ? 300 : int.Parse(_resolution);
        try
        {
            return await StartFeederScan(feederEnabled, pdf, isA3, removeAsh);
        }
        catch (OperationCanceledException ex)
        {
            Scaning = false;
            Log.Info("StartConsoleScan 扫描任务已取消");
            return false;
        }
    }

    public Task<bool> StopConsoleScan()
    {
        tokenSource.Cancel();
        return Task.FromResult(true);
    }

    bool IScan.Scaning()
    {
        return Scaning;
    }


    private void SendScannerEnd()
    {
        Task.Run(async () =>
        {
            Scaning = false;
            await Task.Delay(5000, token);
        });
        token.ThrowIfCancellationRequested();
        ScannerEnd?.Invoke(this, EventArgs.Empty);
    }

    private void SendScannerFail(string errMessage, params string[] param)
    {
        token.ThrowIfCancellationRequested();
        ScannerFail?.Invoke(this, new ScannerFailEventArgs(errMessage) { Param = param });
    }

    private void SendScanFileEnd(string fileName)
    {
        token.ThrowIfCancellationRequested();
        ScanFileEnd?.Invoke(this, new ScanEventArgs(fileName));
    }

    #region 梳稿器扫描

    private async Task<bool> StartFeederScan(bool feederEnabled, bool pdf = false, bool isA3 = false, bool removeAsh = false)
    {
        try
        {
            Scaning = true;
            var gdiImage = new GdiImageContext();

            // Set up
            using var scanningContext = new ScanningContext(gdiImage);

            var controller = new ScanController(scanningContext);

            //controller.ScanEnd += Controller_ScanEnd;

            var twainOption = DefaultOptions(isA3);


            if (_devices == null || !_devices.Any())
            {
                switch (_driver)
                {

                    case ScanDriver.Apple:
                        break;
                    case ScanDriver.Sane:
                        break;
                    case ScanDriver.Escl:
                        _devices = await controller.GetDeviceList(Driver.Escl);
                        break;
                    case ScanDriver.Twain:
                        {
                            var twainOptions = new TwainOptions
                            {
                                Dsm = TwainDsm.New,
                                ShowProgress = false,
                                TransferMode = TwainTransferMode.Memory,
                            };
                            twainOption.TwainOptions = twainOptions;
                            _devices = await controller.GetDeviceList(Driver.Twain);

                            break;
                        }

                    case ScanDriver.Default:
                    case ScanDriver.Wia:
                    default:
                        _devices = await controller.GetDeviceList();
                        break;
                }

            }



            string errMessage;
            if (_devices == null || _devices.Count == 0)
            {
                errMessage = ScanErrorCodes.SE1001;
                SendScannerFail(errMessage);
                return false;
            }



            if (!string.IsNullOrEmpty(_scannerName))
            {
                var firstOrDefault = _devices.FirstOrDefault(x => x.Name == _scannerName);
                if (firstOrDefault == null)
                {
                    //未找到扫描仪{_scannerName},请检查扫描仪状态
                    errMessage = ScanErrorCodes.SE1002;
                    SendScannerFail(errMessage, _scannerName);
                    return false;
                }

                twainOption.Device = firstOrDefault;
            }
            else
            {
                twainOption.Device = _devices.First();
            }
            twainOption.Driver = twainOption.Device.Driver;
            if (!feederEnabled) twainOption.PaperSource = PaperSource.Auto;

            Log.Info($"--------------***************  选择扫描仪{_scannerName} 扫描仪id{twainOption.Device.ID} name {twainOption.Device.Name} driver{twainOption.Device.Driver} 扫描方式 {twainOption.PaperSource}");

            try
            {

                // 去灰底
                if (removeAsh)
                {
                    twainOption.Brightness = 15;
                    twainOption.Contrast = 150;
                    twainOption.BrightnessContrastAfterScan = true;
                }
                var filePath = DrawingImagePath.GetFileDir();
                var asyncEnumerable = controller.Scan(twainOption, token);


                if (pdf)
                {
                    var images = new List<ProcessedImage>();
                    await foreach (var image in asyncEnumerable)
                    {
                        images.Add(image);
                    }
                    if (images.Count > 0)
                    {
                        var fileName = Path.Combine(filePath, $@"{DateTime.Now.ToString("yyyyMMddHHmmss")}scanner.pdf");
                        var pdfExporter = new PdfExporter(scanningContext);
                        if (await pdfExporter.Export(fileName, images))
                        {
                            SendScanFileEnd(fileName);
                        }

                    }
                }
                else
                {
                    int page = 1;  // 确保页码正确
                    await foreach (var image in asyncEnumerable)
                    {
                        var fileName = await Save(image, filePath, page++);
                        SendScanFileEnd(fileName);
                    }
                }


                SendScannerEnd();
                Scaning = false;

            }
            catch (DeviceFeederEmptyException)
            {
                //errMessage = "扫描失败，请检查输搞器中是否放入纸张";
                errMessage = ScanErrorCodes.SE1003;
                Log.Error($"扫描失败， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (DeviceBusyException)
            {
                //errMessage = "扫描仪正在忙，请稍后再试";
                errMessage = ScanErrorCodes.SE1004;
                Log.Error($"扫描仪正在忙， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (DeviceCommunicationException)
            {
                //errMessage = "设备通信异常，请检查连接状态";
                errMessage = ScanErrorCodes.SE1005;
                Log.Error($"设备通信异常， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (DeviceCoverOpenException)
            {
                //errMessage = "扫描仪盖子打开，请关闭盖子后重试";
                errMessage = ScanErrorCodes.SE1006;
                Log.Error($"扫描仪盖子打开， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (DeviceNotFoundException)
            {
                //errMessage = "未找到扫描仪，请确保设备已连接并开启";
                errMessage = ScanErrorCodes.SE1007;
                Log.Error($"未找到扫描仪， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (DeviceOfflineException)
            {
                //errMessage = "扫描仪离线，请检查设备状态";
                errMessage = ScanErrorCodes.SE1008;
                Log.Error($"扫描仪离线， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (DevicePaperJamException)
            {
                //errMessage = "纸张卡住，请检查纸张路径";
                errMessage = ScanErrorCodes.SE1009;
                Log.Error($"纸张卡住， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (DeviceWarmingUpException)
            {
                //errMessage = "扫描仪正在热身，请稍后";
                errMessage = ScanErrorCodes.SE1010;
                Log.Error($"扫描仪正在热身， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (DriverNotSupportedException)
            {
                //errMessage = "扫描仪驱动不支持，请更新驱动程序";
                errMessage = ScanErrorCodes.SE1011;
                Log.Error($"驱动不支持， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (NoDuplexSupportException)
            {
                //errMessage = "扫描仪不支持双面扫描";
                errMessage = ScanErrorCodes.SE1012;
                Log.Error($"不支持双面扫描， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (NoFeederSupportException)
            {
                //errMessage = "扫描仪不支持进纸器";
                errMessage = ScanErrorCodes.SE1013;
                Log.Error($"不支持进纸器， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (ScanDriverUnknownException)
            {
                //errMessage = "扫描驱动程序发生未知错误";
                errMessage = ScanErrorCodes.SE1014;
                Log.Error($"未知扫描驱动程序错误， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (ScanDriverException)
            {
                //errMessage = "扫描驱动程序出现异常，请重启设备";
                errMessage = ScanErrorCodes.SE1015;
                Log.Error($"扫描驱动程序异常， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (Exception e) when (e.Message == "The selected scanner is busy")
            {
                //errMessage = "扫描仪正在扫描。。。请勿重复扫描";
                errMessage = ScanErrorCodes.SE1016;
                Log.Error($"扫描仪正在扫描。。。请勿重复扫描， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (Exception e) when (e.Message == "An error occurred with the scanning driver.")
            {
                //errMessage = "扫描仪驱动出现异常,请检查扫描仪状态";
                errMessage = ScanErrorCodes.SE1017;
                Log.Error($"扫描仪驱动出现异常， err {errMessage}");
                SendScannerFail(errMessage);
                return false;
            }
            catch (Exception exception)
            {
                //Debug.WriteLine(exception);
                Log.Error($"扫描失败， err {exception}");
                //errMessage = "扫描失败，请检查打印机状态";
                errMessage = ScanErrorCodes.SE1018;
                //await Task.Delay(2000, token);
                SendScannerFail(errMessage, exception.Message);
                return false;
            }
        }
        finally
        {
            Scaning = false;
        }
        return true;
    }






    #endregion


    private async Task<string> Save(ProcessedImage image, string filePath, int page)
    {
        Debug.WriteLine(image);
        var filename =
            $@"{DateTime.Now.ToString("yyyyMMddHHmmss")}_page{page}.Jpeg";
        var fileName = Path.Combine(filePath, filename);
        //var imageSaveOptions = new ImageSaveOptions
        //{
        //    //Quality = 100,
        //    PixelFormatHint = ImagePixelFormat.RGB24
        //};

        image.Save(fileName, ImageFileFormat.Jpeg);
        //var newFileName = fileName.Replace(".Jpeg", ".Jpg");
        //await ResizeImage(fileName, newFileName);
        return fileName;
    }


    public async Task ResizeImage(string filePath, string newFilePath)
    {
        var bitmap = new Bitmap(filePath);

        // 将 ImageFile 转换为 Bitmap
        var newWidth = (int)(8.27 * Dpi);
        var newHeight = bitmap.Height * newWidth / bitmap.Width;
        // 调整图像大小
        //Bitmap resizedBitmap = ResizeBitmap(bitmap, newWidth, newHeight);
        using var resizedBitmap = ResizeBitmap(bitmap, A4Width, A4Height);
        // 保存调整大小后的图像
        await SaveBitmapToFile(resizedBitmap, newFilePath);
    }

    private Bitmap ResizeBitmap(Bitmap bitmap, int newWidth, int newHeight)
    {
        // 创建一个 Bitmap 用于存储裁剪后的图像
        var croppedBitmap = new Bitmap(newWidth, newHeight);
        using var g = Graphics.FromImage(croppedBitmap);
        // 设置插值模式以提高图像质量
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        // 计算裁剪后的矩形区域
        var destRect = new Rectangle(0, 0, newWidth, newHeight);
        // 计算裁剪前的源矩形区域
        var sourceRect = new Rectangle(60, 60, bitmap.Width - 110, bitmap.Height - 120);

        #region // 调整对比度

        var contrast = 1.1f; // 增加这个值可以增加对比度，减少则降低对比度
        var brightness = 0.0f; // 如果需要，您可以调整这个值

        // 创建一个 ColorMatrix 对象来调整对比度
        var colorMatrix = new ColorMatrix(
            new[]
            {
                    new[] { contrast, 0, 0, 0, 0 },
                    new[] { 0, contrast, 0, 0, 0 },
                    new[] { 0, 0, contrast, 0, 0 },
                    new float[] { 0, 0, 0, 1, 0 },
                    new[] { brightness, brightness, brightness, 0, 1 }
            });

        // 创建一个 ImageAttributes 对象，并设置 ColorMatrix
        var imgAttr = new ImageAttributes();
        imgAttr.SetColorMatrix(colorMatrix);

        // 使用调整过对比度的属性重新绘制图像
        //g.DrawImage(croppedBitmap, new Rectangle(0, 0, newWidth, newHeight), 0, 0, newWidth, newHeight, GraphicsUnit.Pixel, imgAttr);

        #endregion

        // 绘制裁剪后的图像
        g.DrawImage(bitmap, destRect, 60, 60, bitmap.Width - 110, bitmap.Height - 120, GraphicsUnit.Pixel, imgAttr);

        return croppedBitmap;
    }

    private async Task SaveBitmapToFile(Bitmap bitmap, string filePath)
    {
        // 使用 MemoryStream 临时保存 Bitmap
        using var ms = new MemoryStream();
        bitmap.Save(ms, ImageFormat.Jpeg);
        ms.Position = 0;
        // 异步保存文件
        using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true);
        await ms.CopyToAsync(fs);
    }


    private void Controller_ScanEnd(object sender, ScanEndEventArgs e)
    {

        if (e.HasError)
        {
            string errMessage;
            switch (e.Error)
            {
                case DeviceFeederEmptyException:
                    {
                        errMessage = "扫描失败，请检查输搞器中是否放入纸张";
                        break;
                    }
                case DeviceBusyException:
                    {
                        errMessage = "扫描仪正在忙，请稍后再试";
                        Log.Error($"扫描仪正在忙， err {errMessage}");
                        break;
                    }
                case DeviceCommunicationException:
                    {
                        errMessage = "设备通信异常，请检查连接状态";
                        Log.Error($"设备通信异常， err {errMessage}");
                        break;
                    }
                case DeviceCoverOpenException:
                    {
                        errMessage = "扫描仪盖子打开，请关闭盖子后重试";
                        Log.Error($"扫描仪盖子打开， err {errMessage}");
                        break;
                    }
                case DeviceNotFoundException:
                    {
                        errMessage = "未找到扫描仪，请确保设备已连接并开启";
                        Log.Error($"未找到扫描仪， err {errMessage}");
                        break;
                    }
                case DeviceOfflineException:
                    {
                        errMessage = "扫描仪离线，请检查设备状态";
                        Log.Error($"扫描仪离线， err {errMessage}");
                        break;
                    }
                case DevicePaperJamException:
                    {
                        errMessage = "纸张卡住，请检查纸张路径";
                        Log.Error($"纸张卡住， err {errMessage}");
                        break;
                    }
                case DeviceWarmingUpException:
                    {
                        errMessage = "扫描仪正在热身，请稍后";
                        Log.Error($"扫描仪正在热身， err {errMessage}");
                        break;
                    }
                case DriverNotSupportedException:
                    {
                        errMessage = "扫描仪驱动不支持，请更新驱动程序";
                        Log.Error($"驱动不支持， err {errMessage}");
                        break;
                    }
                case NoDuplexSupportException:
                    {
                        errMessage = "扫描仪不支持双面扫描";
                        Log.Error($"不支持双面扫描， err {errMessage}");
                        break;
                    }
                case NoFeederSupportException:
                    {
                        errMessage = "扫描仪不支持进纸器";
                        Log.Error($"不支持进纸器， err {errMessage}");
                        break;
                    }
                case ScanDriverUnknownException:
                    {
                        errMessage = "扫描驱动程序发生未知错误";
                        Log.Error($"未知扫描驱动程序错误， err {errMessage}");
                        break;
                    }
                case ScanDriverException:
                    {
                        errMessage = "扫描驱动程序出现异常，请重启设备";
                        Log.Error($"扫描驱动程序异常， err {errMessage}");
                        break;
                    }
                case { Message: "The selected scanner is busy" }:
                    {
                        errMessage = "扫描仪正在扫描。。。请勿重复扫描";
                        Log.Error($"扫描仪正在扫描。。。请勿重复扫描， err {errMessage}");
                        break;
                    }
                case { Message: "An error occurred with the scanning driver." }:
                    {
                        errMessage = "扫描仪驱动出现异常,请检查扫描仪状态";
                        Log.Error($"扫描仪驱动出现异常， err {errMessage}");
                        break;
                    }
                default:
                    {
                        errMessage = "扫描失败，请检查打印机状态";
                        Log.Error($"扫描失败， err {errMessage}");
                        break;
                    }
            }
        }

        Scaning = false;
    }

    private ScanOptions DefaultOptions(bool isA3)
    {
        // Set scanning options
        var options = new ScanOptions
        {
            PaperSource = NAPS2.Scan.PaperSource.Feeder,
            PageSize = isA3 ? PageSize.A3 : PageSize.A4,
            Dpi = Dpi,
            UseNativeUI = false,
            ScaleRatio = 1,
            Driver = Driver.Default,
            PageAlign = HorizontalAlign.Center,
            BitDepth = BitDepth.Color,
        };
        return options;
    }

}