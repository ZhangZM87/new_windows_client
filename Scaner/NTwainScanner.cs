using log4net;
using NTwain;
using NTwain.Data;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Scaner
{
    public class NTwainScanner : IScan
    {
        private static readonly log4net.ILog Log = LogManager.GetLogger(typeof(NTwainScanner));
        public event EventHandler ScannerEnd;
        public event EventHandler<ScannerFailEventArgs> ScannerFail;
        public event EventHandler<ScanEventArgs> ScanFileEnd;
        private TwainSession session;
        private CancellationTokenSource tokenSource = new CancellationTokenSource();
        private CancellationToken token;
        private DataSource myDS;
        private readonly string resolution;
        private readonly string scannerName;
        // A3 尺寸一般为 297mm x 420mm（转换为英寸是 11.69 x 16.54 英寸）
        const double A3WidthInInches = 11.69;
        const double A3HeightInInches = 16.54;
        private static string filepath = DrawingImagePath.GetFileDir();
        public NTwainScanner(string resolution, string scannerName = null)
        {
            this.resolution = resolution;
            this.scannerName = scannerName;
            token = tokenSource.Token;
        }

        public bool Scaning()
        {
            if (session is null || myDS is null)
            {
                return false;
            }
            return session.IsSourceOpen || session.IsDsmOpen || myDS.IsOpen;
        }

        public async Task<bool> StartConsoleScan(bool enabled, bool pdf = false,bool isA3 = false,bool removeAsh = false)
        {

            try
            {

                var assembly = Assembly.GetExecutingAssembly();
                TWIdentity appId = TWIdentity.CreateFromAssembly(DataGroups.Image, Assembly.GetExecutingAssembly());
                Log.Info(assembly);

                // 初始化 TWAIN 会话
                session = new TwainSession(appId);
                //var scannerName = "";
                // 绑定事件
                session.TransferReady += Session_TransferReady;
                session.DataTransferred += Session_DataTransferred;
                session.TransferCanceled += Session_TransferCanceled;
                session.SourceDisabled += Session_SourceDisabled;
                session.TransferError += Session_TransferError;
                session.StopOnTransferError = false;

                session.Open();

                // 选择扫描仪

                foreach (var item in session)
                {
                    Console.WriteLine($"Name:{item.Name} Id{item.Id}");
                }
                if (string.IsNullOrEmpty(scannerName))
                {
                    myDS = session.FirstOrDefault();
                }
                else
                {
                    myDS = session.FirstOrDefault(x => x.Name == scannerName);
                }

                if (myDS == null)
                {
                    SendScannerFail(ScanErrorCodes.SE1001);
                    return false;
                }
                // 打开数据源
                myDS.Open();
                //设置扫描参数
                PixelType myValue = PixelType.RGB;
                if (myDS.Capabilities.ICapPixelType.CanSet &&
                    myDS.Capabilities.ICapPixelType.GetValues().Contains(myValue))
                {
                    myDS.Capabilities.ICapPixelType.SetValue(myValue);
                }
                if (isA3)
                {
                    // 使用英寸为单位设置 A3 大小的扫描区域
                    var layout = new TWImageLayout
                    {
                        Frame = new TWFrame
                        {
                            Left = 0,
                            Top = 0,
                            Right = 11.69f,
                            Bottom = 16.54f
                        }
                    };

                    var rc = myDS.DGImage.ImageLayout.Set(layout);

                    if (rc == ReturnCode.Success)
                    {
                        Log.Info("设置 A3 扫描区域成功");
                    }
                    else
                    {
                        Log.Error("设置 A3 扫描区域失败");
                    }
                }

                if (enabled)
                {
                    // 2. 启用自动进纸（可选）
                    if (myDS.Capabilities.CapFeederEnabled.IsSupported)
                    {
                        Console.WriteLine("支持进纸器");
                        // 2. 启用进纸器模式
                        myDS.Capabilities.CapFeederEnabled.SetValue(BoolType.True);
                    }
                    // 3. 启用自动进纸（可选）
                    if (myDS.Capabilities.CapAutoFeed.IsSupported)
                    {
                        myDS.Capabilities.CapAutoFeed.SetValue(BoolType.False);
                    }
                    if (myDS.Capabilities.CapFeederLoaded.IsSupported)
                    {
                        var isPaperLoaded = myDS.Capabilities.CapFeederLoaded.GetValues();
                        bool hasPaper = isPaperLoaded.Contains(BoolType.True);

                        if (!hasPaper)
                        {
                            Console.WriteLine("ADF 没有纸，无法扫描！");
                            SendScannerFail(ScanErrorCodes.SE1003);
                            SourceDisabled();
                            return false;
                        }
                    }
                }
                else
                {
                    //以文件传输
                    if (myDS.Capabilities.ICapXferMech.IsSupported)
                    {
                        myDS.Capabilities.ICapXferMech.SetValue(XferMech.File);
                    }

                    if (myDS.Capabilities.CapFeederEnabled.IsSupported)
                    {
                        myDS.Capabilities.CapFeederEnabled.SetValue(BoolType.False); // 关闭ADF
                    }
                }


                if (myDS.Capabilities.CapAutoScan.IsSupported)
                {
                    myDS.Capabilities.CapAutoScan.SetValue(BoolType.True); // 自动扫描
                }

                if (int.TryParse(resolution, out var result))
                {
                    // 分辨率
                    if (myDS.Capabilities.ICapXResolution.IsSupported)
                    {
                        myDS.Capabilities.ICapXResolution.SetValue(result); // 设置 X 方向分辨率为 300 DPI
                    }

                    if (myDS.Capabilities.ICapYResolution.IsSupported)
                    {
                        myDS.Capabilities.ICapYResolution.SetValue(result); // 设置 Y 方向分辨率为 300 DPI
                    }
                }
                // 使用压缩格式（如JPEG）
                if (myDS.Capabilities.ICapImageFileFormat.IsSupported)
                {
                    myDS.Capabilities.ICapImageFileFormat.SetValue(FileFormat.Jfif);
                }
                // 禁用不必要的图像增强功能
                if (myDS.Capabilities.ICapAutoBright.IsSupported)
                {

                    myDS.Capabilities.ICapAutoBright.SetValue(BoolType.False);
                }


                // 启用扫描（无UI模式）
                SourceEnableMode mode = SourceEnableMode.NoUI;
                Console.WriteLine($"{myDS.Name}开始扫描");
                var code = myDS.Enable(mode, false, IntPtr.Zero);

                Console.WriteLine($"code{code}");
                if (code == ReturnCode.Success)
                {
                    return true;
                }
                else
                {
                    SourceDisabled();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                SendScannerFail(ex.Message);
                return false;
            }
        }

        private void Session_TransferError(object sender, TransferErrorEventArgs e)
        {
            Console.WriteLine($"异常 Session_TransferError{e.Exception.Message}");
            SendScannerFail($"Session_TransferError{e.Exception.Message}");
        }

        private void Session_SourceDisabled(object sender, EventArgs e)
        {
            SourceDisabled();
            SendScannerEnd();
        }


        public static void HandleReturnCode(ReturnCode returnCode)
        {
            switch (returnCode)
            {
                case ReturnCode.Success:
                    Console.WriteLine("✅ 操作成功！");
                    break;

                case ReturnCode.Failure:
                    Console.WriteLine("❌ 操作失败，请检查扫描仪或驱动程序！");
                    break;

                case ReturnCode.CheckStatus:
                    Console.WriteLine("⚠ 需要检查设备状态，可能正在处理中...");
                    break;

                case ReturnCode.Cancel:
                    Console.WriteLine("🚫 用户取消了扫描！");
                    break;

                case ReturnCode.DSEvent:
                    Console.WriteLine("📢 事件已被数据源（DS）处理！");
                    break;

                case ReturnCode.NotDSEvent:
                    Console.WriteLine("🔄 事件未被数据源处理，可能需要应用程序处理！");
                    break;

                case ReturnCode.XferDone:
                    Console.WriteLine("📂 传输完成，扫描数据已就绪！");
                    break;

                case ReturnCode.EndOfList:
                    Console.WriteLine("📌 已到达可用选项的末尾！");
                    break;

                case ReturnCode.InfoNotSupported:
                    Console.WriteLine("🚫 设备不支持该功能！");
                    break;

                case ReturnCode.DataNotAvailable:
                    Console.WriteLine("⚠ 数据不可用，请检查设备或重试！");
                    break;

                case ReturnCode.Busy:
                    Console.WriteLine("⏳ 设备正忙，请稍后重试！");
                    break;

                case ReturnCode.ScannerLocked:
                    Console.WriteLine("🔒 设备已锁定，请检查是否被占用！");
                    break;

                default:
                    Console.WriteLine($"❓ 未知错误码：{returnCode}");
                    break;
            }
        }

        private void SourceDisabled()
        {
            myDS?.Close();
            session?.Close();
            Console.WriteLine("关闭数据源");
        }

        public Task<bool> StopConsoleScan()
        {
            tokenSource.Cancel();
            Console.WriteLine("扫描任务取消");
            return Task.FromResult(true);
        }



        private void Session_TransferCanceled(object sender, TransferCanceledEventArgs e)
        {
            Console.WriteLine($"Session_TransferCanceled{e} 任务备取消");
        }

        private void Session_DataTransferred(object sender, DataTransferredEventArgs e)
        {
            GenerateThumbnail(e);
        }


        void GenerateThumbnail(DataTransferredEventArgs e)
        {
            string savePath = null;
            switch (e.TransferType)
            {
                case XferMech.Native:
                    {
                        try
                        {
                            //生成唯一文件名（避免时间戳重复）
                            savePath = Path.Combine(filepath, $"Scan_{Guid.NewGuid():N}.jpg");


                            // 加载图像并验证格式
                            using (var image = Image.FromStream(e.GetNativeImageStream()))
                            {
                                // 获取JPEG编码器
                                var jpegEncoder = GetEncoder(ImageFormat.Jpeg);
                                if (jpegEncoder == null)
                                {
                                    Console.WriteLine("JPEG编码器未找到");
                                    SendScannerFail(ScanErrorCodes.SE1019);
                                    return;
                                }
                                // 配置编码参数
                                var encoderParams = new EncoderParameters(1);
                                encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, 90L);

                                // 保存图像
                                image.Save(savePath, jpegEncoder, encoderParams);
                            }
                            Console.WriteLine($"扫描文件已保存至：{savePath}");
                            SendScanFileEnd(savePath);
                        }
                        catch (OutOfMemoryException ex)
                        {
                            Console.WriteLine($"内存不足，无法处理图像: {ex.Message}");
                            SendScannerFail(ScanErrorCodes.SE1020, ex.Message);
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"无效的图像数据格式: {ex.Message}");
                            SendScannerFail(ScanErrorCodes.SE1021, ex.Message);
                        }
                        catch (NotSupportedException ex)
                        {
                            Console.WriteLine($"不支持的图像格式: {ex.Message}");
                            SendScannerFail(ScanErrorCodes.SE1022, ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"扫描文件保存失败: {ex.GetType().Name} - {ex.Message}");
                            SendScannerFail(ScanErrorCodes.SE1023, $"{ex.GetType().Name} - {ex.Message}");
                        }
                        finally
                        {
                            // 清理无效文件
                            if (savePath != null && (File.Exists(savePath) && new System.IO.FileInfo(savePath).Length == 0))
                            {
                                File.Delete(savePath);
                            }
                        }
                        break;
                    }
                case XferMech.File:
                    try
                    {
                        // 组合目标文件完整路径
                        savePath = Path.Combine(filepath, $"{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(e.FileDataPath)}");
                        Log.Info($"扫描文件路径{e.FileDataPath}-->{savePath}");
                        Console.WriteLine($"扫描文件路径{e.FileDataPath}-->{savePath}");
                        using (var source = new FileStream(e.FileDataPath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.SequentialScan))
                        using (var dest = new FileStream(savePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.SequentialScan))
                        {
                            source.CopyTo(dest);
                        }

                        // 检查文件是否复制成功
                        if (File.Exists(savePath))
                        {
                            SendScanFileEnd(savePath); // 发送成功消息
                        }
                        else
                        {
                            SendScannerFail(ScanErrorCodes.SE1024);
                        }
                    }
                    catch (Exception ex)
                    {
                        // 捕获异常并发送失败消息
                        SendScannerFail(ScanErrorCodes.SE1025, ex.Message);
                        Console.WriteLine($"文件复制失败：{ex.Message}");
                    }

                    break;
                case XferMech.Memory:
                    // TODO: build current image from multiple data-xferred event
                    break;
            }

        }


        // 获取图像编码器
        private static ImageCodecInfo GetEncoder(ImageFormat format)
        {
            return ImageCodecInfo.GetImageEncoders()
                .FirstOrDefault(codec => codec.FormatID == format.Guid);
        }
        private void Session_TransferReady(object sender, TransferReadyEventArgs e)
        {
            Console.WriteLine($"Session_TransferReady{e}");
        }


        private void SendScannerEnd()
        {
            if (!token.IsCancellationRequested)
            {
                ScannerEnd?.Invoke(this, EventArgs.Empty);
                Console.WriteLine($"扫描完成");
            }
        }

        private void SendScannerFail(string errMessage, params string[] param)
        {
            if (!token.IsCancellationRequested)
            {
                ScannerFail?.Invoke(this, new ScannerFailEventArgs(errMessage) { Param = param });
                Console.WriteLine($"扫描失败{errMessage}");
            }
        }

        private void SendScanFileEnd(string fileName)
        {
            if (!token.IsCancellationRequested)
            {
                ScanFileEnd?.Invoke(this, new ScanEventArgs(fileName));
                Console.WriteLine($"文件扫描完毕:{fileName}");
            }

        }
    }
}
