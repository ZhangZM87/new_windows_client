using Newtonsoft.Json;

namespace PrinterService.Models;

public class RicohStatus
{
    [JsonProperty("device_id")]
    public long DeviceId { get; set; }
    [JsonProperty("system_status")]
    public RicohPrinterStatus SystemStatus { get; set; }
    [JsonProperty("printer_status")]
    public RicohPrinterStatus PrinterStatus { get; set; }
    [JsonProperty("copying_status")]
    public RicohPrinterStatus CopyingStatus { get; set; }
    [JsonProperty("scanner_status")]
    public RicohPrinterStatus ScannerStatus { get; set; }
    [JsonProperty("carbon_dust")]
    public Carbon_Dust[] CarbonDust { get; set; }
    [JsonProperty("papers")]
    public Paper[] Papers { get; set; }
}

public class RicohPrinterStatus
{
    [JsonProperty("status")]
    public string Status { get; set; }
    [JsonProperty("icon")]
    public string Icon { get; set; }
    [JsonProperty("error")]
    public string[] Error { get; set; }
}
public class Carbon_Dust
{
    [JsonProperty("color")]
    public string Color { get; set; }
    [JsonProperty("percent")]
    public int Percent { get; set; }
}

public class Paper
{
    [JsonProperty("name")]
    public string Name { get; set; }
    [JsonProperty("icon1")]
    public string Icon { get; set; }

    [JsonProperty("icon2")]
    public string Icon2 { get; set; }
    [JsonProperty("paper_feed")]
    public string PaperFeed { get; set; }
    [JsonProperty("size")]
    public string Size { get; set; }
    [JsonProperty("status")]
    public string Status { get; set; }
    [JsonProperty("text")]
    public string Text { get; set; }
}
