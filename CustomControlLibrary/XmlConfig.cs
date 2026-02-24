using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using log4net;

namespace CustomControlLibrary;

public class XmlConfig : IDisposable
{
    private static readonly ILog log = LogManager.GetLogger(typeof(XmlConfig));
    private bool _disposedValue;

    void IDisposable.Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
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

    public async void UpdateAll(string parameter1, string value1)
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

    protected virtual void Dispose(bool disposing)
    {
        if (_disposedValue) return;
        if (disposing)
        {
        }

        _disposedValue = true;
    }

    ~XmlConfig()
    {
        Dispose(false);
    }
}