using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SkillVersion : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Optional human-readable label for this version. Pass `null` to clear.
    /// </summary>
    [JsonPropertyName("versionName")]
    public string? VersionName { get; set; }

    /// <summary>
    /// Optional description for this version. Pass `null` to clear.
    /// </summary>
    [JsonPropertyName("versionDescription")]
    public string? VersionDescription { get; set; }

    /// <summary>
    /// This is the skill name at the time of this version.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// This is the skill description at the time of this version.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Markdown instructions loaded into the conversation when the assistant
    /// calls the `load_skill` tool. Supports call variables such as
    /// `{{customer.number}}`, filled in when the skill loads.
    /// </summary>
    [JsonPropertyName("content")]
    public string? Content { get; set; }

    /// <summary>
    /// This is the skill metadata at the time of this version.
    /// </summary>
    [JsonPropertyName("metadata")]
    public object? Metadata { get; set; }

    /// <summary>
    /// These are the function names of the tools the skill owned at the time of
    /// this version.
    /// </summary>
    [JsonPropertyName("toolNames")]
    public IEnumerable<string>? ToolNames { get; set; }

    /// <summary>
    /// This is the unique identifier for the version row.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// This is the unique identifier for the org that owns this version.
    /// </summary>
    [JsonPropertyName("orgId")]
    public required string OrgId { get; set; }

    /// <summary>
    /// This is the unique identifier for the skill this version was snapshotted from.
    /// </summary>
    [JsonPropertyName("skillId")]
    public required string SkillId { get; set; }

    /// <summary>
    /// This is the public monotonic version label, e.g. "v1".
    /// System-owned and incremented per skill; never user-supplied.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version { get; set; }

    /// <summary>
    /// This is the SHA-256 hex of the snapshotted content used for no-op detection.
    /// </summary>
    [JsonPropertyName("configHash")]
    public required string ConfigHash { get; set; }

    /// <summary>
    /// This is the prior version label (vN-1). Null on v1 or for branch roots.
    /// </summary>
    [JsonPropertyName("parentVersion")]
    public string? ParentVersion { get; set; }

    /// <summary>
    /// This is the actor that wrote this version. Email when created via JWT, null when created via API.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; set; }

    /// <summary>
    /// This is the soft-delete timestamp. Null when active.
    /// </summary>
    [JsonPropertyName("deletedAt")]
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// This is the ISO 8601 date-time string of when the version was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; set; }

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
