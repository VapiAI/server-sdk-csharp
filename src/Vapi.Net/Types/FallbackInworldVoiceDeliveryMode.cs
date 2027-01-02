using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(FallbackInworldVoiceDeliveryModeSerializer))]
public enum FallbackInworldVoiceDeliveryMode
{
    [EnumMember(Value = "STABLE")]
    Stable,

    [EnumMember(Value = "BALANCED")]
    Balanced,

    [EnumMember(Value = "CREATIVE")]
    Creative,
}

internal class FallbackInworldVoiceDeliveryModeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<FallbackInworldVoiceDeliveryMode>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        FallbackInworldVoiceDeliveryMode
    > _stringToEnum = new()
    {
        { "STABLE", FallbackInworldVoiceDeliveryMode.Stable },
        { "BALANCED", FallbackInworldVoiceDeliveryMode.Balanced },
        { "CREATIVE", FallbackInworldVoiceDeliveryMode.Creative },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        FallbackInworldVoiceDeliveryMode,
        string
    > _enumToString = new()
    {
        { FallbackInworldVoiceDeliveryMode.Stable, "STABLE" },
        { FallbackInworldVoiceDeliveryMode.Balanced, "BALANCED" },
        { FallbackInworldVoiceDeliveryMode.Creative, "CREATIVE" },
    };

    public override FallbackInworldVoiceDeliveryMode Read(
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
        FallbackInworldVoiceDeliveryMode value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override FallbackInworldVoiceDeliveryMode ReadAsPropertyName(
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
        FallbackInworldVoiceDeliveryMode value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
