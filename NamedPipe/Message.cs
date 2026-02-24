using System;

namespace NamedPipe;

[Serializable]
public class Message<T> : IMessage
{
    public string Name { get; set; }
    public T Data { get; set; }
    public string Type { get => typeof(T).ToString(); }
}