using CustomControlLibrary.Enums;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CustomControlLibrary.Converter
{
    internal class ImageLoadStateToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ImageLoadState state && parameter is string param)
            {
                
                // 将传入的参数（比如 "Loading", "Default", "Loaded"）转换为对应的枚举值
                if (Enum.TryParse(param, out ImageLoadState parameterState))
                {
                    // 如果状态匹配，则返回 Visible，否则返回 Collapsed
                    return state == parameterState ? Visibility.Visible : Visibility.Collapsed;
                }
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
