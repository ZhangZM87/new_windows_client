using System.ComponentModel;

namespace CustomControlLibrary.Enums;

public enum MessageType
{
    [Description("默认")]
    Default,

    [Description("成功")]
    Success,

    [Description("警告")]
    Warning,

    [Description("错误")]
    Error
}