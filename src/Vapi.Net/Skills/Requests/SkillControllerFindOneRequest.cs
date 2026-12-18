using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record SkillControllerFindOneRequest
{
    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
