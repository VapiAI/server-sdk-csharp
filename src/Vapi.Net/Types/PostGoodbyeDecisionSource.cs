using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(PostGoodbyeDecisionSourceSerializer))]
public enum PostGoodbyeDecisionSource
{
    [EnumMember(Value = "transcript")]
    Transcript,

    [EnumMember(Value = "silenceTimer")]
    SilenceTimer,
}

internal class PostGoodbyeDecisionSourceSerializer
    : global::System.Text.Json.Serialization.JsonConverter<PostGoodbyeDecisionSource>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        PostGoodbyeDecisionSource
    > _stringToEnum = new()
    {
        { "transcript", PostGoodbyeDecisionSource.Transcript },
        { "silenceTimer", PostGoodbyeDecisionSource.SilenceTimer },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        PostGoodbyeDecisionSource,
        string
    > _enumToString = new()
    {
        { PostGoodbyeDecisionSource.Transcript, "transcript" },
        { PostGoodbyeDecisionSource.SilenceTimer, "silenceTimer" },
    };

    public override PostGoodbyeDecisionSource Read(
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
        PostGoodbyeDecisionSource value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override PostGoodbyeDecisionSource ReadAsPropertyName(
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
        PostGoodbyeDecisionSource value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
