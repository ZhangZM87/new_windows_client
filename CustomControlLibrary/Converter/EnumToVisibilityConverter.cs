using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace CustomControlLibrary.Converter;

public class EnumToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// 将枚举值与多个参数进行匹配，任意匹配则返回 Visible，否则返回 Collapsed。
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Visibility.Collapsed;
        if (value == null || parameter is not string param)
            return Visibility.Collapsed;
        var valueType = value.GetType();

        // 检查 value 是否为枚举类型
        if (!valueType.IsEnum)
            return Visibility.Collapsed;
        // 将参数分割为多个值
        var parameters = param
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim());

        // 遍历所有参数，任意匹配则返回 Visible
        return (
            from singleParam in parameters
            where Enum.IsDefined(valueType, singleParam)
            select Enum.Parse(valueType, singleParam)
        ).Contains(value)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
