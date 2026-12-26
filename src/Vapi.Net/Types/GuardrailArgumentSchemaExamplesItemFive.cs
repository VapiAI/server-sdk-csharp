using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GuardrailArgumentSchemaExamplesItemFiveSerializer))]
public enum GuardrailArgumentSchemaExamplesItemFive { }

internal class GuardrailArgumentSchemaExamplesItemFiveSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GuardrailArgumentSchemaExamplesItemFive>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GuardrailArgumentSchemaExamplesItemFive
    > _stringToEnum = new() { };

    private static readonly global::System.Collections.Generic.Dictionary<
        GuardrailArgumentSchemaExamplesItemFive,
        string
    > _enumToString = new() { };

    public override GuardrailArgumentSchemaExamplesItemFive Read(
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
        GuardrailArgumentSchemaExamplesItemFive value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GuardrailArgumentSchemaExamplesItemFive ReadAsPropertyName(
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
        GuardrailArgumentSchemaExamplesItemFive value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
