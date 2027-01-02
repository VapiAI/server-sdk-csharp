using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ClientMessageToolCompletedTypeSerializer))]
public enum ClientMessageToolCompletedType
{
    [EnumMember(Value = "tool.completed")]
    ToolCompleted,
}

internal class ClientMessageToolCompletedTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ClientMessageToolCompletedType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ClientMessageToolCompletedType
    > _stringToEnum = new() { { "tool.completed", ClientMessageToolCompletedType.ToolCompleted } };

    private static readonly global::System.Collections.Generic.Dictionary<
        ClientMessageToolCompletedType,
        string
    > _enumToString = new() { { ClientMessageToolCompletedType.ToolCompleted, "tool.completed" } };

    public override ClientMessageToolCompletedType Read(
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
        ClientMessageToolCompletedType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ClientMessageToolCompletedType ReadAsPropertyName(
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
        ClientMessageToolCompletedType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
