using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

/// <summary>
/// Fallback configuration for transcribing speech with Google, including model and language.
/// </summary>
[Serializable]
public record FallbackGoogleTranscriber : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is the model that will be used for the transcription.
    /// </summary>
    [JsonPropertyName("model")]
    public FallbackGoogleTranscriberModel? Model { get; set; }

    /// <summary>
    /// This is the language that will be set for the transcription.
    /// </summary>
    [JsonPropertyName("language")]
    public FallbackGoogleTranscriberLanguage? Language { get; set; }

    /// <summary>
    /// Domain-specific terms and proper nouns to boost during transcription.
    /// Supported by `gemini-transcribe-live-1` (up to 1,000 terms).
    /// </summary>
    [JsonPropertyName("customVocabulary")]
    public IEnumerable<string>? CustomVocabulary { get; set; }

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
