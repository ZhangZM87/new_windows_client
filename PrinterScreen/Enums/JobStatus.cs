namespace PrinterScreen.Enums
{
    internal enum JobStatus
    {
        /// <summary>
        ///  无状态
        /// </summary>
        None = 0,
        /// <summary>
        /// 打印中
        /// </summary>
        Printing,
        /// <summary>
        /// // 打印完成
        /// </summary>
        PrintCompleted,
        /// <summary>
        /// // 打印失败
        /// </summary>
        PrintFailed
    }
}