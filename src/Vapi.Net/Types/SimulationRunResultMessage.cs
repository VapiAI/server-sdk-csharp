using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SimulationRunResultMessage : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is the phone number that the message is associated with.
    /// </summary>
    [JsonPropertyName("phoneNumber")]
    public object? PhoneNumber { get; set; }

    /// <summary>
    /// This is the version label (e.g. `v3`) of the assistant the call was
    /// configured with. `null` for inline assistants, squad/workflow calls,
    /// pre-resolution assistant-request messages, and orgs not on
    /// assistant versioning.
    /// </summary>
    [JsonPropertyName("assistantVersion")]
    public string? AssistantVersion { get; set; }

    [JsonPropertyName("type")]
    public required SimulationRunResultMessageType Type { get; set; }

    [JsonPropertyName("runId")]
    public required string RunId { get; set; }

    [JsonPropertyName("isSimulation")]
    public required bool IsSimulation { get; set; }

    /// <summary>
    /// Individual cancellations take precedence over failures, matching the parent run. Inspect itemCounts.failed even when canceled.
    /// </summary>
    [JsonPropertyName("status")]
    public required SimulationRunResultMessageStatus Status { get; set; }

    /// <summary>
    /// Milliseconds from queueing to completion, including evaluation.
    /// </summary>
    [JsonPropertyName("durationMs")]
    public required double DurationMs { get; set; }

    [JsonPropertyName("itemCounts")]
    public required SimulationRunResultCounts ItemCounts { get; set; }

    /// <summary>
    /// Up to 100 failed iterations, ordered by run item ID.
    /// </summary>
    [JsonPropertyName("failures")]
    public IEnumerable<SimulationRunResultFailure> Failures { get; set; } =
        new List<SimulationRunResultFailure>();

    /// <summary>
    /// True when failure details were unavailable or exceeded 100 items or 10 entries per check list. Page through GET /eval/simulation/run/{id}/item?status=failed&limit=100&page=1 for full results.
    /// </summary>
    [JsonPropertyName("failuresTruncated")]
    public required bool FailuresTruncated { get; set; }

    /// <summary>
    /// This is the timestamp of the message.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public double? Timestamp { get; set; }

    /// <summary>
    /// This is the call that the message is associated with.
    /// </summary>
    [JsonPropertyName("call")]
    public Call? Call { get; set; }

    /// <summary>
    /// This is the customer that the message is associated with.
    /// </summary>
    [JsonPropertyName("customer")]
    public CreateCustomerDto? Customer { get; set; }

    /// <summary>
    /// This is the assistant that the message is associated with.
    /// </summary>
    [JsonPropertyName("assistant")]
    public CreateAssistantDto? Assistant { get; set; }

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
