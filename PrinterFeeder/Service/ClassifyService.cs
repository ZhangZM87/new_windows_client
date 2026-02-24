using log4net;
using PrinterCommon.Enum;
using PrinterCommon.Models;
using PrinterCommon.Models.Vo;
using PrinterFeeder.Library;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PrinterFeeder.Services
{
    internal class ClassifyService
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(OrderIndex));
        private static async Task<ProClassify> GetClassify()
        {
            var url = $"/{Properties.Settings.Default.API_Route}/windows/classify";
            var Id = Classify.Id;
            var postData = new { id = Id };
            try
            {
                var result = await CurlClient.PostAsync<ResultVo<ProClassify>>(url, postData);
                if (result.code == 200)
                {
                    var proClassify = result.data;
                    proClassify.Capacity = proClassify.Capacity.Where(MainWindow._deviceInfo.Capacity.Contains).ToList();
                    return proClassify;
                }
            }
            catch (Exception ex)
            {
                Log.Error("GetClassify", ex);
            }
            return null;
        }

        public static ScanSizeEnum CanScanSize()
        {
            var capacity = MainWindow._deviceInfo?.Capacity;
            if (capacity == null)
            {
                return ScanSizeEnum.A4;
            }
            bool supportsA3 = capacity.Contains("a3");
            bool supportsA4 = capacity.Contains("a4");

            var result = (supportsA3, supportsA4) switch
            {
                (true, true) => ScanSizeEnum.All,
                (true, false) => ScanSizeEnum.A3,
                (false, true) => ScanSizeEnum.A4,
                _ => ScanSizeEnum.A4
            };
            return result;
        }
    }
}
