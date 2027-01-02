using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GuardrailArgumentSchemaTypeZeroSerializer))]
public enum GuardrailArgumentSchemaTypeZero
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

internal class GuardrailArgumentSchemaTypeZeroSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GuardrailArgumentSchemaTypeZero>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GuardrailArgumentSchemaTypeZero
    > _stringToEnum = new()
    {
        { "string", GuardrailArgumentSchemaTypeZero.String },
        { "number", GuardrailArgumentSchemaTypeZero.Number },
        { "integer", GuardrailArgumentSchemaTypeZero.Integer },
        { "boolean", GuardrailArgumentSchemaTypeZero.Boolean },
        { "array", GuardrailArgumentSchemaTypeZero.Array },
        { "object", GuardrailArgumentSchemaTypeZero.Object },
        { "null", GuardrailArgumentSchemaTypeZero.Null },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        GuardrailArgumentSchemaTypeZero,
        string
    > _enumToString = new()
    {
        { GuardrailArgumentSchemaTypeZero.String, "string" },
        { GuardrailArgumentSchemaTypeZero.Number, "number" },
        { GuardrailArgumentSchemaTypeZero.Integer, "integer" },
        { GuardrailArgumentSchemaTypeZero.Boolean, "boolean" },
        { GuardrailArgumentSchemaTypeZero.Array, "array" },
        { GuardrailArgumentSchemaTypeZero.Object, "object" },
        { GuardrailArgumentSchemaTypeZero.Null, "null" },
    };

    public override GuardrailArgumentSchemaTypeZero Read(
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
        GuardrailArgumentSchemaTypeZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GuardrailArgumentSchemaTypeZero ReadAsPropertyName(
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
        GuardrailArgumentSchemaTypeZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
