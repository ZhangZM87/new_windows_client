using System;
using System.IO;
using System.Security.AccessControl;
using System.Xml;
using log4net;

namespace PrinterClient
{
    public class XmlConfig : IDisposable
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(XmlConfig));
        private bool disposedValue;

        void IDisposable.Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public void Create(string Parameter1, string Value1)
        {
            try
            {
                var filepath = GetXmlPath("config.xml");
                if (!File.Exists(filepath)) insert(filepath, Parameter1, Value1);
                SetAccess(filepath);
                var filepath1 = GetXmlPath("service.xml");
                if (!File.Exists(filepath1)) insert(filepath1, Parameter1, Value1);
                SetAccess(filepath1);
                var filepath2 = GetXmlPath();
                if (!File.Exists(filepath2)) insert(filepath2, Parameter1, Value1);
                SetAccess(filepath2);
            }
            catch (Exception ex)
            {
                log.Error("Create", ex);
            }
        }

        private void insert(string filepath, string Parameter1, string Value1)
        {
            // 创建一个 XmlDocument 对象
            var xmlDoc = new XmlDocument();
            try
            {
                // 创建 XML 声明并添加到 XML 文档中
                var xmlDeclaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                xmlDoc.AppendChild(xmlDeclaration);
                // 创建根节点
                var root = xmlDoc.CreateElement("Configuration");
                xmlDoc.AppendChild(root);
                // 添加配置参数
                AddConfigParameter(xmlDoc, root, Parameter1, Value1);
                // 保存 XML 文件
                xmlDoc.Save(filepath);
                // 读取 XML 文件
                //ReadConfigFile("config.xml");
                log.Info($"filepath:{filepath}");
            }
            catch (Exception ex)
            {
                log.Error("CreateConfig", ex);
            }
            finally
            {
                xmlDoc = null;
            }
        }

        public void SetAccess(string filepath)
        {
            try
            {
                // 获取文件的访问控制列表
                var fileSecurity = File.GetAccessControl(filepath);
                // 添加完全控制权限给当前用户
                fileSecurity.AddAccessRule(new FileSystemAccessRule(Environment.UserName, FileSystemRights.FullControl,
                    AccessControlType.Allow));
                // 设置文件的访问控制列表
                File.SetAccessControl(filepath, fileSecurity);
                SecurityInfo.SetSecurityInfo(filepath);
            }
            catch (Exception ex)
            {
                log.Error("SetAccess", ex);
            }
        }

        // 添加配置参数
        private void AddConfigParameter(XmlDocument xmlDoc, XmlElement root, string paramName, string paramValue)
        {
            var parameter = xmlDoc.CreateElement(paramName);
            parameter.InnerText = paramValue;
            root.AppendChild(parameter);
        }

        private string GetXmlPath(string filename = "scan.xml")
        {
            //string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
            //string parentDirectory = Path.GetDirectoryName(currentDirectory);
            //parentDirectory = Path.GetDirectoryName(parentDirectory);
            //string workingDirectory = Path.Combine(parentDirectory, "Config");

            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var workingDirectory = Path.Combine(localAppData, @"Printer", @"Config");
            var filepath = Path.Combine(workingDirectory, filename);
            //log.Info($"GetXmlPath:{filepath}");
            if (!Directory.Exists(workingDirectory)) Directory.CreateDirectory(workingDirectory);
            return filepath;
        }

        // 读取 XML 文件
        private void ReadConfigFile(string fileName)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(fileName);
            var nodeList = xmlDoc.SelectNodes("/Configuration/*");
            foreach (XmlNode node in nodeList)
            {
                // Console.WriteLine($"{node.Name}: {node.InnerText}");
            }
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
            catch (Exception ex)
            {
                log.Error("CreateConfig", ex);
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
        public string Read(string paramName, string filename = "scan.xml")
        {
            var filepath = GetXmlPath(filename);
            try
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.Load(filepath);
                var node = xmlDoc.SelectSingleNode("/Configuration/" + paramName);
                if (node != null) return node.InnerText;
            }
            catch (Exception ex)
            {
                log.Error("CreateConfig", ex);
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