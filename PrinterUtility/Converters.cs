using System;
using System.Linq;

namespace PrinterUtility;

public class ConvertersUtil
{
    /// <summary>
    ///  数组转十六进制字符
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="len"></param>
    /// <returns></returns>
    public static string ByteToHexStr(byte[] bytes, int len)
    {
        string returnStr = "";
        if (bytes == null) return returnStr;
        for (int i = 0; i < len; i++)
        {
            returnStr += bytes[i].ToString("X2");
        }
        return returnStr;
    }

    /// <summary>
    /// 将字节数组按照大端字节序转换为整数（支持任意字节长度）
    /// </summary>
    /// <param name="byteArray"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static int ToInt32BigEndian(byte[] byteArray)
    {
        // 将字节数组按照大端字节序转换为整数

        return byteArray.Aggregate(0, (current, byteValue) => (current << 8) | byteValue);
    }

    /// <summary>
    /// 按小端字节序将字节数组转换为整数
    /// </summary>
    /// <param name="byteArray"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static int ToInt32LittleEndian(byte[] byteArray)
    {
        int result = 0;

        // 遍历字节数组，每个字节对应正确的权重（小端字节序）
        for (var i = 0; i < byteArray.Length; i++)
        {
            result |= byteArray[i] << (8 * i);  // 每个字节按其位置偏移
        }

        return result;
    }
}