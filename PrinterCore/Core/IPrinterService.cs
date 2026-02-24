using System.Threading.Tasks;

namespace PrinterCore.Core;

public interface IPrinterService
{
    Task<bool> Print();

    Task<bool> Pause();

    Task<bool> Cancel();

    Task<bool> Deleted();

    Task<bool> DeletedAll();
}