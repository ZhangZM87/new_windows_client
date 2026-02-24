using log4net;
using Printer.Dialog;
using Printer.DTO;
using Printer.Tools;
using PrinterCommon.Models.Vo;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Printer.Service
{
    internal class SystemService
    {

        private static readonly ILog Log = LogManager.GetLogger(typeof(SystemService));
        public static async Task<VersionInfo> LastVersion()
        {
            var sn = Properties.Settings.Default.DeviceSn;
            var url = $"/api/cloud/winVersion/index?sn={sn}";

            try
            {
                var result = await CurlClient.GetAsync<ResultVo<VersionsDto>>(url).ConfigureAwait(false);

                if (result is not { code: 200, data.Items.Count: > 0 })
                    return new VersionInfo();

                // 获取最大版本项
                var maxVersionInfo = result.data.Items
                    .Select(x => new VersionInfo
                    {
                        Version = x.Version,
                        VersionNumber = SafeParseVersion(x.Version),
                        Desc = x.Desc,
                    })
                    .Where(x => x.VersionNumber != null)
                    .OrderByDescending(x => x.VersionNumber)
                    .FirstOrDefault();

                return maxVersionInfo ?? new VersionInfo();
            }
            catch (Exception ex)
            {
                Log.Error($"LastVersion 异常: {ex}");
                return new VersionInfo();
            }
        }



        private static Version SafeParseVersion(string? version)
        {
            return Version.TryParse(version, out var v) ? v : null;
        }

        public static async Task<VersionInfo> CurrentVersionInfo()
        {
            var versionInfo = new VersionInfo();
            try
            {
                // 获取程序集的版本号
                var version = AssemblyUtil.GetCurrentVersion();
                versionInfo.Version = version.ToString();
                var lastVersion = await SystemService.LastVersion();

                versionInfo.LastVersion = new Version("0.0.0.0").Equals(lastVersion?.VersionNumber) ? versionInfo.Version : lastVersion.VersionNumber.ToString();
                // 判断是否需要更新
                versionInfo.Update = lastVersion?.VersionNumber != null && lastVersion.VersionNumber > version;
            }
            catch (Exception ex)
            {
                Log.Error($"CheckVersion获取版本信息失败{ex}");
            }

            return versionInfo;
        }
    }
}
