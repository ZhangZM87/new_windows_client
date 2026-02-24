using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Principal;
using log4net;

namespace PrinterClient
{
    internal class SecurityInfo
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(SecurityInfo));

        // 声明SetNamedSecurityInfo函数
        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern uint SetNamedSecurityInfo(
            string pObjectName,
            SE_OBJECT_TYPE ObjectType,
            SECURITY_INFORMATION SecurityInfo,
            IntPtr psidOwner,
            IntPtr psidGroup,
            IntPtr pDacl,
            IntPtr pSacl
        );

        public static void SetSecurityInfo(string filepath)
        {
            try
            {
                // 获取当前用户的SID（Security Identifier）
                IntPtr pSidOwner;
                var result = ConvertStringSidToSid(GetCurrentUserSid(), out pSidOwner);
                if (!result) throw new Win32Exception(Marshal.GetLastWin32Error());
                // 调用SetNamedSecurityInfo函数来设置文件的所有者
                var returnValue = SetNamedSecurityInfo(filepath, SE_OBJECT_TYPE.SE_FILE_OBJECT,
                    SECURITY_INFORMATION.OWNER_SECURITY_INFORMATION, pSidOwner, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

                if (returnValue != 0) throw new Win32Exception((int)returnValue);
                log.Info($"文件 {filepath} 的所有者已成功修改为当前登录用户。");
            }
            catch (Exception ex)
            {
                log.Error("SetSecurityInfo", ex);
            }
        }

        // 获取当前用户的SID
        private static string GetCurrentUserSid()
        {
            var currentUser = WindowsIdentity.GetCurrent();
            return currentUser.User.Value;
        }

        // 声明ConvertStringSidToSid函数
        [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ConvertStringSidToSid(string stringSid, out IntPtr pSid);

        // 枚举文件的安全对象类型
        private enum SE_OBJECT_TYPE
        {
            SE_UNKNOWN_OBJECT_TYPE = 0,
            SE_FILE_OBJECT,
            SE_SERVICE,
            SE_PRINTER,
            SE_REGISTRY_KEY,
            SE_LMSHARE,
            SE_KERNEL_OBJECT,
            SE_WINDOW_OBJECT,
            SE_DS_OBJECT,
            SE_DS_OBJECT_ALL,
            SE_PROVIDER_DEFINED_OBJECT,
            SE_WMIGUID_OBJECT,
            SE_REGISTRY_WOW64_32KEY
        }

        // 枚举安全信息类型
        [Flags]
        private enum SECURITY_INFORMATION
        {
            OWNER_SECURITY_INFORMATION = 0x00000001,
            GROUP_SECURITY_INFORMATION = 0x00000002,
            DACL_SECURITY_INFORMATION = 0x00000004,
            SACL_SECURITY_INFORMATION = 0x00000008,
            LABEL_SECURITY_INFORMATION = 0x00000010,
            ATTRIBUTE_SECURITY_INFORMATION = 0x00000020,
            SCOPE_SECURITY_INFORMATION = 0x00000040,
            PROCESS_TRUST_LABEL_SECURITY_INFORMATION = 0x00000080,
            BACKUP_SECURITY_INFORMATION = 0x00010000,

            //PROTECTED_DACL_SECURITY_INFORMATION = 0x80000000,
            PROTECTED_SACL_SECURITY_INFORMATION = 0x40000000,
            UNPROTECTED_DACL_SECURITY_INFORMATION = 0x20000000,
            UNPROTECTED_SACL_SECURITY_INFORMATION = 0x10000000
        }
    }
}