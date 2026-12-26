using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SkillUsageResponseDto : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// These are the assistants that use the skill: followers of the latest
    /// version first, then each saved assistant version that uses it and still
    /// serves calls (its current version, or an older one a squad or the
    /// traffic allocation in effect routes to).
    /// </summary>
    [JsonPropertyName("results")]
    public IEnumerable<SkillUsageAssistantDto> Results { get; set; } =
        new List<SkillUsageAssistantDto>();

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
