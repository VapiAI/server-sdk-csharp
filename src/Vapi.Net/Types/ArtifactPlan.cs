using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

/// <summary>
/// Controls artifacts generated and stored for calls, including recordings, packet captures, logs, transcripts, structured outputs, scorecards, and custom storage paths.
/// </summary>
[Serializable]
public record ArtifactPlan : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// This determines whether assistant's calls are recorded. Defaults to true.
    ///
    /// Usage:
    /// - If you don't want to record the calls, set this to false.
    /// - If you want to record the calls when `assistant.hipaaEnabled` (deprecated) or `assistant.compliancePlan.hipaaEnabled` explicity set this to true and make sure to provide S3 or GCP credentials on the Provider Credentials page in the Dashboard.
    ///
    /// You can find the recording at `call.artifact.recordingUrl` and `call.artifact.stereoRecordingUrl` after the call is ended.
    ///
    /// @default true
    /// </summary>
    [JsonPropertyName("recordingEnabled")]
    public bool? RecordingEnabled { get; set; }

    /// <summary>
    /// This determines the format of the recording. Defaults to `wav;l16`.
    ///
    /// @default 'wav;l16'
    /// </summary>
    [JsonPropertyName("recordingFormat")]
    public ArtifactPlanRecordingFormat? RecordingFormat { get; set; }

    /// <summary>
    /// This determines whether to use custom storage (S3 or GCP) for call recordings when storage credentials are configured.
    ///
    /// When set to false, recordings will be stored on Vapi's storage instead of your custom storage, even if you have custom storage credentials configured.
    ///
    /// Usage:
    /// - Set to false if you have custom storage configured but want to store recordings on Vapi's storage for this assistant.
    /// - Set to true (or leave unset) to use your custom storage for recordings when available.
    ///
    /// If your organization has ZDR (zero data retention) or PCI enabled, recordings are never written to Vapi storage. In that case, false means "do not use my custom storage", so nothing is stored at all.
    ///
    /// @default true
    /// </summary>
    [JsonPropertyName("recordingUseCustomStorageEnabled")]
    public bool? RecordingUseCustomStorageEnabled { get; set; }

    /// <summary>
    /// This determines whether the video is recorded during the call. Defaults to false. Only relevant for `webCall` type.
    ///
    /// You can find the video recording at `call.artifact.videoRecordingUrl` after the call is ended.
    ///
    /// @default false
    /// </summary>
    [JsonPropertyName("videoRecordingEnabled")]
    public bool? VideoRecordingEnabled { get; set; }

    /// <summary>
    /// Resolution of web call video recordings. Defaults to `720p`.
    /// Older web SDKs still use `720p` when retrying from the client.
    /// </summary>
    [JsonPropertyName("videoRecordingResolution")]
    public ArtifactPlanVideoRecordingResolution? VideoRecordingResolution { get; set; }

    /// <summary>
    /// This determines whether the artifact contains the full message history, even after handoff context engineering. Defaults to false.
    /// </summary>
    [JsonPropertyName("fullMessageHistoryEnabled")]
    public bool? FullMessageHistoryEnabled { get; set; }

    /// <summary>
    /// This determines whether the SIP packet capture is enabled. Defaults to true. Only relevant for `phone` type calls where phone number's provider is `vapi` or `byo-phone-number`.
    ///
    /// You can find the packet capture at `call.artifact.pcapUrl` after the call is ended.
    ///
    /// @default true
    /// </summary>
    [JsonPropertyName("pcapEnabled")]
    public bool? PcapEnabled { get; set; }

    /// <summary>
    /// This is the path where the SIP packet capture will be uploaded. This is only used if you have provided S3 or GCP credentials on the Provider Credentials page in the Dashboard.
    ///
    /// If credential.s3PathPrefix or credential.bucketPlan.path is set, this will append to it.
    ///
    /// Usage:
    /// - If you want to upload the packet capture to a specific path, set this to the path. Example: `/my-assistant-captures`.
    /// - If you want to upload the packet capture to the root of the bucket, set this to `/`.
    ///
    /// @default '/'
    /// </summary>
    [JsonPropertyName("pcapS3PathPrefix")]
    public string? PcapS3PathPrefix { get; set; }

    /// <summary>
    /// This determines whether to use custom storage (S3 or GCP) for SIP packet captures when storage credentials are configured.
    ///
    /// When set to false, packet captures will be stored on Vapi's storage instead of your custom storage, even if you have custom storage credentials configured.
    ///
    /// Usage:
    /// - Set to false if you have custom storage configured but want to store packet captures on Vapi's storage for this assistant.
    /// - Set to true (or leave unset) to use your custom storage for packet captures when available.
    ///
    /// If your organization has ZDR (zero data retention) or PCI enabled, packet captures are never written to Vapi storage. In that case, false means "do not use my custom storage", so nothing is stored at all.
    ///
    /// @default true
    /// </summary>
    [JsonPropertyName("pcapUseCustomStorageEnabled")]
    public bool? PcapUseCustomStorageEnabled { get; set; }

    /// <summary>
    /// This determines whether the call logs are enabled. Defaults to true.
    ///
    /// @default true
    /// </summary>
    [JsonPropertyName("loggingEnabled")]
    public bool? LoggingEnabled { get; set; }

    /// <summary>
    /// This determines whether to use custom storage (S3 or GCP) for call logs when storage credentials are configured.
    ///
    /// When set to false, logs will be stored on Vapi's storage instead of your custom storage, even if you have custom storage credentials configured.
    ///
    /// Usage:
    /// - Set to false if you have custom storage configured but want to store logs on Vapi's storage for this assistant.
    /// - Set to true (or leave unset) to use your custom storage for logs when available.
    ///
    /// If your organization has ZDR (zero data retention) or PCI enabled, logs are never written to Vapi storage. In that case, false means "do not use my custom storage", so nothing is stored at all.
    ///
    /// @default true
    /// </summary>
    [JsonPropertyName("loggingUseCustomStorageEnabled")]
    public bool? LoggingUseCustomStorageEnabled { get; set; }

    /// <summary>
    /// This is the plan for `call.artifact.transcript`. To disable, set `transcriptPlan.enabled` to false.
    /// </summary>
    [JsonPropertyName("transcriptPlan")]
    public TranscriptPlan? TranscriptPlan { get; set; }

    /// <summary>
    /// This is the path where the recording will be uploaded. This is only used if you have provided S3 or GCP credentials on the Provider Credentials page in the Dashboard.
    ///
    /// If credential.s3PathPrefix or credential.bucketPlan.path is set, this will append to it.
    ///
    /// Usage:
    /// - If you want to upload the recording to a specific path, set this to the path. Example: `/my-assistant-recordings`.
    /// - If you want to upload the recording to the root of the bucket, set this to `/`.
    ///
    /// @default '/'
    /// </summary>
    [JsonPropertyName("recordingPath")]
    public string? RecordingPath { get; set; }

    /// <summary>
    /// This is an array of structured output IDs to be calculated during the call.
    /// The outputs will be extracted and stored in `call.artifact.structuredOutputs` after the call is ended.
    /// </summary>
    [JsonPropertyName("structuredOutputIds")]
    public IEnumerable<string>? StructuredOutputIds { get; set; }

    /// <summary>
    /// This is an array of transient structured outputs to be calculated during the call.
    /// The outputs will be extracted and stored in `call.artifact.structuredOutputs` after the call is ended.
    /// Use this to provide inline structured output configurations instead of referencing existing ones via structuredOutputIds.
    /// </summary>
    [JsonPropertyName("structuredOutputs")]
    public IEnumerable<CreateStructuredOutputDto>? StructuredOutputs { get; set; }

    /// <summary>
    /// This is an array of scorecard IDs that will be evaluated based on the structured outputs extracted during the call.
    /// The scorecards will be evaluated and the results will be stored in `call.artifact.scorecards` after the call has ended.
    /// </summary>
    [JsonPropertyName("scorecardIds")]
    public IEnumerable<string>? ScorecardIds { get; set; }

    /// <summary>
    /// This is the array of scorecards that will be evaluated based on the structured outputs extracted during the call.
    /// The scorecards will be evaluated and the results will be stored in `call.artifact.scorecards` after the call has ended.
    /// </summary>
    [JsonPropertyName("scorecards")]
    public IEnumerable<CreateScorecardDto>? Scorecards { get; set; }

    /// <summary>
    /// This is the path where the call logs will be uploaded. This is only used if you have provided S3 or GCP credentials on the Provider Credentials page in the Dashboard.
    ///
    /// If credential.s3PathPrefix or credential.bucketPlan.path is set, this will append to it.
    ///
    /// Usage:
    /// - If you want to upload the call logs to a specific path, set this to the path. Example: `/my-assistant-logs`.
    /// - If you want to upload the call logs to the root of the bucket, set this to `/`.
    ///
    /// @default '/'
    /// </summary>
    [JsonPropertyName("loggingPath")]
    public string? LoggingPath { get; set; }

    /// <summary>
    /// This is the folder where the end-of-call report (`&lt;callId&gt;.json`) will be uploaded. This is only used if you have provided storage credentials on the Provider Credentials page in the Dashboard.
    ///
    /// If credential.s3PathPrefix, credential.bucketPlan.path or (for `aws` role credentials) credential.bucketPlan.pathPrefix is set, this will append to it.
    ///
    /// Usage:
    /// - If you want to group reports per call, set this per call in `assistantOverrides.artifactPlan.callReportPath`. Example: `vapi/call/my-customer`.
    /// - If you want to build the folder from call data, use Liquid variables from `assistantOverrides.variableValues`, `customer`, `phoneNumber` or `transport`. Example: `vapi/call/{{customerId}}` with `variableValues: { "customerId": "c-123" }` uploads to `vapi/call/c-123/&lt;callId&gt;.json`.
    ///
    /// If a variable is missing or renders empty, or the folder has a `.` or `..` segment or Liquid syntax coming from a variable's value, the report is uploaded to `vapi/call` instead. Time variables such as `{{date}}` render when the report is uploaded, which can happen more than once per call. With zero data retention, a later upload can use the assistant's folder or `vapi/call`.
    ///
    /// For squads, the first member's `artifactPlan` and the call's `assistantOverrides` are used.
    ///
    /// @default 'vapi/call'
    /// </summary>
    [JsonPropertyName("callReportPath")]
    public string? CallReportPath { get; set; }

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
