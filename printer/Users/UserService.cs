using System;
using System.Threading.Tasks;
using HandyControl.Controls;
using log4net;
using Printer.Dialog;
using Printer.Library;
using Printer.Properties;
using Printer.Service;
using PrinterCommon.Models.Vo;

namespace Printer.Users;

public class UserService
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(UserService));

    //获取登录状态
    public static async Task<bool> IsLogin()
    {
        try
        {
            Log.Info("IsLogin begin");
            var url = "/api/cloud/win/checkStatus";
            var postData = new
            {
                sn = Settings.Default.DeviceSn,
                access_token = Settings.Default.AccessToken,
                version = Settings.Default.Version
            };
            Log.Info("IsLogin 1111111111");
            var result = await CurlClient.PostAsync<ResultVo<AppStatus>>(
                url,
                postData
            );
            Log.Info($"IsLogin 222222 {result?.data}");
            if (result is { code: 200 })
            {
                var appStatus = result.data;
                return appStatus.LoginStatus;
            }

            Log.Info("IsLogin end");
        }
        catch (Exception ex)
        {
            Growl.Warning(LangHelper.GetLocalizedString("NetworkConnectionError"));
        }

        return false;
    }

    /// <summary>
    ///     退出登录状态
    /// </summary>
    /// <returns></returns>
    public static void Logout()
    {
        //UserModelService.UpdateSn("", Settings.Default.DeviceSn, "");
        //Settings.Default.DeviceSn = "";
        //// 保存设置
        //Settings.Default.Save();
        PrinterSmartStart.KillProcess();
    }
}