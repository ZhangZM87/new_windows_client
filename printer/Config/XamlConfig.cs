using Printer.Library;
using PrinterUtility.Config;

namespace Printer.Config
{
    internal class XamlConfig:IInitialize
    {
        public int Order()
        {
            return 999;
        }

        public void Initialize()
        {
            var xmlConfig = new XmlConfig();
            xmlConfig.Create("Name", "无人自助打印");
        }
    }
}
