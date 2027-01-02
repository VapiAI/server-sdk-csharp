using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

/// <summary>
/// Configuration for generating assistant responses with OpenAI, including model selection, fallback models, prompts, tools, prompt caching, and generation settings.
/// </summary>
[Serializable]
public record OpenAiModel : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This is the starting state for the conversation.
    /// </summary>
    [JsonPropertyName("messages")]
    public IEnumerable<OpenAiMessage>? Messages { get; set; }

    /// <summary>
    /// These are the tools that the assistant can use during the call. To use existing tools, use `toolIds`.
    ///
    /// Both `tools` and `toolIds` can be used together.
    /// </summary>
    [JsonPropertyName("tools")]
    public IEnumerable<object>? Tools { get; set; }

    /// <summary>
    /// These are the tools that the assistant can use during the call. To use transient tools, use `tools`.
    ///
    /// Both `tools` and `toolIds` can be used together.
    /// </summary>
    [JsonPropertyName("toolIds")]
    public IEnumerable<string>? ToolIds { get; set; }

    /// <summary>
    /// These are version-pinned references to tools. Each entry pins a specific
    /// version of a tool by `(toolId, version)`. When the same `toolId` appears
    /// in both `toolIds` and `toolRefs[]`, the `toolRefs` pin wins (the
    /// `toolIds` entry is dropped at write time).
    /// </summary>
    [JsonPropertyName("toolRefs")]
    public IEnumerable<ToolRef>? ToolRefs { get; set; }

    /// <summary>
    /// [BETA] Skills are in private beta, by invite only. See the
    /// [Skills guide](https://docs.vapi.ai/assistants/skills).
    ///
    /// These are the skills the assistant can load during the call. Each id
    /// follows the skill's latest version. To pin a version, use `skillRefs`;
    /// a skill in both lists keeps only its pin. An assistant can have at most
    /// 20 skills.
    ///
    /// Skills are meant for saved assistants: attach them to a saved assistant
    /// and reference it by `assistantId`. An inline (transient) assistant on
    /// `POST /call` skips the checks a save runs, such as the 20-skill cap,
    /// duplicate pins and the versioning a pin needs, so pass a saved
    /// assistant there too. Configurations stored to run later (saved squads,
    /// scheduled and batch calls, campaigns, sessions and similar) refuse
    /// skills with a 400 in any assistant model they hold.
    /// </summary>
    [JsonPropertyName("skillIds")]
    public IEnumerable<string>? SkillIds { get; set; }

    /// <summary>
    /// [BETA] Skills are in private beta, by invite only. See the
    /// [Skills guide](https://docs.vapi.ai/assistants/skills).
    ///
    /// These are version-pinned references to skills. Each entry pins a specific
    /// version of a skill by `(skillId, version)`, and each skill can be pinned
    /// once. A new pin needs assistant versioning on for the organization. When
    /// a skill is in both `skillIds` and `skillRefs`, the pin wins.
    ///
    /// Where skills can be attached is described on `skillIds`.
    /// </summary>
    [JsonPropertyName("skillRefs")]
    public IEnumerable<SkillRef>? SkillRefs { get; set; }

    /// <summary>
    /// These are the options for the knowledge base.
    /// </summary>
    [JsonPropertyName("knowledgeBase")]
    public CreateCustomKnowledgeBaseDto? KnowledgeBase { get; set; }

    /// <summary>
    /// Configuration for the GPT-Live speaker.
    /// </summary>
    [JsonPropertyName("speaker")]
    public OpenAiSpeaker? Speaker { get; set; }

    /// <summary>
    /// Opt-in for GPT-Live 1.1 and 1.2. Decide whether to end the call after a spoken farewell.
    /// </summary>
    [JsonPropertyName("postGoodbyeEndCallPlan")]
    public PostGoodbyeEndCallPlan? PostGoodbyeEndCallPlan { get; set; }

    /// <summary>
    /// Configuration for the reasoner supporting the GPT-Live speaker.
    /// </summary>
    [JsonPropertyName("reasoner")]
    public OpenAiReasoner? Reasoner { get; set; }

    /// <summary>
    /// This is the OpenAI model that will be used.
    /// For GPT-Live configuration and supported settings, see https://docs.vapi.ai/gpt-live/overview.
    ///
    /// When using Vapi OpenAI or your own Azure Credentials, you have the option to specify the region for the selected model. This shouldn't be specified unless you have a specific reason to do so. Vapi will automatically find the fastest region that make sense.
    /// This is helpful when you are required to comply with Data Residency rules. Learn more about Azure regions here https://azure.microsoft.com/en-us/explore/global-infrastructure/data-residency/.
    ///
    /// @default undefined
    /// </summary>
    [JsonPropertyName("model")]
    public required OpenAiModelModel Model { get; set; }

    /// <summary>
    /// These are the fallback models that will be used if the primary model fails. This shouldn't be specified unless you have a specific reason to do so. Vapi will automatically find the fastest fallbacks that make sense.
    /// </summary>
    [JsonPropertyName("fallbackModels")]
    public IEnumerable<OpenAiModelFallbackModelsItem>? FallbackModels { get; set; }

    /// <summary>
    /// Azure OpenAI doesn't support `maxLength` right now https://learn.microsoft.com/en-us/azure/ai-services/openai/how-to/structured-outputs?tabs=python-secure%2Cdotnet-entra-id&pivots=programming-language-csharp#unsupported-type-specific-keywords. Need to strip.
    ///
    /// - `strip-parameters-with-unsupported-validation` will strip parameters with unsupported validation.
    /// - `strip-unsupported-validation` will keep the parameters but strip unsupported validation.
    ///
    /// @default `strip-unsupported-validation`
    /// </summary>
    [JsonPropertyName("toolStrictCompatibilityMode")]
    public OpenAiModelToolStrictCompatibilityMode? ToolStrictCompatibilityMode { get; set; }

    /// <summary>
    /// This controls the prompt cache retention policy for models that support extended caching (GPT-4.1, GPT-5 series).
    ///
    /// - `in_memory`: Default behavior, cache retained in GPU memory only
    /// - `24h`: Extended caching, keeps cached prefixes active for up to 24 hours by offloading to GPU-local storage
    ///
    /// Only applies to models: gpt-5.6-sol, gpt-5.6-terra, gpt-5.6-luna, gpt-5.5, chat-latest, gpt-5.4, gpt-5.4-mini, gpt-5.4-nano, gpt-5.2, gpt-5.1, gpt-5.1-codex, gpt-5.1-codex-mini, gpt-5.1-chat-latest, gpt-5, gpt-5-codex, gpt-4.1
    ///
    /// @default undefined (uses API default which is 'in_memory')
    /// </summary>
    [JsonPropertyName("promptCacheRetention")]
    public OpenAiModelPromptCacheRetention? PromptCacheRetention { get; set; }

    /// <summary>
    /// This is the prompt cache key for models that support extended caching (GPT-4.1, GPT-5 series).
    ///
    /// Providing a cache key allows you to share cached prefixes across requests.
    ///
    /// @default undefined
    /// </summary>
    [JsonPropertyName("promptCacheKey")]
    public string? PromptCacheKey { get; set; }

    /// <summary>
    /// This is the OpenAI service tier to request.
    ///
    /// - `fast`: requests Fast mode, which gives faster responses at a higher per-token rate. How much faster depends on the model.
    /// - `priority`: the old name for `fast`, accepted and billed the same.
    /// - `default`: standard processing.
    /// - `auto`: the default when unset. On Vapi's OpenAI keys this is standard processing; on your own OpenAI key, OpenAI applies your project's default tier.
    ///
    /// OpenAI sets Fast mode rates per model, and they are not a fixed multiple of the standard rates. Vapi bills them only when OpenAI reports that it served the request in Fast mode. Otherwise the request is billed at standard rates, for example when Fast mode isn't available for the model on Vapi, OpenAI downgrades the request, or the request runs on Azure OpenAI.
    ///
    /// Supported models and their Fast mode rates: https://docs.vapi.ai/providers/model/openai
    /// </summary>
    [JsonPropertyName("serviceTier")]
    public OpenAiModelServiceTier? ServiceTier { get; set; }

    /// <summary>
    /// Reasoning effort for reasoning-capable OpenAI models.
    /// For `gpt-realtime-2`: forwarded to V2 stream's session.update as `reasoning.effort`.
    /// For non-realtime OpenAI models, model-aware validation limits newly public
    /// values while preserving the existing four-value storage contract.
    /// </summary>
    [JsonPropertyName("reasoningEffort")]
    public OpenAiModelReasoningEffort? ReasoningEffort { get; set; }

    /// <summary>
    /// This is the temperature that will be used for calls. Default is 0.5.
    /// </summary>
    [JsonPropertyName("temperature")]
    public double? Temperature { get; set; }

    /// <summary>
    /// This is the max number of tokens that the assistant will be allowed to generate
    /// in each turn of the conversation. Default is 250.
    /// On gpt-6-luna, claude-haiku-5-5, and claude-sonnet-5-5 no cap is applied
    /// unless you set one. The Claude models send their 128,000-token maximum.
    /// Reasoning uses output tokens, so a small cap can leave the reply empty.
    /// </summary>
    [JsonPropertyName("maxTokens")]
    public double? MaxTokens { get; set; }

    /// <summary>
    /// This determines whether we detect user's emotion while they speak and send it as an additional info to model.
    ///
    /// Default `false` because the model is usually are good at understanding the user's emotion from text.
    ///
    /// @default false
    /// </summary>
    [JsonPropertyName("emotionRecognitionEnabled")]
    public bool? EmotionRecognitionEnabled { get; set; }

    /// <summary>
    /// This sets how many turns at the start of the conversation to use a smaller, faster model from the same provider before switching to the primary model. Example, gpt-3.5-turbo if provider is openai.
    ///
    /// Default is 0.
    ///
    /// @default 0
    /// </summary>
    [JsonPropertyName("numFastTurns")]
    public double? NumFastTurns { get; set; }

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
