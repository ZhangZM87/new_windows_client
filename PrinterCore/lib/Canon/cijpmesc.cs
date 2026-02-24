using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace PrinterCore.lib;

internal class Escape
{
    public delegate bool IsMaintenanceAppSupportEntryPoint(IntPtr phPrinter);

    public delegate bool IsModelDependentInstalledEntryPoint(IntPtr phPrinter);

    // EscapeCode
    private const int ESCAPECODE_CIJPM_SDK_MODULE_PATH = 0x00b272c9;
    private const int ESCAPECODE_CIJPM_SDK_ISSUPPORTED = 0x00b272ce;

    // Signature and Version
    private const int CIJPM_SDK_PATHINFO_SIGNATURE = 0x636e6e66;
    private const int CIJPM_SDK_PATHINFO_VER = 0x00010000;
    private const int CIJPM_SDK_PATHINFO_VER2 = 0x00020000;


    // AppBuild
    private const int CIJPM_SDK_PATHINFO_APPBUILD_64 = 64;
    private const int CIJPM_SDK_PATHINFO_APPBUILD_32 = 32;

    private const string
        CIJPM_SDK_MEMORY_PATHINFO_FORMAT = "CanonIJCnmPMSDK"; //"CanonIJCnmPMSDK%08x%08x"; // process ID and thread ID

    private const int CIJPM_SDK_MEMORY_PATHINFO_LENGTH = 31; // string length
    private const int CIJPM_SDK_MEMORY_PATHINFO_BUFSIZE = 2 * 2 * 260 + 1;
    private const string SZ_ISMODELDEPENDENTINSTALLEDENTRYPOINT = "IsModeldependentInstalledEntryPoint";

    private const int
        LOAD_WITH_ALTERED_SEARCH_PATH = 0x00000008; //For Win32API Argment's parameter(a kind of search path method)

    private const string SZ_ISMAINTENANCEAPPSUPPORTENTRYPOINT = "IsMaintenanceAppSupportEntryPoint";

    /*
     * UI module name
     */
    private const string CIJPM_UI_MODULE_NAME = "cnmpaui.dll";

    /*
     *
     */
    private const int MAX_PATH = 260;

    /*
     * Maintenance Application Registry key
     */
    private const string CIJPM_SUBKEY_MNTAPP = "SOFTWARE\\Canon\\cnmpa";
    private const string CIJPM_VALNAME_MNTAPP = "Path";

    /*
     * Driver Version
     */
    private const int CIJPM_V4DRIVER_VERSION = 4;

    // maintenance support type
    private const int CIJPM_MNTSUPPORTTYPE_DRIVERUI = 1;
    private const int CIJPM_MNTSUPPORTTYPE_MAINTENANCEAPP = 2;

    // Escape Function Number
    private const int QUERYESCSUPPORT = 8;

    /*
     * SDK module name
     */
    private static string CIJPM_SDK_MODULE_NAME = "";
    /*
     *  CIJPM_GetModulePath
     *
     *  ARGUMENTS
     *   strPrinter : PrinterName
     *
     *  RETURN
     *   Non-NULL :  The full path of SDK Access Module
     *   NULL     :  SDK is not supported or error occurs
     */

    [DllImport("winspool.drv", CharSet = CharSet.Auto)]
    public static extern bool OpenPrinter(string strPrinter, out IntPtr hPrinter, IntPtr pDef);

    [DllImport("Winspool.drv", CharSet = CharSet.Auto)]
    public static extern bool ClosePrinter(IntPtr hPrinter);

    public static string CIJPM_GetModulePath(string strPrinter)
    {
        string lpszPathW = null;
        var iNeeded = 0;
        var iEscapeID = ESCAPECODE_CIJPM_SDK_MODULE_PATH;
        var pEscapeID = IntPtr.Zero;
        var hDC = IntPtr.Zero;
        CIJPM_SDK_PATHINFO cijPathInfo;
        CIJPM_SDK_PATHINFO2 cijPathInfo2;
        var pPathInfo = IntPtr.Zero;
        var pPathInfo2 = IntPtr.Zero;
        CIJPM_SDK_ISSUPPORTEDINFO cijPMSDKSupportInfo;
        long lRet = 0;
        var iPtrSize = Marshal.SizeOf(IntPtr.Zero);
        uint CIJPM_SDK_PATHINFO_APPBUILD;
        var bufMntAppSDKModulePath = "";
        var bufMntAppUIModulePath = "";
        var bIsMaintenanceAppSupport = false;
        var bPMSDKIsSupported = true;
        var hPrinter = IntPtr.Zero;


        // Inputparameter check
        if (string.IsNullOrEmpty(strPrinter)) goto CLEAN_UP;

        if (iPtrSize == 8)
            CIJPM_SDK_PATHINFO_APPBUILD = CIJPM_SDK_PATHINFO_APPBUILD_64;
        else
            CIJPM_SDK_PATHINFO_APPBUILD = CIJPM_SDK_PATHINFO_APPBUILD_32;

        //Get ModulePath
        var pDf = IntPtr.Zero;
        var hWnd = IntPtr.Zero;

        var bMntAppInstalled = false;

        if (!OpenPrinter(strPrinter, out hPrinter, pDf)) goto CLEAN_UP;

        // CreateDC
        hDC = CreateDC("WINSPOOL", strPrinter, null, IntPtr.Zero);
        if (hDC == IntPtr.Zero) goto CLEAN_UP;

        //String 
        bMntAppInstalled = IsMaintenanceAppInstalled(ref bufMntAppUIModulePath);

        GetDriverVersionFromDriverInfo(hPrinter);

        if (bMntAppInstalled)
        {
            //If MntApp is installed then Load UI module
            bufMntAppUIModulePath += CIJPM_UI_MODULE_NAME;
            var handleDLL = IntPtr.Zero;
            try
            {
                handleDLL = LoadLibraryEx(bufMntAppUIModulePath, IntPtr.Zero, LOAD_WITH_ALTERED_SEARCH_PATH);

                if (handleDLL != IntPtr.Zero)
                {
                    //The presence or absence check of model-dependent modules
                    var pfnGetDependentInstallEntryPoint_Ptr =
                        GetProcAddress(handleDLL, SZ_ISMODELDEPENDENTINSTALLEDENTRYPOINT);

                    if (pfnGetDependentInstallEntryPoint_Ptr != IntPtr.Zero)
                    {
                        //check maintenance app supporting
                        var FuncIsModelDependentInstalledEntryPoint =
                            (IsModelDependentInstalledEntryPoint)Marshal.GetDelegateForFunctionPointer(
                                pfnGetDependentInstallEntryPoint_Ptr, typeof(IsModelDependentInstalledEntryPoint));

                        if (FuncIsModelDependentInstalledEntryPoint != null)
                            if (FuncIsModelDependentInstalledEntryPoint(hPrinter))
                            {
                                var pfnMaintenanceAppSupportEntryPoint_Ptr =
                                    GetProcAddress(handleDLL, SZ_ISMAINTENANCEAPPSUPPORTENTRYPOINT);

                                if (pfnMaintenanceAppSupportEntryPoint_Ptr != IntPtr.Zero)
                                {
                                    var funcIsMaintenanceAppSupportEntryPoint =
                                        (IsMaintenanceAppSupportEntryPoint)Marshal.GetDelegateForFunctionPointer(
                                            pfnMaintenanceAppSupportEntryPoint_Ptr,
                                            typeof(IsMaintenanceAppSupportEntryPoint));

                                    if (funcIsMaintenanceAppSupportEntryPoint != null)
                                    {
                                        bIsMaintenanceAppSupport = funcIsMaintenanceAppSupportEntryPoint(hPrinter);

                                        if (bIsMaintenanceAppSupport)
                                            //GetSDK Module path
                                            if (GetSDKModulePath(ref bufMntAppSDKModulePath))
                                            {
                                                if (bufMntAppSDKModulePath == null) goto CLEAN_UP;
                                                lpszPathW = bufMntAppSDKModulePath;
                                            }
                                    }
                                }
                            }
                    }
                }
            }
            finally
            {
                if (handleDLL != IntPtr.Zero) FreeLibrary(handleDLL);
            }
        }

        if (lpszPathW == null && CIJPM_V4DRIVER_VERSION != GetDriverVersionFromDriverInfo(hPrinter))
        {
            // path is not loaded and DrvVersion is not 4(is not supported) 

            pEscapeID = Marshal.AllocHGlobal(Marshal.SizeOf(iEscapeID));
            if (pEscapeID == IntPtr.Zero) goto CLEAN_UP;

            iEscapeID = ESCAPECODE_CIJPM_SDK_ISSUPPORTED;
            pEscapeID = Marshal.AllocHGlobal(Marshal.SizeOf(iEscapeID));

            Marshal.WriteInt32(pEscapeID, iEscapeID);

            var maintenanceAppUIBuf = "";

            bMntAppInstalled = IsMaintenanceAppInstalled(ref maintenanceAppUIBuf);

            lRet = ExtEscape(
                hDC,
                QUERYESCSUPPORT,
                Marshal.SizeOf(iEscapeID),
                pEscapeID,
                0,
                null);

            if (lRet > 0)
            {
                var strBuilderBuf = new StringBuilder(sizeof(int));

                iNeeded = ExtEscape(
                    hDC,
                    ESCAPECODE_CIJPM_SDK_ISSUPPORTED,
                    0,
                    IntPtr.Zero,
                    sizeof(int),
                    strBuilderBuf);

                var chArray = new char[sizeof(int)];

                strBuilderBuf.CopyTo(0, chArray, 0, strBuilderBuf.Length);

                var byteArray = new byte[chArray.Length];

                for (var i = 0; i < byteArray.Length; ++i) byteArray[i] = Convert.ToByte(chArray[i]);

                var val = BitConverter.ToInt32(byteArray, 0);

                if (iNeeded != 0) bPMSDKIsSupported = val != 0;
            }

            if (iNeeded == 0)
            {
                string szMapName = null;
                var pHex = "0123456789abcdef";
                var lpwszMapBuf = IntPtr.Zero;
                uint dwIndex = 0;
                var hMapFile = IntPtr.Zero;
                var pbResultMap = IntPtr.Zero;

                cijPMSDKSupportInfo = new CIJPM_SDK_ISSUPPORTEDINFO();
                cijPMSDKSupportInfo.dwProcessID = GetCurrentProcessId();
                cijPMSDKSupportInfo.dwThreadID = GetCurrentProcessId();

                for (dwIndex = 0; dwIndex < 8; dwIndex++)
                {
                    var iShift = (int)(28 - 4 * dwIndex);
                    var ideci = (int)(0x0000000F & (cijPMSDKSupportInfo.dwProcessID >> iShift));
                    szMapName += pHex.Substring(ideci, 1);
                }

                for (dwIndex = 0; dwIndex < 8; dwIndex++)
                {
                    var iShift = (int)(28 - 4 * dwIndex);
                    var ideci = (int)(0x0000000F & (cijPMSDKSupportInfo.dwThreadID >> iShift));
                    szMapName += pHex.Substring(ideci, 1);
                }
            }

            if (bPMSDKIsSupported)
            {
                // release pointer if it ise used
                if (pEscapeID != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(pEscapeID);
                    pEscapeID = IntPtr.Zero;
                }

                iEscapeID = ESCAPECODE_CIJPM_SDK_MODULE_PATH;
                pEscapeID = Marshal.AllocHGlobal(Marshal.SizeOf(iEscapeID));

                Marshal.WriteInt32(pEscapeID, iEscapeID);

                lRet = ExtEscape(
                    hDC,
                    QUERYESCSUPPORT,
                    Marshal.SizeOf(iEscapeID),
                    pEscapeID,
                    0,
                    null);

                if (lRet > 0)
                {
                    cijPathInfo = new CIJPM_SDK_PATHINFO();
                    cijPathInfo.dwSize = (uint)Marshal.SizeOf(cijPathInfo);
                    cijPathInfo.dwSignature = CIJPM_SDK_PATHINFO_SIGNATURE;
                    cijPathInfo.dwVersion = CIJPM_SDK_PATHINFO_VER;
                    cijPathInfo.dwAppBuild = CIJPM_SDK_PATHINFO_APPBUILD;

                    //It converts it into the pointer that indicates the structure from the structure
                    pPathInfo = Marshal.AllocHGlobal(Marshal.SizeOf(cijPathInfo));

                    if (pPathInfo != IntPtr.Zero)
                    {
                        Marshal.StructureToPtr(cijPathInfo, pPathInfo, true);

                        //Get Size of full path of SDK Module
                        iNeeded = ExtEscape(hDC, iEscapeID, Marshal.SizeOf(cijPathInfo), pPathInfo, 0, null);
                        if (iNeeded > 0)
                        {
                            var strPath = new StringBuilder(iNeeded);

                            iNeeded = ExtEscape(hDC, iEscapeID, Marshal.SizeOf(cijPathInfo), pPathInfo, iNeeded,
                                strPath);

                            lpszPathW = strPath.ToString();
                        }
                    }
                }

                if (string.IsNullOrEmpty(lpszPathW))
                {
                    string szMapName = null;
                    var pHex = "0123456789abcdef";
                    var lpwszMapBuf = IntPtr.Zero;
                    uint dwIndex = 0;
                    var hMapFile = IntPtr.Zero;

                    cijPathInfo2 = new CIJPM_SDK_PATHINFO2();

                    cijPathInfo2.dwSize = (uint)Marshal.SizeOf(cijPathInfo2);
                    cijPathInfo2.dwSignature = CIJPM_SDK_PATHINFO_SIGNATURE;
                    cijPathInfo2.dwVersion = CIJPM_SDK_PATHINFO_VER2;
                    cijPathInfo2.dwAppBuild = CIJPM_SDK_PATHINFO_APPBUILD;
                    cijPathInfo2.dwProcessID = GetCurrentProcessId();
                    cijPathInfo2.dwThreadID = GetCurrentThreadId();

                    szMapName = CIJPM_SDK_MEMORY_PATHINFO_FORMAT;

                    for (dwIndex = 0; dwIndex < 8; dwIndex++)
                    {
                        var iShift = (int)(28 - 4 * dwIndex);
                        var ideci = (int)(0x0000000F & (cijPathInfo2.dwProcessID >> iShift));
                        szMapName += pHex.Substring(ideci, 1);
                    }

                    for (dwIndex = 0; dwIndex < 8; dwIndex++)
                    {
                        var iShift = (int)(28 - 4 * dwIndex);
                        var ideci = (int)(0x0000000F & (cijPathInfo2.dwThreadID >> iShift));
                        szMapName += pHex.Substring(ideci, 1);
                    }

                    hMapFile = CreateFileMapping((IntPtr)(-1), //INVALID_HANDLE_VALUE,
                        IntPtr.Zero,
                        0x04, //PAGE_READWRITE,
                        0,
                        CIJPM_SDK_MEMORY_PATHINFO_BUFSIZE,
                        szMapName);

                    if (hMapFile != IntPtr.Zero)
                    {
                        lpwszMapBuf = MapViewOfFile(hMapFile,
                            0x001f, //FILE_MAP_ALL_ACCESS,
                            0,
                            0,
                            CIJPM_SDK_MEMORY_PATHINFO_BUFSIZE);

                        if (lpwszMapBuf != IntPtr.Zero)
                        {
                            // It converts it into the pointer that indicates the structure from the structure
                            pPathInfo2 = Marshal.AllocHGlobal(Marshal.SizeOf(cijPathInfo2));

                            if (pPathInfo2 != IntPtr.Zero)
                            {
                                Marshal.StructureToPtr(cijPathInfo2, pPathInfo2, true);

                                iNeeded = ExtEscape(
                                    hDC,
                                    iEscapeID,
                                    Marshal.SizeOf(cijPathInfo2),
                                    pPathInfo2,
                                    0,
                                    null);

                                lpszPathW = Marshal.PtrToStringAuto(lpwszMapBuf);

                                UnmapViewOfFile(lpwszMapBuf);
                            }
                        }
                    }

                    CloseHandle(hMapFile);
                }
            }
        }

        CLEAN_UP:

        if (pEscapeID != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(pEscapeID);
            pEscapeID = IntPtr.Zero;
        }


        if (pPathInfo != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(pPathInfo);
            pPathInfo = IntPtr.Zero;
        }

        if (pPathInfo2 != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(pPathInfo2);
            pPathInfo = IntPtr.Zero;
        }

        if (hDC != IntPtr.Zero)
        {
            DeleteDC(hDC);
            hDC = IntPtr.Zero;
        }

        if (hPrinter != IntPtr.Zero) ClosePrinter(hPrinter);

        return lpszPathW;
    }

    private static unsafe uint GetDriverVersionFromDriverInfo(
        IntPtr hPrinter)
    {
        var dwNeeded = 0;
        var ptr = new IntPtr(&dwNeeded);
        uint dwVersion = 0;
        var ERROR_INSUFFICIENT_BUFFER = 122;

        var bRtn = GetPrinterDriver(hPrinter, null, 2, IntPtr.Zero, 0, ptr);

        //if dwNeeded is 0 when calling GetPrinterDriver, bRtn is equal to 0(Error) and LastError become ERROR_INSUFFICIENT_BUFFER
        if (bRtn != 0 || Marshal.GetLastWin32Error() == ERROR_INSUFFICIENT_BUFFER)
        {
            var dinfo = new DRIVER_INFO_2();
            var info = Marshal.AllocHGlobal(dwNeeded);
            //allocate
            var x = Marshal.SizeOf(dinfo);
            Marshal.StructureToPtr(dinfo, info, false);
            bRtn = GetPrinterDriver(hPrinter, null, 2, info, dwNeeded, ptr);
            if (bRtn != 0)
            {
                dinfo = (DRIVER_INFO_2)Marshal.PtrToStructure(info, typeof(DRIVER_INFO_2));
                dwVersion = dinfo.cVersion;
            }

            //release
            Marshal.FreeHGlobal(info);
        }

        return dwVersion;
    }

    /*
     * GetExecutePath
     */
    private static bool GetExecutePath(
        ref string executionPath
    )
    {
        if (executionPath == null) return false;

        //IDisposable
        using (var regKey =
               Registry.LocalMachine.OpenSubKey(CIJPM_SUBKEY_MNTAPP, false))
        {
            if (regKey == null) return false;

            var regVal = regKey.GetValue(CIJPM_VALNAME_MNTAPP);

            if (regVal == null) return false;

            var dataType = regVal.GetType();

            if (dataType == typeof(string))
            {
                //Get Full path
                var executionPathWithFileName = Path.GetFullPath((string)regVal);
                //remove execution FileName
                executionPath = Path.GetDirectoryName(executionPathWithFileName) + "\\";
                return true;
            }
        }

        return false;
    }

    /*
     * IsMaintenanceAppInstalled
     */
    private static bool
        IsMaintenanceAppInstalled(
            ref string pathBuf
        )
    {
        // Check of maintenance application installed
        // if it is installed, get the execution path
        return GetExecutePath(ref pathBuf);
    }

    /*
     * GetSDKModulePath
     */
    private static bool
        GetSDKModulePath(
            ref string SDKModulePathBuf
        )
    {
        // Get execution path
        var getExecutePathSucceeded = GetExecutePath(ref SDKModulePathBuf);

        if (IntPtr.Size == 8)
            CIJPM_SDK_MODULE_NAME = "cnmpabm6.dll";
        else
            CIJPM_SDK_MODULE_NAME = "cnmpabm3.dll";

        if (getExecutePathSucceeded)
            // Get SDK module path.
            SDKModulePathBuf += CIJPM_SDK_MODULE_NAME;

        return getExecutePathSucceeded;
    }

    // Dll Import
    [DllImport("Gdi32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr CreateDC(string lpszDriver, string lpszDevice, string lpszOutput, IntPtr lpInitData);

    [DllImport("Gdi32.dll", CharSet = CharSet.Auto)]
    private static extern int ExtEscape(IntPtr hdc, int nEscape, int cbInput, IntPtr lpszInData, int cbOutput,
        StringBuilder lpszOutData);

    [DllImport("gdi32.dll")]
    private static extern bool DeleteDC(IntPtr hdc);

    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentProcessId();

    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentThreadId();

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    public static extern IntPtr CreateFileMapping(
        IntPtr hFile,
        IntPtr lpFileMappingAttributes,
        uint flProtect,
        uint dwMaximumSizeHigh,
        uint dwMaximumSizeLow,
        [MarshalAs(UnmanagedType.LPTStr)] string lpName);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr MapViewOfFile(
        IntPtr hFileMappingObject,
        uint dwDesiredAccess,
        uint dwFileOffsetHigh,
        uint dwFileOffsetLow,
        uint dwNumberOfBytesToMap);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

    [DllImport("msvcrt.dll", SetLastError = false)]
    private static extern IntPtr memcpy(IntPtr dest, IntPtr src, int count);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseHandle(IntPtr hObject);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr flag, int dwFlags);

    [DllImport("kernel32.dll")]
    public static extern bool FreeLibrary(IntPtr hModule);

    [DllImport("kernel32.dll")]
    public static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

    [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern int GetPrinterDriver(IntPtr hPrinter, string enviroment, int level, IntPtr pDriverInfo,
        int cbBuf, IntPtr pcbNeeded);


    // Definition PathInfo structure
    [StructLayout(LayoutKind.Sequential)]
    private struct CIJPM_SDK_PATHINFO
    {
        public UInt32 dwSize; // Size of this structure in bytes
        public UInt32 dwSignature; // Signature:	it should be CIJPM_SDK_PATHINFO_SIGNATURE.
        public UInt32 dwVersion; // Structure version: major in upper word, minor in lower word.
        public UInt32 dwAppBuild; // ApplicationBuild: CIJPM_SDK_PATHINFO_APPBUILD_64/32
    }

    // Definition PathInfo2 structure
    [StructLayout(LayoutKind.Sequential)]
    private struct CIJPM_SDK_PATHINFO2
    {
        public UInt32 dwSize; // Size of this structure in bytes
        public UInt32 dwSignature; // Signature:	it should be CIJPM_SDK_PATHINFO_SIGNATURE.
        public UInt32 dwVersion; // Structure version: major in upper word, minor in lower word.
        public UInt32 dwAppBuild; // ApplicationBuild: CIJPM_SDK_PATHINFO_APPBUILD_64/32
        public UInt32 dwProcessID; // Process ID of caller
        public UInt32 dwThreadID; // Thread ID of caller
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct CIJPM_SDK_ISSUPPORTEDINFO
    {
        public UInt32 dwProcessID;
        public UInt32 dwThreadID;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DRIVER_INFO_2
    {
        public uint cVersion;
        [MarshalAs(UnmanagedType.LPTStr)] public String name;
        [MarshalAs(UnmanagedType.LPTStr)] public String environment;
        [MarshalAs(UnmanagedType.LPTStr)] public String driverPath;
        [MarshalAs(UnmanagedType.LPTStr)] public String dataFile;
        [MarshalAs(UnmanagedType.LPTStr)] public String configFile;
    }
}