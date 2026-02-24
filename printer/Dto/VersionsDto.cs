using System.Collections.Generic;
using Newtonsoft.Json;

namespace Printer.DTO;

internal class VersionsDto
{
    public List<VersionItemDto> Items { get; set; }
}

internal class VersionItemDto
{
    public string Id { get; set; }

    [JsonProperty("elf_file")] public string ElfFile { get; set; }

    [JsonProperty("config_file")] public string ConfigFile { get; set; }

    public string Version { get; set; } = "0.0.0.0";
    public string Desc { get; set; }

    [JsonProperty("update_date")] public string UpdateDate { get; set; }

    [JsonProperty("Created_at")] public string CreatedAt { get; set; }

    [JsonProperty("Updated_at")] public string UpdatedAt { get; set; }
}