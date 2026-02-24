using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CustomControlLibrary.Converter;

public class InverseBooleanToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // 将布尔值反转，并转换为 Visibility
        if (value is bool boolValue) return boolValue ? Visibility.Collapsed : Visibility.Visible;
        return Visibility.Visible; // 默认情况下可见
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // 从 Visibility 转换回布尔值
        if (value is Visibility visibility) return visibility == Visibility.Visible;
        return false; // 默认返回 false
    }
}