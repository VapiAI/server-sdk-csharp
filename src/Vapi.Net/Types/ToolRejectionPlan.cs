using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

/// <summary>
/// Conditions evaluated to determine whether a requested tool call should be rejected.
/// </summary>
[Serializable]
public record ToolRejectionPlan : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is the list of conditions that must be evaluated.
    ///
    /// Usage:
    /// - If all conditions match (AND logic), the tool call is rejected.
    /// - For OR logic at the top level, use a single 'group' condition with operator: 'OR'.
    ///
    /// @default [] - Empty array means tool always executes
    /// </summary>
    [JsonPropertyName("conditions")]
    public IEnumerable<object>? Conditions { get; set; }

    /// <summary>
    /// This is the message sent to the model as the tool result when this plan rejects a tool call.
    ///
    /// If not set, the model receives "Tool call rejected based on configured rejection plan".
    /// The text is sent as written; it is not rendered as a template.
    /// Takes effect only for orgs with the `enable-tool-rejection-custom-message` flag on.
    /// Do not put secrets here: it is sent to the model and logged.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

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
