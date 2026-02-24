using System.IO.MemoryMappedFiles;
using System.Text;
using log4net;

namespace Printer.Library;

public class SharedMemory
{
    // 共享内存的大小
    private const int MemorySize = 1024;

    // 共享内存名称
    private const string SharedMemoryName = "PrinterDeviceSn";

    // 共享内存中数据的偏移量
    private const int DataOffset = 0;
    private static readonly ILog log = LogManager.GetLogger(typeof(SharedMemory));

    // 写入数据到共享内存
    public static void Write(string data)
    {
        var memoryMappedFile = MemoryMappedFile.CreateOrOpen(SharedMemoryName, MemorySize);
        var accessor = memoryMappedFile.CreateViewAccessor(DataOffset, MemorySize);
        var buffer = Encoding.UTF8.GetBytes(data);
        accessor.WriteArray(0, buffer, 0, buffer.Length);
    }

    // 从共享内存读取数据
    public static string Read()
    {
        var memoryMappedFile = MemoryMappedFile.OpenExisting(SharedMemoryName);
        var accessor = memoryMappedFile.CreateViewAccessor(DataOffset, MemorySize);
        var buffer = new byte[MemorySize];
        accessor.ReadArray(0, buffer, 0, MemorySize);
        return Encoding.UTF8.GetString(buffer).Trim('\0');
    }

    // 清除共享内存中的数据
    public static void ClearSharedMemory()
    {
        using (var memoryMappedFile = MemoryMappedFile.CreateOrOpen(SharedMemoryName, MemorySize))
        {
            using (var accessor = memoryMappedFile.CreateViewAccessor(DataOffset, MemorySize))
            {
                accessor.WriteArray(0, new byte[MemorySize], 0, MemorySize);
            }
        }
    }
}