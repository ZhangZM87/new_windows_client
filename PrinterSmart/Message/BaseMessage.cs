namespace PrinterSmart.Message;

public class BaseMessage(string message)
{
    public string Message { get; set; } = message;
}