using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SkillControllerFindOneVersionRequest
{
    /// <summary>
    /// When true, returns the version even if soft-deleted. Defaults to false.
    /// </summary>
    [JsonIgnore]
    public bool? IncludeDeleted { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
