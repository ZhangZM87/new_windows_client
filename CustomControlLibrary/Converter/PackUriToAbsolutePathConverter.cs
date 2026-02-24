using System;
using System.IO;
using System.Reflection;
using System.Windows.Data;

namespace CustomControlLibrary.Converter
{
    public class PackUriToAbsolutePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is string packUri && packUri.StartsWith("pack://application:,,,/"))
            {
                // 获取当前程序集路径
                string assemblyPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                // 去掉 pack://application:,,,/
                string relativePath = packUri.Replace("pack://application:,,,/", "").Replace("/", "\\");
                // 组合成绝对路径
                string absolutePath = Path.Combine(assemblyPath, relativePath);

                return absolutePath;
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
