using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SimulationRunResultFailure : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("simulationRunItemId")]
    public required string SimulationRunItemId { get; set; }

    [JsonPropertyName("simulationId")]
    public string? SimulationId { get; set; }

    [JsonPropertyName("iterationNumber")]
    public required double IterationNumber { get; set; }

    [JsonPropertyName("reason")]
    public required SimulationRunResultFailureReason Reason { get; set; }

    /// <summary>
    /// Human-readable explanation without raw errors, transcripts or evaluation content.
    /// </summary>
    [JsonPropertyName("explanation")]
    public required string Explanation { get; set; }

    /// <summary>
    /// Zero-based indices in results.evaluations of failed required checks.
    /// </summary>
    [JsonPropertyName("failedEvaluationIndices")]
    public IEnumerable<double>? FailedEvaluationIndices { get; set; }

    /// <summary>
    /// Latency metrics that failed required checks.
    /// </summary>
    [JsonPropertyName("failedLatencyMetrics")]
    public IEnumerable<string>? FailedLatencyMetrics { get; set; }

    /// <summary>
    /// Zero-based indices in results.latencyEvaluations.
    /// </summary>
    [JsonPropertyName("failedLatencyIndices")]
    public IEnumerable<double>? FailedLatencyIndices { get; set; }

    /// <summary>
    /// Zero-based indices of failed required replay metric checks.
    /// </summary>
    [JsonPropertyName("failedTranscriptEvaluationIndices")]
    public IEnumerable<double>? FailedTranscriptEvaluationIndices { get; set; }

    /// <summary>
    /// Zero-based indices of required replay key values without an exact match.
    /// </summary>
    [JsonPropertyName("failedKeyValueIndices")]
    public IEnumerable<double>? FailedKeyValueIndices { get; set; }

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
