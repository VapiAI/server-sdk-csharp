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

    [EnumMember(Value = "ja")]
    Ja,

    [EnumMember(Value = "zh")]
    Zh,

    [EnumMember(Value = "yue")]
    Yue,

    [EnumMember(Value = "ko")]
    Ko,

    [EnumMember(Value = "hi")]
    Hi,

    [EnumMember(Value = "ar")]
    Ar,

    [EnumMember(Value = "vi")]
    Vi,

    [EnumMember(Value = "sv")]
    Sv,

    [EnumMember(Value = "nl")]
    Nl,

    [EnumMember(Value = "ru")]
    Ru,

    [EnumMember(Value = "da")]
    Da,

    [EnumMember(Value = "no")]
    No,

    [EnumMember(Value = "ro")]
    Ro,

    [EnumMember(Value = "fi")]
    Fi,

    [EnumMember(Value = "ur")]
    Ur,

    [EnumMember(Value = "ca")]
    Ca,

    [EnumMember(Value = "he")]
    He,

    [EnumMember(Value = "tr")]
    Tr,

    [EnumMember(Value = "af")]
    Af,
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
        { "ja", FallbackAssemblyAiVoiceLanguage.Ja },
        { "zh", FallbackAssemblyAiVoiceLanguage.Zh },
        { "yue", FallbackAssemblyAiVoiceLanguage.Yue },
        { "ko", FallbackAssemblyAiVoiceLanguage.Ko },
        { "hi", FallbackAssemblyAiVoiceLanguage.Hi },
        { "ar", FallbackAssemblyAiVoiceLanguage.Ar },
        { "vi", FallbackAssemblyAiVoiceLanguage.Vi },
        { "sv", FallbackAssemblyAiVoiceLanguage.Sv },
        { "nl", FallbackAssemblyAiVoiceLanguage.Nl },
        { "ru", FallbackAssemblyAiVoiceLanguage.Ru },
        { "da", FallbackAssemblyAiVoiceLanguage.Da },
        { "no", FallbackAssemblyAiVoiceLanguage.No },
        { "ro", FallbackAssemblyAiVoiceLanguage.Ro },
        { "fi", FallbackAssemblyAiVoiceLanguage.Fi },
        { "ur", FallbackAssemblyAiVoiceLanguage.Ur },
        { "ca", FallbackAssemblyAiVoiceLanguage.Ca },
        { "he", FallbackAssemblyAiVoiceLanguage.He },
        { "tr", FallbackAssemblyAiVoiceLanguage.Tr },
        { "af", FallbackAssemblyAiVoiceLanguage.Af },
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
        { FallbackAssemblyAiVoiceLanguage.Ja, "ja" },
        { FallbackAssemblyAiVoiceLanguage.Zh, "zh" },
        { FallbackAssemblyAiVoiceLanguage.Yue, "yue" },
        { FallbackAssemblyAiVoiceLanguage.Ko, "ko" },
        { FallbackAssemblyAiVoiceLanguage.Hi, "hi" },
        { FallbackAssemblyAiVoiceLanguage.Ar, "ar" },
        { FallbackAssemblyAiVoiceLanguage.Vi, "vi" },
        { FallbackAssemblyAiVoiceLanguage.Sv, "sv" },
        { FallbackAssemblyAiVoiceLanguage.Nl, "nl" },
        { FallbackAssemblyAiVoiceLanguage.Ru, "ru" },
        { FallbackAssemblyAiVoiceLanguage.Da, "da" },
        { FallbackAssemblyAiVoiceLanguage.No, "no" },
        { FallbackAssemblyAiVoiceLanguage.Ro, "ro" },
        { FallbackAssemblyAiVoiceLanguage.Fi, "fi" },
        { FallbackAssemblyAiVoiceLanguage.Ur, "ur" },
        { FallbackAssemblyAiVoiceLanguage.Ca, "ca" },
        { FallbackAssemblyAiVoiceLanguage.He, "he" },
        { FallbackAssemblyAiVoiceLanguage.Tr, "tr" },
        { FallbackAssemblyAiVoiceLanguage.Af, "af" },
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
