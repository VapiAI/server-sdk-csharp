using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(SimulationRunResultMessageStatusSerializer))]
public enum SimulationRunResultMessageStatus
{
    [EnumMember(Value = "passed")]
    Passed,

    [EnumMember(Value = "failed")]
    Failed,

    [EnumMember(Value = "canceled")]
    Canceled,
}

internal class SimulationRunResultMessageStatusSerializer
    : global::System.Text.Json.Serialization.JsonConverter<SimulationRunResultMessageStatus>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        SimulationRunResultMessageStatus
    > _stringToEnum = new()
    {
        { "passed", SimulationRunResultMessageStatus.Passed },
        { "failed", SimulationRunResultMessageStatus.Failed },
        { "canceled", SimulationRunResultMessageStatus.Canceled },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        SimulationRunResultMessageStatus,
        string
    > _enumToString = new()
    {
        { SimulationRunResultMessageStatus.Passed, "passed" },
        { SimulationRunResultMessageStatus.Failed, "failed" },
        { SimulationRunResultMessageStatus.Canceled, "canceled" },
    };

    public override SimulationRunResultMessageStatus Read(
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
        SimulationRunResultMessageStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override SimulationRunResultMessageStatus ReadAsPropertyName(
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
        SimulationRunResultMessageStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
