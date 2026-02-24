using System.Collections.Generic;

namespace PrinterScan.Library;

public static class GlobalVariables
{
    public static List<string> GlobalStringList { get; set; } = new();

    public static void Add(string item)
    {
        GlobalStringList.Add(item);
    }

    public static void Pop()
    {
        if (GlobalStringList.Count == 0) return;
        var item = GlobalStringList[GlobalStringList.Count - 1];
        GlobalStringList.Remove(item);
    }

    public static void Remove(string item)
    {
        GlobalStringList.Remove(item);
    }

    public static void Clear()
    {
        GlobalStringList.Clear();
    }

    public static void Modify(string oldValue, string newValue)
    {
        var index = GlobalStringList.IndexOf(oldValue);
        if (index != -1) GlobalStringList[index] = newValue;
    }
}