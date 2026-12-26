using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(PostGoodbyeDecisionAnswerSerializer))]
public enum PostGoodbyeDecisionAnswer
{
    [EnumMember(Value = "goodbye")]
    Goodbye,

    [EnumMember(Value = "question")]
    Question,

    [EnumMember(Value = "hold_on")]
    HoldOn,

    [EnumMember(Value = "voicemail_prompt")]
    VoicemailPrompt,

    [EnumMember(Value = "other")]
    Other,
}

internal class PostGoodbyeDecisionAnswerSerializer
    : global::System.Text.Json.Serialization.JsonConverter<PostGoodbyeDecisionAnswer>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        PostGoodbyeDecisionAnswer
    > _stringToEnum = new()
    {
        { "goodbye", PostGoodbyeDecisionAnswer.Goodbye },
        { "question", PostGoodbyeDecisionAnswer.Question },
        { "hold_on", PostGoodbyeDecisionAnswer.HoldOn },
        { "voicemail_prompt", PostGoodbyeDecisionAnswer.VoicemailPrompt },
        { "other", PostGoodbyeDecisionAnswer.Other },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        PostGoodbyeDecisionAnswer,
        string
    > _enumToString = new()
    {
        { PostGoodbyeDecisionAnswer.Goodbye, "goodbye" },
        { PostGoodbyeDecisionAnswer.Question, "question" },
        { PostGoodbyeDecisionAnswer.HoldOn, "hold_on" },
        { PostGoodbyeDecisionAnswer.VoicemailPrompt, "voicemail_prompt" },
        { PostGoodbyeDecisionAnswer.Other, "other" },
    };

    public override PostGoodbyeDecisionAnswer Read(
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
        PostGoodbyeDecisionAnswer value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override PostGoodbyeDecisionAnswer ReadAsPropertyName(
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
        PostGoodbyeDecisionAnswer value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
