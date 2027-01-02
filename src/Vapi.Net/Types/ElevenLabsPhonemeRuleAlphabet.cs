using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ElevenLabsPhonemeRuleAlphabetSerializer))]
public enum ElevenLabsPhonemeRuleAlphabet
{
    [EnumMember(Value = "ipa")]
    Ipa,

    [EnumMember(Value = "cmu-arpabet")]
    CmuArpabet,
}

internal class ElevenLabsPhonemeRuleAlphabetSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ElevenLabsPhonemeRuleAlphabet>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ElevenLabsPhonemeRuleAlphabet
    > _stringToEnum = new()
    {
        { "ipa", ElevenLabsPhonemeRuleAlphabet.Ipa },
        { "cmu-arpabet", ElevenLabsPhonemeRuleAlphabet.CmuArpabet },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ElevenLabsPhonemeRuleAlphabet,
        string
    > _enumToString = new()
    {
        { ElevenLabsPhonemeRuleAlphabet.Ipa, "ipa" },
        { ElevenLabsPhonemeRuleAlphabet.CmuArpabet, "cmu-arpabet" },
    };

    public override ElevenLabsPhonemeRuleAlphabet Read(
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
        ElevenLabsPhonemeRuleAlphabet value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ElevenLabsPhonemeRuleAlphabet ReadAsPropertyName(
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
        ElevenLabsPhonemeRuleAlphabet value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
