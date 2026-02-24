namespace PrinterSmart.Message;

internal class WinJobAddedMessage(string printerName, int jobId)
{
    public int JobId { get; private set; } = jobId;
    public string PrinterName { get; private set; } = printerName;
}