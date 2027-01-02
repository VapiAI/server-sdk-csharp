using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GuardrailActionToolDescriptorTypeSerializer))]
public enum GuardrailActionToolDescriptorType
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

internal class GuardrailActionToolDescriptorTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GuardrailActionToolDescriptorType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GuardrailActionToolDescriptorType
    > _stringToEnum = new()
    {
        { "endCall", GuardrailActionToolDescriptorType.EndCall },
        { "transferCall", GuardrailActionToolDescriptorType.TransferCall },
        { "function", GuardrailActionToolDescriptorType.Function },
        { "apiRequest", GuardrailActionToolDescriptorType.ApiRequest },
        { "sms", GuardrailActionToolDescriptorType.Sms },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        GuardrailActionToolDescriptorType,
        string
    > _enumToString = new()
    {
        { GuardrailActionToolDescriptorType.EndCall, "endCall" },
        { GuardrailActionToolDescriptorType.TransferCall, "transferCall" },
        { GuardrailActionToolDescriptorType.Function, "function" },
        { GuardrailActionToolDescriptorType.ApiRequest, "apiRequest" },
        { GuardrailActionToolDescriptorType.Sms, "sms" },
    };

    public override GuardrailActionToolDescriptorType Read(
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
        GuardrailActionToolDescriptorType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GuardrailActionToolDescriptorType ReadAsPropertyName(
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
        GuardrailActionToolDescriptorType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
