using System;

namespace PrinterScreen
{
    public class ResultVo<T> : IDisposable
    {
        public bool succes { get; set; }
        public int code { get; set; }
        public string message { get; set; }
        public T data { get; set; }


        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        ~ResultVo()
        {
            // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
            Dispose();
        }
    }

    public class ResultSuccess : IDisposable
    {
        public bool succes { get; set; }
        public int code { get; set; }
        public string message { get; set; }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        ~ResultSuccess()
        {
            Dispose();
        }
    }
}