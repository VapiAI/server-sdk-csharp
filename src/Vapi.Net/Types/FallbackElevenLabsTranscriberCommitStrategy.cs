using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(FallbackElevenLabsTranscriberCommitStrategySerializer))]
public enum FallbackElevenLabsTranscriberCommitStrategy
{
    [EnumMember(Value = "vad")]
    Vad,

    [EnumMember(Value = "turn_prediction")]
    TurnPrediction,
}

internal class FallbackElevenLabsTranscriberCommitStrategySerializer
    : global::System.Text.Json.Serialization.JsonConverter<FallbackElevenLabsTranscriberCommitStrategy>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        FallbackElevenLabsTranscriberCommitStrategy
    > _stringToEnum = new()
    {
        { "vad", FallbackElevenLabsTranscriberCommitStrategy.Vad },
        { "turn_prediction", FallbackElevenLabsTranscriberCommitStrategy.TurnPrediction },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        FallbackElevenLabsTranscriberCommitStrategy,
        string
    > _enumToString = new()
    {
        { FallbackElevenLabsTranscriberCommitStrategy.Vad, "vad" },
        { FallbackElevenLabsTranscriberCommitStrategy.TurnPrediction, "turn_prediction" },
    };

    public override FallbackElevenLabsTranscriberCommitStrategy Read(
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
        FallbackElevenLabsTranscriberCommitStrategy value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override FallbackElevenLabsTranscriberCommitStrategy ReadAsPropertyName(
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
        FallbackElevenLabsTranscriberCommitStrategy value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
