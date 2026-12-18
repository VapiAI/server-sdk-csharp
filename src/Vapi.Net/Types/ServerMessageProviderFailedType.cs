using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ServerMessageProviderFailedTypeSerializer))]
public enum ServerMessageProviderFailedType
{
    [EnumMember(Value = "provider.failed")]
    ProviderFailed,
}

internal class ServerMessageProviderFailedTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ServerMessageProviderFailedType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ServerMessageProviderFailedType
    > _stringToEnum = new()
    {
        { "provider.failed", ServerMessageProviderFailedType.ProviderFailed },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ServerMessageProviderFailedType,
        string
    > _enumToString = new()
    {
        { ServerMessageProviderFailedType.ProviderFailed, "provider.failed" },
    };

    public override ServerMessageProviderFailedType Read(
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
        ServerMessageProviderFailedType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ServerMessageProviderFailedType ReadAsPropertyName(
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
        ServerMessageProviderFailedType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
