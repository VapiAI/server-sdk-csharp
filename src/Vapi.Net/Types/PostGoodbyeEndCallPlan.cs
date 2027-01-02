using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record PostGoodbyeEndCallPlan : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Phrases the assistant actually says to close the conversation.
    /// </summary>
    [JsonPropertyName("closingPhrases")]
    public IEnumerable<string> ClosingPhrases { get; set; } = new List<string>();

    /// <summary>
    /// Time the caller has to reply after the assistant has finished saying goodbye.
    /// </summary>
    [JsonPropertyName("silenceTimeoutSeconds")]
    public int? SilenceTimeoutSeconds { get; set; }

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
