using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SkillConflictResponseDto : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is the kind of conflict:
    /// - `skill_name_conflict`: another skill in the organization has this name.
    /// - `skill_write_conflict`: another write to this skill is in progress. Retry with backoff.
    /// - `version_pinned`: saved versions pin a version of this skill, listed in `pinnedBy`.
    /// - `skill_in_use`: assistants (`assistantIds`), saved assistant versions (`followedBy`) or active sessions (`sessionIds`) use this skill.
    /// </summary>
    [JsonPropertyName("error")]
    public required SkillConflictResponseDtoError Error { get; set; }

    /// <summary>
    /// These are the saved versions that pin a version of this skill. Present
    /// with `version_pinned`.
    /// </summary>
    [JsonPropertyName("pinnedBy")]
    public IEnumerable<VersionPinReference>? PinnedBy { get; set; }

    /// <summary>
    /// These are the assistants whose model uses this skill through `skillIds` or
    /// `skillRefs`. Present with `skill_in_use`.
    /// </summary>
    [JsonPropertyName("assistantIds")]
    public IEnumerable<string>? AssistantIds { get; set; }

    /// <summary>
    /// These are the saved assistant versions that use this skill. Present with
    /// `skill_in_use`.
    /// </summary>
    [JsonPropertyName("followedBy")]
    public IEnumerable<SkillFollowerReference>? FollowedBy { get; set; }

    /// <summary>
    /// These are the active sessions whose assistant uses this skill. Present
    /// with `skill_in_use`.
    /// </summary>
    [JsonPropertyName("sessionIds")]
    public IEnumerable<string>? SessionIds { get; set; }

    /// <summary>
    /// This is the reason the write was refused.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; set; }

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
