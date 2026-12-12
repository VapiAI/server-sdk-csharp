using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(AssemblyAiVoiceLanguageSerializer))]
public enum AssemblyAiVoiceLanguage
{
    [EnumMember(Value = "en")]
    En,

    [EnumMember(Value = "es")]
    Es,

    [EnumMember(Value = "fr")]
    Fr,

    [EnumMember(Value = "de")]
    De,

    [EnumMember(Value = "it")]
    It,

    [EnumMember(Value = "pt")]
    Pt,
}

internal class AssemblyAiVoiceLanguageSerializer
    : global::System.Text.Json.Serialization.JsonConverter<AssemblyAiVoiceLanguage>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        AssemblyAiVoiceLanguage
    > _stringToEnum = new()
    {
        { "en", AssemblyAiVoiceLanguage.En },
        { "es", AssemblyAiVoiceLanguage.Es },
        { "fr", AssemblyAiVoiceLanguage.Fr },
        { "de", AssemblyAiVoiceLanguage.De },
        { "it", AssemblyAiVoiceLanguage.It },
        { "pt", AssemblyAiVoiceLanguage.Pt },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        AssemblyAiVoiceLanguage,
        string
    > _enumToString = new()
    {
        { AssemblyAiVoiceLanguage.En, "en" },
        { AssemblyAiVoiceLanguage.Es, "es" },
        { AssemblyAiVoiceLanguage.Fr, "fr" },
        { AssemblyAiVoiceLanguage.De, "de" },
        { AssemblyAiVoiceLanguage.It, "it" },
        { AssemblyAiVoiceLanguage.Pt, "pt" },
    };

    public override AssemblyAiVoiceLanguage Read(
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
        AssemblyAiVoiceLanguage value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override AssemblyAiVoiceLanguage ReadAsPropertyName(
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
        AssemblyAiVoiceLanguage value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
