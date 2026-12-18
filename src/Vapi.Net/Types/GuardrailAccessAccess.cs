using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GuardrailAccessAccessSerializer))]
public enum GuardrailAccessAccess
{
    [EnumMember(Value = "enabled")]
    Enabled,

    [EnumMember(Value = "compliance-restricted")]
    ComplianceRestricted,

    [EnumMember(Value = "disabled")]
    Disabled,
}

internal class GuardrailAccessAccessSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GuardrailAccessAccess>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GuardrailAccessAccess
    > _stringToEnum = new()
    {
        { "enabled", GuardrailAccessAccess.Enabled },
        { "compliance-restricted", GuardrailAccessAccess.ComplianceRestricted },
        { "disabled", GuardrailAccessAccess.Disabled },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        GuardrailAccessAccess,
        string
    > _enumToString = new()
    {
        { GuardrailAccessAccess.Enabled, "enabled" },
        { GuardrailAccessAccess.ComplianceRestricted, "compliance-restricted" },
        { GuardrailAccessAccess.Disabled, "disabled" },
    };

    public override GuardrailAccessAccess Read(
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
        GuardrailAccessAccess value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GuardrailAccessAccess ReadAsPropertyName(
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
        GuardrailAccessAccess value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
