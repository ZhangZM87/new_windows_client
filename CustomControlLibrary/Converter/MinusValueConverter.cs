using System;
using System.Globalization;
using System.Windows.Data;

namespace CustomControlLibrary.Converter;

public class MinusValueConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter != null && value is double numericValue &&
            double.TryParse(parameter.ToString(), out var addValue)) return numericValue - addValue;
        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException("This converter only supports one-way conversion.");
    }
}