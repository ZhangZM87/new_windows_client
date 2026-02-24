namespace PrinterCore.Core;

public interface IListener
{
    /// <summary>
    ///     开始监听
    /// </summary>
    /// <returns></returns>
    void StartListener();

    /// <summary>
    ///     结束监听
    /// </summary>
    /// <returns></returns>
    void StopListener();
}