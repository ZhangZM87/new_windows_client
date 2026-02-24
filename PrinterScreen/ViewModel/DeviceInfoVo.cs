using System;
using System.Collections.Generic;
using CustomControlLibrary.ViewModel;
using Newtonsoft.Json;

namespace PrinterScreen.ViewModel;

public class DeviceInfoVo : ViewModelBase
{
    public string Id { get; set; }
    public string Sn { get; set; }
    public string AppId { get; set; }

    private string name;
    public string Name { get => name; set => SetProperty(ref name, value, nameof(Name)); }

    private string phone;
    public string Phone { get => phone; set => SetProperty(ref phone, value, nameof(Phone)); }

    [JsonProperty("bind_status")]
    public int BindStatus { get; set; }

    [JsonProperty("run_status")]
    public int RunStatus { get; set; }

    private bool isRun;

    public bool IsRun { get => isRun; set => SetProperty(ref isRun, value, nameof(IsRun)); }

    [JsonProperty("run_status_text")]
    public string RunStatusText { get; set; }


    private string lastErrorText;

    [JsonProperty("last_error_text")]
    public string LastErrorText { get => lastErrorText; set => SetProperty(ref lastErrorText, value, nameof(LastErrorText)); }



    [JsonProperty("error_text")]
    public string ErrorText { get; set; }

    public List<string> Capacity { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string OpenStart { get; set; }
    public string OpenEnd { get; set; }
    public List<string> Carousels { get; set; }
    public string Qr { get; set; }

    [JsonProperty("sales_qr")] public string SalesQr { get; set; }

    public string Pwd { get; set; }

    private string qrCode;
    public string Qrcode
    {
        get => qrCode;
        set => SetProperty(ref qrCode, value, nameof(Qrcode));
    }

}