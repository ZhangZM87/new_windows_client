using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using CustomControlLibrary.ViewModel;

namespace CustomControlLibrary.View;

/// <summary>
///     PreviewImageModule.xaml 的交互逻辑
/// </summary>
public partial class PreviewImageModule : UserControl
{
    public delegate void CloseEventHandler(object sender, MouseButtonEventArgs e);

    public delegate void PreviewEventHandler(object sender, MouseButtonEventArgs e);

    public PreviewImageModule(string tagPath)
    {
        InitializeComponent();
        DataContext = new PreviewImageModuleViewModel(tagPath);
    }

    /// <summary>
    ///     关闭
    /// </summary>
    public event CloseEventHandler CloseEvent;

    /// <summary>
    ///     预览
    /// </summary>
    public event PreviewEventHandler PreviewEvent;


    public async Task InitImage()
    {
        await Dispatcher.InvokeAsync(() =>
        {
            if (DataContext is not PreviewImageModuleViewModel vm) return;
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(vm.TagPath, UriKind.Absolute);
            bitmap.DecodePixelWidth = 160;  // 设置缩略图宽度
            bitmap.DecodePixelHeight = 215; // 设置缩略图高度
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreColorProfile; 
            bitmap.EndInit();
            bitmap.Freeze(); // 使其跨线程可访问，也能稍微减少资源占用
            ThumbnailImage.Source = bitmap;
            vm.Loading = false;
        });
    }

    private void ThumbnailImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        PreviewEvent?.Invoke(DeleteButton, e);
    }
    private void DeleteButton_OnClick(object sender, RoutedEventArgs e)
    {
        CloseEvent?.Invoke(ThumbnailImage, null);
    }
}