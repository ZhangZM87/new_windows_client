using System;
using System.Runtime.InteropServices;

namespace PrinterCore.Model.WinModel;

[StructLayout(LayoutKind.Sequential)]
public struct JOB_INFO_2
{
    public int JobId;
    public string pPrinterName;
    public string pMachineName;
    public string pUserName;
    public string pDocument;
    public string pNotifyName;
    public string pDatatype;
    public string pPrintProcessor;
    public string pParameters;
    public string pDriverName;
    public IntPtr pDevMode;
    public string pStatus;
    public IntPtr pSecurityDescriptor;
    public int Status;
    public int Priority;
    public int Position;
    public int StartTime;
    public int UntilTime;
    public int TotalPages;
    public int Size;
    public SYSTEMTIME Submitted;
    public int Time;
    public int PagesPrinted;
}