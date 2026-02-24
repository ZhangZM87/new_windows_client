using System;
using System.Runtime.InteropServices;

namespace PrinterCore.Model.WinModel;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
public struct PRINTER_INFO_2
{
    public int Flags;
    public IntPtr pDescription;
    public IntPtr pName;
    public IntPtr pDevMode;
    public IntPtr SepFile;
    public IntPtr PrintProcessor;
    public IntPtr pDatatype;
    public IntPtr Parameters;
    public IntPtr SecurityDescriptor;
    public IntPtr pEnviro;
    public IntPtr pDevInfo;
}