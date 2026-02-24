using PrinterCommon.Enum;

namespace PrinterService.Services
{
    internal class SystemService
    {
        public static SystemServiceEnum Service { get; private set; }

        static SystemService()
        {
            Service = SystemServiceEnum.None;
            switch (Properties.Settings.Default.API_URL)
            {
                case "http://api.jingzaowu.com":
                case "https://api.jingzaowu.com":
                    break;
                case "http://pc.iprinter.com.tw":
                case "https://pc.iprinter.com.tw":
                    Service = SystemServiceEnum.Twain;
                    break;
                default:
                    break;
            }
        }

    }
}
