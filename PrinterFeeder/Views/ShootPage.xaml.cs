using AForge.Video.DirectShow;
using CustomControlLibrary.Service;
using CustomControlLibrary.View.Dialogs;
using CustomControlLibrary.View.Windows;
using HandyControl.Controls;
using PrinterFeeder.ViewModel;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace PrinterFedder.View.Pages
{
    /// <summary>
    /// Shoot.xaml 的交互逻辑
    /// </summary>
    [PrinterCommon.Attributes.Components]
    public partial class ShootPage : Page
    {
        private VideoCaptureDevice _videoDevice;
        private FilterInfoCollection _videoDevices;
        private ShootPageViewModel viewModel = new ShootPageViewModel(new WindowDialogService(),new ConfirmImageWindow());
        public ShootPage()
        {
            InitializeComponent();
            this.DataContext = viewModel;
            Init();
        }

        private void Init()
        {
            _videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (_videoDevices.Count > 0)
            {
                //摄像头
                _videoDevice = new VideoCaptureDevice(_videoDevices[0].MonikerString);
                _videoDevice.VideoResolution = _videoDevice.VideoCapabilities[0]; //设置分辨率  不设置此属性，程序会崩
                //_frameRate = _videoDevice.VideoResolution.AverageFrameRate / 2;
                videoSourcePlayer.VideoSource = _videoDevice;
            }
            else
            {
                Growl.Warning("无可用摄像头");
            }
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                if (videoSourcePlayer.IsRunning)
                {
                    //System.Windows.Media.Imaging
                    BitmapSource bitmapSource = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                                    videoSourcePlayer.GetCurrentVideoFrame().GetHbitmap(),
                                    IntPtr.Zero,
                                     Int32Rect.Empty,//System.Drawing.Imaging;
                                    BitmapSizeOptions.FromEmptyOptions());
                    PngBitmapEncoder pE = new PngBitmapEncoder();
                    pE.Frames.Add(BitmapFrame.Create(bitmapSource));
                    string picName = PrinterFeeder.Library.DrawingImage.GetImageFileName();
                    using Stream stream = File.Create(picName);
                    pE.Save(stream);
                    stream.Close();
                    viewModel.AddItem(picName);
                }
                else
                {
                    Growl.Warning("摄像头未在运行");
                }
            }
            catch (Exception ex)
            {
                Growl.Warning("摄像头异常：" + ex.Message);
            }

        }

        // 停止摄像头
        private void Window_Closed(object sender, EventArgs e)
        {
            if (videoSourcePlayer != null && videoSourcePlayer.IsRunning)
            {
                videoSourcePlayer.Stop();
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (videoSourcePlayer != null && !videoSourcePlayer.IsRunning)
            {
                videoSourcePlayer.Start();
            }
        }

        private void ThumbnailImage_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is Image image)
            {
                var imagePath = image.Tag.ToString();
                var dialog = new ImagePreviewDialog();
                dialog.ShowConfirmation(imagePath);
            }
        }
    }
}
