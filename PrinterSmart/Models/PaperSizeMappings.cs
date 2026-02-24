using System.Collections.Generic;

namespace PrinterSmart.Models;

internal class PaperSizeMappings
{
    public static Dictionary<int, string> SizeMappings = new()
    {
        { 1, "DMPAPER_LETTER" },
        { 2, "DMPAPER_LETTER" },
        { 5, "DMPAPER_LEGAL" },
        { 42, "DMPAPER_9X11" },
        { 45, "DMPAPER_10X11" }
    };

    public static string GetSizeConstant(int size)
    {
        if (SizeMappings.ContainsKey(size))
            return SizeMappings[size];
        return null;
    }
}