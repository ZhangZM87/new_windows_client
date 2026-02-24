
using PrinterCommon.Models.DbModel;

namespace PrinterCore.Core;

public interface IPrinterStatus<T> where T :struct
{
    T GetPrinterStatus(string printName);

    string GetPrinterStateDescription(T state);

    void ToCloudPrinterStatus(T state,CloudPrinter printer);
}