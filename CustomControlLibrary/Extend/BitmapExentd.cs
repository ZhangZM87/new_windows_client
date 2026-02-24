using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace CustomControlLibrary.Extend;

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
        using MemoryStream ms = new MemoryStream();
        bitmap.Save(ms, format);
        byte[] arr = new byte[ms.Length];
        ms.Position = 0;
        ms.Read(arr, 0, (int)ms.Length);
        return prefix + Convert.ToBase64String(arr);

    }
}