using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record UpdateSkillVersionMetadataDto
{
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

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
