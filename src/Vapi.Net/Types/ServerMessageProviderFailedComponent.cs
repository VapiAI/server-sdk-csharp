using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ServerMessageProviderFailedComponentSerializer))]
public enum ServerMessageProviderFailedComponent
{
    [EnumMember(Value = "voice")]
    Voice,

    [EnumMember(Value = "transcriber")]
    Transcriber,

    [EnumMember(Value = "model")]
    Model,
}

internal class ServerMessageProviderFailedComponentSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ServerMessageProviderFailedComponent>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ServerMessageProviderFailedComponent
    > _stringToEnum = new()
    {
        { "voice", ServerMessageProviderFailedComponent.Voice },
        { "transcriber", ServerMessageProviderFailedComponent.Transcriber },
        { "model", ServerMessageProviderFailedComponent.Model },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ServerMessageProviderFailedComponent,
        string
    > _enumToString = new()
    {
        { ServerMessageProviderFailedComponent.Voice, "voice" },
        { ServerMessageProviderFailedComponent.Transcriber, "transcriber" },
        { ServerMessageProviderFailedComponent.Model, "model" },
    };

    public override ServerMessageProviderFailedComponent Read(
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
        ServerMessageProviderFailedComponent value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ServerMessageProviderFailedComponent ReadAsPropertyName(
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
        ServerMessageProviderFailedComponent value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
