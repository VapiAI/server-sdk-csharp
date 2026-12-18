using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GptLiveHandoffLatencyOutcomeSerializer))]
public enum GptLiveHandoffLatencyOutcome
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

internal class GptLiveHandoffLatencyOutcomeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GptLiveHandoffLatencyOutcome>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GptLiveHandoffLatencyOutcome
    > _stringToEnum = new()
    {
        { "completed", GptLiveHandoffLatencyOutcome.Completed },
        { "error", GptLiveHandoffLatencyOutcome.Error },
        { "cancelled", GptLiveHandoffLatencyOutcome.Cancelled },
        { "unknown", GptLiveHandoffLatencyOutcome.Unknown },
        { "incomplete", GptLiveHandoffLatencyOutcome.Incomplete },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        GptLiveHandoffLatencyOutcome,
        string
    > _enumToString = new()
    {
        { GptLiveHandoffLatencyOutcome.Completed, "completed" },
        { GptLiveHandoffLatencyOutcome.Error, "error" },
        { GptLiveHandoffLatencyOutcome.Cancelled, "cancelled" },
        { GptLiveHandoffLatencyOutcome.Unknown, "unknown" },
        { GptLiveHandoffLatencyOutcome.Incomplete, "incomplete" },
    };

    public override GptLiveHandoffLatencyOutcome Read(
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
        GptLiveHandoffLatencyOutcome value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GptLiveHandoffLatencyOutcome ReadAsPropertyName(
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
        GptLiveHandoffLatencyOutcome value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
