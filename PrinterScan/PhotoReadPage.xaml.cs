using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using CustomControlLibrary.Library;
using HandyControl.Controls;
using log4net;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterCommon.Statics;
using PrinterScan.Library;
using PrinterScan.Properties;
using PrinterUtility.Library;
using PrinterUtility.Util;
using Brushes = System.Drawing.Brushes;
using DrawingImage = PrinterScan.Library.DrawingImage;
using Image = System.Drawing.Image;

namespace PrinterScan;

/// <summary>
///     PhotoUploadWindow.xaml 的交互逻辑
/// </summary>
public partial class PhotoReadPage : Page
{
    private readonly ILog log = LogManager.GetLogger(typeof(PhotoReadPage));
    private readonly CancellationTokenSource cancellationTokenSource = new();
    private bool isReading;
    private readonly MediaPlayer mediaPlayer = new();

    private CancellationToken token;
    //public event EventHandler GoHome;

    public PhotoReadPage()
    {
        InitializeComponent();
        InitializeCountdownTimer();
        token = cancellationTokenSource.Token;
        GlobalVariables.GlobalStringList.Clear();
    }

    public event EventHandler GoReadResultPage;

    private void Page_Unloaded(object sender, RoutedEventArgs e)
    {
        CloseMedia();
        isReading = false;
    }

    private void Page_Loaded(object sender, RoutedEventArgs e)
    {
        if (NavigationService != null)
            NavigationService.Navigating += (sender, e) =>
            {
                // 判断是否正在离开当前页面
                if (e.NavigationMode == NavigationMode.Back)
                {
                    cancellationTokenSource.Cancel();
                    CountdownTimer.Instance.ResetTime();
                }
            };
    }

    public async void Init()
    {
        mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceRecognizing")));
        mediaPlayer.Volume = 1f;
        mediaPlayer.Play();
        isReading = true;
        await Task.Run(StartListening);
    }

    private async Task StartListening()
    {
        while (isReading)
        {
            await ReadCardNo();
            await Task.Delay(5000);
            //GC.Collect();
        }
    }

    private async Task ReadCardNo()
    {
        try
        {
            // 第一次检查任务取消
            token.ThrowIfCancellationRequested();

            // 读取身份证信息
            var card = ReadCard.ReadCardNo(false);

            // 文件路径处理
            var fileDir = DrawingImage.GetFileDir();


            // 获取身份证正反面图片并保存
            var frontId = await GetAndSaveCardImageAsync(card, 0, fileDir);
            if (string.IsNullOrEmpty(frontId)) return;

            var backId = await GetAndSaveCardImageAsync(card, 1, fileDir);
            if (string.IsNullOrEmpty(backId)) return;

            isReading = false;
            var newFileName = DrawingImage.GetFilePath();

            // 背景图片路径
            var id_card_background = Path.GetFullPath("Resource/image/id_card_background.png");

            // 合成身份证图像并添加阴影
            ImageUtil.AddShadowAndCombineOnA4(frontId, backId, id_card_background, newFileName, 1000);

            // 第二次检查任务取消
            token.ThrowIfCancellationRequested();

            // 读取身份证附加图像并保存
            var id = await GetAndSaveCardImageAsync(card, 3, fileDir);
            if (string.IsNullOrEmpty(id)) return;

            // 上传文件
            await UploadFile(id, newFileName);
        }
        catch (OperationCanceledException)
        {
            log.Info("身份证复印任务已取消");
            // 可以在这里处理取消操作后的清理工作
        }
        catch (Exception ex)
        {
            log.Error("ReadCardNo", ex);
            GoFailReadCard();
        }
    }

    private async Task<string> GetAndSaveCardImageAsync(CardInfoStruct card, int side, string fileDir)
    {
        try
        {
            var now = DateTimeOffset.UtcNow;
            // 检查任务取消
            token.ThrowIfCancellationRequested();

            var sfzImage = new byte[200 * 1024];
            var outSfzLen = 1024 * 200;

            if (!ReadCard.GetIdBmpImage(card, sfzImage, side, ref outSfzLen)) return null;

            var filePath = Path.Combine(fileDir, now.ToUnixTimeMilliseconds() + ".bmp");
            await FileUtil.SaveByteToFileAsync(filePath, sfzImage, outSfzLen);

            return filePath;
        }
        catch (OperationCanceledException)
        {
            throw; // 继续抛出取消异常
        }
        catch (Exception ex)
        {
            log.Error($"Error saving card image for side {side}", ex);
            return null;
        }
    }

    private void GoFailReadCard()
    {
        isReading = false;
        Dispatcher.Invoke(() =>
        {
            mediaPlayer.Open(new Uri(LangHelper.GetLocalizedString("VoiceReaderFail")));
            mediaPlayer.Volume = 1f;
            mediaPlayer.Play();
        });
    }

    private async Task UploadFile(string filename, string filepath)
    {
        if (filepath == null)
        {
            GoFailReadCard();
            return;
        }

        GlobalFilePages.FilePages = new List<FilePage>();
        var url = $"/{Properties.Settings.Default.API_Route}/windows/uploadImage";
        var deviceId = Settings.Default.DeviceId;
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "device_id", deviceId }
            };
            var result = await CurlClient.UploadAsync<ResultVo<FilePage>>(url, filepath, postData);
            if (result?.code == 200)
            {
                var filePage = result.data;
                log.Info(filePage.Id);
                filePage.OldPath = filename;
                GlobalFilePages.FilePages.Add(filePage);
                Dispatcher.Invoke(() =>
                {
                    token.ThrowIfCancellationRequested();
                    GoReadResultPage?.Invoke(this, new EventArgs());
                });
            }
            else
            {
                Growl.Info(LangHelper.GetLocalizedString("FileUploadFailed"));
                log.Warn("UploadFile,");
            }
        }
        catch (Exception ex)
        {
            log.Error("UploadFile", ex);
        }
    }

    public string CreateA4Composition(string file, float w, float h)
    {
        try
        {
            var canvasWidth = (int)(210 * 180 / 25.4); // A4 宽度
            var canvasHeight = (int)(297 * 180 / 25.4); // A4 高度
            using (var resultBitmap = new Bitmap(canvasWidth, canvasHeight))
            {
                using (var g = Graphics.FromImage(resultBitmap))
                {
                    g.FillRectangle(Brushes.White, 0, 0, canvasWidth, canvasHeight);
                    DrawImage(g, file, w, h, (canvasWidth - (int)(w * 180 / 25.4)) / 2,
                        (canvasHeight - (int)(h * 180 / 25.4)) / 2);
                }

                var filepath = DrawingImage.GetFilePath();
                resultBitmap.Save(filepath, ImageFormat.Png);
                return filepath;
            }
        }
        catch (Exception ex)
        {
            log.Error("CreateA4Composition", ex);
            return "";
        }
    }

    private static void DrawImage(Graphics g, string imagePath, float width, float height, int x, int y)
    {
        // 以实际大小绘制图片
        var image = Image.FromFile(imagePath);
        g.DrawImage(image, x, y, width * 180 / 25.4f, height * 180 / 25.4f);
    }

    private void CloseMedia()
    {
        mediaPlayer.Stop();
        mediaPlayer.Close();
    }

    private void InitializeCountdownTimer()
    {
        //CountdownTimer.Instance.CountdownFinished += CountdownTimer_CountdownFinished;
        isReading = false;
        CountdownTimer.Instance.ResetTime(20);
    }

    private void GoPrint(object sender, EventArgs e)
    {
    }
}