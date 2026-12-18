using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SkillFollowerReference : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is the kind of row that follows the skill. Always `assistant_version`.
    /// </summary>
    [JsonPropertyName("sourceType")]
    public required SkillFollowerReferenceSourceType SourceType { get; set; }

    /// <summary>
    /// This is the unique identifier of the saved assistant version.
    /// </summary>
    [JsonPropertyName("sourceId")]
    public required string SourceId { get; set; }

    /// <summary>
    /// This is the unique identifier of the assistant the version belongs to.
    /// </summary>
    [JsonPropertyName("assistantId")]
    public required string AssistantId { get; set; }

    /// <summary>
    /// This is the public version label of the assistant version, e.g. "v3".
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version { get; set; }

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
