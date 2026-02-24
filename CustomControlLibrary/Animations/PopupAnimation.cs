using System.Windows;
using System;
using System.Windows.Media.Animation;
using System.Windows.Controls.Primitives;

namespace CustomControlLibrary.Animations;

internal static class PopupAnimation
{
    #region 附加属性

    public static readonly DependencyProperty DurationProperty =
        DependencyProperty.RegisterAttached("Duration", typeof(TimeSpan), typeof(PopupAnimation),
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
        if (d is Popup popup )
        {
            InitializePopupAnimation(popup);
        }
    }

    private static void OnEnableAnimationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Popup popup)
        {
            if ((bool)e.NewValue)
            {
                // 启用动画
                InitializePopupAnimation(popup);
            }
            else
            {
                // 禁用动画
                DetachPopupAnimation(popup);
            }
        }
    }

    private static void InitializePopupAnimation(Popup popup)
    {
        SetupPopupAnimation(popup);
    }

    private static void OnPopupLoaded(object sender, RoutedEventArgs e)
    {
        if (sender is Popup popup)
        {
            popup.Loaded -= OnPopupLoaded;
            SetupPopupAnimation(popup);
        }
    }

    private static void SetupPopupAnimation(Popup popup)
    {
        // 移除旧的事件处理程序
        popup.Opened -= Popup_Opened;
        popup.Closed -= Popup_Closed;

        // 添加新的事件处理程序
        popup.Opened += Popup_Opened;
        popup.Closed += Popup_Closed;

        // 设置初始状态
        if (popup.Child != null)
        {
            popup.Child.Opacity = 0;
            popup.Child.IsHitTestVisible = false;
        }
    }

    private static void DetachPopupAnimation(Popup popup)
    {
        // 移除事件处理程序
        popup.Opened -= Popup_Opened;
        popup.Closed -= Popup_Closed;
        popup.Loaded -= OnPopupLoaded;

        // 恢复默认状态
        if (popup.Child != null)
        {
            popup.Child.Opacity = 1;
            popup.Child.IsHitTestVisible = true;

            // 清除动画
            popup.Child.BeginAnimation(UIElement.OpacityProperty, null);
        }
    }

    #endregion

    #region 事件处理

    private static void Popup_Opened(object sender, EventArgs e)
    {
        if (sender is Popup popup && popup.Child != null)
        {
            ApplyOpenAnimation(popup);
        }
    }

    private static void Popup_Closed(object sender, EventArgs e)
    {
        if (sender is Popup popup && popup.Child != null)
        {
            ApplyCloseAnimation(popup);
        }
    }

    #endregion

    #region 动画实现

    /// <summary>
    /// 应用打开动画（淡入）
    /// </summary>
    private static void ApplyOpenAnimation(Popup popup)
    {
        var duration = GetDuration(popup);

        // 确保子元素存在
        if (popup.Child == null) return;

        // 停止任何正在进行的动画
        popup.Child.BeginAnimation(UIElement.OpacityProperty, null);

        // 创建淡入动画
        var animation = new DoubleAnimation
        {
            From = 0,
            To = 1,
            Duration = new Duration(duration),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };

        // 动画完成时启用交互
        animation.Completed += (s, args) =>
        {
            if (popup.Child != null)
            {
                popup.Child.IsHitTestVisible = true;
            }
        };

        // 开始动画
        popup.Child.BeginAnimation(UIElement.OpacityProperty, animation);
    }

    /// <summary>
    /// 应用关闭动画（淡出）
    /// </summary>
    private static void ApplyCloseAnimation(Popup popup)
    {
        var duration = GetDuration(popup);

        // 确保子元素存在
        if (popup.Child == null) return;

        // 立即禁用交互
        popup.Child.IsHitTestVisible = false;

        // 停止任何正在进行的动画
        popup.Child.BeginAnimation(UIElement.OpacityProperty, null);

        // 创建淡出动画
        var animation = new DoubleAnimation
        {
            From = popup.Child.Opacity,
            To = 0,
            Duration = new Duration(duration),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };

        // 开始动画
        popup.Child.BeginAnimation(UIElement.OpacityProperty, animation);
    }

    #endregion

    #region 扩展方法 - 支持异步关闭

    /// <summary>
    /// 异步关闭Popup（带动画）
    /// </summary>
    public static void CloseWithAnimation(this Popup popup, Action completedCallback = null)
    {
        if (popup.Child == null)
        {
            popup.IsOpen = false;
            completedCallback?.Invoke();
            return;
        }

        var duration = GetDuration(popup);

        // 立即禁用交互
        popup.Child.IsHitTestVisible = false;

        // 停止任何正在进行的动画
        popup.Child.BeginAnimation(UIElement.OpacityProperty, null);

        // 创建淡出动画
        var animation = new DoubleAnimation
        {
            From = popup.Child.Opacity,
            To = 0,
            Duration = new Duration(duration),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
        };

        // 创建故事板
        var storyboard = new Storyboard();
        storyboard.Children.Add(animation);

        // 设置动画目标
        Storyboard.SetTarget(animation, popup.Child);
        Storyboard.SetTargetProperty(animation, new PropertyPath(UIElement.OpacityProperty));

        // 动画完成时执行关闭操作
        storyboard.Completed += (s, e) =>
        {
            popup.IsOpen = false;
            completedCallback?.Invoke();
        };

        // 开始动画
        storyboard.Begin();
    }

    #endregion
}
