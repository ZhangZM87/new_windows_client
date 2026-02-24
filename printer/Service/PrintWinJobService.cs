using PrinterCommon.Models.DbModel;
using PrinterUtility.Db;

namespace Printer.Services;

internal class PrintWinJobService(IFreeSql dbContext)
: BaseServiceAsync<PrintWinJob, int>(dbContext)
{

}
