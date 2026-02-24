using System.Collections.Generic;

namespace PrinterSmart;

internal class WinJobFinishMessage
{
    public WinJobFinishMessage(List<int> ids)
    {
        JobIds = ids;
    }

    public List<int> JobIds { get; private set; }
}