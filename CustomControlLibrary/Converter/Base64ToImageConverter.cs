using System.Globalization;
using System.IO;
using System.Windows.Media.Imaging;
using System;
using System.Windows.Data;
using System.Text.RegularExpressions;

namespace CustomControlLibrary.Converter;

public class Base64ToImageConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null)
            return null;

        if (value is string base64String && !string.IsNullOrEmpty(base64String))
        {
            // 移除可能的 Base64 头部（如 data:image/png;base64,）
            base64String = RemoveBase64Header(base64String);

            // 判断是否是有效的 Base64 格式
            if (IsBase64String(base64String))
            {
                try
                {
                    byte[] imageBytes = System.Convert.FromBase64String(base64String);
                    using var stream = new MemoryStream(imageBytes);
                    var image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = stream;
                    image.EndInit();
                    image.Freeze(); // 线程安全
                    return image;
                }
                catch
                {
                    return null;
                }
            }
        }
        return value;
    }

    // 移除 Base64 头部信息
    private static string RemoveBase64Header(string base64String)
    {
        int index = base64String.IndexOf(";base64,");
        if (index > 0)
        {
            return base64String.Substring(index + 8); // 8 是 ";base64," 的长度
        }
        return base64String;
    }

    // 判断字符串是否是有效的 Base64
    private static bool IsBase64String(string base64String)
    {
        if (string.IsNullOrEmpty(base64String))
            return false;
        // 排除 URL 开头的字符串（如 "http://" 或 "https://"）
        if (base64String.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            base64String.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return false;
        // Base64 长度必须是 4 的倍数
        if (base64String.Length % 4 != 0)
            return false;

        // 只包含 Base64 允许的字符
        return Regex.IsMatch(base64String, @"^[a-zA-Z0-9\+/]*={0,2}$", RegexOptions.None);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }

}