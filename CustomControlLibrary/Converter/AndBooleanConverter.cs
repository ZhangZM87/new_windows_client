using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace CustomControlLibrary.Converter
{
    public class AndBooleanConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // 确保所有值都为 true
            return values.All(v => v is bool b && b);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException("AndBooleanConverter does not support ConvertBack.");
        }
    }
}
