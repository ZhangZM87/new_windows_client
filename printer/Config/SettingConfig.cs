using Printer.Service;
using PrinterCommon.Constant;
using PrinterUtility.Config;

namespace Printer.Config
{
    internal class SettingConfig : IInitialize
    {
        public void Initialize()
        {
            var operationQueue = bool.TryParse(SettingService.Read(SettingConstant.OPERATION_QUEUE), out _);
            if (!operationQueue)
            {
                SettingService.Add(SettingConstant.OPERATION_QUEUE, "True");
            }
            var pluginQueueShow = bool.TryParse(SettingService.Read(SettingConstant.PLUGIN_QUEUE_SHOW), out _);
            if (!pluginQueueShow)
            {
                SettingService.Add(SettingConstant.PLUGIN_QUEUE_SHOW, "True");
            }
            var autoReboot = bool.TryParse(SettingService.Read(SettingConstant.AUTO_REBOOT), out _);

            if (!autoReboot)
            {
                SettingService.Add(SettingConstant.AUTO_REBOOT, "True");
            }
            // adobe 默认关闭
            //var useAdobe = bool.TryParse(SettingService.Read(SettingConstant.UseAdobe), out _);
            //if (!useAdobe)
            //{
            //    SettingService.Add(SettingConstant.UseAdobe, "True");
            //}

        }

        public int Order()
        {
            return 0;
        }
    }
}
