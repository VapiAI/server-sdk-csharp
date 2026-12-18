using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record Skill : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is the label of the newest published version, e.g. "v3". Null until
    /// the first version is published.
    /// </summary>
    [JsonPropertyName("latestVersion")]
    public string? LatestVersion { get; set; }

    /// <summary>
    /// This is the name of the skill. The assistant sees it in the `load_skill`
    /// tool, so it must be lowercase letters, digits and single hyphens
    /// (kebab-case), at most 64 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// This is the description of the skill. The assistant reads it to decide
    /// when to load the skill, so say what it covers and when to use it.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; set; }

    /// <summary>
    /// Markdown instructions loaded into the conversation when the assistant
    /// calls the `load_skill` tool. Supports call variables such as
    /// `{{customer.number}}`, filled in when the skill loads.
    /// </summary>
    [JsonPropertyName("content")]
    public required string Content { get; set; }

    /// <summary>
    /// These are the function names of the assistant tools this skill owns.
    /// Until the assistant loads this skill in a conversation, a call to one of
    /// them is refused with a note to load the skill first, so the procedure's
    /// steps are in front of the model before it acts. A tool that several
    /// skills list is allowed once any of them is loaded. Leave it empty for a
    /// skill that only gives instructions. `load_skill` is reserved for the tool
    /// that loads skills and is refused.
    /// </summary>
    [JsonPropertyName("toolNames")]
    public IEnumerable<string>? ToolNames { get; set; }

    /// <summary>
    /// This is optional metadata stored with the skill, such as the remaining
    /// frontmatter fields of an imported SKILL.md. Vapi stores it as given and
    /// does not read it.
    /// </summary>
    [JsonPropertyName("metadata")]
    public object? Metadata { get; set; }

    /// <summary>
    /// This is the unique identifier for the skill.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// This is the unique identifier for the org that this skill belongs to.
    /// </summary>
    [JsonPropertyName("orgId")]
    public required string OrgId { get; set; }

    /// <summary>
    /// This is the ISO 8601 date-time string of when the skill was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// This is the ISO 8601 date-time string of when the skill was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTime UpdatedAt { get; set; }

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
