using System;
using System.Windows;
using System.Windows.Threading;

namespace CustomControlLibrary.Attach;

/// <summary>
///     延时显示控件
/// </summary>
public class DelayedVisibility
{
    public static readonly DependencyProperty DelayTimeProperty = DependencyProperty.RegisterAttached(
        "DelayTime", typeof(int), typeof(DelayedVisibility), new PropertyMetadata(0, OnDelayTimeChanged));

    public static int GetDelayTime(DependencyObject obj)
    {
        return (int)obj.GetValue(DelayTimeProperty);
    }

    public static void SetDelayTime(DependencyObject obj, int value)
    {
        obj.SetValue(DelayTimeProperty, value);
    }

    private static void OnDelayTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not UIElement element || e.NewValue is not int delayTime) return;
        element.Visibility = Visibility.Collapsed;

        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(delayTime)
        };
        timer.Tick += (sender, args) =>
        {
            element.Visibility = Visibility.Visible;
            ((DispatcherTimer)sender).Stop();
        };
        timer.Start();
    }
}