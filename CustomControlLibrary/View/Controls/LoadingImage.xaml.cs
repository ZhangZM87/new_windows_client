using HandyControl.Controls;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CustomControlLibrary.View.Controls;

/// <summary>
///     LoadingImage.xaml 的交互逻辑
/// </summary>
public partial class LoadingImage : UserControl
{


    // 定义 IsFunctionPanelEnabled 依赖属性
    public static readonly DependencyProperty IsFunctionPanelEnabledProperty =
        DependencyProperty.Register(
            nameof(IsFunctionPanelEnabled),
            typeof(bool),
            typeof(LoadingImage),
            new PropertyMetadata(false));


    // 定义 IsFunctionPanelEnabled 依赖属性
    public static readonly DependencyProperty StretchProperty =
        DependencyProperty.Register(
            nameof(Stretch),
            typeof(Stretch),
            typeof(LoadingImage),
            new PropertyMetadata(Stretch.Uniform));

    public Stretch Stretch
    {
        get => (Stretch)GetValue(StretchProperty);
        set => SetValue(StretchProperty, value);
    }


    // 提供 IsFunctionPanelEnabled 的属性
    /// <summary>
    /// 是否启用功能面板
    /// </summary>
    public bool IsFunctionPanelEnabled
    {
        get => (bool)GetValue(IsFunctionPanelEnabledProperty);
        set => SetValue(IsFunctionPanelEnabledProperty, value);
    }

    public static readonly DependencyProperty RefreshCommandProperty =
        DependencyProperty.Register(
            nameof(RefreshCommand),
            typeof(ICommand),
            typeof(LoadingImage),
            new PropertyMetadata(null));

    public ICommand RefreshCommand
    {
        get => (ICommand)GetValue(RefreshCommandProperty);
        set => SetValue(RefreshCommandProperty, value);
    }


    public static readonly DependencyProperty ImagePathProperty = DependencyProperty.Register(
        nameof(ImagePath), typeof(string), typeof(LoadingImage),
        new PropertyMetadata(default(string), OnImagePathChanged));

    private static void OnImagePathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (LoadingImage)d;
        var newPath = e.NewValue as string;
        if (!string.IsNullOrEmpty(newPath))
        {
            control.LoadImage(newPath);
        }
    }



    public string ImagePath
    {
        get => (string)GetValue(ImagePathProperty);
        set => SetValue(ImagePathProperty, value);
    }

    public LoadingImage()
    {
        InitializeComponent();
    }

    private void LoadImage(string imagePath)
    {
        this.Dispatcher.Invoke(() =>
        {
            try
            {
                if (string.IsNullOrEmpty(imagePath))
                {
                    LoadFailedImage();
                    return;
                }
                LoadingCircle.Visibility = Visibility.Visible;
                // 创建 BitmapImage
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.DownloadCompleted += Bitmap_DownloadCompleted;
                var uri = new Uri(imagePath, UriKind.RelativeOrAbsolute);
                bitmap.UriSource = uri;


                // 判断是否是网络图像
                bool isNetworkImage = uri.IsAbsoluteUri && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

                bitmap.DownloadFailed += Bitmap_DownloadFailed;
                bitmap.CacheOption = BitmapCacheOption.OnLoad; // 确保立即加载图像
                bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                bitmap.EndInit();
                MyImage.Source = bitmap;
                if (!isNetworkImage)
                {
                    LoadingCircle.Visibility = Visibility.Collapsed;
                    MyImage.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex) { LoadFailedImage(); }

        });


    }

    private void LoadFailedImage()
    {
        var uri = new Uri("pack://application:,,,/CustomControlLibrary;component/Resources/Images/ImageNotFound.jpg");
        var bitmap = new BitmapImage(uri);
        MyImage.Source = bitmap;
    }
    private void Bitmap_DownloadFailed(object sender, ExceptionEventArgs e)
    {
        LoadFailedImage();
    }

    private void Bitmap_DownloadCompleted(object sender, EventArgs e)
    {
        this.Dispatcher.Invoke(() =>
        {
            LoadingCircle.Visibility = Visibility.Collapsed;
            MyImage.Visibility = Visibility.Visible;
        });


    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        if (RefreshCommand is not null)
        {
            return;
        }
        LoadImage(ImagePath);
    }
}