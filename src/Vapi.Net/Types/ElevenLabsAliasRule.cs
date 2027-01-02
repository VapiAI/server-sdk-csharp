using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record ElevenLabsAliasRule : IJsonOnDeserialized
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
    /// The replacement string for alias pronunciation
    /// </summary>
    [JsonPropertyName("alias")]
    public required string Alias { get; set; }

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
