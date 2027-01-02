using global::System.Text.Json.Serialization;
using OneOf;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record ProviderResourceControllerUpdateProviderResourceRequest
{
    [JsonIgnore]
    public required OneOf<
        UpdateCartesiaPronunciationDictionaryDto,
        UpdateElevenLabsPronunciationDictionaryDto
    > Body { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
