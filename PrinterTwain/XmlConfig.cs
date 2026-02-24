using System;
using System.IO;
using System.Threading;
using System.Xml;

namespace PrinterTwain
{
    public class XmlConfig : IDisposable
    {
        private bool disposedValue;

        void IDisposable.Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private string GetXmlPath()
        {
            //string exeDirectory = System.Reflection.Assembly.GetEntryAssembly().Location;
            //string exePath = System.IO.Path.GetDirectoryName(exeDirectory);
            //string baseDirectory = Path.GetDirectoryName(exePath);
            //string rootFolder = Path.Combine(baseDirectory, "Config");
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var workingDirectory = Path.Combine(localAppData, @"Printer", @"Config");
            return Path.Combine(workingDirectory, "feeder.xml");
        }

        public string Update(string Parameter1, string NewValue1)
        {
            try
            {
                var filepath = GetXmlPath();
                // 读取 XML 文件
                var xmlDoc = new XmlDocument();
                xmlDoc.Load(filepath);
                // 更新参数值
                UpdateConfigParameter(xmlDoc, Parameter1, NewValue1);
                // 保存更新后的 XML 文件
                xmlDoc.Save(filepath);
                // 读取并显示更新后的参数值
                return Read(Parameter1);
            }
            catch
            {
                return "";
            }
        }

        // 更新参数值
        private void UpdateConfigParameter(XmlDocument xmlDoc, string paramName, string newValue)
        {
            var node = xmlDoc.SelectSingleNode("/Configuration/" + paramName);
            if (node != null)
            {
                node.InnerText = newValue;
            }
            else
            {
                var root = xmlDoc.DocumentElement;
                var newParameter = xmlDoc.CreateElement(paramName);
                newParameter.InnerText = newValue;
                root.AppendChild(newParameter);
            }
        }

        // 读取并显示参数值
        public string Read(string paramName)
        {
            var filepath = GetXmlPath();
            try
            {
                using (var fs = File.Open(filepath, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                }
            }
            catch (IOException)
            {
                Thread.Sleep(2000);
            }

            try
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.Load(filepath);
                var node = xmlDoc.SelectSingleNode("/Configuration/" + paramName);
                if (node != null) return node.InnerText;
            }
            catch
            {
            }

            return null;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                }

                disposedValue = true;
            }
        }

        ~XmlConfig()
        {
            Dispose(false);
        }
    }
}