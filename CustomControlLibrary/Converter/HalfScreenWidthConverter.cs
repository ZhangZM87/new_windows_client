using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Data;

namespace CustomControlLibrary.Converter;
[Description("返回一个数值的一般")]

public class HalfScreenWidthConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double screenWidth)
        {
            return screenWidth / 2;
        }
        return 0;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value; // 不需要转换回去
    }

}