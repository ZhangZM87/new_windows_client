using AForge.Video.DirectShow;
using Autofac;
using CustomControlLibrary.Extend;
using CustomControlLibrary.Library;
using HandyControl.Controls;
using log4net;
using NamedPipe;
using PrinterScan.Config;
using PrinterScan.ViewModel;
using NamedPipe.Messages;
using System;
using System.Drawing;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
namespace PrinterScan.Views
{
    /// <summary>
    /// FaceRecognitionControl.xaml 的交互逻辑
    /// </summary>

    public partial class FaceRecognitionControl : UserControl
    {
        private VideoCaptureDevice _videoDevice;
        private FilterInfoCollection _videoDevices;
        private readonly FaceRecognitionControlViewModel _viewModel = App.Container.Resolve<FaceRecognitionControlViewModel>();
        private int _frameCounter = 0;
        private int _frameRate = 60; // 每60帧进行一次人脸检测
        private readonly Pen _pen = new Pen(Color.FromArgb(96, 205, 255), 4); // 蓝色框
        private static readonly ILog Log = LogManager.GetLogger(typeof(FaceRecognitionControl));
        //private RotateFlipType pType = RotateFlipType.RotateNoneFlipX;
        //private static readonly ILog Log = LogManager.GetLogger(typeof(FaceRecognitionControl));

        public event Action<string> FaceDetectedEvent;

        private static readonly DependencyProperty DependencyFaceRecognitionEnable =
            DependencyProperty.Register(
                nameof(FaceRecognitionEnable),
                typeof(bool),
                typeof(FaceRecognitionControl),
                new PropertyMetadata(false, OnFaceRecognitionEnableChanged)
            );

        private static void OnFaceRecognitionEnableChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e
        )
        {
            var control = (FaceRecognitionControl)d; // 获取到当前控件实例
            bool newValue = (bool)e.NewValue; // 获取新值

            // 在这里处理值变化时的逻辑
            // 例如，如果值为 true，启动人脸识别
            if (newValue)
            {
                control.CanFaceRecognitionEnable = true;
            }
            else
            {
                control.CanFaceRecognitionEnable = false;
            }
        }

        /// <summary>
        /// 人脸识别启用
        /// </summary>
        public bool FaceRecognitionEnable
        {
            get => (bool)GetValue(DependencyFaceRecognitionEnable);
            set => SetValue(DependencyFaceRecognitionEnable, value);
        }

        /// <summary>
        /// 是否能够人脸识别
        /// </summary>
        public bool CanFaceRecognitionEnable { get; set; }

        public FaceRecognitionControl()
        {
            InitializeComponent();
            this.DataContext = _viewModel;
            Init();
        }

        public string ImagePath
        {
            get => (string)GetValue(ImagePathProperty);
            set => SetValue(ImagePathProperty, value);
        }

        public static readonly DependencyProperty ImagePathProperty = DependencyProperty.Register(
            nameof(ImagePath),
            typeof(string),
            typeof(FaceRecognitionControl),
            new PropertyMetadata(string.Empty)
        );

        /// <summary>
        /// 画面水平翻转(水平镜像)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="image"></param>
        private void VideoSourcePlayer_NewFrame(object sender, ref Bitmap image)
        {
            if (image == null)
                return;

            // 实时按角度绘制
            //image.RotateFlip(pType);

            if (!CanFaceRecognitionEnable)
            {
                return;
            }

            if (++_frameCounter % _frameRate == 0)
            {
                _frameCounter = 0;
                var copy = (Bitmap)image.Clone();

                ThreadPool.QueueUserWorkItem(
                    (_) =>
                    {
                        var mapName = Guid.NewGuid().ToString();
                        FaceRecognitionControlViewModel.WriteBitmapToMemoryMappedFile(mapName, copy);
                        PipeClientConfig.Client?.SendMessage(PipeNames.PrinterScan, new FaceDetectionMessage() { MapName = mapName });
                        copy?.Dispose(); // 确保在处理完成后释放 Bitmap
                    }
                );
            }

            if (_viewModel.Rectangles == null)
                return;

            if (_viewModel.Rectangles.Length <= 0) return;
            var base64 = image.ToBase64(System.Drawing.Imaging.ImageFormat.Jpeg);
            FaceDetectedEvent?.Invoke(base64);
            using Graphics g = Graphics.FromImage(image);
            foreach (var rect in _viewModel.Rectangles)
            {
                g.DrawRectangle(_pen, rect.Left, rect.Top, rect.Width, rect.Height);
            }
        }


        public void Init()
        {
            CanFaceRecognitionEnable = FaceRecognitionEnable;
            _videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            // 如果设备可用，初始化第一个设备
            if (_videoDevices.Count > 0)
            {
                //摄像头
                _videoDevice = new VideoCaptureDevice(_videoDevices[0].MonikerString);
                _videoDevice.VideoResolution = _videoDevice.VideoCapabilities[0]; //设置分辨率  不设置此属性，程序会崩
                _frameRate = _videoDevice.VideoResolution.AverageFrameRate / 2;
                videoSourcePlayer.VideoSource = _videoDevice;
                videoSourcePlayer.NewFrame += VideoSourcePlayer_NewFrame;
            }
        }

        public bool Start()
        {
            bool isStarted = false; // 用于记录启动状态

            this.Dispatcher.Invoke(() =>
            {
                try
                {
                    // 检查视频设备是否可用
                    if (_videoDevice == null)
                    {
                        Growl.Warning(LangHelper.GetLocalizedString("NoCameraDevice"));
                        this.Visibility = Visibility.Collapsed;
                        return;
                    }

                    // 设置控件可见
                    this.Visibility = Visibility.Visible;

                    // 检查 VideoSourcePlayer 的运行状态
                    if (videoSourcePlayer is { IsRunning: false })
                    {
                        // 启动视频流
                        videoSourcePlayer.Start();
                    }

                    // 判断是否成功启动
                    if (videoSourcePlayer is { IsRunning: true })
                    {
                        isStarted = true;
                    }
                }
                catch (Exception ex)
                {
                    // 处理异常并记录失败信息
                    Growl.Error($"{LangHelper.GetLocalizedString("CameraDeviceError")}: {ex.Message}");
                    isStarted = false;
                }
            });

            return isStarted;
        }

        public void Stop()
        {

            this.Dispatcher.Invoke(() =>
            {
                this.Visibility = Visibility.Collapsed;
                if (videoSourcePlayer != null && videoSourcePlayer.IsRunning)
                {
                    videoSourcePlayer.Stop();
                }
                _viewModel.Close();
            });
        }


        // 停止摄像头
        private void Window_Closed(object sender, EventArgs e)
        {
            if (videoSourcePlayer != null && videoSourcePlayer.IsRunning)
            {
                videoSourcePlayer.Stop();
            }
            _viewModel.Close();
        }

    }
}
