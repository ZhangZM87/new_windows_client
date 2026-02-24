using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using log4net;
using PrinterUtility.Http;

namespace PrinterScan.Models;

internal class CarouselsView : IDisposable
{
    private static readonly ILog _log = LogManager.GetLogger(typeof(CarouselsView));

    public CarouselsView(List<string> carousels)
    {
        Images = new ObservableCollection<string>();
        // 在这里添加图片路径到 Images 集合
        foreach (var imagePath in carousels) Images.Add(imagePath);
    }

    public ObservableCollection<string> Images { get; set; }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public static async Task<string> DownloadAndSaveImageAsync(string imageUrl)
    {
        var filePath = GetFilePath(imageUrl);
        try
        {
            if (await FlurlClient.ExistAsync(imageUrl, filePath)) return filePath;
            var downloader = new DownloaderManager();
            if (await downloader.DownloadFileAsync(imageUrl, filePath))
            {
                return filePath;
            } 
            
        }
        catch (Exception ex)
        {
            //MessageBox.Show($"下载图片时出错：{ex.Message}");
            _log.Error($"下载图片时出错：{ex.Message}");
        }

        return imageUrl;
    }

    private static Bitmap ResizeImage(BitmapImage image, int width, int height)
    {
        using (var ms = new MemoryStream())
        {
            BitmapEncoder encoder = new BmpBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(image));
            encoder.Save(ms);
            var img = Image.FromStream(ms);
            return new Bitmap(img, new Size(width, height));
        }
    }

    public static string GetFilePath(string fileUrl)
    {
        var baseDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory);
        var rootFolder = Path.Combine(Path.GetDirectoryName(baseDirectory), "Downloads");
        var todayFolder = Path.Combine(rootFolder, "Static");
        if (!Directory.Exists(todayFolder)) Directory.CreateDirectory(todayFolder);
        var filename = Path.GetFileName(fileUrl);
        return Path.Combine(todayFolder, filename);
    }

    ~CarouselsView()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose();
    }
}