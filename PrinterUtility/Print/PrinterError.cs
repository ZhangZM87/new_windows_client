using log4net;

namespace PrinterUtility.Print;

public class PrinterError
{
    private static readonly ILog log = LogManager.GetLogger(typeof(PrinterError));

    public PrinterError()
    {
    }

    public PrinterError(string englishDescription, string chineseDescription, int alertCode)
    {
        EnglishDescription = englishDescription;
        ChineseDescription = chineseDescription;
        AlertCode = alertCode;
    }

    public string EnglishDescription { get; set; } // 错误信息英文
    public string ChineseDescription { get; set; } // 错误信息中文
    public int AlertCode { get; set; } // 错误代码
    public string ErrorOrigin { get; set; }
    public string JobId { get; set; }

    public int Id { get; set; }

    public override string ToString()
    {
        return
            $"Code: {AlertCode}, English: {EnglishDescription}, Chinese: {ChineseDescription}, ErrorOrigin: {ErrorOrigin}, JobId: {JobId}";
    }
}