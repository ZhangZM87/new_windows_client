using System;

namespace NamedPipe.Messages
{
    [Serializable]
    public class PipeClienSettingMessage
    {
        public string Name { get; set; }
        public string ClientId { get; set; }
    }
}
