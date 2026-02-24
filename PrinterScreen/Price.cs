using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace PrinterScreen
{
    public class PriceConfig : IDisposable
    {
        public double Price { get; set; }
        public int Number { get; set; }

        [JsonProperty("product_id")] public string ProductId { get; set; }


        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        ~PriceConfig()
        {
            // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
            Dispose();
        }
    }

    public class PriceItem : IDisposable
    {
        public List<PriceConfig> PriceConfig { get; set; }


        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        ~PriceItem()
        {
            // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
            Dispose();
        }
    }

    public class PriceDTO : IDisposable
    {
        public Dictionary<string, List<PriceConfig>> copy_paper { get; set; }
        public Dictionary<string, List<PriceConfig>> scan_document { get; set; }


        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        ~PriceDTO()
        {
            // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
            Dispose();
        }
    }
}