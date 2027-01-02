using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

/// <summary>
/// Configuration for transcribing speech during assistant conversations with ElevenLabs, including model, language, speech thresholds, and fallback settings.
/// </summary>
[Serializable]
public record ElevenLabsTranscriber : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is the model that will be used for the transcription.
    /// </summary>
    [JsonPropertyName("model")]
    public ElevenLabsTranscriberModel? Model { get; set; }

    /// <summary>
    /// How ElevenLabs commits transcripts. Defaults to turn_prediction for scribe_v3_live and vad for other models.
    /// turn_prediction lets ElevenLabs' turn model decide the end of a turn (scribe_v3_live only).
    /// VAD parameters still apply as a silence fallback with turn_prediction.
    /// An explicit startSpeakingPlan.smartEndpointingPlan or enabled legacy smartEndpointingEnabled takes precedence over native turn endpointing.
    /// When native turn endpointing is active, startSpeakingPlan.customEndpointingRules and transcriptionEndpointingPlan delays are bypassed.
    /// Member/squad overrides inherit the model; if the effective model is not scribe_v3_live, an inherited native strategy is normalized to vad.
    /// </summary>
    [JsonPropertyName("commitStrategy")]
    public ElevenLabsTranscriberCommitStrategy? CommitStrategy { get; set; }

    /// <summary>
    /// Language for transcription. `multi` enables automatic code-switching on scribe_v3_live.
    /// </summary>
    [JsonPropertyName("language")]
    public ElevenLabsTranscriberLanguage? Language { get; set; }

    /// <summary>
    /// Language detection hints for scribe_v3_live. Duplicates are removed; [] explicitly clears inherited hints.
    /// </summary>
    [JsonPropertyName("languages")]
    public IEnumerable<ElevenLabsTranscriberLanguagesItem>? Languages { get; set; }

    /// <summary>
    /// Words or phrases to bias the transcription towards, such as product names. Supported on scribe_v2 (up to 100 terms of 50 characters each) and scribe_v2_realtime or scribe_v3_live (up to 50 terms of 20 characters each). Each term has at most 5 words and none of `&lt; &gt; { } [ ] \`. Adds ElevenLabs' keyterm prompting rate to the transcriber cost.
    /// </summary>
    [JsonPropertyName("keyterms")]
    public IEnumerable<string>? Keyterms { get; set; }

    /// <summary>
    /// This is the number of seconds of silence before VAD commits (0.3-3.0).
    /// </summary>
    [JsonPropertyName("silenceThresholdSeconds")]
    public double? SilenceThresholdSeconds { get; set; }

    /// <summary>
    /// This is the VAD sensitivity (0.1-0.9, lower indicates more sensitive).
    /// </summary>
    [JsonPropertyName("confidenceThreshold")]
    public double? ConfidenceThreshold { get; set; }

    /// <summary>
    /// This is the minimum speech duration for VAD (50-2000ms).
    /// </summary>
    [JsonPropertyName("minSpeechDurationMs")]
    public double? MinSpeechDurationMs { get; set; }

    /// <summary>
    /// This is the minimum silence duration for VAD (50-2000ms).
    /// </summary>
    [JsonPropertyName("minSilenceDurationMs")]
    public double? MinSilenceDurationMs { get; set; }

    /// <summary>
    /// This is the plan for transcriber provider fallbacks in the event that the primary transcriber provider fails.
    /// </summary>
    [JsonPropertyName("fallbackPlan")]
    public FallbackTranscriberPlan? FallbackPlan { get; set; }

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
