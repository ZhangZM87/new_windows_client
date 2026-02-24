using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;

namespace PrinterCore.lib;

internal class Api
{
    //CIJPM_GetVersion Define
    private const string SZ_CIJPM_GETVERSION = "CIJPM_GetVersion";

    //CIJPM_Open Define
    private const string SZ_CIJPM_OPEN = "CIJPM_Open";

    //CIJPM_Close Define
    private const string SZ_CIJPM_CLOSE = "CIJPM_Close";

    //CIJPM_EnumMaintenanceItems Define
    private const string SZ_CIJPM_ENUMMAINTENANCEITEMS = "CIJPM_EnumMaintenanceItems";

    //CIJPM_EnumMaintenanceItemParams Define
    private const string SZ_CIJPM_ENUMMAINTENANCEITEMPARAMS = "CIJPM_EnumMaintenanceItemParams";

    //CIJPM_ExecuteMaintenance Define
    private const string SZ_CIJPM_EXECUTEMAINTENANCE = "CIJPM_ExecuteMaintenance";
    private bool bCloseSupport;
    private bool bEnumMaintenanceItemParamsSupport;
    private bool bEnumMaintenanceItemsSupport;
    private bool bExecuteMaintenanceSupport;

    //SupportFlag
    private bool bGetVersionSupport;
    private bool bOpenSupport;
    private readonly Type[] CIJPM_CLOSE_PARAMETERTYPE = { typeof(IntPtr) };
    private readonly Type CIJPM_CLOSE_RETTYPE = typeof(int);

    private readonly Type[] CIJPM_ENUMMAINTENANCEITEMPARAMS_PARAMETERTYPE =
        { typeof(IntPtr), typeof(uint), typeof(IntPtr), typeof(uint), typeof(uint).MakeByRefType() };

    private readonly Type CIJPM_ENUMMAINTENANCEITEMPARAMS_RETTYPE = typeof(int);

    private readonly Type[] CIJPM_ENUMMAINTENANCEITEMS_PARAMETERTYPE =
        { typeof(IntPtr), typeof(IntPtr), typeof(uint), typeof(uint).MakeByRefType() };

    private readonly Type CIJPM_ENUMMAINTENANCEITEMS_RETTYPE = typeof(int);
    private readonly Type[] CIJPM_EXECUTEMAINTENANCE_PARAMETERTYPE = { typeof(IntPtr), typeof(uint), typeof(uint) };
    private readonly Type CIJPM_EXECUTEMAINTENANCE_RETTYPE = typeof(int);
    private readonly Type[] CIJPM_GETVERSION_PARAMETERTYPE = { typeof(uint).MakeByRefType() };
    private readonly Type CIJPM_GETVERSION_RETTYPE = typeof(int);
    private readonly Type[] CIJPM_OPEN_PARAMETERTYPE = { typeof(string), typeof(IntPtr).MakeByRefType() };
    private readonly Type CIJPM_OPEN_RETTYPE = typeof(int);


    //ModuleBuilder
    private ModuleBuilder moduleBuild;

    /*
     * MarshalExportFunction
     *
     * DESCRIPTION
     *   Class Constructor
     *
     * ARGUMENTS
     *   strSDKFilePath : The full path of SDK Access Module
     *
     */
    public Api(string strSDKFilePath)
    {
        var assemblyName = new AssemblyName();
        AssemblyBuilder assemblyBuild = null;

        var bCallCreateGlobalFunctionsFlag = false;

        //Prevent double define
        if (moduleBuild != null) goto CLEANUP;

        //Inputparameter check
        if (string.IsNullOrEmpty(strSDKFilePath)) goto CLEANUP;


        //Make assemblymodule 
        assemblyName.Name = "DynamicPinvokeAssmbly";
        assemblyBuild = AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
        moduleBuild = assemblyBuild.DefineDynamicModule("DynamicPinvokeModule");


        //CIJPM_GetVersion
        var methodBuild_CIJPM_GetVersion = InvokeMethod(moduleBuild,
            strSDKFilePath,
            SZ_CIJPM_GETVERSION,
            CIJPM_GETVERSION_RETTYPE,
            CIJPM_GETVERSION_PARAMETERTYPE
        );

        if (methodBuild_CIJPM_GetVersion != null)
        {
            bCallCreateGlobalFunctionsFlag = true;

            methodBuild_CIJPM_GetVersion.SetImplementationFlags(
                MethodImplAttributes.PreserveSig | methodBuild_CIJPM_GetVersion.GetMethodImplementationFlags()
            );
        }


        //CIJPM_Open
        var methodBuild_CIJPM_Open = InvokeMethod(moduleBuild,
            strSDKFilePath,
            SZ_CIJPM_OPEN,
            CIJPM_OPEN_RETTYPE,
            CIJPM_OPEN_PARAMETERTYPE
        );

        if (methodBuild_CIJPM_Open != null)
        {
            bCallCreateGlobalFunctionsFlag = true;

            methodBuild_CIJPM_Open.SetImplementationFlags(
                MethodImplAttributes.PreserveSig | methodBuild_CIJPM_Open.GetMethodImplementationFlags()
            );
        }


        //CIJPM_Close
        var methodBuild_CIJPM_Close = InvokeMethod(moduleBuild,
            strSDKFilePath,
            SZ_CIJPM_CLOSE,
            CIJPM_CLOSE_RETTYPE,
            CIJPM_CLOSE_PARAMETERTYPE
        );

        if (methodBuild_CIJPM_Close != null)
        {
            bCallCreateGlobalFunctionsFlag = true;

            methodBuild_CIJPM_Close.SetImplementationFlags(
                MethodImplAttributes.PreserveSig | methodBuild_CIJPM_Close.GetMethodImplementationFlags()
            );
        }


        //CIJPM_EnumMaintenanceItems
        var methodBuild_CIJPM_EnumMaintenanceItems = InvokeMethod(moduleBuild,
            strSDKFilePath,
            SZ_CIJPM_ENUMMAINTENANCEITEMS,
            CIJPM_ENUMMAINTENANCEITEMS_RETTYPE,
            CIJPM_ENUMMAINTENANCEITEMS_PARAMETERTYPE
        );

        if (methodBuild_CIJPM_EnumMaintenanceItems != null)
        {
            bCallCreateGlobalFunctionsFlag = true;

            methodBuild_CIJPM_EnumMaintenanceItems.SetImplementationFlags(
                MethodImplAttributes.PreserveSig | methodBuild_CIJPM_EnumMaintenanceItems.GetMethodImplementationFlags()
            );
        }


        //CIJPM_EnumMaintenanceItemParams
        var methodBuild_CIJPM_EnumMaintenanceItemParams = InvokeMethod(moduleBuild,
            strSDKFilePath,
            SZ_CIJPM_ENUMMAINTENANCEITEMPARAMS,
            CIJPM_ENUMMAINTENANCEITEMPARAMS_RETTYPE,
            CIJPM_ENUMMAINTENANCEITEMPARAMS_PARAMETERTYPE
        );

        if (methodBuild_CIJPM_EnumMaintenanceItemParams != null)
        {
            bCallCreateGlobalFunctionsFlag = true;

            methodBuild_CIJPM_EnumMaintenanceItemParams.SetImplementationFlags(
                MethodImplAttributes.PreserveSig |
                methodBuild_CIJPM_EnumMaintenanceItemParams.GetMethodImplementationFlags()
            );
        }


        //CIJPM_ExecuteMaintenance
        var methodBuild_CIJPM_ExecuteMaintenance = InvokeMethod(moduleBuild,
            strSDKFilePath,
            SZ_CIJPM_EXECUTEMAINTENANCE,
            CIJPM_EXECUTEMAINTENANCE_RETTYPE,
            CIJPM_EXECUTEMAINTENANCE_PARAMETERTYPE
        );

        if (methodBuild_CIJPM_ExecuteMaintenance != null)
        {
            bCallCreateGlobalFunctionsFlag = true;

            methodBuild_CIJPM_ExecuteMaintenance.SetImplementationFlags(
                MethodImplAttributes.PreserveSig | methodBuild_CIJPM_ExecuteMaintenance.GetMethodImplementationFlags()
            );
        }


        if (bCallCreateGlobalFunctionsFlag) moduleBuild.CreateGlobalFunctions();

        //whether each Function is supported
        {
            //CIJPM_GetVersion
            CIJPM_GetVersion_Supported();

            //CIJPM_Open
            CIJPM_Open_Supported();

            //CIJPM_Close
            CIJPM_Close_Supported();

            //CIJPM_EnumMaintenanceItems
            CIJPM_EnumMaintenanceItems_Supported();

            //CIJPM_EnumMaintenanceItemParams
            CIJPM_EnumMaintenanceItemParams_Supported();

            //CIJPM_ExecuteMaintenance
            CIJPM_ExecuteMaintenance_Supported();
        }

        CLEANUP: ;
    }


    /*
     * ~MarshalExportFunction
     *
     * DESCRIPTION
     *   Class Destructor
     */
    ~Api()
    {
        moduleBuild = null;
    }


    /*
     * CIJPM_GetVersion
     *
     * DESCRIPTION
     *   Call CIJPM_GetVersion in Canon Inkjet Printer Maintenace SDK
     *
     * ARGUMENT
     *   iSDKVersion : Variable that receive Canon Inkjet Printer Maintenace SDKVersion
     *
     * RETURN
     *   0 or more   : success
     *   Less than 0 : error
     */
    public int CIJPM_GetVersion(out uint iSDKVersion)
    {
        var retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;

        iSDKVersion = 0;
        object[] GetVersionInputParam = null;

        //Support check
        if (IsGetVersionSupport() == false)
        {
            retval = ReturnValueDefine.CIJPM_E_API_NOT_SUPPORT;
            goto CLEANUP;
        }

        //Parameter check
        if (moduleBuild == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        //Set Inputparameter object
        GetVersionInputParam = new object[] { iSDKVersion };

        if (GetVersionInputParam == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        retval = (int)moduleBuild.GetMethod(SZ_CIJPM_GETVERSION).Invoke(null, GetVersionInputParam);


        iSDKVersion = (uint)GetVersionInputParam.GetValue(0);


        CLEANUP:

        return retval;
    }


    /*
     * CIJPM_Open
     *
     * DESCRIPTION
     *   Call CIJPM_Open in Canon Inkjet Printer Maintenance SDK
     *
     * ARGUMENT
     *   strPrinterName   : PrinterName
     *   phCIJPM          : Pointer that receives Canon Inkjet Printer Maintenance SDK handle
     *
     * RETURN
     *   0 or more   : success
     *   Less than 0 : error
     */
    public  int CIJPM_Open(string strPrinterName, out IntPtr phCIJPM)
    {
        var retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;

        phCIJPM = IntPtr.Zero;
        object[] OpenInputParam = null;

        //Support check
        if (IsOpenSupport() == false || IsCloseSupport() == false)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_NOT_SUPPORT;
            goto CLEANUP;
        }

        //Parameter check
        if (moduleBuild == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        if (string.IsNullOrEmpty(strPrinterName))
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_INVALID_PARAMETER;
            goto CLEANUP;
        }

        //Set Inputparameter object
        OpenInputParam = new object[] { strPrinterName, phCIJPM };

        if (OpenInputParam == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        retval = (int)moduleBuild.GetMethod(SZ_CIJPM_OPEN).Invoke(null, OpenInputParam);


        phCIJPM = (IntPtr)OpenInputParam.GetValue(1);


        CLEANUP:

        return retval;
    }


    /*
     * CIJPM_Close
     *
     * DESCRIPTION
     *   Call CIJPM_Close in Canon Inkjet Printer Maintenance SDK
     *
     * ARGUMENT
     *   hCIJPM : Canon Inkjet Printer Maintenance SDK handle
     *
     * RETURN
     *   0 or more   : success
     *   Less than 0 : error
     */
    public int CIJPM_Close(IntPtr hCIJPM)
    {
        var retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;

        object[] CloseInputParam = null;

        //Support check
        if (IsOpenSupport() == false || IsCloseSupport() == false)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_NOT_SUPPORT;
            goto CLEANUP;
        }

        //Parameter check
        if (moduleBuild == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        //Set Inputparameter object
        CloseInputParam = new object[] { hCIJPM };

        if (CloseInputParam == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        retval = (int)moduleBuild.GetMethod(SZ_CIJPM_CLOSE).Invoke(null, CloseInputParam);


        CLEANUP:

        return retval;
    }


    /*
     * CIJPM_EnumMaintenanceItems
     *
     * DESCRIPTION
     *   Call CIJPM_EnumMaintenanceItems in Canon Inkjet Printer Maintenace SDK
     *
     * ARGUMENT
     *   hCIJPM    : Canon Inkjet Printer Maintenance SDK handle
     *   pBuffer   : Pointer to an array that receives IDs of maintenance function
     *   cbBuffer  : Size of pBuffer
     *   cbNeeded  : Bytes received or required
     *
     * RETURN
     *   0 or more   : success
     *   Less than 0 : error
     */
    public int CIJPM_EnumMaintenanceItems(IntPtr hCIJPM, IntPtr pBuffer, uint cbBuffer, out uint cbNeeded)
    {
        var retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;

        cbNeeded = 0;
        object[] EnumMaintenanceItemsInputParam = null;

        //Support check
        if (IsEnumMaintenanceItemsSupport() == false)
        {
            retval = ReturnValueDefine.CIJPM_E_API_NOT_SUPPORT;
            goto CLEANUP;
        }

        //Parameter check
        if (moduleBuild == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        //Set Inputparameter object
        EnumMaintenanceItemsInputParam = new object[] { hCIJPM, pBuffer, cbBuffer, cbNeeded };

        if (EnumMaintenanceItemsInputParam == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        retval = (int)moduleBuild.GetMethod(SZ_CIJPM_ENUMMAINTENANCEITEMS).Invoke(null, EnumMaintenanceItemsInputParam);

        cbNeeded = (uint)EnumMaintenanceItemsInputParam.GetValue(3);

        CLEANUP:

        return retval;
    }

    /*
     * CIJPM_EnumMaintenanceItemParams
     *
     * DESCRIPTION
     *   Call CIJPM_EnumMaintenanceItemParams in Canon Inkjet Printer Maintenace SDK
     *
     * ARGUMENT
     *   hCIJPM     : Canon Inkjet Printer Maintenance SDK handle
     *   uItemID    : ID of maintenance function
     *   pBuffer    : Pointer to an array that receives sub paremeters
     *   cbBuffer   : Size of pBuffer
     *   cbNeeded   : Bytes received or required
     *
     * RETURN
     *   0 or more   : success
     *   Less than 0 : error
     */
    public int CIJPM_EnumMaintenanceItemParams(IntPtr hCIJPM, uint uItemID, IntPtr pBuffer, uint cbBuffer,
        out uint cbNeeded)
    {
        var retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;

        cbNeeded = 0;
        object[] EnumMaintenanceItemParamsInputParam = null;

        //Support check
        if (IsEnumMaintenanceItemParamsSupport() == false)
        {
            retval = ReturnValueDefine.CIJPM_E_API_NOT_SUPPORT;
            goto CLEANUP;
        }

        //Parameter check
        if (moduleBuild == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        //Set Inputparameter object
        EnumMaintenanceItemParamsInputParam = new object[] { hCIJPM, uItemID, pBuffer, cbBuffer, cbNeeded };

        if (EnumMaintenanceItemParamsInputParam == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        retval = (int)moduleBuild.GetMethod(SZ_CIJPM_ENUMMAINTENANCEITEMPARAMS)
            .Invoke(null, EnumMaintenanceItemParamsInputParam);

        cbNeeded = (uint)EnumMaintenanceItemParamsInputParam.GetValue(4);

        CLEANUP:

        return retval;
    }

    /*
     * CIJPM_ExecuteMaintenance
     *
     * DESCRIPTION
     *   Call CIJPM_ExecuteMaintenance in Canon Inkjet Printer Maintenace SDK
     *
     * ARGUMENT
     *   hCIJPM     : Canon Inkjet Printer Maintenance SDK handle
     *   uItemID    : ID of maintenance function
     *   uParamID   : Sub parameter of maintenance function specified by uItemID
     *
     * RETURN
     *   0 or more   : success
     *   Less than 0 : error
     */
    public int CIJPM_ExecuteMaintenance(IntPtr hCIJPM, uint uItemID, uint uParamID)
    {
        var retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;

        object[] ExecuteMaintenanceInputParam = null;

        //Support check
        if (IsExecuteMaintenanceSupport() == false)
        {
            retval = ReturnValueDefine.CIJPM_E_API_NOT_SUPPORT;
            goto CLEANUP;
        }

        //Parameter check
        if (moduleBuild == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        //Set Inputparameter object
        ExecuteMaintenanceInputParam = new object[] { hCIJPM, uItemID, uParamID };

        if (ExecuteMaintenanceInputParam == null)
        {
            retval = ReturnValueDefine.CIJPM_E_SDK_ERROR;
            goto CLEANUP;
        }

        retval = (int)moduleBuild.GetMethod(SZ_CIJPM_EXECUTEMAINTENANCE).Invoke(null, ExecuteMaintenanceInputParam);

        CLEANUP:

        return retval;
    }


    /*
     * IsGetVersionSupport
     *
     * DESCRIPTION
     *   whether CIJPM_GetVersion is supported or not
     *
     * RETURN
     *   true   : Support
     *   false  : Not support
     */
    public bool IsGetVersionSupport()
    {
        return bGetVersionSupport;
    }


    /*
     * IsOpenSupport
     *
     * DESCRIPTION
     *   whether CIJPM_Open is supported or not
     *
     * RETURN
     *   true   : Support
     *   false  : Not support
     */
    public bool IsOpenSupport()
    {
        return bOpenSupport;
    }


    /*
     * IsCloseSupport
     *
     * DESCRIPTION
     *   whether CIJPM_Close is supported or not
     *
     * RETURN
     *   true   : Support
     *   false  : Not support
     */
    public bool IsCloseSupport()
    {
        return bCloseSupport;
    }


    /*
     * IsEnumMaintenanceItemsSupport
     *
     * DESCRIPTION
     *   whether CIJPM_EnumMaintenanceItems is supported or not
     *
     * RETURN
     *   true   : Support
     *   false  : Not support
     */
    public bool IsEnumMaintenanceItemsSupport()
    {
        return bEnumMaintenanceItemsSupport;
    }


    /*
     * IsEnumMaintenanceItemParamsSupport
     *
     * DESCRIPTION
     *   whether CIJPM_EnumMaintenanceItemParams is supported or not
     *
     * RETURN
     *   true   : Support
     *   false  : Not support
     */
    public bool IsEnumMaintenanceItemParamsSupport()
    {
        return bEnumMaintenanceItemParamsSupport;
    }


    /*
     * IsExecuteMaintenanceSupport
     *
     * DESCRIPTION
     *   whether CIJPM_ExecuteMaintenance is supported or not
     *
     * RETURN
     *   true   : Support
     *   false  : Not support
     */
    public bool IsExecuteMaintenanceSupport()
    {
        return bExecuteMaintenanceSupport;
    }


    //Invoke Each function 
    private MethodBuilder InvokeMethod(ModuleBuilder moduleBuild, string strSDKFilePath, string strFunctionName,
        Type tReturnType, Type[] tParameterType)
    {
        MethodBuilder methodBuild = null;
        var bSuccess = false;

        //Inputparameter check
        if (moduleBuild == null || string.IsNullOrEmpty(strSDKFilePath) || string.IsNullOrEmpty(strFunctionName) ||
            tReturnType == null || tParameterType == null) goto CLEANUP;

        try
        {
            methodBuild = moduleBuild.DefinePInvokeMethod(
                strFunctionName,
                strSDKFilePath,
                MethodAttributes.HideBySig | MethodAttributes.PinvokeImpl | MethodAttributes.Static |
                MethodAttributes.Public,
                CallingConventions.Standard,
                tReturnType,
                tParameterType,
                CallingConvention.StdCall,
                CharSet.Auto);
        }

        catch (ArgumentException)
        {
            goto CLEANUP;
        }

        catch (InvalidOperationException)
        {
            goto CLEANUP;
        }

        bSuccess = true;

        CLEANUP:

        if (bSuccess == false)
            if (methodBuild != null)
                methodBuild = null;

        return methodBuild;
    }


    //CIJPM_GetVersion_Supported
    private void CIJPM_GetVersion_Supported()
    {
        object[] GetVersionInputParam = { null };

        try
        {
            moduleBuild.GetMethod(SZ_CIJPM_GETVERSION).Invoke(null, GetVersionInputParam);
        }
        catch (TargetInvocationException)
        {
            bGetVersionSupport = false;
            return;
        }

        bGetVersionSupport = true;
    }


    //CIJPM_Open_Supported
    private void CIJPM_Open_Supported()
    {
        object[] OpenInputParam = { null, null };

        try
        {
            moduleBuild.GetMethod(SZ_CIJPM_OPEN).Invoke(null, OpenInputParam);
        }
        catch (TargetInvocationException)
        {
            bOpenSupport = false;
            return;
        }

        bOpenSupport = true;
    }


    //CIJPM_Close_Supported
    private void CIJPM_Close_Supported()
    {
        object[] CloseInputParam = { null };

        try
        {
            moduleBuild.GetMethod(SZ_CIJPM_CLOSE).Invoke(null, CloseInputParam);
        }
        catch (TargetInvocationException)
        {
            bCloseSupport = false;
            return;
        }

        bCloseSupport = true;
    }


    //CIJPM_EnumMaintenanceItems_Supported
    private void CIJPM_EnumMaintenanceItems_Supported()
    {
        object[] EnumMaintenanceItemsInputParam = { null, null, null, null };

        try
        {
            moduleBuild.GetMethod(SZ_CIJPM_ENUMMAINTENANCEITEMS).Invoke(null, EnumMaintenanceItemsInputParam);
        }
        catch (TargetInvocationException)
        {
            bEnumMaintenanceItemsSupport = false;
            return;
        }

        bEnumMaintenanceItemsSupport = true;
    }


    //CIJPM_EnumMaintenanceItemParams_Supported
    private void CIJPM_EnumMaintenanceItemParams_Supported()
    {
        object[] EnumMaintenanceItemParamsInputParam = { null, null, null, null, null };

        try
        {
            moduleBuild.GetMethod(SZ_CIJPM_ENUMMAINTENANCEITEMPARAMS).Invoke(null, EnumMaintenanceItemParamsInputParam);
        }
        catch (TargetInvocationException)
        {
            bEnumMaintenanceItemParamsSupport = false;
            return;
        }

        bEnumMaintenanceItemParamsSupport = true;
    }


    //CIJPM_ExecuteMaintenance_Supported
    private void CIJPM_ExecuteMaintenance_Supported()
    {
        object[] ExecuteMaintenanceInputParam = { null, null, null };

        try
        {
            moduleBuild.GetMethod(SZ_CIJPM_EXECUTEMAINTENANCE).Invoke(null, ExecuteMaintenanceInputParam);
        }
        catch (TargetInvocationException)
        {
            bExecuteMaintenanceSupport = false;
            return;
        }

        bExecuteMaintenanceSupport = true;
    }
}