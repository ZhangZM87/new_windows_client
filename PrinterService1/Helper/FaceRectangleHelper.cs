using DlibDotNet;
using DlibDotNet.Extensions;
using log4net;
using NamedPipe;
using NamedPipe.Messages;
using PrinterService.Config;
using System;
using System.Drawing;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
namespace PrinterService.Helper
{
    [PrinterCommon.Attributes.Components(PrinterCommon.Attributes.ServiceLifetime.Singleton)]
    public class FaceRectangleHelper : IMessageHandler<FaceDetectionMessage>
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(FaceRectangleHelper));
        private static string _faceDataPath;
        private static bool _faceRecognitionFileLoaded;
        private static FrontalFaceDetector faceDetector;
        static FaceRectangleHelper()
        {
            var path = @"Lib\shape_predictor_5_face_landmarks.dat";
            _faceDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
            if (!File.Exists(_faceDataPath))
            {
                Log.Error($"人脸识别配置文件{_faceDataPath}不存在");
                Console.WriteLine($"人脸识别配置文件{_faceDataPath}不存在");
                _faceRecognitionFileLoaded = false;
            }
            else
            {
                _faceRecognitionFileLoaded = true;
                faceDetector = Dlib.GetFrontalFaceDetector();
            }
        }



        public void Handle(FaceDetectionMessage message)
        {
            if (_faceRecognitionFileLoaded)
            {
                var bitmap = ReadBitmapFromMemoryMappedFile(message.MapName);
                if (bitmap != null)
                {
                    var rectangle = FaceRectangleFromImage(bitmap, out var numOfFaceDetected);
                    if (rectangle != null)
                    {
                        var result = rectangle.Select(x => new FaceRectanglesSuccessMessage()
                        {
                            Left = x.Left,
                            Top = x.Top,
                            Height = x.Height,
                            Width = x.Width
                        }).ToArray();

                        PipeServiceConfig.PipeService?.SendMessageToAllClients(new FaceDetectionSuccessMessage()
                        {
                            Rectangles = result,
                            MapName = message.MapName
                        });
                    }
                    bitmap.Dispose(); // 显式释放 Bitmap 资源
                }
            }
        }


        /// <summary>
        /// 从内存映射文件中读取 Bitmap。
        /// </summary>
        /// <param name="mapName">内存映射文件的名称。</param>
        /// <returns>从内存映射文件中还原的 Bitmap 对象。</returns>
        private static Bitmap ReadBitmapFromMemoryMappedFile(string mapName)
        {
            try
            {
                using (MemoryMappedFile mmf = MemoryMappedFile.OpenExisting(mapName))
                {
                    using (MemoryMappedViewStream stream = mmf.CreateViewStream())
                    {
                        byte[] bitmapBytes = new byte[stream.Length];
                        stream.Read(bitmapBytes, 0, bitmapBytes.Length);

                        // 将字节数组转换为 Bitmap
                        Bitmap bitmap = BytesToBitmap(bitmapBytes);
                        Console.WriteLine("Bitmap saved from shared memory.");
                        return bitmap;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return null;
        }
        static Bitmap BytesToBitmap(byte[] bytes)
        {
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                return new Bitmap(ms);
            }
        }

        private DlibDotNet.Rectangle[] FaceRectangleFromImage(Bitmap image, out int numOfFaceDetected)
        {
            numOfFaceDetected = 0;
            if (image == null)
                return null;
            try
            {
                using (Array2D<RgbPixel> img = image.ToArray2D<RgbPixel>())
                {
                    //using var shapePredictor = ShapePredictor.Deserialize(_faceDataPath);
                    return faceDetector.Operator(img);
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            return null;
        }
    }
}
