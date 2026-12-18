using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

/// <summary>
/// Language-model cost for a call, including model, token usage, and amount.
/// </summary>
[Serializable]
public record ModelCost : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Billable duration in seconds for minute-billed realtime models (GPT-Live and Phonic); omitted for token-billed models.
    /// </summary>
    [JsonPropertyName("seconds")]
    public double? Seconds { get; set; }

    /// <summary>
    /// Whether the reported usage is complete. False means the cost reflects missing or partial usage and may understate provider spend. Omitted when the provider integration does not report completeness.
    /// </summary>
    [JsonPropertyName("usageComplete")]
    public bool? UsageComplete { get; set; }

    /// <summary>
    /// This is the model that was used during the call.
    ///
    /// When the cost is attributed to the configured assistant model, it matches
    /// one of the following:
    /// - `call.assistant.model`,
    /// - `call.assistantId-&gt;model`,
    /// - `call.squad[n].assistant.model`,
    /// - `call.squad[n].assistantId-&gt;model`,
    /// - `call.squadId-&gt;[n].assistant.model`,
    /// - `call.squadId-&gt;[n].assistantId-&gt;model`.
    ///
    /// GPT-Live reports the provider-selected model when available, otherwise the
    /// checkpoint requested at session startup. This can differ from the assistant model.
    /// </summary>
    [JsonPropertyName("model")]
    public object Model { get; set; } = new Dictionary<string, object?>();

    /// <summary>
    /// This is the number of prompt tokens used in the call. These should be total prompt tokens used in the call for single assistant calls, while squad calls will have multiple model costs one for each assistant that was used.
    /// </summary>
    [JsonPropertyName("promptTokens")]
    public required double PromptTokens { get; set; }

    /// <summary>
    /// This is the number of completion tokens generated in the call. These should be total completion tokens used in the call for single assistant calls, while squad calls will have multiple model costs one for each assistant that was used.
    /// </summary>
    [JsonPropertyName("completionTokens")]
    public required double CompletionTokens { get; set; }

    /// <summary>
    /// This is the number of cached prompt tokens used in the call. This is only applicable to certain providers (e.g., OpenAI, Azure OpenAI) that support prompt caching. Cached tokens are billed at a discounted rate.
    /// </summary>
    [JsonPropertyName("cachedPromptTokens")]
    public double? CachedPromptTokens { get; set; }

    /// <summary>
    /// This is the number of reasoning tokens generated in the call. This is only applicable to reasoning models (e.g., OpenAI o-series, GPT-5) on providers that report them.
    ///
    /// This is a **subset of `completionTokens`**, not an addition to it: reasoning tokens are already counted in `completionTokens` and are already billed at the output-token rate. It is reported separately for visibility only and does not affect `cost`.
    /// </summary>
    [JsonPropertyName("reasoningTokens")]
    public double? ReasoningTokens { get; set; }

    /// <summary>
    /// This is the cost split by OpenAI service tier. It is only set on call costs, and only when OpenAI reported the tier it served for a request that asked for Fast mode.
    ///
    /// There is one row per reported tier, plus one row without `serviceTier` for usage with no reported tier. The rows add up to the token counts above, and to `cost` within rounding.
    /// </summary>
    [JsonPropertyName("serviceTierBreakdown")]
    public IEnumerable<ModelCostServiceTierBreakdown>? ServiceTierBreakdown { get; set; }

    /// <summary>
    /// This is the cost of the component in USD.
    /// </summary>
    [JsonPropertyName("cost")]
    public required double Cost { get; set; }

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
