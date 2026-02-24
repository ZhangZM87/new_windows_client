using System.Collections.Generic;
using System.IO;

namespace PrinterFeeder.Library;

public static class GlobalDrivers
{
    public static List<DriveInfo> driverList { get; set; } = new();

    public static void Add(DriveInfo item)
    {
        if (item != null) driverList.Add(item);
    }

    public static void Pop()
    {
        if (driverList.Count == 0) return;
        var item = driverList[driverList.Count - 1];
        driverList.Remove(item);
    }

    public static void Remove(DriveInfo item)
    {
        driverList.Remove(item);
    }

    public static void Modify(int index, DriveInfo newItem)
    {
        if (index >= 0 && index < driverList.Count) driverList[index] = newItem;
    }
}