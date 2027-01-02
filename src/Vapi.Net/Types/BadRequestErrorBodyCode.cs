using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(BadRequestErrorBodyCodeSerializer))]
public enum BadRequestErrorBodyCode
{
    [EnumMember(Value = "PHONE_NUMBER_AREA_CODE_UNAVAILABLE")]
    PhoneNumberAreaCodeUnavailable,

    [EnumMember(Value = "PHONE_NUMBER_INVENTORY_UNAVAILABLE")]
    PhoneNumberInventoryUnavailable,
}

internal class BadRequestErrorBodyCodeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<BadRequestErrorBodyCode>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        BadRequestErrorBodyCode
    > _stringToEnum = new()
    {
        {
            "PHONE_NUMBER_AREA_CODE_UNAVAILABLE",
            BadRequestErrorBodyCode.PhoneNumberAreaCodeUnavailable
        },
        {
            "PHONE_NUMBER_INVENTORY_UNAVAILABLE",
            BadRequestErrorBodyCode.PhoneNumberInventoryUnavailable
        },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        BadRequestErrorBodyCode,
        string
    > _enumToString = new()
    {
        {
            BadRequestErrorBodyCode.PhoneNumberAreaCodeUnavailable,
            "PHONE_NUMBER_AREA_CODE_UNAVAILABLE"
        },
        {
            BadRequestErrorBodyCode.PhoneNumberInventoryUnavailable,
            "PHONE_NUMBER_INVENTORY_UNAVAILABLE"
        },
    };

    public override BadRequestErrorBodyCode Read(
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
        BadRequestErrorBodyCode value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override BadRequestErrorBodyCode ReadAsPropertyName(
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
        BadRequestErrorBodyCode value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
