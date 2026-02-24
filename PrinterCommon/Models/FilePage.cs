using Newtonsoft.Json;

namespace PrinterCommon.Models;

public class FilePage
{
    public int Id { get; set; }

    [JsonProperty("file_id")] public int FileId { get; set; }

    /// <summary>
    ///     后缀名
    /// </summary>
    public string Ext { get; set; }

    public string Path { get; set; }

    [JsonProperty("handle_status")] public int HandleStatus { get; set; }

    public int Page { get; set; }

    [JsonProperty("start_page")] public int StartPage { get; set; }

    [JsonProperty("end_page")] public int EndPage { get; set; }

    public int Status { get; set; }
    public string Url { get; set; }
    public string Icon { get; set; }

    public string Storage { get; set; }
    public string OldPath { get; set; }

    [JsonProperty("check_status")] public int CheckStatus { get; set; }

    public string Filename { get; set; }
    public bool Edit { get; set; }
}

public class HandleFilePage
{
    public string Url { get; set; }
    public HandleInfo handle { get; set; }
    public string path { get; set; }
    public string old_path { get; set; }
}

public class HandleInfo
{
    public string old { get; set; }
    public string imgEnhance { get; set; }
    public string blackToWhite { get; set; }
    public string sketch { get; set; }
    public string round { get; set; }
}