using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ClientMessageStatusUpdateTypeSerializer))]
public enum ClientMessageStatusUpdateType
{
    [EnumMember(Value = "status-update")]
    StatusUpdate,
}

internal class ClientMessageStatusUpdateTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ClientMessageStatusUpdateType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ClientMessageStatusUpdateType
    > _stringToEnum = new() { { "status-update", ClientMessageStatusUpdateType.StatusUpdate } };

    private static readonly global::System.Collections.Generic.Dictionary<
        ClientMessageStatusUpdateType,
        string
    > _enumToString = new() { { ClientMessageStatusUpdateType.StatusUpdate, "status-update" } };

    public override ClientMessageStatusUpdateType Read(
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
        ClientMessageStatusUpdateType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ClientMessageStatusUpdateType ReadAsPropertyName(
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
        ClientMessageStatusUpdateType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
