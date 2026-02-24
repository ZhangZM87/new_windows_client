using System;
using System.Drawing.Imaging;
using PrinterUtility.Enums;

namespace PrinterUtility.Extend;

public static class ImageFormatExtend
{
    #region enum Converter

    public static ImageFormat ToImageFormat(this ImageFormatEnum format)
    {
        return format switch
        {
            ImageFormatEnum.Bmp => ImageFormat.Bmp,
            ImageFormatEnum.Gif => ImageFormat.Gif,
            ImageFormatEnum.Jpeg => ImageFormat.Jpeg,
            ImageFormatEnum.Png => ImageFormat.Png,
            ImageFormatEnum.Tiff => ImageFormat.Tiff,
            ImageFormatEnum.Wmf => ImageFormat.Wmf,
            _ => throw new ArgumentException("Invalid image format.")
        };
    }

    #endregion
}