using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace PrinterUtility.Extend;

public static class BitmapExtend
{
    public static string ToBase64(this Bitmap bitmap, ImageFormat format)
    {

        // 确定前缀
        var prefix = format switch
        {
            _ when Equals(format, ImageFormat.Jpeg) => "data:image/jpeg;base64,",
            _ when Equals(format, ImageFormat.Png) => "data:image/png;base64,",
            _ when Equals(format, ImageFormat.Gif) => "data:image/gif;base64,",
            _ => "data:image/unknown;base64,"
        };
        try
        {
            MemoryStream ms = new MemoryStream();
            bitmap.Save(ms, format);
            byte[] arr = new byte[ms.Length];
            ms.Position = 0;
            ms.Read(arr, 0, (int)ms.Length);
            ms.Close();
            return prefix + Convert.ToBase64String(arr);

        }
        catch (Exception ex)
        {
            return null;
        }

        return string.Empty;
    }
}