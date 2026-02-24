using System.Collections.Generic;
using PrinterCommon.Models;

namespace PrinterCommon.Statics;

public static class GlobalFilePages
{
    public static List<FilePage> FilePages { get; set; } = new();

    public static void Add(FilePage item)
    {
        if (item != null) FilePages.Add(item);
    }

    public static void Pop()
    {
        if (FilePages.Count == 0) return;
        var item = FilePages[FilePages.Count - 1];
        FilePages.Remove(item);
    }

    public static void Remove(FilePage item)
    {
        FilePages.Remove(item);
    }

    public static void Modify(int index, FilePage newItem)
    {
        if (index >= 0 && index < FilePages.Count) FilePages[index] = newItem;
    }
}