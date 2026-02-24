using System;

namespace NamedPipe.Messages;

[Serializable]
public struct LangChangedMessage
{
    public string Lang { get; set; }
}