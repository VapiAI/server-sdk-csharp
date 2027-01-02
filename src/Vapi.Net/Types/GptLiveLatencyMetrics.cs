using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record GptLiveLatencyMetrics : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("unmatchedHandoffs")]
    public IEnumerable<GptLiveHandoffLatency> UnmatchedHandoffs { get; set; } =
        new List<GptLiveHandoffLatency>();

    [JsonPropertyName("handoffLatencyAverage")]
    public double? HandoffLatencyAverage { get; set; }

    [JsonPropertyName("reasonerStepLatencyAverage")]
    public double? ReasonerStepLatencyAverage { get; set; }

    [JsonPropertyName("toolLatencyAverage")]
    public double? ToolLatencyAverage { get; set; }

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
