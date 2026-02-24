using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Printer.Converter
{
    internal class LanguageVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CultureInfo currentCulture)
            {
                // 例如：在 "en" 语言下隐藏
                return currentCulture.Name == "en" ? Visibility.Collapsed : Visibility.Visible;
            }
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
