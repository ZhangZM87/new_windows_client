namespace PrinterSmart.Enum;

/// <summary>
///     文件接收状态
/// </summary>
public enum FileReceivingStatus
{
    /// <summary>
    ///     正在接收文件
    /// </summary>
    ReceivingFile = 0,

    /// <summary>
    ///     接收文件失败
    /// </summary>
    ReceivingFail,

    /// <summary>
    ///     正在下载
    /// </summary>
    ReceivingDownLoading,

    /// <summary>
    ///     下载失败
    /// </summary>
    ReceivingDownLoadFail,

    /// <summary>
    ///     下载成功
    /// </summary>
    ReceivingDownLoadSuccess
}