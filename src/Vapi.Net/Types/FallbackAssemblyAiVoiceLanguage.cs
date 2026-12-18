using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(FallbackAssemblyAiVoiceLanguageSerializer))]
public enum FallbackAssemblyAiVoiceLanguage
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

internal class FallbackAssemblyAiVoiceLanguageSerializer
    : global::System.Text.Json.Serialization.JsonConverter<FallbackAssemblyAiVoiceLanguage>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        FallbackAssemblyAiVoiceLanguage
    > _stringToEnum = new()
    {
        { "en", FallbackAssemblyAiVoiceLanguage.En },
        { "es", FallbackAssemblyAiVoiceLanguage.Es },
        { "fr", FallbackAssemblyAiVoiceLanguage.Fr },
        { "de", FallbackAssemblyAiVoiceLanguage.De },
        { "it", FallbackAssemblyAiVoiceLanguage.It },
        { "pt", FallbackAssemblyAiVoiceLanguage.Pt },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        FallbackAssemblyAiVoiceLanguage,
        string
    > _enumToString = new()
    {
        { FallbackAssemblyAiVoiceLanguage.En, "en" },
        { FallbackAssemblyAiVoiceLanguage.Es, "es" },
        { FallbackAssemblyAiVoiceLanguage.Fr, "fr" },
        { FallbackAssemblyAiVoiceLanguage.De, "de" },
        { FallbackAssemblyAiVoiceLanguage.It, "it" },
        { FallbackAssemblyAiVoiceLanguage.Pt, "pt" },
    };

    public override FallbackAssemblyAiVoiceLanguage Read(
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
        FallbackAssemblyAiVoiceLanguage value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override FallbackAssemblyAiVoiceLanguage ReadAsPropertyName(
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
        FallbackAssemblyAiVoiceLanguage value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
