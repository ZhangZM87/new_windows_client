using log4net;
using PrinterUtility.Config;
using System;
using System.IO;

namespace Printer.Config
{
    internal class FileTidying : IInitialize
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(FileTidying));
        void IInitialize.Initialize()
        {
            try
            {
                // 获取当前程序运行目录
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                // 构建目标文件完整路径
                string dllPath = Path.Combine(baseDir, "Service", "X64", "pdfium.dll");

                // 如果文件存在则删除
                if (File.Exists(dllPath))
                {
                    File.Delete(dllPath);
                    Log.Info("pdfium.dll 已成功删除。");
                }
                else
                {
                    Log.Info("pdfium.dll 不存在，无需删除。");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"删除 pdfium.dll 失败：{ex.Message}");
            }
        }

        int IOrder.Order()
        {
            return 1000;
        }
    }
}
