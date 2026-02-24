using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;

namespace PrinterUtility.Extend;

public static class ByteArrayExtend
{
    /// <summary>
    /// 扩展方法：将字节数组转换为十六进制字符串
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="separator">分隔符</param>
    /// <param name="toUpper"></param>
    /// <returns></returns>
    public static string ToHexString(this IEnumerable<byte> bytes, string separator = "", bool toUpper = true)
    {
        // 优化：直接使用 IEnumerable 而非将其转换为数组
        var enumerable = bytes as byte[] ?? bytes.ToArray();
        StringBuilder hexString = new StringBuilder(enumerable.Count() * 3);  // 每个字节 2 位 + 分隔符

        bool firstByte = true;
        foreach (var b in enumerable)
        {
            // 每个字节转换为 2 位十六进制数
            if (!firstByte && !string.IsNullOrEmpty(separator))
            {
                hexString.Append(separator);  // 添加分隔符
            }
            // 根据 toUpper 参数决定使用小写还是大写
            string hexValue = toUpper ? $"{b:X2}" : $"{b:x2}";
            hexString.Append(hexValue);
            firstByte = false;
        }

        return hexString.ToString();
    }


    /// <summary>
    /// 扩展方法：将字节数组转换
    /// </summary>
    /// <param name="bytes"></param>
    /// <returns></returns>
    public static int ToInt32(this IEnumerable<byte> bytes)
    {
        // 优化：直接使用 IEnumerable 而非将其转换为数组
        var enumerable = bytes as byte[] ?? bytes.ToArray();

        // If the system architecture is little-endian (that is, little end first),
        // reverse the byte array.
        if (BitConverter.IsLittleEndian)
            Array.Reverse(enumerable);

        // 如果字节数组不足 4 个字节，则用 0 补充至 4 字节
        var byteArray = new byte[4];

        for (int i = 0; i < enumerable.Length; i++)
        {
            byteArray[i] = enumerable[i];
        }
        int result = BitConverter.ToInt32(byteArray, 0);

        return result;
    }


    /// <summary>
    /// 扩展方法：将字节数组转换
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="imagePath"></param>
    /// <returns></returns>
    public static Image ToImage(this IEnumerable<byte> bytes, string imagePath)
    {
        // 优化：直接使用 IEnumerable 而非将其转换为数组
        var enumerable = bytes as byte[] ?? bytes.ToArray();
        MemoryStream memoryStream = new MemoryStream(enumerable);
       return Image.FromStream(memoryStream);
      
    }


    public static Bitmap ToBitMap(this IEnumerable<byte> bytes, string imagePath)
    {
        // 优化：直接使用 IEnumerable 而非将其转换为数组
        var enumerable = bytes as byte[] ?? bytes.ToArray();
        MemoryStream memoryStream = new MemoryStream(enumerable);
        return new Bitmap(memoryStream);
    }

}