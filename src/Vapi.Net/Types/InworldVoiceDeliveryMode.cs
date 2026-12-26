using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(InworldVoiceDeliveryModeSerializer))]
public enum InworldVoiceDeliveryMode
{
    [EnumMember(Value = "STABLE")]
    Stable,

    [EnumMember(Value = "BALANCED")]
    Balanced,

    [EnumMember(Value = "CREATIVE")]
    Creative,
}

internal class InworldVoiceDeliveryModeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<InworldVoiceDeliveryMode>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        InworldVoiceDeliveryMode
    > _stringToEnum = new()
    {
        { "STABLE", InworldVoiceDeliveryMode.Stable },
        { "BALANCED", InworldVoiceDeliveryMode.Balanced },
        { "CREATIVE", InworldVoiceDeliveryMode.Creative },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        InworldVoiceDeliveryMode,
        string
    > _enumToString = new()
    {
        { InworldVoiceDeliveryMode.Stable, "STABLE" },
        { InworldVoiceDeliveryMode.Balanced, "BALANCED" },
        { InworldVoiceDeliveryMode.Creative, "CREATIVE" },
    };

    public override InworldVoiceDeliveryMode Read(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception("The JSON value could not be read as a string.");
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void Write(
        global::System.Text.Json.Utf8JsonWriter writer,
        InworldVoiceDeliveryMode value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override InworldVoiceDeliveryMode ReadAsPropertyName(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception(
                "The JSON property name could not be read as a string."
            );
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void WriteAsPropertyName(
        global::System.Text.Json.Utf8JsonWriter writer,
        InworldVoiceDeliveryMode value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
