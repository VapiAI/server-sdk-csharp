using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record GuardrailActionToolDescriptor : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Existing saved tool; never an automatically provisioned tool.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// Authenticated owner, also used to scope dashboard caches.
    /// </summary>
    [JsonPropertyName("orgId")]
    public required string OrgId { get; set; }

    /// <summary>
    /// Saved display name, function name, or built-in type as fallback.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Tool variants supported by guardrail execution.
    /// </summary>
    [JsonPropertyName("type")]
    public required GuardrailActionToolDescriptorType Type { get; set; }

    /// <summary>
    /// Normalized invocation schema; SMS presets remain defined for references and are marked read-only.
    /// </summary>
    [JsonPropertyName("parameters")]
    public required GuardrailArgumentSchema Parameters { get; set; }

    /// <summary>
    /// Read-only SMS recipient/message presets. Credentials and sender settings are excluded.
    /// </summary>
    [JsonPropertyName("inheritedArguments")]
    public object InheritedArguments { get; set; } = new Dictionary<string, object?>();

    /// <summary>
    /// Optional direct API header inputs with declared types and optionality; preset literals are excluded.
    /// </summary>
    [JsonPropertyName("headerParameters")]
    public GuardrailArgumentSchema? HeaderParameters { get; set; }

    /// <summary>
    /// Names the API URL and header templates reference. An action can set them to override the call's own values; none is required, since the call context or a Liquid default can fill them. Direct header inputs are described separately.
    /// </summary>
    [JsonPropertyName("variableNames")]
    public IEnumerable<string> VariableNames { get; set; } = new List<string>();

    /// <summary>
    /// Argument names an action cannot set on this tool, which save or the runtime refuse: static parameter keys, names the dispatcher would send unencrypted under an encrypted path, body fields left out of the inputs and the keys of objects the body builds, bot_say, and schema fields the transfer runtime folds onto destination. A saved action holding one must drop it. Omitted when there are none.
    /// </summary>
    [JsonPropertyName("refusedArgumentNames")]
    public IEnumerable<string>? RefusedArgumentNames { get; set; }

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
