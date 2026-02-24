using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using log4net;
using Newtonsoft.Json;

namespace Printer.Library;

public class XmlConfig
{
    public const string PrintConfig = "config.xml";
    public const string ServiceConfig = "service.xml";
    public const string ScanConfig = "scan.xml";
    public const string ScreenConfig = "screen.xml";
    public const string SmartConfig = "smart.xml";
    public const string FeederConfig = "feeder.xml";
    private static readonly ILog log = LogManager.GetLogger(typeof(XmlConfig));

    public void Create(string parameter1, string value1)
    {
        try
        {
            var filepath = GetXmlPath();
            if (!ValidationXml(filepath)) Insert(filepath, parameter1, value1);
            var filepath1 = GetXmlPath("service.xml");
            if (!ValidationXml(filepath1)) Insert(filepath1, parameter1, value1);
            var filepath2 = GetXmlPath("scan.xml");
            if (!ValidationXml(filepath2)) Insert(filepath2, parameter1, value1);
            var filepath3 = GetXmlPath("screen.xml");
            if (!ValidationXml(filepath3)) Insert(filepath3, parameter1, value1);
            var filepath4 = GetXmlPath("smart.xml");
            if (!ValidationXml(filepath4)) Insert(filepath4, parameter1, value1);
            var filepath5 = GetXmlPath("feeder.xml");
            if (!ValidationXml(filepath5)) Insert(filepath5, parameter1, value1);
        }
        catch (Exception ex)
        {
            log.Error("Create", ex);
        }
    }

    //
    private bool ValidationXml(string filepath)
    {
        if (!File.Exists(filepath)) return false;
        try
        {
            var doc = new XmlDocument();
            doc.Load(filepath);
            return true;
        }
        catch (XmlException ex)
        {
            log.Info($"XML 文件解析失败：{ex.Message}");
        }
        catch (Exception ex)
        {
            // 如果发生其他异常，输出错误消息
            log.Info($"发生了错误：{ex.Message}");
        }

        return false;
    }

    private void Insert(string filepath, string parameter1, string value1)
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
            AddConfigParameter(xmlDoc, root, parameter1, value1);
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

    // 添加配置参数
    private void AddConfigParameter(XmlDocument xmlDoc, XmlElement root, string paramName, string paramValue)
    {
        var parameter = xmlDoc.CreateElement(paramName);
        parameter.InnerText = paramValue;
        root.AppendChild(parameter);
    }

    private string GetXmlPath(string filename = "config.xml")
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var workingDirectory = Path.Combine(localAppData, @"Printer", @"Config");
        //string workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config");
        var filepath = Path.Combine(workingDirectory, filename);
        if (!Directory.Exists(workingDirectory)) Directory.CreateDirectory(workingDirectory);
        return filepath;
    }

    public void Update(string filename, string parameter1, string newValue1)
    {
        try
        {
            var filepath = GetXmlPath(filename);
            // 读取 XML 文件
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(filepath);
            // 更新参数值
            UpdateConfigParameter(xmlDoc, parameter1, newValue1);
            // 保存更新后的 XML 文件
            xmlDoc.Save(filepath);
        }
        catch (Exception ex)
        {
            log.Error("Update", ex);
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
            root!.AppendChild(newParameter);
        }
    }

    /// <summary>
    ///     检查其他插件是否已经启用
    /// </summary>
    /// <param name="v"></param>
    /// <exception cref="NotImplementedException"></exception>
    internal Dictionary<string, string> CheckPluginOpen()
    {
        try
        {
            var result = new Dictionary<string, string>
            {
                { ScanConfig, Read("OpenScan", ScanConfig) },
                { ScreenConfig, Read("OpenScreen", ScreenConfig) },
                { SmartConfig, Read("OpenSmart", SmartConfig) },
                { FeederConfig, Read("OpenFeeder", FeederConfig) }
            };
            return result;
        }
        catch (Exception ex)
        {
            log.Error("ReadAll", ex);
        }

        return null;
    }

    public Dictionary<string, string> ReadAll(string parameter1)
    {
        try
        {
            var result = new Dictionary<string, string>
            {
                { PrintConfig, Read(parameter1) },
                { ServiceConfig, Read(parameter1, ServiceConfig) },
                { ScanConfig, Read(parameter1, ScanConfig) },
                { ScreenConfig, Read(parameter1, ScreenConfig) },
                { SmartConfig, Read(parameter1, SmartConfig) },
                { FeederConfig, Read(parameter1, FeederConfig) }
            };
            return result;
        }
        catch (Exception ex)
        {
            log.Error("ReadAll", ex);
        }

        return null;
    }

    public async Task UpdateAll(string parameter1, string value1)
    {
        try
        {
            var filepath = GetXmlPath();
            await IsReading(filepath);
            Update(filepath, parameter1, value1);

            var filepath1 = GetXmlPath("service.xml");
            await IsReading(filepath1);
            Update(filepath1, parameter1, value1);

            var filepath2 = GetXmlPath("scan.xml");
            await IsReading(filepath2);
            Update(filepath2, parameter1, value1);

            var filepath3 = GetXmlPath("screen.xml");
            await IsReading(filepath3);
            Update(filepath3, parameter1, value1);

            var filepath4 = GetXmlPath("smart.xml");
            await IsReading(filepath4);
            Update(filepath4, parameter1, value1);

            var filepath5 = GetXmlPath("feeder.xml");
            await IsReading(filepath5);
            Update(filepath5, parameter1, value1);
        }
        catch (Exception ex)
        {
            log.Error("UpdateAll", ex);
        }
    }

    public void UpdateScan(string parameter1, string value1)
    {
        try
        {
            //string filepath = GetXmlPath("config.xml");
            //Update(filepath, Parameter1, Value1);
            var filepath2 = GetXmlPath("scan.xml");
            Update(filepath2, parameter1, value1);
        }
        catch (Exception ex)
        {
            log.Error("UpdateScan", ex);
        }
    }

    public void UpdateFeeder(string parameter1, string value1)
    {
        try
        {
            //string filepath = GetXmlPath("config.xml");
            //Update(filepath, Parameter1, Value1);
            var filepath2 = GetXmlPath("feeder.xml");
            Update(filepath2, parameter1, value1);
            log.Info($"UpdateFeeder Parameter1 {parameter1} Value1 {value1}");
        }
        catch (Exception ex)
        {
            log.Error("UpdateFeeder", ex);
        }
    }

    public void UpdateService(string parameter1, string value1)
    {
        try
        {
            //string filepath = GetXmlPath("config.xml");
            //Update(filepath, Parameter1, Value1);
            var filepath1 = GetXmlPath("service.xml");
            Update(filepath1, parameter1, value1);
        }
        catch (Exception ex)
        {
            log.Error("UpdateScan", ex);
        }
    }

    public void UpdateScreen(string parameter1, string value1)
    {
        try
        {
            //string filepath = GetXmlPath("config.xml");
            //Update(filepath, Parameter1, Value1);
            var filepath2 = GetXmlPath("screen.xml");
            Update(filepath2, parameter1, value1);
        }
        catch (Exception ex)
        {
            log.Error("UpdateScreen", ex);
        }
    }

    public void UpdateSmart(string parameter1, string value1)
    {
        try
        {
            //string filepath = GetXmlPath("config.xml");
            //Update(filepath, Parameter1, Value1);
            var filepath2 = GetXmlPath("smart.xml");
            Update(filepath2, parameter1, value1);
        }
        catch (Exception ex)
        {
            log.Error("UpdateSmart", ex);
        }
    }

    public T Read<T>(string paramName, string filename = "config.xml")
    {
        try
        {
            var filepath = GetXmlPath(filename);
            _ = IsReading(filepath);
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(filepath);
            var node = xmlDoc.SelectSingleNode("/Configuration/" + paramName);
            if (node != null) return JsonConvert.DeserializeObject<T>(node.InnerText);
        }
        catch (Exception ex)
        {
            log.Error("CreateConfig", ex);
        }

        return default;
    }


    // 读取并显示参数值
    public string Read(string paramName, string filename = "config.xml")
    {
        try
        {
            var filepath = GetXmlPath(filename);
            _ = IsReading(filepath);
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(filepath);
            var node = xmlDoc.SelectSingleNode("/Configuration/" + paramName);
            if (node != null) return node.InnerText;
        }
        catch (Exception ex)
        {
            log.Error("Read", ex);
        }

        return null;
    }

    public async Task<bool> IsReading(string filePath, int times = 0)
    {
        if (times > 5) return true;
        try
        {
            using var fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
            return false;
        }
        catch (IOException)
        {
            await Task.Delay(1000);
            return await IsReading(filePath, times + 1);
        }
    }
}