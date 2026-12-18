using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record UserMessageMetadata : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Distinct language codes reported by the transcriber for this message's
    /// final transcript fragments, in first-reported order. Absent when the
    /// transcriber did not report a language. Does not include configured defaults.
    /// </summary>
    [JsonPropertyName("detectedLanguages")]
    public IEnumerable<string>? DetectedLanguages { get; set; }

    /// <summary>
    /// Per-word confidence scores from the transcriber. After consecutive
    /// transcript fragments are merged into one message the list covers the whole
    /// merged message, or is absent when any fragment lacked word scores.
    /// </summary>
    [JsonPropertyName("wordLevelConfidence")]
    public IEnumerable<TranscriptWordConfidence>? WordLevelConfidence { get; set; }

    /// <summary>
    /// Marks a message injected out-of-band rather than produced by the
    /// transcriber (e.g. an inbound SMS relayed into the conversation).
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// The channel or address the out-of-band message arrived from (e.g. the
    /// sender's phone number for an SMS).
    /// </summary>
    [JsonPropertyName("source")]
    public string? Source { get; set; }

    /// <summary>
    /// Marks a completed keypad entry (`User's Keypad Entry: &lt;digits&gt;`) when
    /// `keypadInputPlan.triggerResponseEnabled` is `false`. Tagged entries stay
    /// separate in transcripts and in OpenAI-format message history. Anthropic,
    /// Google, Mistral, and Perplexity use a newline between the entry and adjacent
    /// speech when they share a turn. Workflow conversation nodes and smart
    /// endpointing use the latest speech without the tagged entry.
    /// </summary>
    [JsonPropertyName("keypadEntry")]
    public bool? KeypadEntry { get; set; }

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
