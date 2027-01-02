using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GuardrailArgumentSchemaTypeOneItemSerializer))]
public enum GuardrailArgumentSchemaTypeOneItem
{
    [EnumMember(Value = "string")]
    String,

    [EnumMember(Value = "number")]
    Number,

    [EnumMember(Value = "integer")]
    Integer,

    [EnumMember(Value = "boolean")]
    Boolean,

    [EnumMember(Value = "array")]
    Array,

    [EnumMember(Value = "object")]
    Object,

    [EnumMember(Value = "null")]
    Null,
}

internal class GuardrailArgumentSchemaTypeOneItemSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GuardrailArgumentSchemaTypeOneItem>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GuardrailArgumentSchemaTypeOneItem
    > _stringToEnum = new()
    {
        { "string", GuardrailArgumentSchemaTypeOneItem.String },
        { "number", GuardrailArgumentSchemaTypeOneItem.Number },
        { "integer", GuardrailArgumentSchemaTypeOneItem.Integer },
        { "boolean", GuardrailArgumentSchemaTypeOneItem.Boolean },
        { "array", GuardrailArgumentSchemaTypeOneItem.Array },
        { "object", GuardrailArgumentSchemaTypeOneItem.Object },
        { "null", GuardrailArgumentSchemaTypeOneItem.Null },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        GuardrailArgumentSchemaTypeOneItem,
        string
    > _enumToString = new()
    {
        { GuardrailArgumentSchemaTypeOneItem.String, "string" },
        { GuardrailArgumentSchemaTypeOneItem.Number, "number" },
        { GuardrailArgumentSchemaTypeOneItem.Integer, "integer" },
        { GuardrailArgumentSchemaTypeOneItem.Boolean, "boolean" },
        { GuardrailArgumentSchemaTypeOneItem.Array, "array" },
        { GuardrailArgumentSchemaTypeOneItem.Object, "object" },
        { GuardrailArgumentSchemaTypeOneItem.Null, "null" },
    };

    public override GuardrailArgumentSchemaTypeOneItem Read(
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
        GuardrailArgumentSchemaTypeOneItem value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GuardrailArgumentSchemaTypeOneItem ReadAsPropertyName(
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
        GuardrailArgumentSchemaTypeOneItem value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
