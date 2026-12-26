using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

/// <summary>
/// Credentials for authenticating speech recognition and voice synthesis requests with Cartesia.
/// </summary>
[Serializable]
public record CreateCartesiaCredentialDto : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is not returned in the API.
    /// </summary>
    [JsonPropertyName("apiKey")]
    public required string ApiKey { get; set; }

    /// <summary>
    /// This is the URL of a self-hosted Cartesia instance. To use Cartesia's hosted API, omit it when you create the credential. Vapi then uses your region's default endpoint, such as api.cartesia.ai.
    /// In `POST /credential` and `PATCH /credential/{id}`, a host outside `cartesia.ai` requires [Vapi's approval](https://docs.vapi.ai/providers/integrations#use-a-self-hosted-deepgram-or-cartesia-endpoint) for your organization.
    /// </summary>
    [JsonPropertyName("apiUrl")]
    public string? ApiUrl { get; set; }

    /// <summary>
    /// This is the name of credential. This is just for your reference.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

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
