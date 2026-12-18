using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SkillControllerFindAllVersionsRequest
{
    /// <summary>
    /// When true, also returns soft-deleted versions. Defaults to false.
    /// </summary>
    [JsonIgnore]
    public bool? IncludeDeleted { get; set; }

    /// <summary>
    /// Opaque base64-encoded keyset cursor. Omit on first page.
    /// </summary>
    [JsonIgnore]
    public string? Cursor { get; set; }

    /// <summary>
    /// Page size, defaults to 25, capped at 100.
    /// </summary>
    [JsonIgnore]
    public double? Limit { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
