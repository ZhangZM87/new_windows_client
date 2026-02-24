using System;
using System.Threading.Tasks;

namespace PrinterCore.Core;

public interface IPrintJobService
{
    /// <summary>
    ///     打印
    /// </summary>
    /// <returns></returns>
    Task<bool> Print();

    // 打印事件
    event Action PrintStart;
    event Action PrintFail;
    event Action PrintComplete;
}