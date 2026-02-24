using CustomControlLibrary.ViewModel;
using PrinterCommon.Enum;
using System.Collections.Generic;

namespace Printer.ViewModel
{
    internal class PrinterCfgViewModel : ViewModelBase
    {
        public string printer_name { get; set; }
        public List<string> bin { get; set; }
        public List<string> paper { get; set; }
        public List<string> media_type { get; set; }

        public PrinterDriver PrinterDriver { get; set; }
    }
}
