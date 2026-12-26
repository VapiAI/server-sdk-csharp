using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GuardrailActionToolSummaryTypeSerializer))]
public enum GuardrailActionToolSummaryType
{
    [EnumMember(Value = "endCall")]
    EndCall,

    [EnumMember(Value = "transferCall")]
    TransferCall,

    [EnumMember(Value = "function")]
    Function,

    [EnumMember(Value = "apiRequest")]
    ApiRequest,

    [EnumMember(Value = "sms")]
    Sms,
}

internal class GuardrailActionToolSummaryTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GuardrailActionToolSummaryType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GuardrailActionToolSummaryType
    > _stringToEnum = new()
    {
        { "endCall", GuardrailActionToolSummaryType.EndCall },
        { "transferCall", GuardrailActionToolSummaryType.TransferCall },
        { "function", GuardrailActionToolSummaryType.Function },
        { "apiRequest", GuardrailActionToolSummaryType.ApiRequest },
        { "sms", GuardrailActionToolSummaryType.Sms },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        GuardrailActionToolSummaryType,
        string
    > _enumToString = new()
    {
        { GuardrailActionToolSummaryType.EndCall, "endCall" },
        { GuardrailActionToolSummaryType.TransferCall, "transferCall" },
        { GuardrailActionToolSummaryType.Function, "function" },
        { GuardrailActionToolSummaryType.ApiRequest, "apiRequest" },
        { GuardrailActionToolSummaryType.Sms, "sms" },
    };

    public override GuardrailActionToolSummaryType Read(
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
        GuardrailActionToolSummaryType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GuardrailActionToolSummaryType ReadAsPropertyName(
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
        GuardrailActionToolSummaryType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
