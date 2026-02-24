namespace PrinterCommon.Models.DbModel;

public class AppSetting
{
    public int Id { get; set; }

    /// <summary>
    ///     插件名称
    /// </summary>
    public string Plugin { get; set; }

    /// <summary>
    ///     插件是否正在运行
    /// </summary>
    public bool Running { get; set; }

    /// <summary>
    ///     插件是否一直运行
    /// </summary>
    public bool AlwaysRunning { get; set; }
}