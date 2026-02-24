using System.Text;
using WPFLocalizeExtension.Extensions;

namespace CustomControlLibrary.Library;

public static class LangHelper
{
    private static string assemblyName = "CustomControlLibrary";

    public static string GetServiceLang(string lang)
    {
        if (!string.IsNullOrEmpty(lang))
        {
            switch (lang)
            {
                case "fil-PH":
                case "en":
                    return "en";
                default:
                    break;
            }
        }
        return "zh-CN";
    }

    /// <summary>
    /// 根据关键字获取当前语言环境下的提示信息
    /// </summary>
    /// <param name="key"></param>
    /// <param name="resourceFileName"></param>
    /// <returns></returns>
    public static string GetLocalizedString(string key, string resourceFileName = "Lang")
    {
        // Build up the fully-qualified name of the key
        //var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
        var fullKey = assemblyName + ":" + resourceFileName + ":" + key;
        var locExtension = new LocExtension(fullKey);
        locExtension.ResolveLocalizedValue(out string localizedString);
        return localizedString;
    }


    public static T GetLocalizedString<T>(string key, string resourceFileName = "Lang")
    {
        //var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
        var fullKey = assemblyName + ":" + resourceFileName + ":" + key;
        return LocExtension.GetLocalizedValue<T>(fullKey);
    }

    public static string GetLocalizedString(string resourceFileName = "Lang", params string[] keys)
    {
        //var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
        StringBuilder stringBuilder = new StringBuilder();
        foreach (var key in keys)
        {
            var fullKey = assemblyName + ":" + resourceFileName + ":" + key;
            var localizedValue = LocExtension.GetLocalizedValue<string>(fullKey);
            stringBuilder.Append(localizedValue);
        }
        return stringBuilder.ToString();
    }

    public static string GetLocalizedString(string key, string resourceFileName = "Lang", params object[] formatArgs)
    {
        // Build up the fully-qualified name of the key
        //var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
        var fullKey = assemblyName + ":" + resourceFileName + ":" + key;
        var locExtension = new LocExtension(fullKey);
        locExtension.ResolveLocalizedValue(out string localizedString);

        // Format the string if format arguments are provided
        if (formatArgs != null && formatArgs.Length > 0)
        {
            localizedString = string.Format(localizedString, formatArgs);
        }

        return localizedString;
    }
}