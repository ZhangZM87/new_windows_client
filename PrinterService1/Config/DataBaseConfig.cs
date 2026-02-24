using Autofac;
using PrinterService.Services;
using PrinterUtility.Config;

namespace PrinterService.Config;

internal class DataBaseConfig : IInitialize
{
    async void IInitialize.Initialize()
    {
        var jobService = AutofacConfig.Container?.Resolve<PrinterJobService>();
        // 获取所有未下载完成任务，不再重新下载
        if (jobService != null)
            await jobService.BatchUpdateByBeforeTheDayStatusAsync(4);
    }

    int IOrder.Order()
    {
        return 0;
    }
}