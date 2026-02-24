using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using log4net;

namespace PrinterSmart.Library;

public class XmlConfig
{
    private static readonly ILog log = LogManager.GetLogger(typeof(XmlConfig));

    public bool Create(string Parameter1, string Value1)
    {
        var filepath = GetXmlPath();
        if (File.Exists(filepath)) return true;
        try
        {
            // 创建一个 XmlDocument 对象
            var xmlDoc = new XmlDocument();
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
            return true;
        }
        catch (Exception ex)
        {
            log.Error("CreateConfig", ex);
            return false;
        }
    }

    // 添加配置参数
    private void AddConfigParameter(XmlDocument xmlDoc, XmlElement root, string paramName, string paramValue)
    {
        var parameter = xmlDoc.CreateElement(paramName);
        parameter.InnerText = paramValue;
        root.AppendChild(parameter);
    }

    private string GetXmlPath()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var workingDirectory = Path.Combine(localAppData, @"Printer", @"Config");
        return Path.Combine(workingDirectory, "smart.xml");
    }

    private string GetXmlPath(string fileName)
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var workingDirectory = Path.Combine(localAppData, @"Printer", @"Config");
        return Path.Combine(workingDirectory, fileName);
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

    public async void isReading(string filePath, int times = 0)
    {
        if (times > 5) return;
        try
        {
            using (var fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
            {
            }
        }
        catch (IOException)
        {
            await Task.Delay(1000);
            isReading(filePath, times + 1);
        }
    }

    // 读取并显示参数值s
    public string Read(string paramName)
    {
        var filepath = GetXmlPath();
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

    // 读取并显示参数值s
    public string Read(string paramName, string fileName)
    {
        var filepath = GetXmlPath(fileName);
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
}