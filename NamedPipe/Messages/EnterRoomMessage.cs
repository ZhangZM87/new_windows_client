using Newtonsoft.Json;
using System;

namespace NamedPipe.Messages;

[Serializable]
public class EnterRoomMessage
{
    [JsonProperty("sdk_app_id")]
    public int SdkAppId { get; set; }
    [JsonProperty("user_id")]
    public string UserId { get; set; }
    [JsonProperty("user_sig")]
    public string UserSig { get; set; }
    [JsonProperty("room_id")]
    public string RoomId { get; set; }
}


[Serializable]
public class RecordDeviceMessage
{
    public string DevicePId { get; set; }
    public bool CanRecord { get; set; }
}

[Serializable]
public class RecordMessage
{
    public string FileName { get; set; }
    public string Id { get; set; }
    public string RecordType { get; set; }
    public int Priority { get; set; }
}
