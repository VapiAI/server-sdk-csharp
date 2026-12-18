using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GuardrailArgumentSchemaConstFiveSerializer))]
public enum GuardrailArgumentSchemaConstFive { }

internal class GuardrailArgumentSchemaConstFiveSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GuardrailArgumentSchemaConstFive>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GuardrailArgumentSchemaConstFive
    > _stringToEnum = new() { };

    private static readonly global::System.Collections.Generic.Dictionary<
        GuardrailArgumentSchemaConstFive,
        string
    > _enumToString = new() { };

    public override GuardrailArgumentSchemaConstFive Read(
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
        GuardrailArgumentSchemaConstFive value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GuardrailArgumentSchemaConstFive ReadAsPropertyName(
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
        GuardrailArgumentSchemaConstFive value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
