using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Windows.Data;

namespace CustomControlLibrary.Converter;

public class PropertyDescriptionConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null || parameter == null)
            return null;

        var propertyName = parameter.ToString();
        var type = value.GetType();
        var prop = type.GetProperty(propertyName);

        if (prop != null)
        {
            var descAttr = prop.GetCustomAttribute<DescriptionAttribute>();
            return descAttr?.Description ?? propertyName;
        }

        return propertyName;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
