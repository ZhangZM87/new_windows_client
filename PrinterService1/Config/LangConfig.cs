using System;
using System.Collections.Generic;
using log4net;
using PrinterService.Helper;
using PrinterUtility.Config;
using WPFLocalizeExtension.Engine;
using WPFLocalizeExtension.Providers;

namespace PrinterService.Config
{
    internal class LangConfig : IInitialize
    {

        private static readonly ILog Log = LogManager.GetLogger(typeof(LangConfig));

        public int Order()
        {
            return 0;
        }

        public void Initialize()
        {
            InitLang();
        }

        private void InitLang()
        {

            var lang = Properties.Settings.Default.Lang;
            if (!string.IsNullOrEmpty(lang))
            {
                // 设置新的区域性
                WPFLocalizeExtension.Engine.LocalizeDictionary.Instance.Culture =
                    System.Globalization.CultureInfo.GetCultureInfo(lang);

            }
            else
            {
                var culture = new System.Globalization.CultureInfo("zh-CN");
                LocalizeDictionary.Instance.Culture = culture;
            }
            (LocalizeDictionary.Instance.DefaultProvider as ResxLocalizationProvider).SearchCultures =
                new List<System.Globalization.CultureInfo>()
                {
                    System.Globalization.CultureInfo.GetCultureInfo("zh-CN"),
                    System.Globalization.CultureInfo.GetCultureInfo("en"),
                };
            LocalizeDictionary.Instance.OutputMissingKeys = true;
            LocalizeDictionary.Instance.MissingKeyEvent += Instance_MissingKeyEvent;
        }

        private void Instance_MissingKeyEvent(object sender, MissingKeyEventArgs e)
        {
            // Test of FallbackBehavior.
            if (e.Key == "UndefinedKey")
                return;
            try
            {
                var value = LangHelper.GetLocalizedString(e.Key);
                e.MissingKeyResult = value;
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
        }
    }
}
