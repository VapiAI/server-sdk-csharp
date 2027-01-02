using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(SimulationRunResultFailureReasonSerializer))]
public enum SimulationRunResultFailureReason
{
    [EnumMember(Value = "evaluation")]
    Evaluation,

    [EnumMember(Value = "timeout")]
    Timeout,

    [EnumMember(Value = "infrastructure")]
    Infrastructure,

    [EnumMember(Value = "execution")]
    Execution,
}

internal class SimulationRunResultFailureReasonSerializer
    : global::System.Text.Json.Serialization.JsonConverter<SimulationRunResultFailureReason>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        SimulationRunResultFailureReason
    > _stringToEnum = new()
    {
        { "evaluation", SimulationRunResultFailureReason.Evaluation },
        { "timeout", SimulationRunResultFailureReason.Timeout },
        { "infrastructure", SimulationRunResultFailureReason.Infrastructure },
        { "execution", SimulationRunResultFailureReason.Execution },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        SimulationRunResultFailureReason,
        string
    > _enumToString = new()
    {
        { SimulationRunResultFailureReason.Evaluation, "evaluation" },
        { SimulationRunResultFailureReason.Timeout, "timeout" },
        { SimulationRunResultFailureReason.Infrastructure, "infrastructure" },
        { SimulationRunResultFailureReason.Execution, "execution" },
    };

    public override SimulationRunResultFailureReason Read(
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
        SimulationRunResultFailureReason value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override SimulationRunResultFailureReason ReadAsPropertyName(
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
        SimulationRunResultFailureReason value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
