namespace PrinterSmart.Message;

internal class WinJobDeletedMessage
{
    public WinJobDeletedMessage(int jobId)
    {
        this.jobId = jobId;
    }

    public int jobId { get; private set; }
}