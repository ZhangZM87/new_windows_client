using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace CustomControlLibrary.Converter;

public class EnumDescriptionConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null) return null;

        // 尝试将 int 转为枚举
        var enumType = parameter as Type;
        if (enumType == null || !enumType.IsEnum)
            throw new ArgumentException("ConverterParameter must be a valid enum type.");

        if (!Enum.IsDefined(enumType, value))
            return value.ToString();

        var enumValue = (Enum)Enum.ToObject(enumType, value);
        var field = enumType.GetField(enumValue.ToString());
        var descAttr = field?.GetCustomAttribute<DescriptionAttribute>();

        return descAttr?.Description ?? enumValue.ToString();
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
