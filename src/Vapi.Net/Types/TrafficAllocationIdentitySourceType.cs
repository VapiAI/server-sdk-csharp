using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(TrafficAllocationIdentitySourceTypeSerializer))]
public enum TrafficAllocationIdentitySourceType
{
    [EnumMember(Value = "caller-id")]
    CallerId,

    [EnumMember(Value = "sip-header")]
    SipHeader,

    [EnumMember(Value = "variable")]
    Variable,
}

internal class TrafficAllocationIdentitySourceTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<TrafficAllocationIdentitySourceType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        TrafficAllocationIdentitySourceType
    > _stringToEnum = new()
    {
        { "caller-id", TrafficAllocationIdentitySourceType.CallerId },
        { "sip-header", TrafficAllocationIdentitySourceType.SipHeader },
        { "variable", TrafficAllocationIdentitySourceType.Variable },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        TrafficAllocationIdentitySourceType,
        string
    > _enumToString = new()
    {
        { TrafficAllocationIdentitySourceType.CallerId, "caller-id" },
        { TrafficAllocationIdentitySourceType.SipHeader, "sip-header" },
        { TrafficAllocationIdentitySourceType.Variable, "variable" },
    };

    public override TrafficAllocationIdentitySourceType Read(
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
        TrafficAllocationIdentitySourceType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override TrafficAllocationIdentitySourceType ReadAsPropertyName(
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
        TrafficAllocationIdentitySourceType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
