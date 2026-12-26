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
        { "ja", AssemblyAiVoiceLanguage.Ja },
        { "zh", AssemblyAiVoiceLanguage.Zh },
        { "yue", AssemblyAiVoiceLanguage.Yue },
        { "ko", AssemblyAiVoiceLanguage.Ko },
        { "hi", AssemblyAiVoiceLanguage.Hi },
        { "ar", AssemblyAiVoiceLanguage.Ar },
        { "vi", AssemblyAiVoiceLanguage.Vi },
        { "sv", AssemblyAiVoiceLanguage.Sv },
        { "nl", AssemblyAiVoiceLanguage.Nl },
        { "ru", AssemblyAiVoiceLanguage.Ru },
        { "da", AssemblyAiVoiceLanguage.Da },
        { "no", AssemblyAiVoiceLanguage.No },
        { "ro", AssemblyAiVoiceLanguage.Ro },
        { "fi", AssemblyAiVoiceLanguage.Fi },
        { "ur", AssemblyAiVoiceLanguage.Ur },
        { "ca", AssemblyAiVoiceLanguage.Ca },
        { "he", AssemblyAiVoiceLanguage.He },
        { "tr", AssemblyAiVoiceLanguage.Tr },
        { "af", AssemblyAiVoiceLanguage.Af },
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
        { AssemblyAiVoiceLanguage.Ja, "ja" },
        { AssemblyAiVoiceLanguage.Zh, "zh" },
        { AssemblyAiVoiceLanguage.Yue, "yue" },
        { AssemblyAiVoiceLanguage.Ko, "ko" },
        { AssemblyAiVoiceLanguage.Hi, "hi" },
        { AssemblyAiVoiceLanguage.Ar, "ar" },
        { AssemblyAiVoiceLanguage.Vi, "vi" },
        { AssemblyAiVoiceLanguage.Sv, "sv" },
        { AssemblyAiVoiceLanguage.Nl, "nl" },
        { AssemblyAiVoiceLanguage.Ru, "ru" },
        { AssemblyAiVoiceLanguage.Da, "da" },
        { AssemblyAiVoiceLanguage.No, "no" },
        { AssemblyAiVoiceLanguage.Ro, "ro" },
        { AssemblyAiVoiceLanguage.Fi, "fi" },
        { AssemblyAiVoiceLanguage.Ur, "ur" },
        { AssemblyAiVoiceLanguage.Ca, "ca" },
        { AssemblyAiVoiceLanguage.He, "he" },
        { AssemblyAiVoiceLanguage.Tr, "tr" },
        { AssemblyAiVoiceLanguage.Af, "af" },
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
