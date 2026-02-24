using System.Diagnostics;

namespace PrinterUtility.Util;

public static class ProcessUtil
{
    public static void KellProcess(string processName)
    {
        var processes = Process.GetProcessesByName(processName);
        foreach (var item in processes)
        {
            item.Kill();
            item.WaitForExit();
        }
    }
}