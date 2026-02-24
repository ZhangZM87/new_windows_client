using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CustomControlLibrary.ViewModel;
using XamlAnimatedGif;

namespace CustomControlLibrary.View.Controls;

/// <summary>
///     加载gif 动态图
///     LoadingGifImageControl.xaml 的交互逻辑
/// </summary>
public partial class LoadingGifImageControl : UserControl
{
    private readonly LoadingGifImageControlViewModel viewModel;

    public LoadingGifImageControl(string imagePath)
    {
        InitializeComponent();
        viewModel = new LoadingGifImageControlViewModel(imagePath);
        DataContext = viewModel;
        viewModel.IsLoading = true;
    }

    /// <summary>
    ///     图片加载完成
    /// </summary>
    public event EventHandler ImageLoaded;

    public void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var uri = new Uri(viewModel.ImagePath);
            _ = Dispatcher.InvokeAsync(() =>
            {
                AnimationBehavior.AddLoadedHandler(gifImage, async (s, e) =>
                {
                    await Task.Delay(1000);
                    viewModel.IsLoading = false; // 隐藏加载状态
                    //暂时停顿一秒，刚开始加载有一段时间是空白
                    ImageLoaded?.Invoke(this, EventArgs.Empty);
                });
                // 设置 GIF 源文件
                AnimationBehavior.SetSourceUri(gifImage, uri);
            });
        }
        catch
        {
            //    // 处理无效的 ImagePath
            //    throw new ArgumentException("无效的gif图片");
        }
    }
}