namespace PrinterService.Constant;

internal static class Topics
{
    /// <summary>
    ///     测试
    /// </summary>
    public const string Test = "Test";

    /// <summary>
    ///     新订单
    /// </summary>
    public const string NewOrder = "cloud/win/waitPrintJob";

    /// <summary>
    /// 保持连接
    /// </summary>
    public const string Ping = "cloud/win/ping";

    /// <summary>
    /// 设备详情
    /// </summary>
    public const string DeviceDetails = "cloud/win/deviceDetail";

    /// <summary>
    /// 添加设备
    /// </summary>
    public const string NewDevice = "cloud/win/newDevice";

    /// <summary>
    /// 移除设备
    /// </summary>
    public const string RemoveDevice = "cloud/win/removeDevice";

    /// <summary>
    /// 设备更新
    /// </summary>
    public const string Update = "cloud/win/update";

    /// <summary>
    /// 初始化
    /// </summary>
    public const string Initialize = "cloud/win/initialize";

    /// <summary>
    /// 推送状态
    /// </summary>
    public const string DefaultPushTopic = "mqtt/mapper";

    /// <summary>
    ///  重启软件
    /// </summary>
    public const string Restart = "cloud/win/restart";

    /// <summary>
    /// 重启电脑
    /// </summary>

    public const string Reboot = "cloud/win/reboot";

    /// <summary>
    /// 通用事件订阅
    /// </summary>
    public const string GetEvent = "cloud/win/getEvent";


}