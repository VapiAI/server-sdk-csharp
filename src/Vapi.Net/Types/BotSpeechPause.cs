using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record BotSpeechPause : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Longest observed gap between consecutive fragments in milliseconds.
    /// </summary>
    [JsonPropertyName("longestMs")]
    public required double LongestMs { get; set; }

    /// <summary>
    /// End timestamp when this measurement was made.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required double EndTime { get; set; }

    /// <summary>
    /// Estimated playback end in milliseconds when queued audio outlasts the alignment timestamps.
    /// </summary>
    [JsonPropertyName("playbackEndTime")]
    public double? PlaybackEndTime { get; set; }

    /// <summary>
    /// Aligned silence before the first spoken word, in milliseconds.
    /// </summary>
    [JsonPropertyName("leadingSilenceMs")]
    public double? LeadingSilenceMs { get; set; }

    /// <summary>
    /// Aligned silence queued after the last spoken word, in milliseconds.
    /// </summary>
    [JsonPropertyName("queuedSilenceMs")]
    public double? QueuedSilenceMs { get; set; }

    /// <summary>
    /// Combined duration at the time of the measurement, in the containing message's units.
    /// </summary>
    [JsonPropertyName("duration")]
    public double? Duration { get; set; }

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
