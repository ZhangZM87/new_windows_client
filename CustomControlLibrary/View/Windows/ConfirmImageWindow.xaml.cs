using CustomControlLibrary.Service;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CustomControlLibrary.View.Windows;

/// <summary>
/// ConfirmPopup.xaml 的交互逻辑
/// </summary>
public partial class ConfirmImageWindow : System.Windows.Window, IDialogService
{
    public bool Result { get; private set; }

    public ConfirmImageWindow()
    {
        InitializeComponent();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        Result = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Result = false;
        Close();
    }

    public bool ShowConfirmation(string message)
    {
        // 获取父窗口
        var owner = Application.Current.Windows
             .OfType<System.Windows.Window>()
             .FirstOrDefault(w => w.IsActive);

        if (owner == null)
        {
            // 没有父窗口，直接居中显示
            var dlg = new ConfirmImageWindow()
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            dlg.ShowDialog();
            return dlg.Result;
        }

        // 找到父窗口的 ContentPanel（必须是 Panel）
        if (owner.Content is not Panel panel)
            throw new InvalidOperationException("父窗口 Content 不是 Panel，无法添加遮罩");

        // 创建遮罩
        var overlay = new Grid
        {
            Background = new SolidColorBrush(Color.FromArgb(120, 0, 0, 0)), // 半透明黑
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch
        };

        // 将遮罩添加到父窗口
        panel.Children.Add(overlay);

        // 创建 ConfirmWindow
        var dlgWindow = new ConfirmImageWindow()
        {
            Owner = owner,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Topmost = true,
        };
        var bitmapImage = new BitmapImage();
        bitmapImage.BeginInit();
        bitmapImage.UriSource = new Uri(message);
        bitmapImage.EndInit();
        dlgWindow.PreviewImage.Source = bitmapImage;
        // 确保弹窗关闭后移除遮罩
        dlgWindow.Closed += (s, e) =>
        {
            panel.Children.Remove(overlay);
        };
        dlgWindow.ShowDialog();

        return dlgWindow.Result;
    }
}
