using System.Collections.Generic;

namespace CustomControlLibrary.Message;

public class ScanNewFileMessage(List<string> fileNames, string type)
{
    public string Type { get; set; } = type;
    public List<string> FileNames { get; private set; } = fileNames;
}