using System.Collections.Generic;

namespace PrinterFeeder.Models;

public class RequestDto
{
    public string file_name { get; set; }
    public MapperConfig mapperConfig { get; set; }
}

public class MapperConfig
{
    public string url { get; set; }
    public string filePath { get; set; }
    public Dictionary<string, string> formData { get; set; }
    public string name { get; set; }
}