using System.IO;
using System.Threading.Tasks;

namespace PrinterUtility.Util;

public static class FileUtil
{
    public static async Task SaveByteToFileAsync(string filename, byte[] sfzImage, int outSfzLen)
    {
        // 异步保存文件
        using var fs = new FileStream(filename, FileMode.Create);
        await fs.WriteAsync(sfzImage, 0, outSfzLen);
        await fs.FlushAsync(); // 确保写入完成
        fs.Close();
    }


    public static void CopyFileUsingFileStream(string sourceFilePath, string destFilePath)
    {
        using (var source = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.SequentialScan))
        using (var dest = new FileStream(destFilePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.SequentialScan))
        {
            source.CopyTo(dest);
        }
    }
}