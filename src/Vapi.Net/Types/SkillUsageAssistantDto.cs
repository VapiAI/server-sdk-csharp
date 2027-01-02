using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SkillUsageAssistantDto : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is the unique identifier of the assistant that uses the skill.
    /// </summary>
    [JsonPropertyName("assistantId")]
    public required string AssistantId { get; set; }

    /// <summary>
    /// This is the name of the assistant, or null when it has none.
    /// </summary>
    [JsonPropertyName("assistantName")]
    public string? AssistantName { get; set; }

    /// <summary>
    /// This is the saved assistant version that uses the skill, e.g. "v4". Null
    /// for the assistant's live configuration when it follows the skill through
    /// `model.skillIds`.
    /// </summary>
    [JsonPropertyName("assistantVersion")]
    public string? AssistantVersion { get; set; }

    /// <summary>
    /// This is true for the assistant's live configuration or current version,
    /// and false for an older saved version that a squad or the traffic
    /// allocation in effect still routes calls to.
    /// </summary>
    [JsonPropertyName("isCurrentVersion")]
    public required bool IsCurrentVersion { get; set; }

    /// <summary>
    /// This is the skill version the assistant version uses: the pinned label,
    /// e.g. "v2", or "latest" when it follows the skill through `model.skillIds`.
    /// </summary>
    [JsonPropertyName("skillVersion")]
    public required string SkillVersion { get; set; }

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
