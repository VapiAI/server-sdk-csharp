using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record UpdateCartesiaPronunciationDictionaryDto : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// New name for the pronunciation dictionary
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Items to add to the dictionary
    /// </summary>
    [JsonPropertyName("itemsToAdd")]
    public IEnumerable<CartesiaPronunciationDictItem>? ItemsToAdd { get; set; }

    /// <summary>
    /// List of text values to remove from the dictionary
    /// </summary>
    [JsonPropertyName("itemsToRemove")]
    public IEnumerable<string>? ItemsToRemove { get; set; }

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
