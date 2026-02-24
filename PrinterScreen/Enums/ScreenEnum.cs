namespace PrinterScreen.Enums
{
    public enum ScreenStatusEnum
    {
        /// <summary>
        ///     正常 （轮询广告）
        /// </summary>
        None = 0,

        /// <summary>
        ///     打印中
        /// </summary>
        Printing,

        /// <summary>
        ///     打印完成
        /// </summary>
        Complete,

        /// <summary>
        ///     打印失败
        /// </summary>
        Failed
    }
}