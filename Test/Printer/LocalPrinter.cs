using System.Diagnostics;
using System.Drawing.Printing;

namespace Test.Printer;

public class LocalPrinter
{
    public void PaperSizes(string printerName)
    {
        var prtdoc = new PrintDocument();
        prtdoc.PrinterSettings.PrinterName = printerName;
        foreach (PaperSize ps in prtdoc.PrinterSettings.PaperSizes)
        {
            Debug.WriteLine(ps.PaperName);
            Debug.WriteLine(nameof(ps.Kind));
        }
    }
}