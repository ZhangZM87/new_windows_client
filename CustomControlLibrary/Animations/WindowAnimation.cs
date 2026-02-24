using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace CustomControlLibrary.Animations;

/// <summary>
/// 窗口动画助手类 - 提供淡入淡出动画效果
/// </summary>
public static class WindowAnimation
{
    #region 附加属性

    public static readonly DependencyProperty DurationProperty =
        DependencyProperty.RegisterAttached("Duration", typeof(TimeSpan), typeof(WindowAnimation),
            new PropertyMetadata(TimeSpan.FromMilliseconds(300), OnDurationChanged));

    #endregion

    #region 属性访问器

    public static void SetDuration(DependencyObject element, TimeSpan value)
    {
        element.SetValue(DurationProperty, value);
    }

    public static TimeSpan GetDuration(DependencyObject element)
    {
        return (TimeSpan)element.GetValue(DurationProperty);
    }

    #endregion

    #region 属性变更处理

    private static void OnDurationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Window window)
        {
            // 只要设置了Duration属性，就自动启用动画
            InitializeWindowAnimation(window);
        }
    }

    private static void InitializeWindowAnimation(Window window)
    {
        // 移除旧的事件处理程序
        window.Loaded -= Window_Loaded;
        window.Closing -= Window_Closing;

        // 添加新的事件处理程序
        window.Loaded += Window_Loaded;
        window.Closing += Window_Closing;
    }

    #endregion

    #region 事件处理

    private static void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (sender is Window uIElement)
        {
            ApplyOpenAnimation(uIElement);
        }
    }

    private static void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        if (sender is Window window)
        {
            // 取消默认关闭行为，先执行动画
            e.Cancel = true;
            ApplyCloseAnimation(window, () =>
            {
                window.Closing -= Window_Closing;
                window.Close();
            });
        }
    }

    #endregion

    #region 动画实现

    /// <summary>
    /// 应用打开动画（淡入）
    /// </summary>
    private static void ApplyOpenAnimation(Window window)
    {
        var duration = GetDuration(window);

        // 设置初始状态
        window.Opacity = 0;

        // 创建淡入动画
        var animation = new DoubleAnimation
        {
            From = 0,
            To = 1,
            Duration = duration,
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        // 开始动画
        window.BeginAnimation(Window.OpacityProperty, animation);
    }

    /// <summary>
    /// 应用关闭动画（淡出）
    /// </summary>
    private static void ApplyCloseAnimation(Window window, Action completedAction)
    {
        var duration = GetDuration(window);

        // 创建淡出动画
        var animation = new DoubleAnimation
        {
            From = window.Opacity,
            To = 0,
            Duration = duration,
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };

        // 创建故事板
        var storyboard = new Storyboard();
        storyboard.Children.Add(animation);

        // 设置动画目标
        Storyboard.SetTarget(animation, window);
        Storyboard.SetTargetProperty(animation, new PropertyPath(Window.OpacityProperty));

        // 动画完成时执行关闭操作
        storyboard.Completed += (s, e) => completedAction?.Invoke();

        // 开始动画
        storyboard.Begin();
    }

    #endregion
}
