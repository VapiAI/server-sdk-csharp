using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ServerMessageAssistantStartedTypeSerializer))]
public enum ServerMessageAssistantStartedType
{
    [EnumMember(Value = "assistant.started")]
    AssistantStarted,
}

internal class ServerMessageAssistantStartedTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ServerMessageAssistantStartedType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ServerMessageAssistantStartedType
    > _stringToEnum = new()
    {
        { "assistant.started", ServerMessageAssistantStartedType.AssistantStarted },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ServerMessageAssistantStartedType,
        string
    > _enumToString = new()
    {
        { ServerMessageAssistantStartedType.AssistantStarted, "assistant.started" },
    };

    public override ServerMessageAssistantStartedType Read(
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
        ServerMessageAssistantStartedType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ServerMessageAssistantStartedType ReadAsPropertyName(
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
        ServerMessageAssistantStartedType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
