using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;
using Vapi.Net.Core;

namespace Vapi.Net;

[Serializable]
public record GuardrailArgumentSchema : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("type")]
    public OneOf<
        GuardrailArgumentSchemaTypeZero,
        IEnumerable<GuardrailArgumentSchemaTypeOneItem>
    >? Type { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("pattern")]
    public string? Pattern { get; set; }

    [JsonPropertyName("format")]
    public string? Format { get; set; }

    [JsonPropertyName("$id")]
    public string? Id { get; set; }

    [JsonPropertyName("$ref")]
    public string? Ref { get; set; }

    [JsonPropertyName("regex")]
    public string? Regex { get; set; }

    [JsonPropertyName("value")]
    public string? Value { get; set; }

    [JsonPropertyName("target")]
    public string? Target { get; set; }

    [JsonPropertyName("contentEncoding")]
    public string? ContentEncoding { get; set; }

    [JsonPropertyName("contentMediaType")]
    public string? ContentMediaType { get; set; }

    [JsonPropertyName("multipleOf")]
    public double? MultipleOf { get; set; }

    [JsonPropertyName("maximum")]
    public double? Maximum { get; set; }

    [JsonPropertyName("exclusiveMaximum")]
    public double? ExclusiveMaximum { get; set; }

    [JsonPropertyName("minimum")]
    public double? Minimum { get; set; }

    [JsonPropertyName("exclusiveMinimum")]
    public double? ExclusiveMinimum { get; set; }

    [JsonPropertyName("maxLength")]
    public double? MaxLength { get; set; }

    [JsonPropertyName("minLength")]
    public double? MinLength { get; set; }

    [JsonPropertyName("maxItems")]
    public double? MaxItems { get; set; }

    [JsonPropertyName("minItems")]
    public double? MinItems { get; set; }

    [JsonPropertyName("minContains")]
    public double? MinContains { get; set; }

    [JsonPropertyName("maxContains")]
    public double? MaxContains { get; set; }

    [JsonPropertyName("maxProperties")]
    public double? MaxProperties { get; set; }

    [JsonPropertyName("minProperties")]
    public double? MinProperties { get; set; }

    [JsonPropertyName("uniqueItems")]
    public bool? UniqueItems { get; set; }

    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; set; }

    [JsonPropertyName("writeOnly")]
    public bool? WriteOnly { get; set; }

    [JsonPropertyName("required")]
    public IEnumerable<string>? Required { get; set; }

    [JsonPropertyName("properties")]
    public Dictionary<string, OneOf<GuardrailArgumentSchema, bool>>? Properties { get; set; }

    [JsonPropertyName("patternProperties")]
    public Dictionary<string, OneOf<GuardrailArgumentSchema, bool>>? PatternProperties { get; set; }

    [JsonPropertyName("dependentSchemas")]
    public Dictionary<string, OneOf<GuardrailArgumentSchema, bool>>? DependentSchemas { get; set; }

    [JsonPropertyName("definitions")]
    public Dictionary<string, OneOf<GuardrailArgumentSchema, bool>>? Definitions { get; set; }

    [JsonPropertyName("$defs")]
    public Dictionary<string, OneOf<GuardrailArgumentSchema, bool>>? Defs { get; set; }

    [JsonPropertyName("items")]
    public OneOf<GuardrailArgumentSchema, bool>? Items { get; set; }

    [JsonPropertyName("contains")]
    public OneOf<GuardrailArgumentSchema, bool>? Contains { get; set; }

    [JsonPropertyName("propertyNames")]
    public OneOf<GuardrailArgumentSchema, bool>? PropertyNames { get; set; }

    [JsonPropertyName("unevaluatedProperties")]
    public OneOf<GuardrailArgumentSchema, bool>? UnevaluatedProperties { get; set; }

    [JsonPropertyName("not")]
    public OneOf<GuardrailArgumentSchema, bool>? Not { get; set; }

    [JsonPropertyName("if")]
    public OneOf<GuardrailArgumentSchema, bool>? If { get; set; }

    [JsonPropertyName("then")]
    public OneOf<GuardrailArgumentSchema, bool>? Then { get; set; }

    [JsonPropertyName("else")]
    public OneOf<GuardrailArgumentSchema, bool>? Else { get; set; }

    [JsonPropertyName("additionalProperties")]
    public OneOf<GuardrailArgumentSchema, bool>? AdditionalProperties { get; set; }

    [JsonPropertyName("prefixItems")]
    public IEnumerable<OneOf<GuardrailArgumentSchema, bool>>? PrefixItems { get; set; }

    [JsonPropertyName("oneOf")]
    public IEnumerable<OneOf<GuardrailArgumentSchema, bool>>? OneOf { get; set; }

    [JsonPropertyName("anyOf")]
    public IEnumerable<OneOf<GuardrailArgumentSchema, bool>>? AnyOf { get; set; }

    [JsonPropertyName("allOf")]
    public IEnumerable<OneOf<GuardrailArgumentSchema, bool>>? AllOf { get; set; }

    [JsonPropertyName("dependentRequired")]
    public Dictionary<string, IEnumerable<string>>? DependentRequired { get; set; }

    [JsonPropertyName("const")]
    public OneOf<
        string,
        double,
        bool,
        IEnumerable<object>,
        object,
        GuardrailArgumentSchemaConstFive
    >? Const { get; set; }

    [JsonPropertyName("default")]
    public OneOf<
        string,
        double,
        bool,
        IEnumerable<object>,
        object,
        GuardrailArgumentSchemaDefaultFive
    >? Default { get; set; }

    [JsonPropertyName("$schema")]
    public string? Schema { get; set; }

    [JsonPropertyName("$comment")]
    public string? Comment { get; set; }

    [JsonPropertyName("enum")]
    public IEnumerable<
        OneOf<
            string,
            double,
            bool,
            IEnumerable<object>,
            object,
            GuardrailArgumentSchemaEnumItemFive
        >
    >? Enum { get; set; }

    [JsonPropertyName("examples")]
    public IEnumerable<
        OneOf<
            string,
            double,
            bool,
            IEnumerable<object>,
            object,
            GuardrailArgumentSchemaExamplesItemFive
        >
    >? Examples { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties_ { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties_.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
