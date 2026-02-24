using System;

namespace PrinterSmart.Message;

/// <summary>
///     支持回调函数的消息
/// </summary>
/// <param name="message"></param>
/// <param name="callBack"></param>
public sealed class CallBackMessage(string message, Action callBack) : BaseMessage(message)
{
    public Action CallBack { get; set; } = callBack;
}