using System;
using Newtonsoft.Json;

namespace PrinterCommon.Converters.JsonConverters;

public class IntToBoolConverter : JsonConverter
{
    public override bool CanConvert(Type objectType) => objectType == typeof(bool);

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        return reader.TokenType switch
        {
            JsonToken.Integer => Convert.ToInt32(reader.Value) == 1,
            JsonToken.String => reader.Value != null && reader.Value.ToString() == "1",
            _ => throw new JsonSerializationException($"Unexpected token {reader.TokenType} when parsing boolean.")
        };
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        writer.WriteValue(value != null && (bool)value ? 1 : 0);
    }
}