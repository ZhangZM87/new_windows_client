//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Net;
//using System.Net.Http;
//using System.Threading;
//using System.Threading.Tasks;

//namespace PrinterUtility.Util
//{
//    public class FileDownloader1
//    {
//        /// <summary>
//        /// 线程数量
//        /// </summary>
//        public int numThreads = 4;
//        /// <summary>
//        /// 文件下载大小
//        /// </summary>
//        private long downloadedSize;
//        /// <summary>
//        /// 之前进度
//        /// </summary>
//        private int percent;
//        /// <summary>
//        /// 
//        /// </summary>
//        private long fileSize;
//        /// <summary>
//        ///  文件下载完成事件
//        /// </summary>
//        public event Action DownLoadedCompletesEvent;
//        /// <summary>
//        ///  进度汇报事件
//        /// </summary>
//        public event Action<int> ProgressEvent;

//        private List<long> blockSizes;

//        private HttpClient httpClient = new();

//        public long DownloadedSize { get => downloadedSize; }
//        public event Action OnStart;
//        public async Task DownLoadAsync(string fileUrl, string savePath)
//        {
//            // 获取文件大小
//            fileSize = GetFileSize(fileUrl);
//            // 计算每个线程下载的块大小
//            blockSizes = SplitNumberEvenly(fileSize, numThreads);
//            OnStart?.Invoke();
//            List<Task> tasks = new List<Task>();
//            // 下载文件并显示进度
//            for (int i = 0; i < numThreads; i++)
//            {
//                int threadNumber = i;
//                tasks.Add(Task.Run(async () =>
//                {
//                    await DownloadFilePart(fileUrl, savePath, threadNumber);
//                }));

//            }
//            await Task.WhenAll(tasks);
//            DownLoadedCompletesEvent?.Invoke();
//        }

//        /// <summary>
//        ///  根据大小和线程数量计算平局值
//        /// </summary>
//        /// <param name="number"></param>
//        /// <param name="n"></param>
//        /// <returns></returns>
//        private List<long> SplitNumberEvenly(long number, int n)
//        {
//            List<long> result = new List<long>();
//            if (n <= 0)
//            {
//                throw new ArgumentException("n must be greater than zero.");
//            }

//            // 计算每个数字之间的增量
//            long increment = number / n;

//            for (int i = 0; i < n; i++)
//            {
//                long currentNumber = (increment * (i + 1));
//                if (i == n - 1)
//                {
//                    currentNumber = number;
//                }
//                result.Add(currentNumber);
//            }


//            return result;
//        }

//        async Task DownloadFilePart(string fileUrl, string savePath, int threadNumber)
//        {
//            long startByte = threadNumber > 0 ? blockSizes[threadNumber - 1] : 0;
//            long endByte = threadNumber + 1 == blockSizes.Count ? blockSizes[threadNumber] : blockSizes[threadNumber] - 1;
//            Stream stream1 = await httpClient.GetStreamAsync(fileUrl);

//            MemoryStream stream = new MemoryStream();
//            await stream1.CopyToAsync(stream);

//            // 设置读取的起始位置
//            stream.Seek(startByte, SeekOrigin.Begin);

//            // 创建文件流用于保存下载的块
//            using (FileStream fs = new FileStream(savePath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Write))
//            {
//                fs.Seek(startByte, SeekOrigin.Begin);
//                byte[] buffer = new byte[1024];
//                int bytesRead;
//                long bytesWritten = 0; // 已经写入的字节数

//                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
//                {
//                    if (bytesWritten + bytesRead > endByte - startByte)
//                    {
//                        // 如果读取的数据会超过endByte，则只读取到endByte为止
//                        bytesRead = (int)(endByte - startByte - bytesWritten);
//                    }


//                    fs.Write(buffer, 0, bytesRead);
//                    Interlocked.Add(ref downloadedSize, bytesRead);
//                    bytesWritten += bytesRead;
//                    DisplayProgress();
//                }
//            }

//            stream.Close();
//        }

//        void DisplayProgress()
//        {

//            var current = Math.Floor((double)downloadedSize / fileSize * 100);
//            if (percent < current)
//            {
//                //进度 1---100
//                percent = (int)current;
//                ProgressEvent?.Invoke(percent);
//            }
//            //double progress = (double)downloadedSize / fileSize * 100;
//        }

//        /// <summary>
//        /// ///获取文件大小
//        /// </summary>
//        /// <param name="fileUrl"></param>
//        /// <returns></returns>
//        /// <exception cref="InvalidOperationException"></exception>
//        private long GetFileSize(string fileUrl)
//        {
//            WebRequest request = WebRequest.Create(fileUrl);
//            request.Method = "HEAD";

//            using WebResponse response = request.GetResponse();
//            if (long.TryParse(response.Headers.Get("Content-Length"), out var contentLength))
//            {
//                return contentLength;
//            }
//            else
//            {
//                throw new InvalidOperationException("无法获取文件大小。");
//            }
//        }
//    }
//}

