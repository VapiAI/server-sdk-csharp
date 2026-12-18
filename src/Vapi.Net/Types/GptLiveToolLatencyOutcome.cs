using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(GptLiveToolLatencyOutcomeSerializer))]
public enum GptLiveToolLatencyOutcome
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

internal class GptLiveToolLatencyOutcomeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<GptLiveToolLatencyOutcome>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        GptLiveToolLatencyOutcome
    > _stringToEnum = new()
    {
        { "completed", GptLiveToolLatencyOutcome.Completed },
        { "error", GptLiveToolLatencyOutcome.Error },
        { "cancelled", GptLiveToolLatencyOutcome.Cancelled },
        { "unknown", GptLiveToolLatencyOutcome.Unknown },
        { "incomplete", GptLiveToolLatencyOutcome.Incomplete },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        GptLiveToolLatencyOutcome,
        string
    > _enumToString = new()
    {
        { GptLiveToolLatencyOutcome.Completed, "completed" },
        { GptLiveToolLatencyOutcome.Error, "error" },
        { GptLiveToolLatencyOutcome.Cancelled, "cancelled" },
        { GptLiveToolLatencyOutcome.Unknown, "unknown" },
        { GptLiveToolLatencyOutcome.Incomplete, "incomplete" },
    };

    public override GptLiveToolLatencyOutcome Read(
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
        GptLiveToolLatencyOutcome value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override GptLiveToolLatencyOutcome ReadAsPropertyName(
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
        GptLiveToolLatencyOutcome value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
