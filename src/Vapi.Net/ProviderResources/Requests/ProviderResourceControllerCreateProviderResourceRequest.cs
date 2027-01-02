using global::System.Text.Json.Serialization;
using OneOf;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record ProviderResourceControllerCreateProviderResourceRequest
{
    [JsonIgnore]
    public required OneOf<
        CreateCartesiaPronunciationDictionaryDto,
        CreateElevenLabsPronunciationDictionaryFromRulesDto
    > Body { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
