using System;

namespace PrinterCore.lib;

//The function return value
internal class ReturnValueDefine
{
    //The operation completed successfully
    public const int CIJPM_E_SUCCESS = 0; //0x00000000

    //General error
    public const int CIJPM_E_SDK_ERROR = -2147483647; //0x80000001

    //The parameter is incorrect
    public const int CIJPM_E_SDK_INVALID_PARAMETER = -2147483646; //0x80000002

    //Insufficient buffer error
    public const int CIJPM_E_SDK_INSUFFICIENTBUFFER = -2147483645; //0x80000003

    //Item not supported error
    public const int CIJPM_E_SDK_ITEMNOTSUPPORTED = -2147483644; //0x80000004

    //Parameter not supported error
    public const int CIJPM_E_SDK_PARAMNOTSUPPORTED = -2147483643; //0x80000005

    //Version mismatch error
    public const int CIJPM_E_SDK_VERSION_MISMATCH = -2147483632; //0x80000010

    //API not supported error
    public const int CIJPM_E_API_NOT_SUPPORT = -1879048194; //0x8ffffffe

    //SDK not supported error
    public const int CIJPM_E_SDK_NOT_SUPPORT = -1879048193; //0x8fffffff
}

//SDK variables
internal class HCIJPMDefine
{
    //Canon Inkjet Printer Maintenance SDK handle
    public IntPtr HCIJPM = IntPtr.Zero;
}

//Item Identifiers for maintenance function
internal class ItemIdentifiers
{
    public const uint CIJPM_ITEM_FIRST = 1000;
    public const uint CIJPM_ITEM_CLEAN = 1001;
    public const uint CIJPM_ITEM_DEEPCLEAN = 1002;
    public const uint CIJPM_ITEM_CARTRIDGE = 1003;
    public const uint CIJPM_ITEM_POWEROFF = 1004;
    public const uint CIJPM_ITEM_AUTOPOWEROFF = 1005;
    public const uint CIJPM_ITEM_AUTOPOWEROFF_BATTERY = 1006;
    public const uint CIJPM_ITEM_AUTOPOWERON = 1007;
    public const uint CIJPM_ITEM_DRYINGWAIT = 1008;
    public const uint CIJPM_ITEM_PREVENTPAPERJAM = 1009;
    public const uint CIJPM_ITEM_BOTTOMPLATECLEAN = 1010;
    public const uint CIJPM_ITEM_ROLLERCLEAN = 1011;
    public const uint CIJPM_ITEM_SYSTEMCLEAN = 1012;
    public const uint CIJPM_ITEM_LAST = 1012;

    //CIJPM_ITEM_CARTRIDGE	Parameters
    public const uint CIJPM_PARAM_CARTRIDGE_COLOR = 1;
    public const uint CIJPM_PARAM_CARTRIDGE_BK = 2;
    public const uint CIJPM_PARAM_CARTRIDGE_PHOTO = 3;
    public const uint CIJPM_PARAM_CARTRIDGE_BK_COLOR = 4;
    public const uint CIJPM_PARAM_CARTRIDGE_PHOTO_COLOR = 5;
    public const uint CIJPM_PARAM_CARTRIDGE_BK_PHOTO = 6;
    public const uint CIJPM_PARAM_CARTRIDGE_AUTO = 7;

    //CIJPM_PARAM_AUTOPOWEROFF  Parameter
    public const uint CIJPM_PARAM_AUTOPOWEROFF_DISABLE = 0;

    //CIJPM_PARAM_AUTOPOWERON  Parameters
    public const uint CIJPM_PARAM_AUTOPOWERON_DISABLE = 0;
    public const uint CIJPM_PARAM_AUTOPOWERON_ENABLE = 1;

    //CIJPM_ITEM_PREVENTPAPERJAM  Parameters
    public const uint CIJPM_PARAM_PREVENTPAPERJAM_DISABLE = 0;
    public const uint CIJPM_PARAM_PREVENTPAPERJAM_ENABLE = 1;

    //CIJPM_DRYLEVEL Parameters
    public const uint CIJPM_DRYLEVEL_1 = 101;
    public const uint CIJPM_DRYLEVEL_2 = 102;
    public const uint CIJPM_DRYLEVEL_3 = 103;
    public const uint CIJPM_DRYLEVEL_4 = 104;
    public const uint CIJPM_DRYLEVEL_5 = 105;
    public const uint CIJPM_DRYLEVEL_6 = 106;
    public const uint CIJPM_DRYLEVEL_7 = 107;
    public const uint CIJPM_DRYLEVEL_8 = 108;
    public const uint CIJPM_DRYLEVEL_9 = 109;

    //CIJPM_ITEM_ROLLERCLEAN Parameters
    public const uint CIJPM_PARAM_ROLLERCLEAN_1BIN = 1;
    public const uint CIJPM_PARAM_ROLLERCLEAN_FRONT = 2;
    public const uint CIJPM_PARAM_ROLLERCLEAN_REAR = 3;
    public const uint CIJPM_PARAM_ROLLERCLEAN_MANUAL = 4;
    public const uint CIJPM_PARAM_ROLLERCLEAN_FRONT_LOWER = 5;
    public const uint CIJPM_PARAM_ROLLERCLEAN_FRONT_UPPER = 6;
}

//Macro
internal class Macro
{
    public static uint CIJPM_GetMajorVer(uint Ver)
    {
        return Ver >> 16;
    }

    public static bool CIJPM_Succeeded(int iError)
    {
        var bRet = false;

        if (iError >= 0) bRet = true;

        return bRet;
    }

    public static bool CIJPM_Failed(int iError)
    {
        var bRet = false;

        if (iError < 0) bRet = true;

        return bRet;
    }
}