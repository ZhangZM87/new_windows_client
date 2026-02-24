using NamedPipe;
using NamedPipe.Messages;
using PrinterService.Properties;
namespace PrinterService.Services
{
    internal class LangService :IMessageHandler<LangChangedMessage>
    {
        public void Handle(LangChangedMessage message)
        {
            var lang=  message.Lang;
            // 确保选中的语言不是空值
            if (string.IsNullOrEmpty(lang)) return;
            //// 设置新的区域性（例如更新当前的文化）
            WPFLocalizeExtension.Engine.LocalizeDictionary.Instance.Culture =
                System.Globalization.CultureInfo.GetCultureInfo(lang);
            // 保存选中的语言到设置中
            Settings.Default.Lang = lang;
            // 确保设置保存
            Settings.Default.Save();
        }
    }
}
