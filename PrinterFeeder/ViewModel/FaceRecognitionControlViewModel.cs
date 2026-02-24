using CustomControlLibrary.ViewModel;
using NamedPipe;
using NamedPipe.Messages;
using System.Collections.Concurrent;
using System.Drawing;
using System.IO;
using System.IO.MemoryMappedFiles;
namespace PrinterFeeder.ViewModel
{
    [PrinterCommon.Attributes.Components(PrinterCommon.Attributes.ServiceLifetime.Singleton)]
    internal class FaceRecognitionControlViewModel : ViewModelBase, IMessageHandler<FaceDetectionSuccessMessage>
    {
        private FaceRectanglesSuccessMessage[] _rectangles;
        public FaceRectanglesSuccessMessage[] Rectangles => _rectangles;
        private readonly object _rectanglesLock = new object();
        private static readonly ConcurrentDictionary<string, MemoryMappedFile> MemoryMappedFiles = new ConcurrentDictionary<string, MemoryMappedFile>();

        public void Handle(FaceDetectionSuccessMessage message)
        {

            lock (_rectanglesLock) // 使用锁避免并发访问问题
            {
                this._rectangles = message.Rectangles;
            }
            // 释放资源
            if (MemoryMappedFiles.TryGetValue(message.MapName, out var memory))
            {
                memory.Dispose();
                MemoryMappedFiles.TryRemove(message.MapName, out var _);
            }
        }

        /// <summary>
        /// 将 Bitmap 写入内存映射文件。
        /// </summary>
        /// <param name="mapName">内存映射文件的名称。</param>
        /// <param name="bitmap">需要写入的 Bitmap 对象。</param>
        public static void WriteBitmapToMemoryMappedFile(string mapName, Bitmap bitmap)
        {

            // 将 Bitmap 转为字节数组
            byte[] bitmapBytes = BitmapToBytes(bitmap);

            // 创建内存映射文件并写入 Bitmap 数据
            MemoryMappedFile mmf = MemoryMappedFile.CreateOrOpen(mapName, bitmapBytes.Length);
            using (MemoryMappedViewStream stream = mmf.CreateViewStream())
            {
                stream.Write(bitmapBytes, 0, bitmapBytes.Length);
            }
            bitmap?.Dispose();
            MemoryMappedFiles.TryAdd(mapName, mmf);
        }

        static byte[] BitmapToBytes(Bitmap bitmap)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        internal void Close()
        {
            foreach (var item in MemoryMappedFiles)
            {
                item.Value.Dispose();
            }
            MemoryMappedFiles.Clear();
            _rectangles = null;
        }
    }
}
