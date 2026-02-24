using System.Windows;
using System.Windows.Input;

namespace CustomControlLibrary.Attach;

/// <summary>
/// 设置是否限制触屏下下拉窗口导致屏幕抖动
/// </summary>
public class ManipulationBoundaryFeedback
{
    public static bool GetIsFeedback(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsFeedbackProperty);
    }
    public static void SetIsFeedback(DependencyObject obj, bool value)
    {
        obj.SetValue(IsFeedbackProperty, value);
    }


    public static readonly DependencyProperty IsFeedbackProperty =
        DependencyProperty.RegisterAttached("IsFeedback", typeof(bool), typeof(UIElement), new PropertyMetadata(true,
            (s, e) =>
            {
                if (s is UIElement target)
                    target.ManipulationBoundaryFeedback += Target_ManipulationBoundaryFeedback;
            }));

    private static void Target_ManipulationBoundaryFeedback(object sender, ManipulationBoundaryFeedbackEventArgs e)
    {
        if (sender is not UIElement target) return;
        if (!GetIsFeedback(target))
        {
            e.Handled = true;
        }
    }
}