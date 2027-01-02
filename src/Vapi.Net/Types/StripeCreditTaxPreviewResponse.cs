using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record StripeCreditTaxPreviewResponse : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Whether the tax below is real; any other status means the card is charged the subtotal.
    /// </summary>
    [JsonPropertyName("status")]
    public required StripeCreditTaxPreviewResponseStatus Status { get; set; }

    /// <summary>
    /// Credits bought, in cents.
    /// </summary>
    [JsonPropertyName("subtotalCents")]
    public required double SubtotalCents { get; set; }

    /// <summary>
    /// Sales tax added on top, in cents; 0 unless `status` is `complete`.
    /// </summary>
    [JsonPropertyName("taxCents")]
    public required double TaxCents { get; set; }

    /// <summary>
    /// What the card is charged, in cents.
    /// </summary>
    [JsonPropertyName("totalCents")]
    public required double TotalCents { get; set; }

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
