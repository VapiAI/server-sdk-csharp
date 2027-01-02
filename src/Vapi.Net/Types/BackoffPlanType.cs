using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(BackoffPlanTypeSerializer))]
public enum BackoffPlanType
{
    [EnumMember(Value = "fixed")]
    Fixed,

    [EnumMember(Value = "exponential")]
    Exponential,
}

internal class BackoffPlanTypeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<BackoffPlanType>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        BackoffPlanType
    > _stringToEnum = new()
    {
        { "fixed", BackoffPlanType.Fixed },
        { "exponential", BackoffPlanType.Exponential },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        BackoffPlanType,
        string
    > _enumToString = new()
    {
        { BackoffPlanType.Fixed, "fixed" },
        { BackoffPlanType.Exponential, "exponential" },
    };

    public override BackoffPlanType Read(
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
        BackoffPlanType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override BackoffPlanType ReadAsPropertyName(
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
        BackoffPlanType value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
