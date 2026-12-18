using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record GptLiveHandoffLatency : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("outcome")]
    public required GptLiveHandoffLatencyOutcome Outcome { get; set; }

    [JsonPropertyName("reasonerSteps")]
    public IEnumerable<GptLiveReasonerStepLatency> ReasonerSteps { get; set; } =
        new List<GptLiveReasonerStepLatency>();

    [JsonPropertyName("toolCalls")]
    public IEnumerable<GptLiveToolLatency> ToolCalls { get; set; } = new List<GptLiveToolLatency>();

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("durationMs")]
    public double? DurationMs { get; set; }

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
