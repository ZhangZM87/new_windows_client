using CustomControlLibrary.ViewModel;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace CustomControlLibrary.View.Dialogs
{
    /// <summary>
    /// ImagePreviewDialog.xaml 的交互逻辑
    /// </summary>
    public partial class ImagePreviewDialog : Popup
    {
        private BaseImageViewModel viewModel = new BaseImageViewModel();
        public ImagePreviewDialog()
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }


        private void DeleteButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            IsOpen = false;
        }

        public void ShowConfirmation(string imagePath)
        {
            // 获取父窗口
            var owner = Application.Current.Windows
                 .OfType<System.Windows.Window>()
                 .FirstOrDefault(w => w.IsActive);

            if (owner == null)
            {
                // 没有父窗口，直接居中显示
                var dlg = new ImagePreviewDialog()
                {
                    PlacementTarget = owner, // 设置目标元素
                    Placement = PlacementMode.Center, // 在中心显示
                };
                dlg.IsOpen = true;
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

            panel.Children.Add(overlay);

            // 创建 ConfirmWindow
            var dlgWindow = new ImagePreviewDialog()
            {
                PlacementTarget = owner, // 设置目标元素
                Placement = PlacementMode.Center, // 中心显示
            };

            dlgWindow.viewModel.ImagePath = imagePath;
            // 创建打开动画的故事板
            var openStoryboard = new Storyboard();
            // 遮罩淡入动画
            var overlayFadeIn = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(300),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(overlayFadeIn, overlay);
            Storyboard.SetTargetProperty(overlayFadeIn, new PropertyPath(UIElement.OpacityProperty));
            openStoryboard.Children.Add(overlayFadeIn);
 
            // 确保弹窗关闭后移除遮罩
            dlgWindow.Closed += (s, e) =>
            {     // 创建关闭动画的故事板
                var closeStoryboard = new Storyboard();
                // 遮罩淡出动画
                var overlayFadeOut = new DoubleAnimation
                {
                    From = 1,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(200),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
                };
                Storyboard.SetTarget(overlayFadeOut, overlay);
                Storyboard.SetTargetProperty(overlayFadeOut, new PropertyPath(UIElement.OpacityProperty));
                closeStoryboard.Children.Add(overlayFadeOut);

                // 动画完成后移除遮罩
                closeStoryboard.Completed += (sender, args) =>
                {
                    panel.Children.Remove(overlay);
                };
                closeStoryboard.Begin();
            };
            overlay.MouseLeftButtonDown += (s, e) => dlgWindow.IsOpen = false;
            dlgWindow.IsOpen = true;
        }
    }
}
