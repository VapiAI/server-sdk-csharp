using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GuardrailArgumentSchemaEnumItemFiveSerializer))]
public enum GuardrailArgumentSchemaEnumItemFive { }

internal class GuardrailArgumentSchemaEnumItemFiveSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GuardrailArgumentSchemaEnumItemFive>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GuardrailArgumentSchemaEnumItemFive
    > _stringToEnum = new() { };

    private static readonly global::System.Collections.Generic.Dictionary<
        GuardrailArgumentSchemaEnumItemFive,
        string
    > _enumToString = new() { };

    public override GuardrailArgumentSchemaEnumItemFive Read(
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
        GuardrailArgumentSchemaEnumItemFive value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GuardrailArgumentSchemaEnumItemFive ReadAsPropertyName(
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
        GuardrailArgumentSchemaEnumItemFive value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
