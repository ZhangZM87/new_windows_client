using System.Security.Cryptography;
using System.Text;

namespace PrinterUtility.Util
{
    public static class Md5Util
    {
        // 将字符串转换为 MD5 加密后的十六进制字符串
        public static string GetMd5Hash(string input)
        {
            using var md5Hash = MD5.Create();
            var data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            var stringBuilder = new StringBuilder();
            foreach (var t in data) stringBuilder.Append(t.ToString("x2"));
            return stringBuilder.ToString();
        }
    }
}
