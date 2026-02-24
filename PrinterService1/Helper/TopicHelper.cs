using PrinterService.Constant;

namespace PrinterService.Helper
{
    internal class TopicHelper
    {

        public static string MapperTopic => InitTopic(Topics.DefaultPushTopic);
        /// <summary>
        /// 扫描文件
        /// </summary>
        public static string ScanDevice => InitTopic(Topics.GetEvent);
        /// <summary>
        /// 发布打印机状态topic
        /// </summary>
        /// <returns></returns>
        public static string PrinterPushStatusTopic => InitTopic(Topics.DefaultPushTopic);
        /// <summary>
        /// 获取打印机新任务topic
        /// </summary>
        /// <returns></returns>
        public static string NewOrder => InitTopic(Topics.NewOrder);
        /// <summary>
        /// 获取设备详情topic
        /// </summary>
        /// <returns></returns>
        public static string DeviceDetails => InitTopic(Topics.DeviceDetails);

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public static string UpdateTopic => InitTopic(Topics.Update);

        /// <summary>
        /// 移除设备
        /// </summary>
        /// <returns></returns>
        public static string RemoveDevice => InitTopic(Topics.RemoveDevice);

        /// <summary>
        /// 添加新设备
        /// </summary>
        /// <returns></returns>
        public static string AddDevice => InitTopic(Topics.NewDevice);

        /// <summary>
        /// 初始化
        /// </summary>
        public static string Initialize => InitTopic(Topics.Initialize);

        /// <summary>
        /// 重启
        /// </summary>
        /// <returns></returns>
        public static string Restart => InitTopic(Topics.Restart);

        /// <summary>
        /// 
        /// </summary>
        public static string Reboot => InitTopic(Topics.Reboot);

        /// <summary>
        /// 通用mqtt
        /// </summary>
        public static string GetEvent => InitTopic(Topics.GetEvent);

        private static string InitTopic(string topic)
        {
            var sn = Properties.Settings.Default.DeviceSn;
            return $"{topic}/{sn}";
        }

        public static string Ping()
        {
            var sn = Properties.Settings.Default.DeviceSn;
            return $"{Topics.Ping}/{sn}";
        }

    }
}
