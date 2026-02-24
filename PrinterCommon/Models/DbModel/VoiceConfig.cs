namespace PrinterCommon.Models.DbModel;

public class VoiceConfig
{
    public int Id { get; set; }

    /// <summary>
    ///     对应控件名
    /// </summary>
    public string Tag { get; set; }

    /// <summary>
    ///     是否选中
    /// </summary>
    public bool Checked { get; set; }

    /// <summary>
    ///     文本内容
    /// </summary>
    public string Content { get; set; }

    /// <summary>
    ///     文件路径
    /// </summary>

    public string FilePath { get; set; }

    /// <summary>
    ///     条件
    /// </summary>

    public string Conditions { get; set; }

    /// <summary>
    ///     条件限制
    /// </summary>
    public string Limit { get; set; }
}