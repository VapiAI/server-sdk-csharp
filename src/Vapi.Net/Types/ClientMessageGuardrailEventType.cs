using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ClientMessageGuardrailEventTypeSerializer))]
public enum ClientMessageGuardrailEventType
{
    [EnumMember(Value = "guardrail-event")]
    GuardrailEvent,
}

internal class ClientMessageGuardrailEventTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ClientMessageGuardrailEventType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ClientMessageGuardrailEventType
    > _stringToEnum = new()
    {
        { "guardrail-event", ClientMessageGuardrailEventType.GuardrailEvent },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ClientMessageGuardrailEventType,
        string
    > _enumToString = new()
    {
        { ClientMessageGuardrailEventType.GuardrailEvent, "guardrail-event" },
    };

    public override ClientMessageGuardrailEventType Read(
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
        ClientMessageGuardrailEventType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ClientMessageGuardrailEventType ReadAsPropertyName(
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
        ClientMessageGuardrailEventType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
