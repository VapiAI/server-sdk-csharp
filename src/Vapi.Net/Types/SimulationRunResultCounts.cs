using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SimulationRunResultCounts : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// All iterations in the run.
    /// </summary>
    [JsonPropertyName("total")]
    public required double Total { get; set; }

    [JsonPropertyName("passed")]
    public required double Passed { get; set; }

    /// <summary>
    /// Includes grading and execution failures.
    /// </summary>
    [JsonPropertyName("failed")]
    public required double Failed { get; set; }

    [JsonPropertyName("canceled")]
    public required double Canceled { get; set; }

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
