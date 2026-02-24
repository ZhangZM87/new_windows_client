namespace PrinterSmart.Message;

/// <summary>
///     打印机尺寸不支持
/// </summary>
public sealed class SizeNotSupportedMessage(string message) : BaseMessage(message)
{
}