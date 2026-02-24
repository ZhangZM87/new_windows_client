using PrinterCommon.Enum;
using System.Collections.Generic;

namespace Printer.Models
{
    public class PrinterCfg
    {
        public string printer_name { get; set; }
        public List<string> bin { get; set; }
        public List<string> paper { get; set; }
        public List<string> media_type { get; set; }

        /// <summary>
        /// 打印机驱动
        /// </summary>
        public PrinterDriver PrinterDriver { get; set; }
    }
}
