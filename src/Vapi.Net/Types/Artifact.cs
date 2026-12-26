using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using OneOf;
using Vapi.Net.Core;

namespace Vapi.Net;

/// <summary>
/// Artifacts generated during a call, including messages, recordings, transcript, logs, packet capture, workflow-node data, variables, performance metrics, structured outputs, scorecards, and transfers.
/// </summary>
[Serializable]
public record Artifact : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Decisions about the first caller turn after an opted-in GPT-Live farewell.
    /// </summary>
    [JsonPropertyName("postGoodbyeDecisions")]
    public IEnumerable<PostGoodbyeDecision>? PostGoodbyeDecisions { get; set; }

    /// <summary>
    /// These are the messages that were spoken during the call.
    /// </summary>
    [JsonPropertyName("messages")]
    public IEnumerable<
        OneOf<UserMessage, SystemMessage, BotMessage, ToolCallMessage, ToolCallResultMessage>
    >? Messages { get; set; }

    /// <summary>
    /// These are the messages that were spoken during the call, formatted for OpenAI.
    /// </summary>
    [JsonPropertyName("messagesOpenAIFormatted")]
    public IEnumerable<OpenAiMessage>? MessagesOpenAiFormatted { get; set; }

    /// <summary>
    /// Structured outputs skipped because their conditions were not met, keyed by saved or runtime output ID.
    /// </summary>
    [JsonPropertyName("skippedStructuredOutputs")]
    public Dictionary<string, SkippedStructuredOutput>? SkippedStructuredOutputs { get; set; }

    /// <summary>
    /// These are the transfer records for the call's transfer attempts (warm and blind), including
    /// destination, mode, and status. Warm transfer records also include transcripts and messages.
    /// </summary>
    [JsonPropertyName("transfers")]
    public IEnumerable<TransferArtifact>? Transfers { get; set; }

    /// <summary>
    /// This is the recording url for the call. To enable, set `assistant.artifactPlan.recordingEnabled`.
    /// </summary>
    [JsonPropertyName("recordingUrl")]
    public string? RecordingUrl { get; set; }

    /// <summary>
    /// This is the stereo recording url for the call. To enable, set `assistant.artifactPlan.recordingEnabled`.
    /// </summary>
    [JsonPropertyName("stereoRecordingUrl")]
    public string? StereoRecordingUrl { get; set; }

    /// <summary>
    /// This is video recording url for the call. To enable, set `assistant.artifactPlan.videoRecordingEnabled`.
    /// </summary>
    [JsonPropertyName("videoRecordingUrl")]
    public string? VideoRecordingUrl { get; set; }

    /// <summary>
    /// This is video recording start delay in ms. To enable, set `assistant.artifactPlan.videoRecordingEnabled`. This can be used to align the playback of the recording with artifact.messages timestamps.
    /// </summary>
    [JsonPropertyName("videoRecordingStartDelaySeconds")]
    public double? VideoRecordingStartDelaySeconds { get; set; }

    /// <summary>
    /// This is the recording url for the call. To enable, set `assistant.artifactPlan.recordingEnabled`.
    /// </summary>
    [JsonPropertyName("recording")]
    public Recording? Recording { get; set; }

    /// <summary>
    /// This is the transcript of the call. This is derived from `artifact.messages` but provided for convenience.
    /// </summary>
    [JsonPropertyName("transcript")]
    public string? Transcript { get; set; }

    /// <summary>
    /// This is the packet capture url for the call. This is only available for `phone` type calls where phone number's provider is `vapi` or `byo-phone-number`.
    /// </summary>
    [JsonPropertyName("pcapUrl")]
    public string? PcapUrl { get; set; }

    /// <summary>
    /// This is the url for the call logs. This includes all logging output during the call for debugging purposes.
    /// </summary>
    [JsonPropertyName("logUrl")]
    public string? LogUrl { get; set; }

    /// <summary>
    /// This is the history of workflow nodes that were executed during the call.
    /// </summary>
    [JsonPropertyName("nodes")]
    public IEnumerable<NodeArtifact>? Nodes { get; set; }

    /// <summary>
    /// Ordered list of assistants that were active during the call, including after transfers and handoffs.
    /// </summary>
    [JsonPropertyName("assistantActivations")]
    public IEnumerable<AssistantActivation>? AssistantActivations { get; set; }

    /// <summary>
    /// These are the variable values at the end of the workflow execution.
    /// </summary>
    [JsonPropertyName("variableValues")]
    public object? VariableValues { get; set; }

    /// <summary>
    /// This is the performance metrics for the call. It contains the turn latency, broken down by component.
    /// </summary>
    [JsonPropertyName("performanceMetrics")]
    public PerformanceMetrics? PerformanceMetrics { get; set; }

    /// <summary>
    /// These are the structured outputs that will be extracted from the call.
    /// To enable, set `assistant.artifactPlan.structuredOutputIds` with the IDs of the structured outputs you want to extract.
    /// </summary>
    [JsonPropertyName("structuredOutputs")]
    public object? StructuredOutputs { get; set; }

    /// <summary>
    /// These are the scorecards that have been evaluated based on the structured outputs extracted during the call.
    /// To enable, set `assistant.artifactPlan.scorecardIds` or `assistant.artifactPlan.scorecards` with the IDs or objects of the scorecards you want to evaluate.
    /// </summary>
    [JsonPropertyName("scorecards")]
    public object? Scorecards { get; set; }

    /// <summary>
    /// This is when the structured outputs were last updated
    /// </summary>
    [JsonPropertyName("structuredOutputsLastUpdatedAt")]
    public DateTime? StructuredOutputsLastUpdatedAt { get; set; }

    /// <summary>
    /// This is a presigned URL to download the mono recording without
    /// authentication. Populated on API responses and server messages; never
    /// stored. Expires at `presignedUrlsExpiresAt` — after that, use
    /// `GET /call/{id}/mono-recording`.
    /// </summary>
    [JsonPropertyName("presignedMonoUrl")]
    public string? PresignedMonoUrl { get; set; }

    /// <summary>
    /// This is a presigned URL to download the stereo recording without
    /// authentication. Expires at `presignedUrlsExpiresAt` — after that, use
    /// `GET /call/{id}/stereo-recording`.
    /// </summary>
    [JsonPropertyName("presignedStereoUrl")]
    public string? PresignedStereoUrl { get; set; }

    /// <summary>
    /// This is a presigned URL to download the video recording without
    /// authentication. Expires at `presignedUrlsExpiresAt` — after that, use
    /// `GET /call/{id}/video-recording`.
    /// </summary>
    [JsonPropertyName("presignedVideoUrl")]
    public string? PresignedVideoUrl { get; set; }

    /// <summary>
    /// This is a presigned URL to download the assistant-channel mono recording
    /// without authentication. Expires at `presignedUrlsExpiresAt`.
    /// </summary>
    [JsonPropertyName("presignedAssistantUrl")]
    public string? PresignedAssistantUrl { get; set; }

    /// <summary>
    /// This is a presigned URL to download the customer-channel mono recording
    /// without authentication. Expires at `presignedUrlsExpiresAt`.
    /// </summary>
    [JsonPropertyName("presignedCustomerUrl")]
    public string? PresignedCustomerUrl { get; set; }

    /// <summary>
    /// This is a presigned URL to download the packet capture without
    /// authentication. Expires at `presignedUrlsExpiresAt`.
    /// </summary>
    [JsonPropertyName("presignedPcapUrl")]
    public string? PresignedPcapUrl { get; set; }

    /// <summary>
    /// This is a presigned URL to download the call logs without
    /// authentication. Expires at `presignedUrlsExpiresAt`.
    /// </summary>
    [JsonPropertyName("presignedLogUrl")]
    public string? PresignedLogUrl { get; set; }

    /// <summary>
    /// This is when the presigned URLs above expire, as an ISO 8601 timestamp. The raw `*Url` fields remain the stable identifiers and do not expire. Presigned URLs are generated for each API response and each server message. Retries of the same server message carry the same URLs.
    /// </summary>
    [JsonPropertyName("presignedUrlsExpiresAt")]
    public string? PresignedUrlsExpiresAt { get; set; }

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
