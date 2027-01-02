using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record ElevenLabsPhonemeRule : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The string to be replaced in pronunciation
    /// </summary>
    [JsonPropertyName("stringToReplace")]
    public required string StringToReplace { get; set; }

    /// <summary>
    /// Whether `stringToReplace` matches only with the same letter case.
    /// </summary>
    [JsonPropertyName("caseSensitive")]
    public bool? CaseSensitive { get; set; }

    /// <summary>
    /// Whether `stringToReplace` matches only as a whole word, not inside a longer word.
    /// </summary>
    [JsonPropertyName("wordBoundaries")]
    public bool? WordBoundaries { get; set; }

    /// <summary>
    /// The pronunciation in the chosen alphabet. An `ipa` phoneme must be wrapped in forward slashes, e.g. `/həˈloʊ/`; create rejects one without them.
    /// </summary>
    [JsonPropertyName("phoneme")]
    public required string Phoneme { get; set; }

    /// <summary>
    /// The phonetic alphabet used
    /// </summary>
    [JsonPropertyName("alphabet")]
    public required ElevenLabsPhonemeRuleAlphabet Alphabet { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
