using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GptLiveReasonerStepLatencyOutcomeSerializer))]
public enum GptLiveReasonerStepLatencyOutcome
{
    [EnumMember(Value = "completed")]
    Completed,

    [EnumMember(Value = "error")]
    Error,

    [EnumMember(Value = "cancelled")]
    Cancelled,

    [EnumMember(Value = "unknown")]
    Unknown,

    [EnumMember(Value = "incomplete")]
    Incomplete,
}

internal class GptLiveReasonerStepLatencyOutcomeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GptLiveReasonerStepLatencyOutcome>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GptLiveReasonerStepLatencyOutcome
    > _stringToEnum = new()
    {
        { "completed", GptLiveReasonerStepLatencyOutcome.Completed },
        { "error", GptLiveReasonerStepLatencyOutcome.Error },
        { "cancelled", GptLiveReasonerStepLatencyOutcome.Cancelled },
        { "unknown", GptLiveReasonerStepLatencyOutcome.Unknown },
        { "incomplete", GptLiveReasonerStepLatencyOutcome.Incomplete },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        GptLiveReasonerStepLatencyOutcome,
        string
    > _enumToString = new()
    {
        { GptLiveReasonerStepLatencyOutcome.Completed, "completed" },
        { GptLiveReasonerStepLatencyOutcome.Error, "error" },
        { GptLiveReasonerStepLatencyOutcome.Cancelled, "cancelled" },
        { GptLiveReasonerStepLatencyOutcome.Unknown, "unknown" },
        { GptLiveReasonerStepLatencyOutcome.Incomplete, "incomplete" },
    };

    public override GptLiveReasonerStepLatencyOutcome Read(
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
        GptLiveReasonerStepLatencyOutcome value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GptLiveReasonerStepLatencyOutcome ReadAsPropertyName(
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
        GptLiveReasonerStepLatencyOutcome value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
