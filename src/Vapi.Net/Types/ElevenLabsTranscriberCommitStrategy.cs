using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ElevenLabsTranscriberCommitStrategySerializer))]
public enum ElevenLabsTranscriberCommitStrategy
{
    [EnumMember(Value = "vad")]
    Vad,

    [EnumMember(Value = "turn_prediction")]
    TurnPrediction,
}

internal class ElevenLabsTranscriberCommitStrategySerializer
    : global::System.Text.Json.Serialization.JsonConverter<ElevenLabsTranscriberCommitStrategy>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ElevenLabsTranscriberCommitStrategy
    > _stringToEnum = new()
    {
        { "vad", ElevenLabsTranscriberCommitStrategy.Vad },
        { "turn_prediction", ElevenLabsTranscriberCommitStrategy.TurnPrediction },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ElevenLabsTranscriberCommitStrategy,
        string
    > _enumToString = new()
    {
        { ElevenLabsTranscriberCommitStrategy.Vad, "vad" },
        { ElevenLabsTranscriberCommitStrategy.TurnPrediction, "turn_prediction" },
    };

    public override ElevenLabsTranscriberCommitStrategy Read(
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
        ElevenLabsTranscriberCommitStrategy value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ElevenLabsTranscriberCommitStrategy ReadAsPropertyName(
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
        ElevenLabsTranscriberCommitStrategy value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
