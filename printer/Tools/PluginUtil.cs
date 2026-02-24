using System.Collections.Generic;
using System.Linq;
using Printer.Library;

namespace Printer.Tools;

internal class PluginUtil
{
    public static bool CheckPluginOpen(out string pluginName)
    {
        var xmlConfig = new XmlConfig();
        pluginName = string.Empty;
        var result = xmlConfig.CheckPluginOpen();
        var first = result.FirstOrDefault(k => k.Value == "1");
        if (first is KeyValuePair<string, string> pair)
            switch (pair.Key)
            {
                case XmlConfig.ScanConfig:
                    pluginName = "智慧触屏终端";
                    return true;
                case XmlConfig.ScreenConfig:
                    pluginName = "广告展示终端";
                    return true;
                //case XmlConfig.SmartConfig:
                //    pluginName = "电脑计费收银台";
                //    return true;
                case XmlConfig.FeederConfig:
                    pluginName = "一区定制";
                    return true;
            }

        return false;
    }
}