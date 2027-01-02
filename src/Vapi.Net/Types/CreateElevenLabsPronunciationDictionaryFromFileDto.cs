using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record CreateElevenLabsPronunciationDictionaryFromFileDto : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The name of the pronunciation dictionary, used for identification only
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// A description of the pronunciation dictionary, used for identification only
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Workspace access level for the dictionary
    /// </summary>
    [JsonPropertyName("workspaceAccess")]
    public CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess? WorkspaceAccess { get; set; }

    /// <summary>
    /// Lexicon .pls file
    /// </summary>
    [JsonPropertyName("file")]
    public required string File { get; set; }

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
