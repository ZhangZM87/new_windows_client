namespace PrinterMonitor.Common
{
    public class ResultVo<T>
    {
        public bool success { get; set; }
        public int code { get; set; }
        public string message { get; set; }
        public T data { get; set; }
    }
}
