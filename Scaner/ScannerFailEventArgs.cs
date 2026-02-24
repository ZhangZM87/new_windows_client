namespace Scaner;

public class ScannerFailEventArgs(string errMessage)
{
    public string ErrMessage { get; set; } = errMessage;
    public string[] Param { get; set; } = [];
}