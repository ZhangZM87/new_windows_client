using System;
using WPFLocalizeExtension.Extensions;

namespace Printer.Library
{
    internal class LangHelper
    {
        /// <summary>
        /// 根据关键字获取当前语言环境下的提示信息
        /// </summary>
        /// <param name="key"></param>
        /// <param name="resourceFileName"></param>
        /// <returns></returns>
        public static string GetLocalizedString(string key, string resourceFileName = "Lang")
        {
            // Build up the fully-qualified name of the key
            var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            var fullKey = assemblyName + ":" + resourceFileName + ":" + key;
            var locExtension = new LocExtension(fullKey);
            locExtension.ResolveLocalizedValue(out string localizedString);

            return localizedString;
        }


        public static string GetServiceLang
        {
            get
            {
                if (!string.IsNullOrEmpty(Properties.Settings.Default.Lang))
                {
                    switch (Properties.Settings.Default.Lang)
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
        }

        public static string GetLocalizedString(string key, string resourceFileName = "Lang", params object[] formatArgs)
        {
            // Build up the fully-qualified name of the key
            var assemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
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
}
