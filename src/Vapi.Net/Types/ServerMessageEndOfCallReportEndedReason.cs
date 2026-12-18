using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ServerMessageEndOfCallReportEndedReasonSerializer))]
public enum ServerMessageEndOfCallReportEndedReason
{
    [EnumMember(Value = "call.in-progress.error-vapifault-guardrail-evaluation-failed")]
    CallInProgressErrorVapifaultGuardrailEvaluationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-guardrail-playback-timeout")]
    CallInProgressErrorVapifaultGuardrailPlaybackTimeout,

    [EnumMember(Value = "call.in-progress.guardrail-blocked")]
    CallInProgressGuardrailBlocked,

    [EnumMember(Value = "call.in-progress.error-vapifault-call-start-failed")]
    CallInProgressErrorVapifaultCallStartFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-assistant-handoff-start-failed")]
    CallInProgressErrorVapifaultAssistantHandoffStartFailed,

    [EnumMember(Value = "call-start-error-neither-assistant-nor-server-set")]
    CallStartErrorNeitherAssistantNorServerSet,

    [EnumMember(Value = "assistant-request-failed")]
    AssistantRequestFailed,

    [EnumMember(Value = "assistant-request-returned-error")]
    AssistantRequestReturnedError,

    [EnumMember(Value = "assistant-request-returned-unspeakable-error")]
    AssistantRequestReturnedUnspeakableError,

    [EnumMember(Value = "assistant-request-returned-invalid-assistant")]
    AssistantRequestReturnedInvalidAssistant,

    [EnumMember(Value = "assistant-request-returned-no-assistant")]
    AssistantRequestReturnedNoAssistant,

    [EnumMember(Value = "assistant-request-returned-forwarding-phone-number")]
    AssistantRequestReturnedForwardingPhoneNumber,

    [EnumMember(Value = "scheduled-call-deleted")]
    ScheduledCallDeleted,

    [EnumMember(Value = "call.start.error-vapifault-get-org")]
    CallStartErrorVapifaultGetOrg,

    [EnumMember(Value = "call.start.error-vapifault-get-subscription")]
    CallStartErrorVapifaultGetSubscription,

    [EnumMember(Value = "call.start.error-get-assistant")]
    CallStartErrorGetAssistant,

    [EnumMember(Value = "call.start.error-get-phone-number")]
    CallStartErrorGetPhoneNumber,

    [EnumMember(Value = "call.start.error-get-customer")]
    CallStartErrorGetCustomer,

    [EnumMember(Value = "call.start.error-get-resources-validation")]
    CallStartErrorGetResourcesValidation,

    [EnumMember(Value = "call.start.error-vapi-number-international")]
    CallStartErrorVapiNumberInternational,

    [EnumMember(Value = "call.start.error-vapi-number-outbound-daily-limit")]
    CallStartErrorVapiNumberOutboundDailyLimit,

    [EnumMember(Value = "call.start.error-get-transport")]
    CallStartErrorGetTransport,

    [EnumMember(Value = "call.start.error-twilio-credential-rejected")]
    CallStartErrorTwilioCredentialRejected,

    [EnumMember(Value = "call.start.error-subscription-wallet-does-not-exist")]
    CallStartErrorSubscriptionWalletDoesNotExist,

    [EnumMember(Value = "call.start.error-fraud-check-failed")]
    CallStartErrorFraudCheckFailed,

    [EnumMember(Value = "call.start.error-subscription-frozen")]
    CallStartErrorSubscriptionFrozen,

    [EnumMember(Value = "call.start.error-subscription-insufficient-credits")]
    CallStartErrorSubscriptionInsufficientCredits,

    [EnumMember(Value = "call.start.error-subscription-upgrade-failed")]
    CallStartErrorSubscriptionUpgradeFailed,

    [EnumMember(Value = "call.start.error-subscription-concurrency-limit-reached")]
    CallStartErrorSubscriptionConcurrencyLimitReached,

    [EnumMember(Value = "call.start.error-enterprise-feature-not-available-recording-consent")]
    CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent,

    [EnumMember(Value = "call.start.assistant-version-error-validation")]
    CallStartAssistantVersionErrorValidation,

    [EnumMember(Value = "call.start.squad-version-error-validation")]
    CallStartSquadVersionErrorValidation,

    [EnumMember(Value = "assistant-not-valid")]
    AssistantNotValid,

    [EnumMember(Value = "call.start.error-vapifault-database-error")]
    CallStartErrorVapifaultDatabaseError,

    [EnumMember(Value = "assistant-not-found")]
    AssistantNotFound,

    [EnumMember(Value = "call.in-progress.error-vapifault-vapi-transcriber-retired-model")]
    CallInProgressErrorVapifaultVapiTranscriberRetiredModel,

    [EnumMember(Value = "pipeline-error-assembly-ai-voice-failed")]
    PipelineErrorAssemblyAiVoiceFailed,

    [EnumMember(Value = "pipeline-error-openai-voice-failed")]
    PipelineErrorOpenaiVoiceFailed,

    [EnumMember(Value = "pipeline-error-cartesia-voice-failed")]
    PipelineErrorCartesiaVoiceFailed,

    [EnumMember(Value = "pipeline-error-cartesia-voice-invalid-config")]
    PipelineErrorCartesiaVoiceInvalidConfig,

    [EnumMember(Value = "pipeline-error-deepgram-voice-failed")]
    PipelineErrorDeepgramVoiceFailed,

    [EnumMember(Value = "pipeline-error-deepgram-voice-invalid-config")]
    PipelineErrorDeepgramVoiceInvalidConfig,

    [EnumMember(Value = "pipeline-error-eleven-labs-voice-failed")]
    PipelineErrorElevenLabsVoiceFailed,

    [EnumMember(Value = "pipeline-error-playht-voice-failed")]
    PipelineErrorPlayhtVoiceFailed,

    [EnumMember(Value = "pipeline-error-lmnt-voice-failed")]
    PipelineErrorLmntVoiceFailed,

    [EnumMember(Value = "pipeline-error-azure-voice-failed")]
    PipelineErrorAzureVoiceFailed,

    [EnumMember(Value = "pipeline-error-rime-ai-voice-failed")]
    PipelineErrorRimeAiVoiceFailed,

    [EnumMember(Value = "pipeline-error-smallest-ai-voice-failed")]
    PipelineErrorSmallestAiVoiceFailed,

    [EnumMember(Value = "pipeline-error-vapi-voice-failed")]
    PipelineErrorVapiVoiceFailed,

    [EnumMember(Value = "pipeline-error-neuphonic-voice-failed")]
    PipelineErrorNeuphonicVoiceFailed,

    [EnumMember(Value = "pipeline-error-hume-voice-failed")]
    PipelineErrorHumeVoiceFailed,

    [EnumMember(Value = "pipeline-error-sesame-voice-failed")]
    PipelineErrorSesameVoiceFailed,

    [EnumMember(Value = "pipeline-error-inworld-voice-failed")]
    PipelineErrorInworldVoiceFailed,

    [EnumMember(Value = "pipeline-error-minimax-voice-failed")]
    PipelineErrorMinimaxVoiceFailed,

    [EnumMember(Value = "pipeline-error-wellsaid-voice-failed")]
    PipelineErrorWellsaidVoiceFailed,

    [EnumMember(Value = "pipeline-error-xai-voice-failed")]
    PipelineErrorXaiVoiceFailed,

    [EnumMember(Value = "pipeline-error-microsoft-voice-failed")]
    PipelineErrorMicrosoftVoiceFailed,

    [EnumMember(Value = "pipeline-error-microsoft-voice-request-canceled")]
    PipelineErrorMicrosoftVoiceRequestCanceled,

    [EnumMember(Value = "pipeline-error-tavus-video-failed")]
    PipelineErrorTavusVideoFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-assembly-ai-voice-failed")]
    CallInProgressErrorVapifaultAssemblyAiVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-openai-voice-failed")]
    CallInProgressErrorVapifaultOpenaiVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-cartesia-voice-failed")]
    CallInProgressErrorVapifaultCartesiaVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-cartesia-voice-invalid-config")]
    CallInProgressErrorVapifaultCartesiaVoiceInvalidConfig,

    [EnumMember(Value = "call.in-progress.error-vapifault-deepgram-voice-failed")]
    CallInProgressErrorVapifaultDeepgramVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-deepgram-voice-invalid-config")]
    CallInProgressErrorVapifaultDeepgramVoiceInvalidConfig,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-voice-failed")]
    CallInProgressErrorVapifaultElevenLabsVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-playht-voice-failed")]
    CallInProgressErrorVapifaultPlayhtVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-lmnt-voice-failed")]
    CallInProgressErrorVapifaultLmntVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-azure-voice-failed")]
    CallInProgressErrorVapifaultAzureVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-rime-ai-voice-failed")]
    CallInProgressErrorVapifaultRimeAiVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-smallest-ai-voice-failed")]
    CallInProgressErrorVapifaultSmallestAiVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-vapi-voice-failed")]
    CallInProgressErrorVapifaultVapiVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-neuphonic-voice-failed")]
    CallInProgressErrorVapifaultNeuphonicVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-hume-voice-failed")]
    CallInProgressErrorVapifaultHumeVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-sesame-voice-failed")]
    CallInProgressErrorVapifaultSesameVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-inworld-voice-failed")]
    CallInProgressErrorVapifaultInworldVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-minimax-voice-failed")]
    CallInProgressErrorVapifaultMinimaxVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-wellsaid-voice-failed")]
    CallInProgressErrorVapifaultWellsaidVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-voice-failed")]
    CallInProgressErrorVapifaultXaiVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-microsoft-voice-failed")]
    CallInProgressErrorVapifaultMicrosoftVoiceFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-tavus-video-failed")]
    CallInProgressErrorVapifaultTavusVideoFailed,

    [EnumMember(Value = "pipeline-error-vapi-llm-failed")]
    PipelineErrorVapiLlmFailed,

    [EnumMember(Value = "pipeline-error-vapi-400-bad-request-validation-failed")]
    PipelineErrorVapi400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-vapi-401-unauthorized")]
    PipelineErrorVapi401Unauthorized,

    [EnumMember(Value = "pipeline-error-vapi-403-model-access-denied")]
    PipelineErrorVapi403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-vapi-429-exceeded-quota")]
    PipelineErrorVapi429ExceededQuota,

    [EnumMember(Value = "pipeline-error-vapi-500-server-error")]
    PipelineErrorVapi500ServerError,

    [EnumMember(Value = "pipeline-error-vapi-503-server-overloaded-error")]
    PipelineErrorVapi503ServerOverloadedError,

    [EnumMember(Value = "call.in-progress.error-providerfault-vapi-llm-failed")]
    CallInProgressErrorProviderfaultVapiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-vapi-llm-failed")]
    CallInProgressErrorVapifaultVapiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-vapi-400-bad-request-validation-failed")]
    CallInProgressErrorVapifaultVapi400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-vapi-401-unauthorized")]
    CallInProgressErrorVapifaultVapi401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-vapi-403-model-access-denied")]
    CallInProgressErrorVapifaultVapi403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-vapi-429-exceeded-quota")]
    CallInProgressErrorVapifaultVapi429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-vapi-500-server-error")]
    CallInProgressErrorProviderfaultVapi500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-vapi-503-server-overloaded-error")]
    CallInProgressErrorProviderfaultVapi503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-vapi-transcriber-failed")]
    PipelineErrorVapiTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-vapi-transcriber-failed")]
    CallInProgressErrorVapifaultVapiTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-vapi-transcriber-failed")]
    CallInProgressErrorProviderfaultVapiTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-vapi-voice-failed")]
    CallInProgressErrorProviderfaultVapiVoiceFailed,

    [EnumMember(Value = "pipeline-error-deepgram-transcriber-failed")]
    PipelineErrorDeepgramTranscriberFailed,

    [EnumMember(Value = "pipeline-error-deepgram-transcriber-api-key-missing")]
    PipelineErrorDeepgramTranscriberApiKeyMissing,

    [EnumMember(Value = "pipeline-error-deepgram-transcriber-invalid-config")]
    PipelineErrorDeepgramTranscriberInvalidConfig,

    [EnumMember(Value = "call.in-progress.error-vapifault-deepgram-transcriber-failed")]
    CallInProgressErrorVapifaultDeepgramTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-deepgram-transcriber-invalid-config")]
    CallInProgressErrorVapifaultDeepgramTranscriberInvalidConfig,

    [EnumMember(Value = "pipeline-error-gladia-transcriber-failed")]
    PipelineErrorGladiaTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-gladia-transcriber-failed")]
    CallInProgressErrorVapifaultGladiaTranscriberFailed,

    [EnumMember(Value = "pipeline-error-speechmatics-transcriber-failed")]
    PipelineErrorSpeechmaticsTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-speechmatics-transcriber-failed")]
    CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed,

    [EnumMember(Value = "pipeline-error-assembly-ai-transcriber-failed")]
    PipelineErrorAssemblyAiTranscriberFailed,

    [EnumMember(Value = "pipeline-error-assembly-ai-returning-400-insufficent-funds")]
    PipelineErrorAssemblyAiReturning400InsufficentFunds,

    [EnumMember(Value = "pipeline-error-assembly-ai-returning-400-paid-only-feature")]
    PipelineErrorAssemblyAiReturning400PaidOnlyFeature,

    [EnumMember(Value = "pipeline-error-assembly-ai-returning-401-invalid-credentials")]
    PipelineErrorAssemblyAiReturning401InvalidCredentials,

    [EnumMember(Value = "pipeline-error-assembly-ai-returning-500-invalid-schema")]
    PipelineErrorAssemblyAiReturning500InvalidSchema,

    [EnumMember(Value = "pipeline-error-assembly-ai-returning-500-word-boost-parsing-failed")]
    PipelineErrorAssemblyAiReturning500WordBoostParsingFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-assembly-ai-transcriber-failed")]
    CallInProgressErrorVapifaultAssemblyAiTranscriberFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-assembly-ai-returning-400-insufficent-funds"
    )]
    CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-assembly-ai-returning-400-paid-only-feature"
    )]
    CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-assembly-ai-returning-401-invalid-credentials"
    )]
    CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-assembly-ai-returning-500-invalid-schema"
    )]
    CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-assembly-ai-returning-500-word-boost-parsing-failed"
    )]
    CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed,

    [EnumMember(Value = "pipeline-error-talkscriber-transcriber-failed")]
    PipelineErrorTalkscriberTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-talkscriber-transcriber-failed")]
    CallInProgressErrorVapifaultTalkscriberTranscriberFailed,

    [EnumMember(Value = "pipeline-error-azure-speech-transcriber-failed")]
    PipelineErrorAzureSpeechTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-azure-speech-transcriber-failed")]
    CallInProgressErrorVapifaultAzureSpeechTranscriberFailed,

    [EnumMember(Value = "pipeline-error-eleven-labs-transcriber-failed")]
    PipelineErrorElevenLabsTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-transcriber-failed")]
    CallInProgressErrorVapifaultElevenLabsTranscriberFailed,

    [EnumMember(Value = "pipeline-error-google-transcriber-failed")]
    PipelineErrorGoogleTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-google-transcriber-failed")]
    CallInProgressErrorVapifaultGoogleTranscriberFailed,

    [EnumMember(Value = "pipeline-error-openai-transcriber-failed")]
    PipelineErrorOpenaiTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-openai-transcriber-failed")]
    CallInProgressErrorVapifaultOpenaiTranscriberFailed,

    [EnumMember(Value = "pipeline-error-soniox-transcriber-auth-failed")]
    PipelineErrorSonioxTranscriberAuthFailed,

    [EnumMember(Value = "pipeline-error-soniox-transcriber-rate-limited")]
    PipelineErrorSonioxTranscriberRateLimited,

    [EnumMember(Value = "pipeline-error-soniox-transcriber-invalid-config")]
    PipelineErrorSonioxTranscriberInvalidConfig,

    [EnumMember(Value = "pipeline-error-soniox-transcriber-server-error")]
    PipelineErrorSonioxTranscriberServerError,

    [EnumMember(Value = "pipeline-error-soniox-transcriber-failed")]
    PipelineErrorSonioxTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-soniox-transcriber-auth-failed")]
    CallInProgressErrorVapifaultSonioxTranscriberAuthFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-soniox-transcriber-rate-limited")]
    CallInProgressErrorVapifaultSonioxTranscriberRateLimited,

    [EnumMember(Value = "call.in-progress.error-vapifault-soniox-transcriber-invalid-config")]
    CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig,

    [EnumMember(Value = "call.in-progress.error-vapifault-soniox-transcriber-server-error")]
    CallInProgressErrorVapifaultSonioxTranscriberServerError,

    [EnumMember(Value = "call.in-progress.error-vapifault-soniox-transcriber-failed")]
    CallInProgressErrorVapifaultSonioxTranscriberFailed,

    [EnumMember(Value = "pipeline-error-xai-transcriber-auth-failed")]
    PipelineErrorXaiTranscriberAuthFailed,

    [EnumMember(Value = "pipeline-error-xai-transcriber-rate-limited")]
    PipelineErrorXaiTranscriberRateLimited,

    [EnumMember(Value = "pipeline-error-xai-transcriber-invalid-config")]
    PipelineErrorXaiTranscriberInvalidConfig,

    [EnumMember(Value = "pipeline-error-xai-transcriber-server-error")]
    PipelineErrorXaiTranscriberServerError,

    [EnumMember(Value = "pipeline-error-xai-transcriber-failed")]
    PipelineErrorXaiTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-transcriber-auth-failed")]
    CallInProgressErrorVapifaultXaiTranscriberAuthFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-transcriber-rate-limited")]
    CallInProgressErrorVapifaultXaiTranscriberRateLimited,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-transcriber-invalid-config")]
    CallInProgressErrorVapifaultXaiTranscriberInvalidConfig,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-transcriber-server-error")]
    CallInProgressErrorVapifaultXaiTranscriberServerError,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-transcriber-failed")]
    CallInProgressErrorVapifaultXaiTranscriberFailed,

    [EnumMember(Value = "pipeline-error-reson8-transcriber-auth-failed")]
    PipelineErrorReson8TranscriberAuthFailed,

    [EnumMember(Value = "pipeline-error-reson8-transcriber-rate-limited")]
    PipelineErrorReson8TranscriberRateLimited,

    [EnumMember(Value = "pipeline-error-reson8-transcriber-invalid-config")]
    PipelineErrorReson8TranscriberInvalidConfig,

    [EnumMember(Value = "pipeline-error-reson8-transcriber-closed")]
    PipelineErrorReson8TranscriberClosed,

    [EnumMember(Value = "pipeline-error-reson8-transcriber-failed")]
    PipelineErrorReson8TranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-reson8-transcriber-auth-failed")]
    CallInProgressErrorVapifaultReson8TranscriberAuthFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-reson8-transcriber-rate-limited")]
    CallInProgressErrorVapifaultReson8TranscriberRateLimited,

    [EnumMember(Value = "call.in-progress.error-vapifault-reson8-transcriber-invalid-config")]
    CallInProgressErrorVapifaultReson8TranscriberInvalidConfig,

    [EnumMember(Value = "call.in-progress.error-vapifault-reson8-transcriber-closed")]
    CallInProgressErrorVapifaultReson8TranscriberClosed,

    [EnumMember(Value = "call.in-progress.error-vapifault-reson8-transcriber-failed")]
    CallInProgressErrorVapifaultReson8TranscriberFailed,

    [EnumMember(Value = "pipeline-error-cartesia-transcriber-failed")]
    PipelineErrorCartesiaTranscriberFailed,

    [EnumMember(Value = "pipeline-error-cartesia-transcriber-invalid-config")]
    PipelineErrorCartesiaTranscriberInvalidConfig,

    [EnumMember(Value = "call.in-progress.error-vapifault-cartesia-transcriber-failed")]
    CallInProgressErrorVapifaultCartesiaTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-cartesia-transcriber-invalid-config")]
    CallInProgressErrorVapifaultCartesiaTranscriberInvalidConfig,

    [EnumMember(Value = "call.in-progress.error-pipeline-no-available-llm-model")]
    CallInProgressErrorPipelineNoAvailableLlmModel,

    [EnumMember(Value = "worker-shutdown")]
    WorkerShutdown,

    [EnumMember(Value = "vonage-disconnected")]
    VonageDisconnected,

    [EnumMember(Value = "vonage-failed-to-connect-call")]
    VonageFailedToConnectCall,

    [EnumMember(Value = "vonage-completed")]
    VonageCompleted,

    [EnumMember(Value = "phone-call-provider-bypass-enabled-but-no-call-received")]
    PhoneCallProviderBypassEnabledButNoCallReceived,

    [EnumMember(Value = "call.in-progress.error-providerfault-transport-never-connected")]
    CallInProgressErrorProviderfaultTransportNeverConnected,

    [EnumMember(Value = "call.start.error-vapifault-worker-not-available")]
    CallStartErrorVapifaultWorkerNotAvailable,

    [EnumMember(Value = "call.in-progress.error-vapifault-worker-not-available")]
    CallInProgressErrorVapifaultWorkerNotAvailable,

    [EnumMember(Value = "call.in-progress.error-vapifault-transport-never-connected")]
    CallInProgressErrorVapifaultTransportNeverConnected,

    [EnumMember(Value = "call.in-progress.error-vapifault-transport-connected-but-call-not-active")]
    CallInProgressErrorVapifaultTransportConnectedButCallNotActive,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-call-started-but-connection-to-transport-missing"
    )]
    CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing,

    [EnumMember(Value = "call.in-progress.error-vapifault-worker-died")]
    CallInProgressErrorVapifaultWorkerDied,

    [EnumMember(Value = "call.in-progress.twilio-completed-call")]
    CallInProgressTwilioCompletedCall,

    [EnumMember(Value = "call.in-progress.sip-completed-call")]
    CallInProgressSipCompletedCall,

    [EnumMember(Value = "call.in-progress.error-sip-inbound-call-failed-to-connect")]
    CallInProgressErrorSipInboundCallFailedToConnect,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-outbound-sip-503-service-unavailable"
    )]
    CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable,

    [EnumMember(Value = "call.in-progress.error-sip-outbound-call-failed-to-connect")]
    CallInProgressErrorSipOutboundCallFailedToConnect,

    [EnumMember(Value = "call.ringing.error-sip-inbound-call-failed-to-connect")]
    CallRingingErrorSipInboundCallFailedToConnect,

    [EnumMember(Value = "call.in-progress.error-providerfault-openai-llm-failed")]
    CallInProgressErrorProviderfaultOpenaiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-azure-openai-llm-failed")]
    CallInProgressErrorProviderfaultAzureOpenaiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-groq-llm-failed")]
    CallInProgressErrorProviderfaultGroqLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-google-llm-failed")]
    CallInProgressErrorProviderfaultGoogleLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-xai-llm-failed")]
    CallInProgressErrorProviderfaultXaiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-rime-ai-llm-failed")]
    CallInProgressErrorProviderfaultRimeAiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-mistral-llm-failed")]
    CallInProgressErrorProviderfaultMistralLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-minimax-llm-failed")]
    CallInProgressErrorProviderfaultMinimaxLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-inflection-ai-llm-failed")]
    CallInProgressErrorProviderfaultInflectionAiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-cerebras-llm-failed")]
    CallInProgressErrorProviderfaultCerebrasLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-deep-seek-llm-failed")]
    CallInProgressErrorProviderfaultDeepSeekLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-baseten-llm-failed")]
    CallInProgressErrorProviderfaultBasetenLlmFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-chat-pipeline-failed-to-start")]
    CallInProgressErrorVapifaultChatPipelineFailedToStart,

    [EnumMember(Value = "call.in-progress.error-configfault-model-unsupported-in-squad")]
    CallInProgressErrorConfigfaultModelUnsupportedInSquad,

    [EnumMember(Value = "call.in-progress.error-configfault-transport-unsupported-for-model")]
    CallInProgressErrorConfigfaultTransportUnsupportedForModel,

    [EnumMember(Value = "pipeline-error-openai-400-bad-request-validation-failed")]
    PipelineErrorOpenai400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-openai-401-unauthorized")]
    PipelineErrorOpenai401Unauthorized,

    [EnumMember(Value = "pipeline-error-openai-401-incorrect-api-key")]
    PipelineErrorOpenai401IncorrectApiKey,

    [EnumMember(Value = "pipeline-error-openai-401-account-not-in-organization")]
    PipelineErrorOpenai401AccountNotInOrganization,

    [EnumMember(Value = "pipeline-error-openai-403-model-access-denied")]
    PipelineErrorOpenai403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-openai-429-exceeded-quota")]
    PipelineErrorOpenai429ExceededQuota,

    [EnumMember(Value = "pipeline-error-openai-429-rate-limit-reached")]
    PipelineErrorOpenai429RateLimitReached,

    [EnumMember(Value = "pipeline-error-openai-500-server-error")]
    PipelineErrorOpenai500ServerError,

    [EnumMember(Value = "pipeline-error-openai-503-server-overloaded-error")]
    PipelineErrorOpenai503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-openai-llm-failed")]
    PipelineErrorOpenaiLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-openai-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-openai-401-unauthorized")]
    CallInProgressErrorVapifaultOpenai401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-openai-401-incorrect-api-key")]
    CallInProgressErrorVapifaultOpenai401IncorrectApiKey,

    [EnumMember(Value = "call.in-progress.error-vapifault-openai-401-account-not-in-organization")]
    CallInProgressErrorVapifaultOpenai401AccountNotInOrganization,

    [EnumMember(Value = "call.in-progress.error-vapifault-openai-403-model-access-denied")]
    CallInProgressErrorVapifaultOpenai403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-openai-429-exceeded-quota")]
    CallInProgressErrorVapifaultOpenai429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-vapifault-openai-429-rate-limit-reached")]
    CallInProgressErrorVapifaultOpenai429RateLimitReached,

    [EnumMember(Value = "call.in-progress.error-providerfault-openai-500-server-error")]
    CallInProgressErrorProviderfaultOpenai500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-openai-503-server-overloaded-error")]
    CallInProgressErrorProviderfaultOpenai503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-azure-openai-400-bad-request-validation-failed")]
    PipelineErrorAzureOpenai400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-azure-openai-401-unauthorized")]
    PipelineErrorAzureOpenai401Unauthorized,

    [EnumMember(Value = "pipeline-error-azure-openai-403-model-access-denied")]
    PipelineErrorAzureOpenai403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-azure-openai-429-exceeded-quota")]
    PipelineErrorAzureOpenai429ExceededQuota,

    [EnumMember(Value = "pipeline-error-azure-openai-500-server-error")]
    PipelineErrorAzureOpenai500ServerError,

    [EnumMember(Value = "pipeline-error-azure-openai-503-server-overloaded-error")]
    PipelineErrorAzureOpenai503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-azure-openai-llm-failed")]
    PipelineErrorAzureOpenaiLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-azure-openai-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-azure-openai-401-unauthorized")]
    CallInProgressErrorVapifaultAzureOpenai401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-azure-openai-403-model-access-denied")]
    CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-azure-openai-429-exceeded-quota")]
    CallInProgressErrorVapifaultAzureOpenai429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-azure-openai-500-server-error")]
    CallInProgressErrorProviderfaultAzureOpenai500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-azure-openai-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-google-400-bad-request-validation-failed")]
    PipelineErrorGoogle400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-google-401-unauthorized")]
    PipelineErrorGoogle401Unauthorized,

    [EnumMember(Value = "pipeline-error-google-403-model-access-denied")]
    PipelineErrorGoogle403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-google-429-exceeded-quota")]
    PipelineErrorGoogle429ExceededQuota,

    [EnumMember(Value = "pipeline-error-google-500-server-error")]
    PipelineErrorGoogle500ServerError,

    [EnumMember(Value = "pipeline-error-google-503-server-overloaded-error")]
    PipelineErrorGoogle503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-google-llm-failed")]
    PipelineErrorGoogleLlmFailed,

    [EnumMember(Value = "pipeline-error-rime-ai-llm-failed")]
    PipelineErrorRimeAiLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-google-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-google-401-unauthorized")]
    CallInProgressErrorVapifaultGoogle401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-google-403-model-access-denied")]
    CallInProgressErrorVapifaultGoogle403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-google-429-exceeded-quota")]
    CallInProgressErrorVapifaultGoogle429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-google-500-server-error")]
    CallInProgressErrorProviderfaultGoogle500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-google-503-server-overloaded-error")]
    CallInProgressErrorProviderfaultGoogle503ServerOverloadedError,

    [EnumMember(Value = "call.in-progress.error-vapifault-phonic-not-available")]
    CallInProgressErrorVapifaultPhonicNotAvailable,

    [EnumMember(Value = "call.in-progress.error-providerfault-phonic-realtime-failed")]
    CallInProgressErrorProviderfaultPhonicRealtimeFailed,

    [EnumMember(Value = "pipeline-error-xai-400-bad-request-validation-failed")]
    PipelineErrorXai400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-xai-401-unauthorized")]
    PipelineErrorXai401Unauthorized,

    [EnumMember(Value = "pipeline-error-xai-403-model-access-denied")]
    PipelineErrorXai403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-xai-429-exceeded-quota")]
    PipelineErrorXai429ExceededQuota,

    [EnumMember(Value = "pipeline-error-xai-500-server-error")]
    PipelineErrorXai500ServerError,

    [EnumMember(Value = "pipeline-error-xai-503-server-overloaded-error")]
    PipelineErrorXai503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-xai-llm-failed")]
    PipelineErrorXaiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-400-bad-request-validation-failed")]
    CallInProgressErrorVapifaultXai400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-401-unauthorized")]
    CallInProgressErrorVapifaultXai401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-403-model-access-denied")]
    CallInProgressErrorVapifaultXai403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-xai-429-exceeded-quota")]
    CallInProgressErrorVapifaultXai429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-xai-500-server-error")]
    CallInProgressErrorProviderfaultXai500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-xai-503-server-overloaded-error")]
    CallInProgressErrorProviderfaultXai503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-baseten-400-bad-request-validation-failed")]
    PipelineErrorBaseten400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-baseten-401-unauthorized")]
    PipelineErrorBaseten401Unauthorized,

    [EnumMember(Value = "pipeline-error-baseten-403-model-access-denied")]
    PipelineErrorBaseten403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-baseten-429-exceeded-quota")]
    PipelineErrorBaseten429ExceededQuota,

    [EnumMember(Value = "pipeline-error-baseten-500-server-error")]
    PipelineErrorBaseten500ServerError,

    [EnumMember(Value = "pipeline-error-baseten-503-server-overloaded-error")]
    PipelineErrorBaseten503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-baseten-llm-failed")]
    PipelineErrorBasetenLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-baseten-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-baseten-401-unauthorized")]
    CallInProgressErrorVapifaultBaseten401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-baseten-403-model-access-denied")]
    CallInProgressErrorVapifaultBaseten403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-baseten-429-exceeded-quota")]
    CallInProgressErrorVapifaultBaseten429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-baseten-500-server-error")]
    CallInProgressErrorProviderfaultBaseten500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-baseten-503-server-overloaded-error")]
    CallInProgressErrorProviderfaultBaseten503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-mistral-400-bad-request-validation-failed")]
    PipelineErrorMistral400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-mistral-401-unauthorized")]
    PipelineErrorMistral401Unauthorized,

    [EnumMember(Value = "pipeline-error-mistral-403-model-access-denied")]
    PipelineErrorMistral403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-mistral-429-exceeded-quota")]
    PipelineErrorMistral429ExceededQuota,

    [EnumMember(Value = "pipeline-error-mistral-500-server-error")]
    PipelineErrorMistral500ServerError,

    [EnumMember(Value = "pipeline-error-mistral-503-server-overloaded-error")]
    PipelineErrorMistral503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-mistral-llm-failed")]
    PipelineErrorMistralLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-mistral-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultMistral400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-mistral-401-unauthorized")]
    CallInProgressErrorVapifaultMistral401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-mistral-403-model-access-denied")]
    CallInProgressErrorVapifaultMistral403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-mistral-429-exceeded-quota")]
    CallInProgressErrorVapifaultMistral429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-mistral-500-server-error")]
    CallInProgressErrorProviderfaultMistral500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-mistral-503-server-overloaded-error")]
    CallInProgressErrorProviderfaultMistral503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-minimax-400-bad-request-validation-failed")]
    PipelineErrorMinimax400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-minimax-401-unauthorized")]
    PipelineErrorMinimax401Unauthorized,

    [EnumMember(Value = "pipeline-error-minimax-403-model-access-denied")]
    PipelineErrorMinimax403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-minimax-429-exceeded-quota")]
    PipelineErrorMinimax429ExceededQuota,

    [EnumMember(Value = "pipeline-error-minimax-500-server-error")]
    PipelineErrorMinimax500ServerError,

    [EnumMember(Value = "pipeline-error-minimax-503-server-overloaded-error")]
    PipelineErrorMinimax503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-minimax-llm-failed")]
    PipelineErrorMinimaxLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-minimax-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-minimax-401-unauthorized")]
    CallInProgressErrorVapifaultMinimax401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-minimax-403-model-access-denied")]
    CallInProgressErrorVapifaultMinimax403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-minimax-429-exceeded-quota")]
    CallInProgressErrorVapifaultMinimax429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-minimax-500-server-error")]
    CallInProgressErrorProviderfaultMinimax500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-minimax-503-server-overloaded-error")]
    CallInProgressErrorProviderfaultMinimax503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-inflection-ai-400-bad-request-validation-failed")]
    PipelineErrorInflectionAi400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-inflection-ai-401-unauthorized")]
    PipelineErrorInflectionAi401Unauthorized,

    [EnumMember(Value = "pipeline-error-inflection-ai-403-model-access-denied")]
    PipelineErrorInflectionAi403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-inflection-ai-429-exceeded-quota")]
    PipelineErrorInflectionAi429ExceededQuota,

    [EnumMember(Value = "pipeline-error-inflection-ai-500-server-error")]
    PipelineErrorInflectionAi500ServerError,

    [EnumMember(Value = "pipeline-error-inflection-ai-503-server-overloaded-error")]
    PipelineErrorInflectionAi503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-inflection-ai-llm-failed")]
    PipelineErrorInflectionAiLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-inflection-ai-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-inflection-ai-401-unauthorized")]
    CallInProgressErrorVapifaultInflectionAi401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-inflection-ai-403-model-access-denied")]
    CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-inflection-ai-429-exceeded-quota")]
    CallInProgressErrorVapifaultInflectionAi429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-inflection-ai-500-server-error")]
    CallInProgressErrorProviderfaultInflectionAi500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-inflection-ai-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-deep-seek-400-bad-request-validation-failed")]
    PipelineErrorDeepSeek400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-deep-seek-401-unauthorized")]
    PipelineErrorDeepSeek401Unauthorized,

    [EnumMember(Value = "pipeline-error-deep-seek-403-model-access-denied")]
    PipelineErrorDeepSeek403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-deep-seek-429-exceeded-quota")]
    PipelineErrorDeepSeek429ExceededQuota,

    [EnumMember(Value = "pipeline-error-deep-seek-500-server-error")]
    PipelineErrorDeepSeek500ServerError,

    [EnumMember(Value = "pipeline-error-deep-seek-503-server-overloaded-error")]
    PipelineErrorDeepSeek503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-deep-seek-llm-failed")]
    PipelineErrorDeepSeekLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-deep-seek-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-deep-seek-401-unauthorized")]
    CallInProgressErrorVapifaultDeepSeek401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-deep-seek-403-model-access-denied")]
    CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-deep-seek-429-exceeded-quota")]
    CallInProgressErrorVapifaultDeepSeek429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-deep-seek-500-server-error")]
    CallInProgressErrorProviderfaultDeepSeek500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-deep-seek-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-groq-400-bad-request-validation-failed")]
    PipelineErrorGroq400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-groq-401-unauthorized")]
    PipelineErrorGroq401Unauthorized,

    [EnumMember(Value = "pipeline-error-groq-403-model-access-denied")]
    PipelineErrorGroq403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-groq-429-exceeded-quota")]
    PipelineErrorGroq429ExceededQuota,

    [EnumMember(Value = "pipeline-error-groq-500-server-error")]
    PipelineErrorGroq500ServerError,

    [EnumMember(Value = "pipeline-error-groq-503-server-overloaded-error")]
    PipelineErrorGroq503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-groq-llm-failed")]
    PipelineErrorGroqLlmFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-groq-400-bad-request-validation-failed")]
    CallInProgressErrorVapifaultGroq400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-groq-401-unauthorized")]
    CallInProgressErrorVapifaultGroq401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-groq-403-model-access-denied")]
    CallInProgressErrorVapifaultGroq403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-groq-429-exceeded-quota")]
    CallInProgressErrorVapifaultGroq429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-groq-500-server-error")]
    CallInProgressErrorProviderfaultGroq500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-groq-503-server-overloaded-error")]
    CallInProgressErrorProviderfaultGroq503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-cerebras-400-bad-request-validation-failed")]
    PipelineErrorCerebras400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-cerebras-401-unauthorized")]
    PipelineErrorCerebras401Unauthorized,

    [EnumMember(Value = "pipeline-error-cerebras-403-model-access-denied")]
    PipelineErrorCerebras403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-cerebras-429-exceeded-quota")]
    PipelineErrorCerebras429ExceededQuota,

    [EnumMember(Value = "pipeline-error-cerebras-500-server-error")]
    PipelineErrorCerebras500ServerError,

    [EnumMember(Value = "pipeline-error-cerebras-503-server-overloaded-error")]
    PipelineErrorCerebras503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-cerebras-llm-failed")]
    PipelineErrorCerebrasLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-cerebras-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-cerebras-401-unauthorized")]
    CallInProgressErrorVapifaultCerebras401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-cerebras-403-model-access-denied")]
    CallInProgressErrorVapifaultCerebras403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-cerebras-429-exceeded-quota")]
    CallInProgressErrorVapifaultCerebras429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-cerebras-500-server-error")]
    CallInProgressErrorProviderfaultCerebras500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-cerebras-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultCerebras503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-anthropic-400-bad-request-validation-failed")]
    PipelineErrorAnthropic400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-anthropic-401-unauthorized")]
    PipelineErrorAnthropic401Unauthorized,

    [EnumMember(Value = "pipeline-error-anthropic-403-model-access-denied")]
    PipelineErrorAnthropic403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-anthropic-429-exceeded-quota")]
    PipelineErrorAnthropic429ExceededQuota,

    [EnumMember(Value = "pipeline-error-anthropic-500-server-error")]
    PipelineErrorAnthropic500ServerError,

    [EnumMember(Value = "pipeline-error-anthropic-503-server-overloaded-error")]
    PipelineErrorAnthropic503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-anthropic-llm-failed")]
    PipelineErrorAnthropicLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-anthropic-llm-failed")]
    CallInProgressErrorProviderfaultAnthropicLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-anthropic-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-anthropic-401-unauthorized")]
    CallInProgressErrorVapifaultAnthropic401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-anthropic-403-model-access-denied")]
    CallInProgressErrorVapifaultAnthropic403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-anthropic-429-exceeded-quota")]
    CallInProgressErrorVapifaultAnthropic429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-anthropic-500-server-error")]
    CallInProgressErrorProviderfaultAnthropic500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-anthropic-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-anthropic-bedrock-400-bad-request-validation-failed")]
    PipelineErrorAnthropicBedrock400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-anthropic-bedrock-401-unauthorized")]
    PipelineErrorAnthropicBedrock401Unauthorized,

    [EnumMember(Value = "pipeline-error-anthropic-bedrock-403-model-access-denied")]
    PipelineErrorAnthropicBedrock403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-anthropic-bedrock-429-exceeded-quota")]
    PipelineErrorAnthropicBedrock429ExceededQuota,

    [EnumMember(Value = "pipeline-error-anthropic-bedrock-500-server-error")]
    PipelineErrorAnthropicBedrock500ServerError,

    [EnumMember(Value = "pipeline-error-anthropic-bedrock-503-server-overloaded-error")]
    PipelineErrorAnthropicBedrock503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-anthropic-bedrock-llm-failed")]
    PipelineErrorAnthropicBedrockLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-anthropic-bedrock-llm-failed")]
    CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-anthropic-bedrock-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-anthropic-bedrock-401-unauthorized")]
    CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-anthropic-bedrock-403-model-access-denied"
    )]
    CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-anthropic-bedrock-429-exceeded-quota")]
    CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-anthropic-bedrock-500-server-error")]
    CallInProgressErrorProviderfaultAnthropicBedrock500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-anthropic-bedrock-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-anthropic-vertex-400-bad-request-validation-failed")]
    PipelineErrorAnthropicVertex400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-anthropic-vertex-401-unauthorized")]
    PipelineErrorAnthropicVertex401Unauthorized,

    [EnumMember(Value = "pipeline-error-anthropic-vertex-403-model-access-denied")]
    PipelineErrorAnthropicVertex403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-anthropic-vertex-429-exceeded-quota")]
    PipelineErrorAnthropicVertex429ExceededQuota,

    [EnumMember(Value = "pipeline-error-anthropic-vertex-500-server-error")]
    PipelineErrorAnthropicVertex500ServerError,

    [EnumMember(Value = "pipeline-error-anthropic-vertex-503-server-overloaded-error")]
    PipelineErrorAnthropicVertex503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-anthropic-vertex-llm-failed")]
    PipelineErrorAnthropicVertexLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-anthropic-vertex-llm-failed")]
    CallInProgressErrorProviderfaultAnthropicVertexLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-anthropic-vertex-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-anthropic-vertex-401-unauthorized")]
    CallInProgressErrorVapifaultAnthropicVertex401Unauthorized,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-anthropic-vertex-403-model-access-denied"
    )]
    CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-anthropic-vertex-429-exceeded-quota")]
    CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-anthropic-vertex-500-server-error")]
    CallInProgressErrorProviderfaultAnthropicVertex500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-anthropic-vertex-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-together-ai-400-bad-request-validation-failed")]
    PipelineErrorTogetherAi400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-together-ai-401-unauthorized")]
    PipelineErrorTogetherAi401Unauthorized,

    [EnumMember(Value = "pipeline-error-together-ai-403-model-access-denied")]
    PipelineErrorTogetherAi403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-together-ai-429-exceeded-quota")]
    PipelineErrorTogetherAi429ExceededQuota,

    [EnumMember(Value = "pipeline-error-together-ai-500-server-error")]
    PipelineErrorTogetherAi500ServerError,

    [EnumMember(Value = "pipeline-error-together-ai-503-server-overloaded-error")]
    PipelineErrorTogetherAi503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-together-ai-llm-failed")]
    PipelineErrorTogetherAiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-together-ai-llm-failed")]
    CallInProgressErrorProviderfaultTogetherAiLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-together-ai-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-together-ai-401-unauthorized")]
    CallInProgressErrorVapifaultTogetherAi401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-together-ai-403-model-access-denied")]
    CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-together-ai-429-exceeded-quota")]
    CallInProgressErrorVapifaultTogetherAi429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-together-ai-500-server-error")]
    CallInProgressErrorProviderfaultTogetherAi500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-together-ai-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-anyscale-400-bad-request-validation-failed")]
    PipelineErrorAnyscale400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-anyscale-401-unauthorized")]
    PipelineErrorAnyscale401Unauthorized,

    [EnumMember(Value = "pipeline-error-anyscale-403-model-access-denied")]
    PipelineErrorAnyscale403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-anyscale-429-exceeded-quota")]
    PipelineErrorAnyscale429ExceededQuota,

    [EnumMember(Value = "pipeline-error-anyscale-500-server-error")]
    PipelineErrorAnyscale500ServerError,

    [EnumMember(Value = "pipeline-error-anyscale-503-server-overloaded-error")]
    PipelineErrorAnyscale503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-anyscale-llm-failed")]
    PipelineErrorAnyscaleLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-anyscale-llm-failed")]
    CallInProgressErrorProviderfaultAnyscaleLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-anyscale-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-anyscale-401-unauthorized")]
    CallInProgressErrorVapifaultAnyscale401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-anyscale-403-model-access-denied")]
    CallInProgressErrorVapifaultAnyscale403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-anyscale-429-exceeded-quota")]
    CallInProgressErrorVapifaultAnyscale429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-anyscale-500-server-error")]
    CallInProgressErrorProviderfaultAnyscale500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-anyscale-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-openrouter-400-bad-request-validation-failed")]
    PipelineErrorOpenrouter400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-openrouter-401-unauthorized")]
    PipelineErrorOpenrouter401Unauthorized,

    [EnumMember(Value = "pipeline-error-openrouter-403-model-access-denied")]
    PipelineErrorOpenrouter403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-openrouter-429-exceeded-quota")]
    PipelineErrorOpenrouter429ExceededQuota,

    [EnumMember(Value = "pipeline-error-openrouter-500-server-error")]
    PipelineErrorOpenrouter500ServerError,

    [EnumMember(Value = "pipeline-error-openrouter-503-server-overloaded-error")]
    PipelineErrorOpenrouter503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-openrouter-llm-failed")]
    PipelineErrorOpenrouterLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-openrouter-llm-failed")]
    CallInProgressErrorProviderfaultOpenrouterLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-openrouter-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-openrouter-401-unauthorized")]
    CallInProgressErrorVapifaultOpenrouter401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-openrouter-403-model-access-denied")]
    CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-openrouter-429-exceeded-quota")]
    CallInProgressErrorVapifaultOpenrouter429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-openrouter-500-server-error")]
    CallInProgressErrorProviderfaultOpenrouter500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-openrouter-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-perplexity-ai-400-bad-request-validation-failed")]
    PipelineErrorPerplexityAi400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-perplexity-ai-401-unauthorized")]
    PipelineErrorPerplexityAi401Unauthorized,

    [EnumMember(Value = "pipeline-error-perplexity-ai-403-model-access-denied")]
    PipelineErrorPerplexityAi403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-perplexity-ai-429-exceeded-quota")]
    PipelineErrorPerplexityAi429ExceededQuota,

    [EnumMember(Value = "pipeline-error-perplexity-ai-500-server-error")]
    PipelineErrorPerplexityAi500ServerError,

    [EnumMember(Value = "pipeline-error-perplexity-ai-503-server-overloaded-error")]
    PipelineErrorPerplexityAi503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-perplexity-ai-llm-failed")]
    PipelineErrorPerplexityAiLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-perplexity-ai-llm-failed")]
    CallInProgressErrorProviderfaultPerplexityAiLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-perplexity-ai-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-perplexity-ai-401-unauthorized")]
    CallInProgressErrorVapifaultPerplexityAi401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-perplexity-ai-403-model-access-denied")]
    CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-perplexity-ai-429-exceeded-quota")]
    CallInProgressErrorVapifaultPerplexityAi429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-perplexity-ai-500-server-error")]
    CallInProgressErrorProviderfaultPerplexityAi500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-perplexity-ai-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-deepinfra-400-bad-request-validation-failed")]
    PipelineErrorDeepinfra400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-deepinfra-401-unauthorized")]
    PipelineErrorDeepinfra401Unauthorized,

    [EnumMember(Value = "pipeline-error-deepinfra-403-model-access-denied")]
    PipelineErrorDeepinfra403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-deepinfra-429-exceeded-quota")]
    PipelineErrorDeepinfra429ExceededQuota,

    [EnumMember(Value = "pipeline-error-deepinfra-500-server-error")]
    PipelineErrorDeepinfra500ServerError,

    [EnumMember(Value = "pipeline-error-deepinfra-503-server-overloaded-error")]
    PipelineErrorDeepinfra503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-deepinfra-llm-failed")]
    PipelineErrorDeepinfraLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-deepinfra-llm-failed")]
    CallInProgressErrorProviderfaultDeepinfraLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-deepinfra-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-deepinfra-401-unauthorized")]
    CallInProgressErrorVapifaultDeepinfra401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-deepinfra-403-model-access-denied")]
    CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-deepinfra-429-exceeded-quota")]
    CallInProgressErrorVapifaultDeepinfra429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-deepinfra-500-server-error")]
    CallInProgressErrorProviderfaultDeepinfra500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-deepinfra-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-runpod-400-bad-request-validation-failed")]
    PipelineErrorRunpod400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-runpod-401-unauthorized")]
    PipelineErrorRunpod401Unauthorized,

    [EnumMember(Value = "pipeline-error-runpod-403-model-access-denied")]
    PipelineErrorRunpod403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-runpod-429-exceeded-quota")]
    PipelineErrorRunpod429ExceededQuota,

    [EnumMember(Value = "pipeline-error-runpod-500-server-error")]
    PipelineErrorRunpod500ServerError,

    [EnumMember(Value = "pipeline-error-runpod-503-server-overloaded-error")]
    PipelineErrorRunpod503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-runpod-llm-failed")]
    PipelineErrorRunpodLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-runpod-llm-failed")]
    CallInProgressErrorProviderfaultRunpodLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-runpod-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-runpod-401-unauthorized")]
    CallInProgressErrorVapifaultRunpod401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-runpod-403-model-access-denied")]
    CallInProgressErrorVapifaultRunpod403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-runpod-429-exceeded-quota")]
    CallInProgressErrorVapifaultRunpod429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-runpod-500-server-error")]
    CallInProgressErrorProviderfaultRunpod500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-runpod-503-server-overloaded-error")]
    CallInProgressErrorProviderfaultRunpod503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-custom-llm-400-bad-request-validation-failed")]
    PipelineErrorCustomLlm400BadRequestValidationFailed,

    [EnumMember(Value = "pipeline-error-custom-llm-401-unauthorized")]
    PipelineErrorCustomLlm401Unauthorized,

    [EnumMember(Value = "pipeline-error-custom-llm-403-model-access-denied")]
    PipelineErrorCustomLlm403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-custom-llm-429-exceeded-quota")]
    PipelineErrorCustomLlm429ExceededQuota,

    [EnumMember(Value = "pipeline-error-custom-llm-500-server-error")]
    PipelineErrorCustomLlm500ServerError,

    [EnumMember(Value = "pipeline-error-custom-llm-503-server-overloaded-error")]
    PipelineErrorCustomLlm503ServerOverloadedError,

    [EnumMember(Value = "pipeline-error-custom-llm-llm-failed")]
    PipelineErrorCustomLlmLlmFailed,

    [EnumMember(Value = "call.in-progress.error-providerfault-custom-llm-llm-failed")]
    CallInProgressErrorProviderfaultCustomLlmLlmFailed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-custom-llm-400-bad-request-validation-failed"
    )]
    CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-custom-llm-401-unauthorized")]
    CallInProgressErrorVapifaultCustomLlm401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-custom-llm-403-model-access-denied")]
    CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-vapifault-custom-llm-429-exceeded-quota")]
    CallInProgressErrorVapifaultCustomLlm429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-custom-llm-500-server-error")]
    CallInProgressErrorProviderfaultCustomLlm500ServerError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-custom-llm-503-server-overloaded-error"
    )]
    CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError,

    [EnumMember(Value = "call.in-progress.error-pipeline-ws-model-connection-failed")]
    CallInProgressErrorPipelineWsModelConnectionFailed,

    [EnumMember(Value = "pipeline-error-custom-voice-failed")]
    PipelineErrorCustomVoiceFailed,

    [EnumMember(Value = "pipeline-error-cartesia-socket-hang-up")]
    PipelineErrorCartesiaSocketHangUp,

    [EnumMember(Value = "pipeline-error-cartesia-requested-payment")]
    PipelineErrorCartesiaRequestedPayment,

    [EnumMember(Value = "pipeline-error-cartesia-500-server-error")]
    PipelineErrorCartesia500ServerError,

    [EnumMember(Value = "pipeline-error-cartesia-502-server-error")]
    PipelineErrorCartesia502ServerError,

    [EnumMember(Value = "pipeline-error-cartesia-503-server-error")]
    PipelineErrorCartesia503ServerError,

    [EnumMember(Value = "pipeline-error-cartesia-522-server-error")]
    PipelineErrorCartesia522ServerError,

    [EnumMember(Value = "call.in-progress.error-vapifault-cartesia-socket-hang-up")]
    CallInProgressErrorVapifaultCartesiaSocketHangUp,

    [EnumMember(Value = "call.in-progress.error-vapifault-cartesia-requested-payment")]
    CallInProgressErrorVapifaultCartesiaRequestedPayment,

    [EnumMember(Value = "call.in-progress.error-providerfault-cartesia-500-server-error")]
    CallInProgressErrorProviderfaultCartesia500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-cartesia-502-server-error")]
    CallInProgressErrorProviderfaultCartesia502ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-cartesia-503-server-error")]
    CallInProgressErrorProviderfaultCartesia503ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-cartesia-522-server-error")]
    CallInProgressErrorProviderfaultCartesia522ServerError,

    [EnumMember(Value = "pipeline-error-eleven-labs-voice-not-found")]
    PipelineErrorElevenLabsVoiceNotFound,

    [EnumMember(Value = "pipeline-error-eleven-labs-quota-exceeded")]
    PipelineErrorElevenLabsQuotaExceeded,

    [EnumMember(Value = "pipeline-error-eleven-labs-unauthorized-access")]
    PipelineErrorElevenLabsUnauthorizedAccess,

    [EnumMember(Value = "pipeline-error-eleven-labs-unauthorized-to-access-model")]
    PipelineErrorElevenLabsUnauthorizedToAccessModel,

    [EnumMember(Value = "pipeline-error-eleven-labs-professional-voices-only-for-creator-plus")]
    PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus,

    [EnumMember(Value = "pipeline-error-eleven-labs-blocked-free-plan-and-requested-upgrade")]
    PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade,

    [EnumMember(
        Value = "pipeline-error-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
    )]
    PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,

    [EnumMember(
        Value = "pipeline-error-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade"
    )]
    PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,

    [EnumMember(Value = "pipeline-error-eleven-labs-system-busy-and-requested-upgrade")]
    PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade,

    [EnumMember(Value = "pipeline-error-eleven-labs-voice-not-fine-tuned")]
    PipelineErrorElevenLabsVoiceNotFineTuned,

    [EnumMember(Value = "pipeline-error-eleven-labs-invalid-api-key")]
    PipelineErrorElevenLabsInvalidApiKey,

    [EnumMember(Value = "pipeline-error-eleven-labs-invalid-voice-samples")]
    PipelineErrorElevenLabsInvalidVoiceSamples,

    [EnumMember(Value = "pipeline-error-eleven-labs-voice-disabled-by-owner")]
    PipelineErrorElevenLabsVoiceDisabledByOwner,

    [EnumMember(Value = "pipeline-error-eleven-labs-vapi-voice-disabled-by-owner")]
    PipelineErrorElevenLabsVapiVoiceDisabledByOwner,

    [EnumMember(Value = "pipeline-error-eleven-labs-blocked-account-in-probation")]
    PipelineErrorElevenLabsBlockedAccountInProbation,

    [EnumMember(Value = "pipeline-error-eleven-labs-blocked-content-against-their-policy")]
    PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy,

    [EnumMember(Value = "pipeline-error-eleven-labs-missing-samples-for-voice-clone")]
    PipelineErrorElevenLabsMissingSamplesForVoiceClone,

    [EnumMember(Value = "pipeline-error-eleven-labs-voice-not-fine-tuned-and-cannot-be-used")]
    PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed,

    [EnumMember(Value = "pipeline-error-eleven-labs-voice-not-allowed-for-free-users")]
    PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers,

    [EnumMember(Value = "pipeline-error-eleven-labs-max-character-limit-exceeded")]
    PipelineErrorElevenLabsMaxCharacterLimitExceeded,

    [EnumMember(
        Value = "pipeline-error-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification"
    )]
    PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,

    [EnumMember(Value = "pipeline-error-eleven-labs-unsupported-model")]
    PipelineErrorElevenLabsUnsupportedModel,

    [EnumMember(Value = "pipeline-error-eleven-labs-500-server-error")]
    PipelineErrorElevenLabs500ServerError,

    [EnumMember(Value = "pipeline-error-eleven-labs-503-server-error")]
    PipelineErrorElevenLabs503ServerError,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-voice-not-found")]
    CallInProgressErrorVapifaultElevenLabsVoiceNotFound,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-quota-exceeded")]
    CallInProgressErrorVapifaultElevenLabsQuotaExceeded,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-unauthorized-access")]
    CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-unauthorized-to-access-model"
    )]
    CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-professional-voices-only-for-creator-plus"
    )]
    CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-blocked-free-plan-and-requested-upgrade"
    )]
    CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
    )]
    CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade"
    )]
    CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-system-busy-and-requested-upgrade"
    )]
    CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned")]
    CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-invalid-api-key")]
    CallInProgressErrorVapifaultElevenLabsInvalidApiKey,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-invalid-voice-samples")]
    CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-voice-disabled-by-owner")]
    CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-blocked-account-in-probation"
    )]
    CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-blocked-content-against-their-policy"
    )]
    CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-missing-samples-for-voice-clone"
    )]
    CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned-and-cannot-be-used"
    )]
    CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-voice-not-allowed-for-free-users"
    )]
    CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-max-character-limit-exceeded"
    )]
    CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification"
    )]
    CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,

    [EnumMember(Value = "call.in-progress.error-vapifault-eleven-labs-unsupported-model")]
    CallInProgressErrorVapifaultElevenLabsUnsupportedModel,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-eleven-labs-system-busy-and-requested-upgrade"
    )]
    CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
    )]
    CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,

    [EnumMember(Value = "call.in-progress.error-providerfault-eleven-labs-voice-disabled-by-owner")]
    CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-eleven-labs-vapi-voice-disabled-by-owner"
    )]
    CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner,

    [EnumMember(Value = "call.in-progress.error-providerfault-eleven-labs-500-server-error")]
    CallInProgressErrorProviderfaultElevenLabs500ServerError,

    [EnumMember(Value = "call.in-progress.error-providerfault-eleven-labs-503-server-error")]
    CallInProgressErrorProviderfaultElevenLabs503ServerError,

    [EnumMember(Value = "pipeline-error-playht-request-timed-out")]
    PipelineErrorPlayhtRequestTimedOut,

    [EnumMember(Value = "pipeline-error-playht-invalid-voice")]
    PipelineErrorPlayhtInvalidVoice,

    [EnumMember(Value = "pipeline-error-playht-unexpected-error")]
    PipelineErrorPlayhtUnexpectedError,

    [EnumMember(Value = "pipeline-error-playht-out-of-credits")]
    PipelineErrorPlayhtOutOfCredits,

    [EnumMember(Value = "pipeline-error-playht-invalid-emotion")]
    PipelineErrorPlayhtInvalidEmotion,

    [EnumMember(Value = "pipeline-error-playht-voice-must-be-a-valid-voice-manifest-uri")]
    PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri,

    [EnumMember(Value = "pipeline-error-playht-401-unauthorized")]
    PipelineErrorPlayht401Unauthorized,

    [EnumMember(Value = "pipeline-error-playht-403-forbidden-out-of-characters")]
    PipelineErrorPlayht403ForbiddenOutOfCharacters,

    [EnumMember(Value = "pipeline-error-playht-403-forbidden-api-access-not-available")]
    PipelineErrorPlayht403ForbiddenApiAccessNotAvailable,

    [EnumMember(Value = "pipeline-error-playht-429-exceeded-quota")]
    PipelineErrorPlayht429ExceededQuota,

    [EnumMember(Value = "pipeline-error-playht-502-gateway-error")]
    PipelineErrorPlayht502GatewayError,

    [EnumMember(Value = "pipeline-error-playht-504-gateway-error")]
    PipelineErrorPlayht504GatewayError,

    [EnumMember(Value = "call.in-progress.error-vapifault-playht-request-timed-out")]
    CallInProgressErrorVapifaultPlayhtRequestTimedOut,

    [EnumMember(Value = "call.in-progress.error-vapifault-playht-invalid-voice")]
    CallInProgressErrorVapifaultPlayhtInvalidVoice,

    [EnumMember(Value = "call.in-progress.error-vapifault-playht-unexpected-error")]
    CallInProgressErrorVapifaultPlayhtUnexpectedError,

    [EnumMember(Value = "call.in-progress.error-vapifault-playht-out-of-credits")]
    CallInProgressErrorVapifaultPlayhtOutOfCredits,

    [EnumMember(Value = "call.in-progress.error-vapifault-playht-invalid-emotion")]
    CallInProgressErrorVapifaultPlayhtInvalidEmotion,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-playht-voice-must-be-a-valid-voice-manifest-uri"
    )]
    CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri,

    [EnumMember(Value = "call.in-progress.error-vapifault-playht-401-unauthorized")]
    CallInProgressErrorVapifaultPlayht401Unauthorized,

    [EnumMember(Value = "call.in-progress.error-vapifault-playht-403-forbidden-out-of-characters")]
    CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-playht-403-forbidden-api-access-not-available"
    )]
    CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable,

    [EnumMember(Value = "call.in-progress.error-vapifault-playht-429-exceeded-quota")]
    CallInProgressErrorVapifaultPlayht429ExceededQuota,

    [EnumMember(Value = "call.in-progress.error-providerfault-playht-502-gateway-error")]
    CallInProgressErrorProviderfaultPlayht502GatewayError,

    [EnumMember(Value = "call.in-progress.error-providerfault-playht-504-gateway-error")]
    CallInProgressErrorProviderfaultPlayht504GatewayError,

    [EnumMember(Value = "pipeline-error-custom-transcriber-failed")]
    PipelineErrorCustomTranscriberFailed,

    [EnumMember(Value = "call.in-progress.error-vapifault-custom-transcriber-failed")]
    CallInProgressErrorVapifaultCustomTranscriberFailed,

    [EnumMember(
        Value = "pipeline-error-deepgram-returning-400-no-such-model-language-tier-combination"
    )]
    PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination,

    [EnumMember(Value = "pipeline-error-deepgram-returning-401-invalid-credentials")]
    PipelineErrorDeepgramReturning401InvalidCredentials,

    [EnumMember(Value = "pipeline-error-deepgram-returning-403-model-access-denied")]
    PipelineErrorDeepgramReturning403ModelAccessDenied,

    [EnumMember(Value = "pipeline-error-deepgram-returning-404-not-found")]
    PipelineErrorDeepgramReturning404NotFound,

    [EnumMember(Value = "pipeline-error-deepgram-returning-500-invalid-json")]
    PipelineErrorDeepgramReturning500InvalidJson,

    [EnumMember(Value = "pipeline-error-deepgram-returning-502-network-error")]
    PipelineErrorDeepgramReturning502NetworkError,

    [EnumMember(Value = "pipeline-error-deepgram-returning-502-bad-gateway-ehostunreach")]
    PipelineErrorDeepgramReturning502BadGatewayEhostunreach,

    [EnumMember(Value = "pipeline-error-deepgram-returning-econnreset")]
    PipelineErrorDeepgramReturningEconnreset,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-deepgram-returning-400-no-such-model-language-tier-combination"
    )]
    CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-deepgram-returning-401-invalid-credentials"
    )]
    CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials,

    [EnumMember(Value = "call.in-progress.error-vapifault-deepgram-returning-404-not-found")]
    CallInProgressErrorVapifaultDeepgramReturning404NotFound,

    [EnumMember(
        Value = "call.in-progress.error-vapifault-deepgram-returning-403-model-access-denied"
    )]
    CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied,

    [EnumMember(Value = "call.in-progress.error-providerfault-deepgram-returning-500-invalid-json")]
    CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-deepgram-returning-502-network-error"
    )]
    CallInProgressErrorProviderfaultDeepgramReturning502NetworkError,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-deepgram-returning-502-bad-gateway-ehostunreach"
    )]
    CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach,

    [EnumMember(Value = "call.in-progress.error-warm-transfer-max-duration")]
    CallInProgressErrorWarmTransferMaxDuration,

    [EnumMember(Value = "call.in-progress.error-warm-transfer-assistant-cancelled")]
    CallInProgressErrorWarmTransferAssistantCancelled,

    [EnumMember(Value = "call.in-progress.error-warm-transfer-silence-timeout")]
    CallInProgressErrorWarmTransferSilenceTimeout,

    [EnumMember(Value = "call.in-progress.error-warm-transfer-microphone-timeout")]
    CallInProgressErrorWarmTransferMicrophoneTimeout,

    [EnumMember(Value = "assistant-ended-call")]
    AssistantEndedCall,

    [EnumMember(Value = "assistant-said-end-call-phrase")]
    AssistantSaidEndCallPhrase,

    [EnumMember(Value = "assistant-ended-call-with-hangup-task")]
    AssistantEndedCallWithHangupTask,

    [EnumMember(Value = "assistant-ended-call-after-message-spoken")]
    AssistantEndedCallAfterMessageSpoken,

    [EnumMember(Value = "assistant-forwarded-call")]
    AssistantForwardedCall,

    [EnumMember(Value = "assistant-join-timed-out")]
    AssistantJoinTimedOut,

    [EnumMember(Value = "call.in-progress.error-assistant-did-not-receive-customer-audio")]
    CallInProgressErrorAssistantDidNotReceiveCustomerAudio,

    [EnumMember(Value = "call.in-progress.error-transfer-failed")]
    CallInProgressErrorTransferFailed,

    [EnumMember(Value = "customer-busy")]
    CustomerBusy,

    [EnumMember(Value = "customer-ended-call")]
    CustomerEndedCall,

    [EnumMember(Value = "customer-ended-call-before-warm-transfer")]
    CustomerEndedCallBeforeWarmTransfer,

    [EnumMember(Value = "customer-ended-call-after-warm-transfer-attempt")]
    CustomerEndedCallAfterWarmTransferAttempt,

    [EnumMember(Value = "customer-ended-call-during-transfer")]
    CustomerEndedCallDuringTransfer,

    [EnumMember(Value = "customer-did-not-answer")]
    CustomerDidNotAnswer,

    [EnumMember(Value = "customer-did-not-give-microphone-permission")]
    CustomerDidNotGiveMicrophonePermission,

    [EnumMember(Value = "exceeded-max-duration")]
    ExceededMaxDuration,

    [EnumMember(Value = "manually-canceled")]
    ManuallyCanceled,

    [EnumMember(Value = "phone-call-provider-closed-websocket")]
    PhoneCallProviderClosedWebsocket,

    [EnumMember(Value = "call.forwarding.operator-busy")]
    CallForwardingOperatorBusy,

    [EnumMember(Value = "call.forwarding.no-answer")]
    CallForwardingNoAnswer,

    [EnumMember(Value = "silence-timed-out")]
    SilenceTimedOut,

    [EnumMember(Value = "call.in-progress.error-providerfault-outbound-sip-403-forbidden")]
    CallInProgressErrorProviderfaultOutboundSip403Forbidden,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-outbound-sip-407-proxy-authentication-required"
    )]
    CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired,

    [EnumMember(Value = "call.in-progress.error-providerfault-outbound-sip-408-request-timeout")]
    CallInProgressErrorProviderfaultOutboundSip408RequestTimeout,

    [EnumMember(
        Value = "call.in-progress.error-providerfault-outbound-sip-480-temporarily-unavailable"
    )]
    CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable,

    [EnumMember(Value = "sip-outbound-unallocated-number")]
    SipOutboundUnallocatedNumber,

    [EnumMember(Value = "sip-outbound-carrier-released-call")]
    SipOutboundCarrierReleasedCall,

    [EnumMember(Value = "call.ringing.hook-executed-say")]
    CallRingingHookExecutedSay,

    [EnumMember(Value = "call.ringing.hook-executed-transfer")]
    CallRingingHookExecutedTransfer,

    [EnumMember(Value = "call.ending.hook-executed-say")]
    CallEndingHookExecutedSay,

    [EnumMember(Value = "call.ending.hook-executed-transfer")]
    CallEndingHookExecutedTransfer,

    [EnumMember(Value = "call.ringing.sip-inbound-caller-hungup-before-call-connect")]
    CallRingingSipInboundCallerHungupBeforeCallConnect,

    [EnumMember(Value = "twilio-failed-to-connect-call")]
    TwilioFailedToConnectCall,

    [EnumMember(Value = "twilio-reported-customer-misdialed")]
    TwilioReportedCustomerMisdialed,

    [EnumMember(Value = "vonage-rejected")]
    VonageRejected,

    [EnumMember(Value = "voicemail")]
    Voicemail,

    [EnumMember(Value = "call-deleted")]
    CallDeleted,
}

internal class ServerMessageEndOfCallReportEndedReasonSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ServerMessageEndOfCallReportEndedReason>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ServerMessageEndOfCallReportEndedReason
    > _stringToEnum = new()
    {
        {
            "call.in-progress.error-vapifault-guardrail-evaluation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGuardrailEvaluationFailed
        },
        {
            "call.in-progress.error-vapifault-guardrail-playback-timeout",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGuardrailPlaybackTimeout
        },
        {
            "call.in-progress.guardrail-blocked",
            ServerMessageEndOfCallReportEndedReason.CallInProgressGuardrailBlocked
        },
        {
            "call.in-progress.error-vapifault-call-start-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCallStartFailed
        },
        {
            "call.in-progress.error-vapifault-assistant-handoff-start-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssistantHandoffStartFailed
        },
        {
            "call-start-error-neither-assistant-nor-server-set",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorNeitherAssistantNorServerSet
        },
        {
            "assistant-request-failed",
            ServerMessageEndOfCallReportEndedReason.AssistantRequestFailed
        },
        {
            "assistant-request-returned-error",
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedError
        },
        {
            "assistant-request-returned-unspeakable-error",
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedUnspeakableError
        },
        {
            "assistant-request-returned-invalid-assistant",
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedInvalidAssistant
        },
        {
            "assistant-request-returned-no-assistant",
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedNoAssistant
        },
        {
            "assistant-request-returned-forwarding-phone-number",
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedForwardingPhoneNumber
        },
        { "scheduled-call-deleted", ServerMessageEndOfCallReportEndedReason.ScheduledCallDeleted },
        {
            "call.start.error-vapifault-get-org",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapifaultGetOrg
        },
        {
            "call.start.error-vapifault-get-subscription",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapifaultGetSubscription
        },
        {
            "call.start.error-get-assistant",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetAssistant
        },
        {
            "call.start.error-get-phone-number",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetPhoneNumber
        },
        {
            "call.start.error-get-customer",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetCustomer
        },
        {
            "call.start.error-get-resources-validation",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetResourcesValidation
        },
        {
            "call.start.error-vapi-number-international",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapiNumberInternational
        },
        {
            "call.start.error-vapi-number-outbound-daily-limit",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapiNumberOutboundDailyLimit
        },
        {
            "call.start.error-get-transport",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetTransport
        },
        {
            "call.start.error-twilio-credential-rejected",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorTwilioCredentialRejected
        },
        {
            "call.start.error-subscription-wallet-does-not-exist",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionWalletDoesNotExist
        },
        {
            "call.start.error-fraud-check-failed",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorFraudCheckFailed
        },
        {
            "call.start.error-subscription-frozen",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionFrozen
        },
        {
            "call.start.error-subscription-insufficient-credits",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionInsufficientCredits
        },
        {
            "call.start.error-subscription-upgrade-failed",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionUpgradeFailed
        },
        {
            "call.start.error-subscription-concurrency-limit-reached",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionConcurrencyLimitReached
        },
        {
            "call.start.error-enterprise-feature-not-available-recording-consent",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent
        },
        {
            "call.start.assistant-version-error-validation",
            ServerMessageEndOfCallReportEndedReason.CallStartAssistantVersionErrorValidation
        },
        {
            "call.start.squad-version-error-validation",
            ServerMessageEndOfCallReportEndedReason.CallStartSquadVersionErrorValidation
        },
        { "assistant-not-valid", ServerMessageEndOfCallReportEndedReason.AssistantNotValid },
        {
            "call.start.error-vapifault-database-error",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapifaultDatabaseError
        },
        { "assistant-not-found", ServerMessageEndOfCallReportEndedReason.AssistantNotFound },
        {
            "call.in-progress.error-vapifault-vapi-transcriber-retired-model",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapiTranscriberRetiredModel
        },
        {
            "pipeline-error-assembly-ai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiVoiceFailed
        },
        {
            "pipeline-error-openai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenaiVoiceFailed
        },
        {
            "pipeline-error-cartesia-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaVoiceFailed
        },
        {
            "pipeline-error-cartesia-voice-invalid-config",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaVoiceInvalidConfig
        },
        {
            "pipeline-error-deepgram-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramVoiceFailed
        },
        {
            "pipeline-error-deepgram-voice-invalid-config",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramVoiceInvalidConfig
        },
        {
            "pipeline-error-eleven-labs-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceFailed
        },
        {
            "pipeline-error-playht-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtVoiceFailed
        },
        {
            "pipeline-error-lmnt-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorLmntVoiceFailed
        },
        {
            "pipeline-error-azure-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureVoiceFailed
        },
        {
            "pipeline-error-rime-ai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRimeAiVoiceFailed
        },
        {
            "pipeline-error-smallest-ai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSmallestAiVoiceFailed
        },
        {
            "pipeline-error-vapi-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapiVoiceFailed
        },
        {
            "pipeline-error-neuphonic-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorNeuphonicVoiceFailed
        },
        {
            "pipeline-error-hume-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorHumeVoiceFailed
        },
        {
            "pipeline-error-sesame-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSesameVoiceFailed
        },
        {
            "pipeline-error-inworld-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInworldVoiceFailed
        },
        {
            "pipeline-error-minimax-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimaxVoiceFailed
        },
        {
            "pipeline-error-wellsaid-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorWellsaidVoiceFailed
        },
        {
            "pipeline-error-xai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiVoiceFailed
        },
        {
            "pipeline-error-microsoft-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMicrosoftVoiceFailed
        },
        {
            "pipeline-error-microsoft-voice-request-canceled",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMicrosoftVoiceRequestCanceled
        },
        {
            "pipeline-error-tavus-video-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTavusVideoFailed
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-openai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenaiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-cartesia-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-cartesia-voice-invalid-config",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaVoiceInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-deepgram-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-deepgram-voice-invalid-config",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramVoiceInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-playht-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-lmnt-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultLmntVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-azure-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-rime-ai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRimeAiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-smallest-ai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSmallestAiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-neuphonic-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultNeuphonicVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-hume-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultHumeVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-sesame-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSesameVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-inworld-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInworldVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-minimax-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimaxVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-wellsaid-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultWellsaidVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-xai-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-microsoft-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMicrosoftVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-tavus-video-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTavusVideoFailed
        },
        {
            "pipeline-error-vapi-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapiLlmFailed
        },
        {
            "pipeline-error-vapi-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi400BadRequestValidationFailed
        },
        {
            "pipeline-error-vapi-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi401Unauthorized
        },
        {
            "pipeline-error-vapi-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi403ModelAccessDenied
        },
        {
            "pipeline-error-vapi-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi429ExceededQuota
        },
        {
            "pipeline-error-vapi-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi500ServerError
        },
        {
            "pipeline-error-vapi-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi503ServerOverloadedError
        },
        {
            "call.in-progress.error-providerfault-vapi-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-vapi-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-vapi-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-vapi-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapi500ServerError
        },
        {
            "call.in-progress.error-providerfault-vapi-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapi503ServerOverloadedError
        },
        {
            "pipeline-error-vapi-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapiTranscriberFailed
        },
        {
            "call.in-progress.error-providerfault-vapi-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapiTranscriberFailed
        },
        {
            "call.in-progress.error-providerfault-vapi-voice-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapiVoiceFailed
        },
        {
            "pipeline-error-deepgram-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramTranscriberFailed
        },
        {
            "pipeline-error-deepgram-transcriber-api-key-missing",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramTranscriberApiKeyMissing
        },
        {
            "pipeline-error-deepgram-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-deepgram-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-deepgram-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramTranscriberInvalidConfig
        },
        {
            "pipeline-error-gladia-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGladiaTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-gladia-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGladiaTranscriberFailed
        },
        {
            "pipeline-error-speechmatics-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSpeechmaticsTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-speechmatics-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed
        },
        {
            "pipeline-error-assembly-ai-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiTranscriberFailed
        },
        {
            "pipeline-error-assembly-ai-returning-400-insufficent-funds",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning400InsufficentFunds
        },
        {
            "pipeline-error-assembly-ai-returning-400-paid-only-feature",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning400PaidOnlyFeature
        },
        {
            "pipeline-error-assembly-ai-returning-401-invalid-credentials",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning401InvalidCredentials
        },
        {
            "pipeline-error-assembly-ai-returning-500-invalid-schema",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning500InvalidSchema
        },
        {
            "pipeline-error-assembly-ai-returning-500-word-boost-parsing-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning500WordBoostParsingFailed
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-400-insufficent-funds",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-400-paid-only-feature",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-401-invalid-credentials",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-500-invalid-schema",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-500-word-boost-parsing-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed
        },
        {
            "pipeline-error-talkscriber-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTalkscriberTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-talkscriber-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTalkscriberTranscriberFailed
        },
        {
            "pipeline-error-azure-speech-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureSpeechTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-azure-speech-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureSpeechTranscriberFailed
        },
        {
            "pipeline-error-eleven-labs-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsTranscriberFailed
        },
        {
            "pipeline-error-google-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogleTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-google-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogleTranscriberFailed
        },
        {
            "pipeline-error-openai-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenaiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-openai-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenaiTranscriberFailed
        },
        {
            "pipeline-error-soniox-transcriber-auth-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberAuthFailed
        },
        {
            "pipeline-error-soniox-transcriber-rate-limited",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberRateLimited
        },
        {
            "pipeline-error-soniox-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberInvalidConfig
        },
        {
            "pipeline-error-soniox-transcriber-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberServerError
        },
        {
            "pipeline-error-soniox-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-auth-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberAuthFailed
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-rate-limited",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberRateLimited
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberServerError
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberFailed
        },
        {
            "pipeline-error-xai-transcriber-auth-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberAuthFailed
        },
        {
            "pipeline-error-xai-transcriber-rate-limited",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberRateLimited
        },
        {
            "pipeline-error-xai-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberInvalidConfig
        },
        {
            "pipeline-error-xai-transcriber-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberServerError
        },
        {
            "pipeline-error-xai-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-auth-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberAuthFailed
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-rate-limited",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberRateLimited
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberServerError
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberFailed
        },
        {
            "pipeline-error-reson8-transcriber-auth-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberAuthFailed
        },
        {
            "pipeline-error-reson8-transcriber-rate-limited",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberRateLimited
        },
        {
            "pipeline-error-reson8-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberInvalidConfig
        },
        {
            "pipeline-error-reson8-transcriber-closed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberClosed
        },
        {
            "pipeline-error-reson8-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-auth-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberAuthFailed
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-rate-limited",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberRateLimited
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-closed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberClosed
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberFailed
        },
        {
            "pipeline-error-cartesia-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaTranscriberFailed
        },
        {
            "pipeline-error-cartesia-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-cartesia-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-cartesia-transcriber-invalid-config",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-pipeline-no-available-llm-model",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorPipelineNoAvailableLlmModel
        },
        { "worker-shutdown", ServerMessageEndOfCallReportEndedReason.WorkerShutdown },
        { "vonage-disconnected", ServerMessageEndOfCallReportEndedReason.VonageDisconnected },
        {
            "vonage-failed-to-connect-call",
            ServerMessageEndOfCallReportEndedReason.VonageFailedToConnectCall
        },
        { "vonage-completed", ServerMessageEndOfCallReportEndedReason.VonageCompleted },
        {
            "phone-call-provider-bypass-enabled-but-no-call-received",
            ServerMessageEndOfCallReportEndedReason.PhoneCallProviderBypassEnabledButNoCallReceived
        },
        {
            "call.in-progress.error-providerfault-transport-never-connected",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultTransportNeverConnected
        },
        {
            "call.start.error-vapifault-worker-not-available",
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapifaultWorkerNotAvailable
        },
        {
            "call.in-progress.error-vapifault-worker-not-available",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultWorkerNotAvailable
        },
        {
            "call.in-progress.error-vapifault-transport-never-connected",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTransportNeverConnected
        },
        {
            "call.in-progress.error-vapifault-transport-connected-but-call-not-active",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTransportConnectedButCallNotActive
        },
        {
            "call.in-progress.error-vapifault-call-started-but-connection-to-transport-missing",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing
        },
        {
            "call.in-progress.error-vapifault-worker-died",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultWorkerDied
        },
        {
            "call.in-progress.twilio-completed-call",
            ServerMessageEndOfCallReportEndedReason.CallInProgressTwilioCompletedCall
        },
        {
            "call.in-progress.sip-completed-call",
            ServerMessageEndOfCallReportEndedReason.CallInProgressSipCompletedCall
        },
        {
            "call.in-progress.error-sip-inbound-call-failed-to-connect",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorSipInboundCallFailedToConnect
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-503-service-unavailable",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable
        },
        {
            "call.in-progress.error-sip-outbound-call-failed-to-connect",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorSipOutboundCallFailedToConnect
        },
        {
            "call.ringing.error-sip-inbound-call-failed-to-connect",
            ServerMessageEndOfCallReportEndedReason.CallRingingErrorSipInboundCallFailedToConnect
        },
        {
            "call.in-progress.error-providerfault-openai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenaiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-azure-openai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAzureOpenaiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-groq-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGroqLlmFailed
        },
        {
            "call.in-progress.error-providerfault-google-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGoogleLlmFailed
        },
        {
            "call.in-progress.error-providerfault-xai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultXaiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-rime-ai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultRimeAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-mistral-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMistralLlmFailed
        },
        {
            "call.in-progress.error-providerfault-minimax-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMinimaxLlmFailed
        },
        {
            "call.in-progress.error-providerfault-inflection-ai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultInflectionAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-cerebras-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCerebrasLlmFailed
        },
        {
            "call.in-progress.error-providerfault-deep-seek-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepSeekLlmFailed
        },
        {
            "call.in-progress.error-providerfault-baseten-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultBasetenLlmFailed
        },
        {
            "call.in-progress.error-vapifault-chat-pipeline-failed-to-start",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultChatPipelineFailedToStart
        },
        {
            "call.in-progress.error-configfault-model-unsupported-in-squad",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorConfigfaultModelUnsupportedInSquad
        },
        {
            "call.in-progress.error-configfault-transport-unsupported-for-model",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorConfigfaultTransportUnsupportedForModel
        },
        {
            "pipeline-error-openai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai400BadRequestValidationFailed
        },
        {
            "pipeline-error-openai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai401Unauthorized
        },
        {
            "pipeline-error-openai-401-incorrect-api-key",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai401IncorrectApiKey
        },
        {
            "pipeline-error-openai-401-account-not-in-organization",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai401AccountNotInOrganization
        },
        {
            "pipeline-error-openai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai403ModelAccessDenied
        },
        {
            "pipeline-error-openai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai429ExceededQuota
        },
        {
            "pipeline-error-openai-429-rate-limit-reached",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai429RateLimitReached
        },
        {
            "pipeline-error-openai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai500ServerError
        },
        {
            "pipeline-error-openai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-openai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenaiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-openai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-openai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-openai-401-incorrect-api-key",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai401IncorrectApiKey
        },
        {
            "call.in-progress.error-vapifault-openai-401-account-not-in-organization",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai401AccountNotInOrganization
        },
        {
            "call.in-progress.error-vapifault-openai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-openai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai429ExceededQuota
        },
        {
            "call.in-progress.error-vapifault-openai-429-rate-limit-reached",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai429RateLimitReached
        },
        {
            "call.in-progress.error-providerfault-openai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenai500ServerError
        },
        {
            "call.in-progress.error-providerfault-openai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-azure-openai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai400BadRequestValidationFailed
        },
        {
            "pipeline-error-azure-openai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai401Unauthorized
        },
        {
            "pipeline-error-azure-openai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai403ModelAccessDenied
        },
        {
            "pipeline-error-azure-openai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai429ExceededQuota
        },
        {
            "pipeline-error-azure-openai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai500ServerError
        },
        {
            "pipeline-error-azure-openai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-azure-openai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenaiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-azure-openai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-azure-openai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureOpenai401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-azure-openai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-azure-openai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureOpenai429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-azure-openai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAzureOpenai500ServerError
        },
        {
            "call.in-progress.error-providerfault-azure-openai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-google-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle400BadRequestValidationFailed
        },
        {
            "pipeline-error-google-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle401Unauthorized
        },
        {
            "pipeline-error-google-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle403ModelAccessDenied
        },
        {
            "pipeline-error-google-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle429ExceededQuota
        },
        {
            "pipeline-error-google-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle500ServerError
        },
        {
            "pipeline-error-google-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle503ServerOverloadedError
        },
        {
            "pipeline-error-google-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogleLlmFailed
        },
        {
            "pipeline-error-rime-ai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRimeAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-google-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-google-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogle401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-google-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogle403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-google-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogle429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-google-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGoogle500ServerError
        },
        {
            "call.in-progress.error-providerfault-google-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGoogle503ServerOverloadedError
        },
        {
            "call.in-progress.error-vapifault-phonic-not-available",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPhonicNotAvailable
        },
        {
            "call.in-progress.error-providerfault-phonic-realtime-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPhonicRealtimeFailed
        },
        {
            "pipeline-error-xai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai400BadRequestValidationFailed
        },
        {
            "pipeline-error-xai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai401Unauthorized
        },
        {
            "pipeline-error-xai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai403ModelAccessDenied
        },
        {
            "pipeline-error-xai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai429ExceededQuota
        },
        {
            "pipeline-error-xai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai500ServerError
        },
        {
            "pipeline-error-xai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai503ServerOverloadedError
        },
        {
            "pipeline-error-xai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-xai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXai400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-xai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXai401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-xai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXai403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-xai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXai429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-xai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultXai500ServerError
        },
        {
            "call.in-progress.error-providerfault-xai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultXai503ServerOverloadedError
        },
        {
            "pipeline-error-baseten-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten400BadRequestValidationFailed
        },
        {
            "pipeline-error-baseten-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten401Unauthorized
        },
        {
            "pipeline-error-baseten-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten403ModelAccessDenied
        },
        {
            "pipeline-error-baseten-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten429ExceededQuota
        },
        {
            "pipeline-error-baseten-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten500ServerError
        },
        {
            "pipeline-error-baseten-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten503ServerOverloadedError
        },
        {
            "pipeline-error-baseten-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBasetenLlmFailed
        },
        {
            "call.in-progress.error-vapifault-baseten-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-baseten-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultBaseten401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-baseten-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultBaseten403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-baseten-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultBaseten429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-baseten-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultBaseten500ServerError
        },
        {
            "call.in-progress.error-providerfault-baseten-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultBaseten503ServerOverloadedError
        },
        {
            "pipeline-error-mistral-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral400BadRequestValidationFailed
        },
        {
            "pipeline-error-mistral-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral401Unauthorized
        },
        {
            "pipeline-error-mistral-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral403ModelAccessDenied
        },
        {
            "pipeline-error-mistral-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral429ExceededQuota
        },
        {
            "pipeline-error-mistral-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral500ServerError
        },
        {
            "pipeline-error-mistral-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral503ServerOverloadedError
        },
        {
            "pipeline-error-mistral-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistralLlmFailed
        },
        {
            "call.in-progress.error-vapifault-mistral-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMistral400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-mistral-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMistral401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-mistral-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMistral403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-mistral-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMistral429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-mistral-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMistral500ServerError
        },
        {
            "call.in-progress.error-providerfault-mistral-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMistral503ServerOverloadedError
        },
        {
            "pipeline-error-minimax-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax400BadRequestValidationFailed
        },
        {
            "pipeline-error-minimax-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax401Unauthorized
        },
        {
            "pipeline-error-minimax-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax403ModelAccessDenied
        },
        {
            "pipeline-error-minimax-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax429ExceededQuota
        },
        {
            "pipeline-error-minimax-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax500ServerError
        },
        {
            "pipeline-error-minimax-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax503ServerOverloadedError
        },
        {
            "pipeline-error-minimax-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimaxLlmFailed
        },
        {
            "call.in-progress.error-vapifault-minimax-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-minimax-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimax401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-minimax-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimax403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-minimax-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimax429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-minimax-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMinimax500ServerError
        },
        {
            "call.in-progress.error-providerfault-minimax-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMinimax503ServerOverloadedError
        },
        {
            "pipeline-error-inflection-ai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi400BadRequestValidationFailed
        },
        {
            "pipeline-error-inflection-ai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi401Unauthorized
        },
        {
            "pipeline-error-inflection-ai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi403ModelAccessDenied
        },
        {
            "pipeline-error-inflection-ai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi429ExceededQuota
        },
        {
            "pipeline-error-inflection-ai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi500ServerError
        },
        {
            "pipeline-error-inflection-ai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi503ServerOverloadedError
        },
        {
            "pipeline-error-inflection-ai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInflectionAi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInflectionAi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-inflection-ai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultInflectionAi500ServerError
        },
        {
            "call.in-progress.error-providerfault-inflection-ai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError
        },
        {
            "pipeline-error-deep-seek-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek400BadRequestValidationFailed
        },
        {
            "pipeline-error-deep-seek-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek401Unauthorized
        },
        {
            "pipeline-error-deep-seek-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek403ModelAccessDenied
        },
        {
            "pipeline-error-deep-seek-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek429ExceededQuota
        },
        {
            "pipeline-error-deep-seek-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek500ServerError
        },
        {
            "pipeline-error-deep-seek-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek503ServerOverloadedError
        },
        {
            "pipeline-error-deep-seek-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeekLlmFailed
        },
        {
            "call.in-progress.error-vapifault-deep-seek-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-deep-seek-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepSeek401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-deep-seek-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-deep-seek-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepSeek429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-deep-seek-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepSeek500ServerError
        },
        {
            "call.in-progress.error-providerfault-deep-seek-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError
        },
        {
            "pipeline-error-groq-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq400BadRequestValidationFailed
        },
        {
            "pipeline-error-groq-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq401Unauthorized
        },
        {
            "pipeline-error-groq-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq403ModelAccessDenied
        },
        {
            "pipeline-error-groq-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq429ExceededQuota
        },
        {
            "pipeline-error-groq-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq500ServerError
        },
        {
            "pipeline-error-groq-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq503ServerOverloadedError
        },
        {
            "pipeline-error-groq-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroqLlmFailed
        },
        {
            "call.in-progress.error-vapifault-groq-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGroq400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-groq-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGroq401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-groq-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGroq403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-groq-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGroq429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-groq-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGroq500ServerError
        },
        {
            "call.in-progress.error-providerfault-groq-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGroq503ServerOverloadedError
        },
        {
            "pipeline-error-cerebras-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras400BadRequestValidationFailed
        },
        {
            "pipeline-error-cerebras-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras401Unauthorized
        },
        {
            "pipeline-error-cerebras-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras403ModelAccessDenied
        },
        {
            "pipeline-error-cerebras-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras429ExceededQuota
        },
        {
            "pipeline-error-cerebras-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras500ServerError
        },
        {
            "pipeline-error-cerebras-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras503ServerOverloadedError
        },
        {
            "pipeline-error-cerebras-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebrasLlmFailed
        },
        {
            "call.in-progress.error-vapifault-cerebras-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-cerebras-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCerebras401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-cerebras-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCerebras403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-cerebras-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCerebras429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-cerebras-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCerebras500ServerError
        },
        {
            "call.in-progress.error-providerfault-cerebras-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCerebras503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic400BadRequestValidationFailed
        },
        {
            "pipeline-error-anthropic-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic401Unauthorized
        },
        {
            "pipeline-error-anthropic-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic403ModelAccessDenied
        },
        {
            "pipeline-error-anthropic-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic429ExceededQuota
        },
        {
            "pipeline-error-anthropic-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic500ServerError
        },
        {
            "pipeline-error-anthropic-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anthropic-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropic401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anthropic-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropic403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anthropic-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropic429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anthropic-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropic500ServerError
        },
        {
            "call.in-progress.error-providerfault-anthropic-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-bedrock-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock400BadRequestValidationFailed
        },
        {
            "pipeline-error-anthropic-bedrock-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock401Unauthorized
        },
        {
            "pipeline-error-anthropic-bedrock-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock403ModelAccessDenied
        },
        {
            "pipeline-error-anthropic-bedrock-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock429ExceededQuota
        },
        {
            "pipeline-error-anthropic-bedrock-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock500ServerError
        },
        {
            "pipeline-error-anthropic-bedrock-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-bedrock-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrockLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anthropic-bedrock-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anthropic-bedrock-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicBedrock500ServerError
        },
        {
            "call.in-progress.error-providerfault-anthropic-bedrock-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-vertex-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex400BadRequestValidationFailed
        },
        {
            "pipeline-error-anthropic-vertex-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex401Unauthorized
        },
        {
            "pipeline-error-anthropic-vertex-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex403ModelAccessDenied
        },
        {
            "pipeline-error-anthropic-vertex-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex429ExceededQuota
        },
        {
            "pipeline-error-anthropic-vertex-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex500ServerError
        },
        {
            "pipeline-error-anthropic-vertex-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-vertex-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertexLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anthropic-vertex-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicVertexLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicVertex401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anthropic-vertex-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicVertex500ServerError
        },
        {
            "call.in-progress.error-providerfault-anthropic-vertex-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError
        },
        {
            "pipeline-error-together-ai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi400BadRequestValidationFailed
        },
        {
            "pipeline-error-together-ai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi401Unauthorized
        },
        {
            "pipeline-error-together-ai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi403ModelAccessDenied
        },
        {
            "pipeline-error-together-ai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi429ExceededQuota
        },
        {
            "pipeline-error-together-ai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi500ServerError
        },
        {
            "pipeline-error-together-ai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi503ServerOverloadedError
        },
        {
            "pipeline-error-together-ai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-together-ai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultTogetherAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-together-ai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-together-ai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTogetherAi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-together-ai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-together-ai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTogetherAi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-together-ai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultTogetherAi500ServerError
        },
        {
            "call.in-progress.error-providerfault-together-ai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError
        },
        {
            "pipeline-error-anyscale-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale400BadRequestValidationFailed
        },
        {
            "pipeline-error-anyscale-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale401Unauthorized
        },
        {
            "pipeline-error-anyscale-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale403ModelAccessDenied
        },
        {
            "pipeline-error-anyscale-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale429ExceededQuota
        },
        {
            "pipeline-error-anyscale-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale500ServerError
        },
        {
            "pipeline-error-anyscale-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale503ServerOverloadedError
        },
        {
            "pipeline-error-anyscale-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscaleLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anyscale-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnyscaleLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anyscale-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anyscale-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnyscale401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anyscale-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnyscale403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anyscale-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnyscale429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anyscale-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnyscale500ServerError
        },
        {
            "call.in-progress.error-providerfault-anyscale-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError
        },
        {
            "pipeline-error-openrouter-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter400BadRequestValidationFailed
        },
        {
            "pipeline-error-openrouter-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter401Unauthorized
        },
        {
            "pipeline-error-openrouter-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter403ModelAccessDenied
        },
        {
            "pipeline-error-openrouter-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter429ExceededQuota
        },
        {
            "pipeline-error-openrouter-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter500ServerError
        },
        {
            "pipeline-error-openrouter-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter503ServerOverloadedError
        },
        {
            "pipeline-error-openrouter-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouterLlmFailed
        },
        {
            "call.in-progress.error-providerfault-openrouter-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenrouterLlmFailed
        },
        {
            "call.in-progress.error-vapifault-openrouter-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-openrouter-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenrouter401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-openrouter-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-openrouter-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenrouter429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-openrouter-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenrouter500ServerError
        },
        {
            "call.in-progress.error-providerfault-openrouter-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError
        },
        {
            "pipeline-error-perplexity-ai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi400BadRequestValidationFailed
        },
        {
            "pipeline-error-perplexity-ai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi401Unauthorized
        },
        {
            "pipeline-error-perplexity-ai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi403ModelAccessDenied
        },
        {
            "pipeline-error-perplexity-ai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi429ExceededQuota
        },
        {
            "pipeline-error-perplexity-ai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi500ServerError
        },
        {
            "pipeline-error-perplexity-ai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi503ServerOverloadedError
        },
        {
            "pipeline-error-perplexity-ai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-perplexity-ai-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPerplexityAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPerplexityAi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPerplexityAi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-perplexity-ai-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPerplexityAi500ServerError
        },
        {
            "call.in-progress.error-providerfault-perplexity-ai-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError
        },
        {
            "pipeline-error-deepinfra-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra400BadRequestValidationFailed
        },
        {
            "pipeline-error-deepinfra-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra401Unauthorized
        },
        {
            "pipeline-error-deepinfra-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra403ModelAccessDenied
        },
        {
            "pipeline-error-deepinfra-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra429ExceededQuota
        },
        {
            "pipeline-error-deepinfra-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra500ServerError
        },
        {
            "pipeline-error-deepinfra-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra503ServerOverloadedError
        },
        {
            "pipeline-error-deepinfra-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfraLlmFailed
        },
        {
            "call.in-progress.error-providerfault-deepinfra-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepinfraLlmFailed
        },
        {
            "call.in-progress.error-vapifault-deepinfra-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-deepinfra-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepinfra401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-deepinfra-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-deepinfra-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepinfra429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-deepinfra-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepinfra500ServerError
        },
        {
            "call.in-progress.error-providerfault-deepinfra-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError
        },
        {
            "pipeline-error-runpod-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod400BadRequestValidationFailed
        },
        {
            "pipeline-error-runpod-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod401Unauthorized
        },
        {
            "pipeline-error-runpod-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod403ModelAccessDenied
        },
        {
            "pipeline-error-runpod-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod429ExceededQuota
        },
        {
            "pipeline-error-runpod-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod500ServerError
        },
        {
            "pipeline-error-runpod-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod503ServerOverloadedError
        },
        {
            "pipeline-error-runpod-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpodLlmFailed
        },
        {
            "call.in-progress.error-providerfault-runpod-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultRunpodLlmFailed
        },
        {
            "call.in-progress.error-vapifault-runpod-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-runpod-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRunpod401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-runpod-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRunpod403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-runpod-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRunpod429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-runpod-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultRunpod500ServerError
        },
        {
            "call.in-progress.error-providerfault-runpod-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultRunpod503ServerOverloadedError
        },
        {
            "pipeline-error-custom-llm-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm400BadRequestValidationFailed
        },
        {
            "pipeline-error-custom-llm-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm401Unauthorized
        },
        {
            "pipeline-error-custom-llm-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm403ModelAccessDenied
        },
        {
            "pipeline-error-custom-llm-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm429ExceededQuota
        },
        {
            "pipeline-error-custom-llm-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm500ServerError
        },
        {
            "pipeline-error-custom-llm-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm503ServerOverloadedError
        },
        {
            "pipeline-error-custom-llm-llm-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlmLlmFailed
        },
        {
            "call.in-progress.error-providerfault-custom-llm-llm-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCustomLlmLlmFailed
        },
        {
            "call.in-progress.error-vapifault-custom-llm-400-bad-request-validation-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-custom-llm-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomLlm401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-custom-llm-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-custom-llm-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomLlm429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-custom-llm-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCustomLlm500ServerError
        },
        {
            "call.in-progress.error-providerfault-custom-llm-503-server-overloaded-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError
        },
        {
            "call.in-progress.error-pipeline-ws-model-connection-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorPipelineWsModelConnectionFailed
        },
        {
            "pipeline-error-custom-voice-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomVoiceFailed
        },
        {
            "pipeline-error-cartesia-socket-hang-up",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaSocketHangUp
        },
        {
            "pipeline-error-cartesia-requested-payment",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaRequestedPayment
        },
        {
            "pipeline-error-cartesia-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesia500ServerError
        },
        {
            "pipeline-error-cartesia-502-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesia502ServerError
        },
        {
            "pipeline-error-cartesia-503-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesia503ServerError
        },
        {
            "pipeline-error-cartesia-522-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesia522ServerError
        },
        {
            "call.in-progress.error-vapifault-cartesia-socket-hang-up",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaSocketHangUp
        },
        {
            "call.in-progress.error-vapifault-cartesia-requested-payment",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaRequestedPayment
        },
        {
            "call.in-progress.error-providerfault-cartesia-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCartesia500ServerError
        },
        {
            "call.in-progress.error-providerfault-cartesia-502-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCartesia502ServerError
        },
        {
            "call.in-progress.error-providerfault-cartesia-503-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCartesia503ServerError
        },
        {
            "call.in-progress.error-providerfault-cartesia-522-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCartesia522ServerError
        },
        {
            "pipeline-error-eleven-labs-voice-not-found",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceNotFound
        },
        {
            "pipeline-error-eleven-labs-quota-exceeded",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsQuotaExceeded
        },
        {
            "pipeline-error-eleven-labs-unauthorized-access",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsUnauthorizedAccess
        },
        {
            "pipeline-error-eleven-labs-unauthorized-to-access-model",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsUnauthorizedToAccessModel
        },
        {
            "pipeline-error-eleven-labs-professional-voices-only-for-creator-plus",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus
        },
        {
            "pipeline-error-eleven-labs-blocked-free-plan-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-system-busy-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-voice-not-fine-tuned",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceNotFineTuned
        },
        {
            "pipeline-error-eleven-labs-invalid-api-key",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsInvalidApiKey
        },
        {
            "pipeline-error-eleven-labs-invalid-voice-samples",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsInvalidVoiceSamples
        },
        {
            "pipeline-error-eleven-labs-voice-disabled-by-owner",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceDisabledByOwner
        },
        {
            "pipeline-error-eleven-labs-vapi-voice-disabled-by-owner",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVapiVoiceDisabledByOwner
        },
        {
            "pipeline-error-eleven-labs-blocked-account-in-probation",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedAccountInProbation
        },
        {
            "pipeline-error-eleven-labs-blocked-content-against-their-policy",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy
        },
        {
            "pipeline-error-eleven-labs-missing-samples-for-voice-clone",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsMissingSamplesForVoiceClone
        },
        {
            "pipeline-error-eleven-labs-voice-not-fine-tuned-and-cannot-be-used",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed
        },
        {
            "pipeline-error-eleven-labs-voice-not-allowed-for-free-users",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers
        },
        {
            "pipeline-error-eleven-labs-max-character-limit-exceeded",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsMaxCharacterLimitExceeded
        },
        {
            "pipeline-error-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification
        },
        {
            "pipeline-error-eleven-labs-unsupported-model",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsUnsupportedModel
        },
        {
            "pipeline-error-eleven-labs-500-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabs500ServerError
        },
        {
            "pipeline-error-eleven-labs-503-server-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabs503ServerError
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-found",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFound
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-quota-exceeded",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsQuotaExceeded
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-access",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-to-access-model",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-professional-voices-only-for-creator-plus",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-free-plan-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-system-busy-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-invalid-api-key",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsInvalidApiKey
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-invalid-voice-samples",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-disabled-by-owner",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-account-in-probation",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-content-against-their-policy",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-missing-samples-for-voice-clone",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned-and-cannot-be-used",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-allowed-for-free-users",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-max-character-limit-exceeded",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-unsupported-model",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsUnsupportedModel
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-system-busy-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-voice-disabled-by-owner",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-vapi-voice-disabled-by-owner",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-500-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabs500ServerError
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-503-server-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabs503ServerError
        },
        {
            "pipeline-error-playht-request-timed-out",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtRequestTimedOut
        },
        {
            "pipeline-error-playht-invalid-voice",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtInvalidVoice
        },
        {
            "pipeline-error-playht-unexpected-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtUnexpectedError
        },
        {
            "pipeline-error-playht-out-of-credits",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtOutOfCredits
        },
        {
            "pipeline-error-playht-invalid-emotion",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtInvalidEmotion
        },
        {
            "pipeline-error-playht-voice-must-be-a-valid-voice-manifest-uri",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri
        },
        {
            "pipeline-error-playht-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht401Unauthorized
        },
        {
            "pipeline-error-playht-403-forbidden-out-of-characters",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht403ForbiddenOutOfCharacters
        },
        {
            "pipeline-error-playht-403-forbidden-api-access-not-available",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht403ForbiddenApiAccessNotAvailable
        },
        {
            "pipeline-error-playht-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht429ExceededQuota
        },
        {
            "pipeline-error-playht-502-gateway-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht502GatewayError
        },
        {
            "pipeline-error-playht-504-gateway-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht504GatewayError
        },
        {
            "call.in-progress.error-vapifault-playht-request-timed-out",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtRequestTimedOut
        },
        {
            "call.in-progress.error-vapifault-playht-invalid-voice",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtInvalidVoice
        },
        {
            "call.in-progress.error-vapifault-playht-unexpected-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtUnexpectedError
        },
        {
            "call.in-progress.error-vapifault-playht-out-of-credits",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtOutOfCredits
        },
        {
            "call.in-progress.error-vapifault-playht-invalid-emotion",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtInvalidEmotion
        },
        {
            "call.in-progress.error-vapifault-playht-voice-must-be-a-valid-voice-manifest-uri",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri
        },
        {
            "call.in-progress.error-vapifault-playht-401-unauthorized",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayht401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-playht-403-forbidden-out-of-characters",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters
        },
        {
            "call.in-progress.error-vapifault-playht-403-forbidden-api-access-not-available",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable
        },
        {
            "call.in-progress.error-vapifault-playht-429-exceeded-quota",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayht429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-playht-502-gateway-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPlayht502GatewayError
        },
        {
            "call.in-progress.error-providerfault-playht-504-gateway-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPlayht504GatewayError
        },
        {
            "pipeline-error-custom-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-custom-transcriber-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomTranscriberFailed
        },
        {
            "pipeline-error-deepgram-returning-400-no-such-model-language-tier-combination",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination
        },
        {
            "pipeline-error-deepgram-returning-401-invalid-credentials",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning401InvalidCredentials
        },
        {
            "pipeline-error-deepgram-returning-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning403ModelAccessDenied
        },
        {
            "pipeline-error-deepgram-returning-404-not-found",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning404NotFound
        },
        {
            "pipeline-error-deepgram-returning-500-invalid-json",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning500InvalidJson
        },
        {
            "pipeline-error-deepgram-returning-502-network-error",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning502NetworkError
        },
        {
            "pipeline-error-deepgram-returning-502-bad-gateway-ehostunreach",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning502BadGatewayEhostunreach
        },
        {
            "pipeline-error-deepgram-returning-econnreset",
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturningEconnreset
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-400-no-such-model-language-tier-combination",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-401-invalid-credentials",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-404-not-found",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramReturning404NotFound
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-403-model-access-denied",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied
        },
        {
            "call.in-progress.error-providerfault-deepgram-returning-500-invalid-json",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson
        },
        {
            "call.in-progress.error-providerfault-deepgram-returning-502-network-error",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepgramReturning502NetworkError
        },
        {
            "call.in-progress.error-providerfault-deepgram-returning-502-bad-gateway-ehostunreach",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach
        },
        {
            "call.in-progress.error-warm-transfer-max-duration",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorWarmTransferMaxDuration
        },
        {
            "call.in-progress.error-warm-transfer-assistant-cancelled",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorWarmTransferAssistantCancelled
        },
        {
            "call.in-progress.error-warm-transfer-silence-timeout",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorWarmTransferSilenceTimeout
        },
        {
            "call.in-progress.error-warm-transfer-microphone-timeout",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorWarmTransferMicrophoneTimeout
        },
        { "assistant-ended-call", ServerMessageEndOfCallReportEndedReason.AssistantEndedCall },
        {
            "assistant-said-end-call-phrase",
            ServerMessageEndOfCallReportEndedReason.AssistantSaidEndCallPhrase
        },
        {
            "assistant-ended-call-with-hangup-task",
            ServerMessageEndOfCallReportEndedReason.AssistantEndedCallWithHangupTask
        },
        {
            "assistant-ended-call-after-message-spoken",
            ServerMessageEndOfCallReportEndedReason.AssistantEndedCallAfterMessageSpoken
        },
        {
            "assistant-forwarded-call",
            ServerMessageEndOfCallReportEndedReason.AssistantForwardedCall
        },
        {
            "assistant-join-timed-out",
            ServerMessageEndOfCallReportEndedReason.AssistantJoinTimedOut
        },
        {
            "call.in-progress.error-assistant-did-not-receive-customer-audio",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorAssistantDidNotReceiveCustomerAudio
        },
        {
            "call.in-progress.error-transfer-failed",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorTransferFailed
        },
        { "customer-busy", ServerMessageEndOfCallReportEndedReason.CustomerBusy },
        { "customer-ended-call", ServerMessageEndOfCallReportEndedReason.CustomerEndedCall },
        {
            "customer-ended-call-before-warm-transfer",
            ServerMessageEndOfCallReportEndedReason.CustomerEndedCallBeforeWarmTransfer
        },
        {
            "customer-ended-call-after-warm-transfer-attempt",
            ServerMessageEndOfCallReportEndedReason.CustomerEndedCallAfterWarmTransferAttempt
        },
        {
            "customer-ended-call-during-transfer",
            ServerMessageEndOfCallReportEndedReason.CustomerEndedCallDuringTransfer
        },
        { "customer-did-not-answer", ServerMessageEndOfCallReportEndedReason.CustomerDidNotAnswer },
        {
            "customer-did-not-give-microphone-permission",
            ServerMessageEndOfCallReportEndedReason.CustomerDidNotGiveMicrophonePermission
        },
        { "exceeded-max-duration", ServerMessageEndOfCallReportEndedReason.ExceededMaxDuration },
        { "manually-canceled", ServerMessageEndOfCallReportEndedReason.ManuallyCanceled },
        {
            "phone-call-provider-closed-websocket",
            ServerMessageEndOfCallReportEndedReason.PhoneCallProviderClosedWebsocket
        },
        {
            "call.forwarding.operator-busy",
            ServerMessageEndOfCallReportEndedReason.CallForwardingOperatorBusy
        },
        {
            "call.forwarding.no-answer",
            ServerMessageEndOfCallReportEndedReason.CallForwardingNoAnswer
        },
        { "silence-timed-out", ServerMessageEndOfCallReportEndedReason.SilenceTimedOut },
        {
            "call.in-progress.error-providerfault-outbound-sip-403-forbidden",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip403Forbidden
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-407-proxy-authentication-required",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-408-request-timeout",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip408RequestTimeout
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-480-temporarily-unavailable",
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable
        },
        {
            "sip-outbound-unallocated-number",
            ServerMessageEndOfCallReportEndedReason.SipOutboundUnallocatedNumber
        },
        {
            "sip-outbound-carrier-released-call",
            ServerMessageEndOfCallReportEndedReason.SipOutboundCarrierReleasedCall
        },
        {
            "call.ringing.hook-executed-say",
            ServerMessageEndOfCallReportEndedReason.CallRingingHookExecutedSay
        },
        {
            "call.ringing.hook-executed-transfer",
            ServerMessageEndOfCallReportEndedReason.CallRingingHookExecutedTransfer
        },
        {
            "call.ending.hook-executed-say",
            ServerMessageEndOfCallReportEndedReason.CallEndingHookExecutedSay
        },
        {
            "call.ending.hook-executed-transfer",
            ServerMessageEndOfCallReportEndedReason.CallEndingHookExecutedTransfer
        },
        {
            "call.ringing.sip-inbound-caller-hungup-before-call-connect",
            ServerMessageEndOfCallReportEndedReason.CallRingingSipInboundCallerHungupBeforeCallConnect
        },
        {
            "twilio-failed-to-connect-call",
            ServerMessageEndOfCallReportEndedReason.TwilioFailedToConnectCall
        },
        {
            "twilio-reported-customer-misdialed",
            ServerMessageEndOfCallReportEndedReason.TwilioReportedCustomerMisdialed
        },
        { "vonage-rejected", ServerMessageEndOfCallReportEndedReason.VonageRejected },
        { "voicemail", ServerMessageEndOfCallReportEndedReason.Voicemail },
        { "call-deleted", ServerMessageEndOfCallReportEndedReason.CallDeleted },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ServerMessageEndOfCallReportEndedReason,
        string
    > _enumToString = new()
    {
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGuardrailEvaluationFailed,
            "call.in-progress.error-vapifault-guardrail-evaluation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGuardrailPlaybackTimeout,
            "call.in-progress.error-vapifault-guardrail-playback-timeout"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressGuardrailBlocked,
            "call.in-progress.guardrail-blocked"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCallStartFailed,
            "call.in-progress.error-vapifault-call-start-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssistantHandoffStartFailed,
            "call.in-progress.error-vapifault-assistant-handoff-start-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorNeitherAssistantNorServerSet,
            "call-start-error-neither-assistant-nor-server-set"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantRequestFailed,
            "assistant-request-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedError,
            "assistant-request-returned-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedUnspeakableError,
            "assistant-request-returned-unspeakable-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedInvalidAssistant,
            "assistant-request-returned-invalid-assistant"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedNoAssistant,
            "assistant-request-returned-no-assistant"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantRequestReturnedForwardingPhoneNumber,
            "assistant-request-returned-forwarding-phone-number"
        },
        { ServerMessageEndOfCallReportEndedReason.ScheduledCallDeleted, "scheduled-call-deleted" },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapifaultGetOrg,
            "call.start.error-vapifault-get-org"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapifaultGetSubscription,
            "call.start.error-vapifault-get-subscription"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetAssistant,
            "call.start.error-get-assistant"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetPhoneNumber,
            "call.start.error-get-phone-number"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetCustomer,
            "call.start.error-get-customer"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetResourcesValidation,
            "call.start.error-get-resources-validation"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapiNumberInternational,
            "call.start.error-vapi-number-international"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapiNumberOutboundDailyLimit,
            "call.start.error-vapi-number-outbound-daily-limit"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorGetTransport,
            "call.start.error-get-transport"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorTwilioCredentialRejected,
            "call.start.error-twilio-credential-rejected"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionWalletDoesNotExist,
            "call.start.error-subscription-wallet-does-not-exist"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorFraudCheckFailed,
            "call.start.error-fraud-check-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionFrozen,
            "call.start.error-subscription-frozen"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionInsufficientCredits,
            "call.start.error-subscription-insufficient-credits"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionUpgradeFailed,
            "call.start.error-subscription-upgrade-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorSubscriptionConcurrencyLimitReached,
            "call.start.error-subscription-concurrency-limit-reached"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent,
            "call.start.error-enterprise-feature-not-available-recording-consent"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartAssistantVersionErrorValidation,
            "call.start.assistant-version-error-validation"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartSquadVersionErrorValidation,
            "call.start.squad-version-error-validation"
        },
        { ServerMessageEndOfCallReportEndedReason.AssistantNotValid, "assistant-not-valid" },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapifaultDatabaseError,
            "call.start.error-vapifault-database-error"
        },
        { ServerMessageEndOfCallReportEndedReason.AssistantNotFound, "assistant-not-found" },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapiTranscriberRetiredModel,
            "call.in-progress.error-vapifault-vapi-transcriber-retired-model"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiVoiceFailed,
            "pipeline-error-assembly-ai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenaiVoiceFailed,
            "pipeline-error-openai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaVoiceFailed,
            "pipeline-error-cartesia-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaVoiceInvalidConfig,
            "pipeline-error-cartesia-voice-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramVoiceFailed,
            "pipeline-error-deepgram-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramVoiceInvalidConfig,
            "pipeline-error-deepgram-voice-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceFailed,
            "pipeline-error-eleven-labs-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtVoiceFailed,
            "pipeline-error-playht-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorLmntVoiceFailed,
            "pipeline-error-lmnt-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureVoiceFailed,
            "pipeline-error-azure-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRimeAiVoiceFailed,
            "pipeline-error-rime-ai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSmallestAiVoiceFailed,
            "pipeline-error-smallest-ai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapiVoiceFailed,
            "pipeline-error-vapi-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorNeuphonicVoiceFailed,
            "pipeline-error-neuphonic-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorHumeVoiceFailed,
            "pipeline-error-hume-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSesameVoiceFailed,
            "pipeline-error-sesame-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInworldVoiceFailed,
            "pipeline-error-inworld-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimaxVoiceFailed,
            "pipeline-error-minimax-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorWellsaidVoiceFailed,
            "pipeline-error-wellsaid-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiVoiceFailed,
            "pipeline-error-xai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMicrosoftVoiceFailed,
            "pipeline-error-microsoft-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMicrosoftVoiceRequestCanceled,
            "pipeline-error-microsoft-voice-request-canceled"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTavusVideoFailed,
            "pipeline-error-tavus-video-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiVoiceFailed,
            "call.in-progress.error-vapifault-assembly-ai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenaiVoiceFailed,
            "call.in-progress.error-vapifault-openai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaVoiceFailed,
            "call.in-progress.error-vapifault-cartesia-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaVoiceInvalidConfig,
            "call.in-progress.error-vapifault-cartesia-voice-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramVoiceFailed,
            "call.in-progress.error-vapifault-deepgram-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramVoiceInvalidConfig,
            "call.in-progress.error-vapifault-deepgram-voice-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceFailed,
            "call.in-progress.error-vapifault-eleven-labs-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtVoiceFailed,
            "call.in-progress.error-vapifault-playht-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultLmntVoiceFailed,
            "call.in-progress.error-vapifault-lmnt-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureVoiceFailed,
            "call.in-progress.error-vapifault-azure-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRimeAiVoiceFailed,
            "call.in-progress.error-vapifault-rime-ai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSmallestAiVoiceFailed,
            "call.in-progress.error-vapifault-smallest-ai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapiVoiceFailed,
            "call.in-progress.error-vapifault-vapi-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultNeuphonicVoiceFailed,
            "call.in-progress.error-vapifault-neuphonic-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultHumeVoiceFailed,
            "call.in-progress.error-vapifault-hume-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSesameVoiceFailed,
            "call.in-progress.error-vapifault-sesame-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInworldVoiceFailed,
            "call.in-progress.error-vapifault-inworld-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimaxVoiceFailed,
            "call.in-progress.error-vapifault-minimax-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultWellsaidVoiceFailed,
            "call.in-progress.error-vapifault-wellsaid-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiVoiceFailed,
            "call.in-progress.error-vapifault-xai-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMicrosoftVoiceFailed,
            "call.in-progress.error-vapifault-microsoft-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTavusVideoFailed,
            "call.in-progress.error-vapifault-tavus-video-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapiLlmFailed,
            "pipeline-error-vapi-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi400BadRequestValidationFailed,
            "pipeline-error-vapi-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi401Unauthorized,
            "pipeline-error-vapi-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi403ModelAccessDenied,
            "pipeline-error-vapi-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi429ExceededQuota,
            "pipeline-error-vapi-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi500ServerError,
            "pipeline-error-vapi-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapi503ServerOverloadedError,
            "pipeline-error-vapi-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapiLlmFailed,
            "call.in-progress.error-providerfault-vapi-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapiLlmFailed,
            "call.in-progress.error-vapifault-vapi-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-vapi-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapi401Unauthorized,
            "call.in-progress.error-vapifault-vapi-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapi403ModelAccessDenied,
            "call.in-progress.error-vapifault-vapi-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapi429ExceededQuota,
            "call.in-progress.error-vapifault-vapi-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapi500ServerError,
            "call.in-progress.error-providerfault-vapi-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapi503ServerOverloadedError,
            "call.in-progress.error-providerfault-vapi-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorVapiTranscriberFailed,
            "pipeline-error-vapi-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultVapiTranscriberFailed,
            "call.in-progress.error-vapifault-vapi-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapiTranscriberFailed,
            "call.in-progress.error-providerfault-vapi-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultVapiVoiceFailed,
            "call.in-progress.error-providerfault-vapi-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramTranscriberFailed,
            "pipeline-error-deepgram-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramTranscriberApiKeyMissing,
            "pipeline-error-deepgram-transcriber-api-key-missing"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramTranscriberInvalidConfig,
            "pipeline-error-deepgram-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramTranscriberFailed,
            "call.in-progress.error-vapifault-deepgram-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-deepgram-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGladiaTranscriberFailed,
            "pipeline-error-gladia-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGladiaTranscriberFailed,
            "call.in-progress.error-vapifault-gladia-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSpeechmaticsTranscriberFailed,
            "pipeline-error-speechmatics-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed,
            "call.in-progress.error-vapifault-speechmatics-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiTranscriberFailed,
            "pipeline-error-assembly-ai-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning400InsufficentFunds,
            "pipeline-error-assembly-ai-returning-400-insufficent-funds"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning400PaidOnlyFeature,
            "pipeline-error-assembly-ai-returning-400-paid-only-feature"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning401InvalidCredentials,
            "pipeline-error-assembly-ai-returning-401-invalid-credentials"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning500InvalidSchema,
            "pipeline-error-assembly-ai-returning-500-invalid-schema"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAssemblyAiReturning500WordBoostParsingFailed,
            "pipeline-error-assembly-ai-returning-500-word-boost-parsing-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiTranscriberFailed,
            "call.in-progress.error-vapifault-assembly-ai-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds,
            "call.in-progress.error-vapifault-assembly-ai-returning-400-insufficent-funds"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature,
            "call.in-progress.error-vapifault-assembly-ai-returning-400-paid-only-feature"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials,
            "call.in-progress.error-vapifault-assembly-ai-returning-401-invalid-credentials"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema,
            "call.in-progress.error-vapifault-assembly-ai-returning-500-invalid-schema"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed,
            "call.in-progress.error-vapifault-assembly-ai-returning-500-word-boost-parsing-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTalkscriberTranscriberFailed,
            "pipeline-error-talkscriber-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTalkscriberTranscriberFailed,
            "call.in-progress.error-vapifault-talkscriber-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureSpeechTranscriberFailed,
            "pipeline-error-azure-speech-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureSpeechTranscriberFailed,
            "call.in-progress.error-vapifault-azure-speech-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsTranscriberFailed,
            "pipeline-error-eleven-labs-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsTranscriberFailed,
            "call.in-progress.error-vapifault-eleven-labs-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogleTranscriberFailed,
            "pipeline-error-google-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogleTranscriberFailed,
            "call.in-progress.error-vapifault-google-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenaiTranscriberFailed,
            "pipeline-error-openai-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenaiTranscriberFailed,
            "call.in-progress.error-vapifault-openai-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberAuthFailed,
            "pipeline-error-soniox-transcriber-auth-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberRateLimited,
            "pipeline-error-soniox-transcriber-rate-limited"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberInvalidConfig,
            "pipeline-error-soniox-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberServerError,
            "pipeline-error-soniox-transcriber-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorSonioxTranscriberFailed,
            "pipeline-error-soniox-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberAuthFailed,
            "call.in-progress.error-vapifault-soniox-transcriber-auth-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberRateLimited,
            "call.in-progress.error-vapifault-soniox-transcriber-rate-limited"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-soniox-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberServerError,
            "call.in-progress.error-vapifault-soniox-transcriber-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultSonioxTranscriberFailed,
            "call.in-progress.error-vapifault-soniox-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberAuthFailed,
            "pipeline-error-xai-transcriber-auth-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberRateLimited,
            "pipeline-error-xai-transcriber-rate-limited"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberInvalidConfig,
            "pipeline-error-xai-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberServerError,
            "pipeline-error-xai-transcriber-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiTranscriberFailed,
            "pipeline-error-xai-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberAuthFailed,
            "call.in-progress.error-vapifault-xai-transcriber-auth-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberRateLimited,
            "call.in-progress.error-vapifault-xai-transcriber-rate-limited"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-xai-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberServerError,
            "call.in-progress.error-vapifault-xai-transcriber-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXaiTranscriberFailed,
            "call.in-progress.error-vapifault-xai-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberAuthFailed,
            "pipeline-error-reson8-transcriber-auth-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberRateLimited,
            "pipeline-error-reson8-transcriber-rate-limited"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberInvalidConfig,
            "pipeline-error-reson8-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberClosed,
            "pipeline-error-reson8-transcriber-closed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorReson8TranscriberFailed,
            "pipeline-error-reson8-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberAuthFailed,
            "call.in-progress.error-vapifault-reson8-transcriber-auth-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberRateLimited,
            "call.in-progress.error-vapifault-reson8-transcriber-rate-limited"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberInvalidConfig,
            "call.in-progress.error-vapifault-reson8-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberClosed,
            "call.in-progress.error-vapifault-reson8-transcriber-closed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultReson8TranscriberFailed,
            "call.in-progress.error-vapifault-reson8-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaTranscriberFailed,
            "pipeline-error-cartesia-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaTranscriberInvalidConfig,
            "pipeline-error-cartesia-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaTranscriberFailed,
            "call.in-progress.error-vapifault-cartesia-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-cartesia-transcriber-invalid-config"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorPipelineNoAvailableLlmModel,
            "call.in-progress.error-pipeline-no-available-llm-model"
        },
        { ServerMessageEndOfCallReportEndedReason.WorkerShutdown, "worker-shutdown" },
        { ServerMessageEndOfCallReportEndedReason.VonageDisconnected, "vonage-disconnected" },
        {
            ServerMessageEndOfCallReportEndedReason.VonageFailedToConnectCall,
            "vonage-failed-to-connect-call"
        },
        { ServerMessageEndOfCallReportEndedReason.VonageCompleted, "vonage-completed" },
        {
            ServerMessageEndOfCallReportEndedReason.PhoneCallProviderBypassEnabledButNoCallReceived,
            "phone-call-provider-bypass-enabled-but-no-call-received"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultTransportNeverConnected,
            "call.in-progress.error-providerfault-transport-never-connected"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallStartErrorVapifaultWorkerNotAvailable,
            "call.start.error-vapifault-worker-not-available"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultWorkerNotAvailable,
            "call.in-progress.error-vapifault-worker-not-available"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTransportNeverConnected,
            "call.in-progress.error-vapifault-transport-never-connected"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTransportConnectedButCallNotActive,
            "call.in-progress.error-vapifault-transport-connected-but-call-not-active"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing,
            "call.in-progress.error-vapifault-call-started-but-connection-to-transport-missing"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultWorkerDied,
            "call.in-progress.error-vapifault-worker-died"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressTwilioCompletedCall,
            "call.in-progress.twilio-completed-call"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressSipCompletedCall,
            "call.in-progress.sip-completed-call"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorSipInboundCallFailedToConnect,
            "call.in-progress.error-sip-inbound-call-failed-to-connect"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable,
            "call.in-progress.error-providerfault-outbound-sip-503-service-unavailable"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorSipOutboundCallFailedToConnect,
            "call.in-progress.error-sip-outbound-call-failed-to-connect"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallRingingErrorSipInboundCallFailedToConnect,
            "call.ringing.error-sip-inbound-call-failed-to-connect"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenaiLlmFailed,
            "call.in-progress.error-providerfault-openai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAzureOpenaiLlmFailed,
            "call.in-progress.error-providerfault-azure-openai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGroqLlmFailed,
            "call.in-progress.error-providerfault-groq-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGoogleLlmFailed,
            "call.in-progress.error-providerfault-google-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultXaiLlmFailed,
            "call.in-progress.error-providerfault-xai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultRimeAiLlmFailed,
            "call.in-progress.error-providerfault-rime-ai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMistralLlmFailed,
            "call.in-progress.error-providerfault-mistral-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMinimaxLlmFailed,
            "call.in-progress.error-providerfault-minimax-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultInflectionAiLlmFailed,
            "call.in-progress.error-providerfault-inflection-ai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCerebrasLlmFailed,
            "call.in-progress.error-providerfault-cerebras-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepSeekLlmFailed,
            "call.in-progress.error-providerfault-deep-seek-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultBasetenLlmFailed,
            "call.in-progress.error-providerfault-baseten-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultChatPipelineFailedToStart,
            "call.in-progress.error-vapifault-chat-pipeline-failed-to-start"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorConfigfaultModelUnsupportedInSquad,
            "call.in-progress.error-configfault-model-unsupported-in-squad"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorConfigfaultTransportUnsupportedForModel,
            "call.in-progress.error-configfault-transport-unsupported-for-model"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai400BadRequestValidationFailed,
            "pipeline-error-openai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai401Unauthorized,
            "pipeline-error-openai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai401IncorrectApiKey,
            "pipeline-error-openai-401-incorrect-api-key"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai401AccountNotInOrganization,
            "pipeline-error-openai-401-account-not-in-organization"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai403ModelAccessDenied,
            "pipeline-error-openai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai429ExceededQuota,
            "pipeline-error-openai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai429RateLimitReached,
            "pipeline-error-openai-429-rate-limit-reached"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai500ServerError,
            "pipeline-error-openai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenai503ServerOverloadedError,
            "pipeline-error-openai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenaiLlmFailed,
            "pipeline-error-openai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-openai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai401Unauthorized,
            "call.in-progress.error-vapifault-openai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai401IncorrectApiKey,
            "call.in-progress.error-vapifault-openai-401-incorrect-api-key"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai401AccountNotInOrganization,
            "call.in-progress.error-vapifault-openai-401-account-not-in-organization"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai403ModelAccessDenied,
            "call.in-progress.error-vapifault-openai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai429ExceededQuota,
            "call.in-progress.error-vapifault-openai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenai429RateLimitReached,
            "call.in-progress.error-vapifault-openai-429-rate-limit-reached"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenai500ServerError,
            "call.in-progress.error-providerfault-openai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenai503ServerOverloadedError,
            "call.in-progress.error-providerfault-openai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai400BadRequestValidationFailed,
            "pipeline-error-azure-openai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai401Unauthorized,
            "pipeline-error-azure-openai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai403ModelAccessDenied,
            "pipeline-error-azure-openai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai429ExceededQuota,
            "pipeline-error-azure-openai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai500ServerError,
            "pipeline-error-azure-openai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenai503ServerOverloadedError,
            "pipeline-error-azure-openai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAzureOpenaiLlmFailed,
            "pipeline-error-azure-openai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-azure-openai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureOpenai401Unauthorized,
            "call.in-progress.error-vapifault-azure-openai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied,
            "call.in-progress.error-vapifault-azure-openai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAzureOpenai429ExceededQuota,
            "call.in-progress.error-vapifault-azure-openai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAzureOpenai500ServerError,
            "call.in-progress.error-providerfault-azure-openai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError,
            "call.in-progress.error-providerfault-azure-openai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle400BadRequestValidationFailed,
            "pipeline-error-google-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle401Unauthorized,
            "pipeline-error-google-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle403ModelAccessDenied,
            "pipeline-error-google-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle429ExceededQuota,
            "pipeline-error-google-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle500ServerError,
            "pipeline-error-google-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogle503ServerOverloadedError,
            "pipeline-error-google-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGoogleLlmFailed,
            "pipeline-error-google-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRimeAiLlmFailed,
            "pipeline-error-rime-ai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-google-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogle401Unauthorized,
            "call.in-progress.error-vapifault-google-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogle403ModelAccessDenied,
            "call.in-progress.error-vapifault-google-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGoogle429ExceededQuota,
            "call.in-progress.error-vapifault-google-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGoogle500ServerError,
            "call.in-progress.error-providerfault-google-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGoogle503ServerOverloadedError,
            "call.in-progress.error-providerfault-google-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPhonicNotAvailable,
            "call.in-progress.error-vapifault-phonic-not-available"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPhonicRealtimeFailed,
            "call.in-progress.error-providerfault-phonic-realtime-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai400BadRequestValidationFailed,
            "pipeline-error-xai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai401Unauthorized,
            "pipeline-error-xai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai403ModelAccessDenied,
            "pipeline-error-xai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai429ExceededQuota,
            "pipeline-error-xai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai500ServerError,
            "pipeline-error-xai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXai503ServerOverloadedError,
            "pipeline-error-xai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorXaiLlmFailed,
            "pipeline-error-xai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXai400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-xai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXai401Unauthorized,
            "call.in-progress.error-vapifault-xai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXai403ModelAccessDenied,
            "call.in-progress.error-vapifault-xai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultXai429ExceededQuota,
            "call.in-progress.error-vapifault-xai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultXai500ServerError,
            "call.in-progress.error-providerfault-xai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultXai503ServerOverloadedError,
            "call.in-progress.error-providerfault-xai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten400BadRequestValidationFailed,
            "pipeline-error-baseten-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten401Unauthorized,
            "pipeline-error-baseten-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten403ModelAccessDenied,
            "pipeline-error-baseten-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten429ExceededQuota,
            "pipeline-error-baseten-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten500ServerError,
            "pipeline-error-baseten-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBaseten503ServerOverloadedError,
            "pipeline-error-baseten-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorBasetenLlmFailed,
            "pipeline-error-baseten-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-baseten-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultBaseten401Unauthorized,
            "call.in-progress.error-vapifault-baseten-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultBaseten403ModelAccessDenied,
            "call.in-progress.error-vapifault-baseten-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultBaseten429ExceededQuota,
            "call.in-progress.error-vapifault-baseten-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultBaseten500ServerError,
            "call.in-progress.error-providerfault-baseten-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultBaseten503ServerOverloadedError,
            "call.in-progress.error-providerfault-baseten-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral400BadRequestValidationFailed,
            "pipeline-error-mistral-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral401Unauthorized,
            "pipeline-error-mistral-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral403ModelAccessDenied,
            "pipeline-error-mistral-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral429ExceededQuota,
            "pipeline-error-mistral-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral500ServerError,
            "pipeline-error-mistral-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistral503ServerOverloadedError,
            "pipeline-error-mistral-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMistralLlmFailed,
            "pipeline-error-mistral-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMistral400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-mistral-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMistral401Unauthorized,
            "call.in-progress.error-vapifault-mistral-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMistral403ModelAccessDenied,
            "call.in-progress.error-vapifault-mistral-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMistral429ExceededQuota,
            "call.in-progress.error-vapifault-mistral-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMistral500ServerError,
            "call.in-progress.error-providerfault-mistral-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMistral503ServerOverloadedError,
            "call.in-progress.error-providerfault-mistral-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax400BadRequestValidationFailed,
            "pipeline-error-minimax-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax401Unauthorized,
            "pipeline-error-minimax-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax403ModelAccessDenied,
            "pipeline-error-minimax-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax429ExceededQuota,
            "pipeline-error-minimax-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax500ServerError,
            "pipeline-error-minimax-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimax503ServerOverloadedError,
            "pipeline-error-minimax-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorMinimaxLlmFailed,
            "pipeline-error-minimax-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-minimax-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimax401Unauthorized,
            "call.in-progress.error-vapifault-minimax-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimax403ModelAccessDenied,
            "call.in-progress.error-vapifault-minimax-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultMinimax429ExceededQuota,
            "call.in-progress.error-vapifault-minimax-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMinimax500ServerError,
            "call.in-progress.error-providerfault-minimax-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultMinimax503ServerOverloadedError,
            "call.in-progress.error-providerfault-minimax-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi400BadRequestValidationFailed,
            "pipeline-error-inflection-ai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi401Unauthorized,
            "pipeline-error-inflection-ai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi403ModelAccessDenied,
            "pipeline-error-inflection-ai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi429ExceededQuota,
            "pipeline-error-inflection-ai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi500ServerError,
            "pipeline-error-inflection-ai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAi503ServerOverloadedError,
            "pipeline-error-inflection-ai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorInflectionAiLlmFailed,
            "pipeline-error-inflection-ai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-inflection-ai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInflectionAi401Unauthorized,
            "call.in-progress.error-vapifault-inflection-ai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied,
            "call.in-progress.error-vapifault-inflection-ai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultInflectionAi429ExceededQuota,
            "call.in-progress.error-vapifault-inflection-ai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultInflectionAi500ServerError,
            "call.in-progress.error-providerfault-inflection-ai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError,
            "call.in-progress.error-providerfault-inflection-ai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek400BadRequestValidationFailed,
            "pipeline-error-deep-seek-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek401Unauthorized,
            "pipeline-error-deep-seek-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek403ModelAccessDenied,
            "pipeline-error-deep-seek-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek429ExceededQuota,
            "pipeline-error-deep-seek-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek500ServerError,
            "pipeline-error-deep-seek-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeek503ServerOverloadedError,
            "pipeline-error-deep-seek-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepSeekLlmFailed,
            "pipeline-error-deep-seek-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-deep-seek-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepSeek401Unauthorized,
            "call.in-progress.error-vapifault-deep-seek-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied,
            "call.in-progress.error-vapifault-deep-seek-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepSeek429ExceededQuota,
            "call.in-progress.error-vapifault-deep-seek-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepSeek500ServerError,
            "call.in-progress.error-providerfault-deep-seek-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError,
            "call.in-progress.error-providerfault-deep-seek-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq400BadRequestValidationFailed,
            "pipeline-error-groq-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq401Unauthorized,
            "pipeline-error-groq-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq403ModelAccessDenied,
            "pipeline-error-groq-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq429ExceededQuota,
            "pipeline-error-groq-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq500ServerError,
            "pipeline-error-groq-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroq503ServerOverloadedError,
            "pipeline-error-groq-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorGroqLlmFailed,
            "pipeline-error-groq-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGroq400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-groq-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGroq401Unauthorized,
            "call.in-progress.error-vapifault-groq-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGroq403ModelAccessDenied,
            "call.in-progress.error-vapifault-groq-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultGroq429ExceededQuota,
            "call.in-progress.error-vapifault-groq-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGroq500ServerError,
            "call.in-progress.error-providerfault-groq-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultGroq503ServerOverloadedError,
            "call.in-progress.error-providerfault-groq-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras400BadRequestValidationFailed,
            "pipeline-error-cerebras-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras401Unauthorized,
            "pipeline-error-cerebras-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras403ModelAccessDenied,
            "pipeline-error-cerebras-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras429ExceededQuota,
            "pipeline-error-cerebras-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras500ServerError,
            "pipeline-error-cerebras-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebras503ServerOverloadedError,
            "pipeline-error-cerebras-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCerebrasLlmFailed,
            "pipeline-error-cerebras-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-cerebras-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCerebras401Unauthorized,
            "call.in-progress.error-vapifault-cerebras-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCerebras403ModelAccessDenied,
            "call.in-progress.error-vapifault-cerebras-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCerebras429ExceededQuota,
            "call.in-progress.error-vapifault-cerebras-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCerebras500ServerError,
            "call.in-progress.error-providerfault-cerebras-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCerebras503ServerOverloadedError,
            "call.in-progress.error-providerfault-cerebras-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic400BadRequestValidationFailed,
            "pipeline-error-anthropic-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic401Unauthorized,
            "pipeline-error-anthropic-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic403ModelAccessDenied,
            "pipeline-error-anthropic-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic429ExceededQuota,
            "pipeline-error-anthropic-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic500ServerError,
            "pipeline-error-anthropic-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropic503ServerOverloadedError,
            "pipeline-error-anthropic-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicLlmFailed,
            "pipeline-error-anthropic-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicLlmFailed,
            "call.in-progress.error-providerfault-anthropic-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anthropic-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropic401Unauthorized,
            "call.in-progress.error-vapifault-anthropic-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropic403ModelAccessDenied,
            "call.in-progress.error-vapifault-anthropic-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropic429ExceededQuota,
            "call.in-progress.error-vapifault-anthropic-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropic500ServerError,
            "call.in-progress.error-providerfault-anthropic-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError,
            "call.in-progress.error-providerfault-anthropic-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock400BadRequestValidationFailed,
            "pipeline-error-anthropic-bedrock-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock401Unauthorized,
            "pipeline-error-anthropic-bedrock-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock403ModelAccessDenied,
            "pipeline-error-anthropic-bedrock-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock429ExceededQuota,
            "pipeline-error-anthropic-bedrock-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock500ServerError,
            "pipeline-error-anthropic-bedrock-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrock503ServerOverloadedError,
            "pipeline-error-anthropic-bedrock-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicBedrockLlmFailed,
            "pipeline-error-anthropic-bedrock-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed,
            "call.in-progress.error-providerfault-anthropic-bedrock-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anthropic-bedrock-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized,
            "call.in-progress.error-vapifault-anthropic-bedrock-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied,
            "call.in-progress.error-vapifault-anthropic-bedrock-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota,
            "call.in-progress.error-vapifault-anthropic-bedrock-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicBedrock500ServerError,
            "call.in-progress.error-providerfault-anthropic-bedrock-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError,
            "call.in-progress.error-providerfault-anthropic-bedrock-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex400BadRequestValidationFailed,
            "pipeline-error-anthropic-vertex-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex401Unauthorized,
            "pipeline-error-anthropic-vertex-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex403ModelAccessDenied,
            "pipeline-error-anthropic-vertex-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex429ExceededQuota,
            "pipeline-error-anthropic-vertex-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex500ServerError,
            "pipeline-error-anthropic-vertex-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertex503ServerOverloadedError,
            "pipeline-error-anthropic-vertex-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnthropicVertexLlmFailed,
            "pipeline-error-anthropic-vertex-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicVertexLlmFailed,
            "call.in-progress.error-providerfault-anthropic-vertex-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anthropic-vertex-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicVertex401Unauthorized,
            "call.in-progress.error-vapifault-anthropic-vertex-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied,
            "call.in-progress.error-vapifault-anthropic-vertex-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota,
            "call.in-progress.error-vapifault-anthropic-vertex-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicVertex500ServerError,
            "call.in-progress.error-providerfault-anthropic-vertex-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError,
            "call.in-progress.error-providerfault-anthropic-vertex-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi400BadRequestValidationFailed,
            "pipeline-error-together-ai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi401Unauthorized,
            "pipeline-error-together-ai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi403ModelAccessDenied,
            "pipeline-error-together-ai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi429ExceededQuota,
            "pipeline-error-together-ai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi500ServerError,
            "pipeline-error-together-ai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAi503ServerOverloadedError,
            "pipeline-error-together-ai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorTogetherAiLlmFailed,
            "pipeline-error-together-ai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultTogetherAiLlmFailed,
            "call.in-progress.error-providerfault-together-ai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-together-ai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTogetherAi401Unauthorized,
            "call.in-progress.error-vapifault-together-ai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied,
            "call.in-progress.error-vapifault-together-ai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultTogetherAi429ExceededQuota,
            "call.in-progress.error-vapifault-together-ai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultTogetherAi500ServerError,
            "call.in-progress.error-providerfault-together-ai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError,
            "call.in-progress.error-providerfault-together-ai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale400BadRequestValidationFailed,
            "pipeline-error-anyscale-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale401Unauthorized,
            "pipeline-error-anyscale-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale403ModelAccessDenied,
            "pipeline-error-anyscale-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale429ExceededQuota,
            "pipeline-error-anyscale-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale500ServerError,
            "pipeline-error-anyscale-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscale503ServerOverloadedError,
            "pipeline-error-anyscale-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorAnyscaleLlmFailed,
            "pipeline-error-anyscale-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnyscaleLlmFailed,
            "call.in-progress.error-providerfault-anyscale-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anyscale-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnyscale401Unauthorized,
            "call.in-progress.error-vapifault-anyscale-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnyscale403ModelAccessDenied,
            "call.in-progress.error-vapifault-anyscale-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultAnyscale429ExceededQuota,
            "call.in-progress.error-vapifault-anyscale-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnyscale500ServerError,
            "call.in-progress.error-providerfault-anyscale-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError,
            "call.in-progress.error-providerfault-anyscale-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter400BadRequestValidationFailed,
            "pipeline-error-openrouter-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter401Unauthorized,
            "pipeline-error-openrouter-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter403ModelAccessDenied,
            "pipeline-error-openrouter-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter429ExceededQuota,
            "pipeline-error-openrouter-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter500ServerError,
            "pipeline-error-openrouter-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouter503ServerOverloadedError,
            "pipeline-error-openrouter-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorOpenrouterLlmFailed,
            "pipeline-error-openrouter-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenrouterLlmFailed,
            "call.in-progress.error-providerfault-openrouter-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-openrouter-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenrouter401Unauthorized,
            "call.in-progress.error-vapifault-openrouter-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied,
            "call.in-progress.error-vapifault-openrouter-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultOpenrouter429ExceededQuota,
            "call.in-progress.error-vapifault-openrouter-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenrouter500ServerError,
            "call.in-progress.error-providerfault-openrouter-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError,
            "call.in-progress.error-providerfault-openrouter-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi400BadRequestValidationFailed,
            "pipeline-error-perplexity-ai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi401Unauthorized,
            "pipeline-error-perplexity-ai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi403ModelAccessDenied,
            "pipeline-error-perplexity-ai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi429ExceededQuota,
            "pipeline-error-perplexity-ai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi500ServerError,
            "pipeline-error-perplexity-ai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAi503ServerOverloadedError,
            "pipeline-error-perplexity-ai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPerplexityAiLlmFailed,
            "pipeline-error-perplexity-ai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPerplexityAiLlmFailed,
            "call.in-progress.error-providerfault-perplexity-ai-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-perplexity-ai-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPerplexityAi401Unauthorized,
            "call.in-progress.error-vapifault-perplexity-ai-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied,
            "call.in-progress.error-vapifault-perplexity-ai-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPerplexityAi429ExceededQuota,
            "call.in-progress.error-vapifault-perplexity-ai-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPerplexityAi500ServerError,
            "call.in-progress.error-providerfault-perplexity-ai-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError,
            "call.in-progress.error-providerfault-perplexity-ai-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra400BadRequestValidationFailed,
            "pipeline-error-deepinfra-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra401Unauthorized,
            "pipeline-error-deepinfra-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra403ModelAccessDenied,
            "pipeline-error-deepinfra-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra429ExceededQuota,
            "pipeline-error-deepinfra-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra500ServerError,
            "pipeline-error-deepinfra-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfra503ServerOverloadedError,
            "pipeline-error-deepinfra-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepinfraLlmFailed,
            "pipeline-error-deepinfra-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepinfraLlmFailed,
            "call.in-progress.error-providerfault-deepinfra-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-deepinfra-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepinfra401Unauthorized,
            "call.in-progress.error-vapifault-deepinfra-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied,
            "call.in-progress.error-vapifault-deepinfra-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepinfra429ExceededQuota,
            "call.in-progress.error-vapifault-deepinfra-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepinfra500ServerError,
            "call.in-progress.error-providerfault-deepinfra-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError,
            "call.in-progress.error-providerfault-deepinfra-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod400BadRequestValidationFailed,
            "pipeline-error-runpod-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod401Unauthorized,
            "pipeline-error-runpod-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod403ModelAccessDenied,
            "pipeline-error-runpod-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod429ExceededQuota,
            "pipeline-error-runpod-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod500ServerError,
            "pipeline-error-runpod-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpod503ServerOverloadedError,
            "pipeline-error-runpod-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorRunpodLlmFailed,
            "pipeline-error-runpod-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultRunpodLlmFailed,
            "call.in-progress.error-providerfault-runpod-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-runpod-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRunpod401Unauthorized,
            "call.in-progress.error-vapifault-runpod-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRunpod403ModelAccessDenied,
            "call.in-progress.error-vapifault-runpod-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultRunpod429ExceededQuota,
            "call.in-progress.error-vapifault-runpod-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultRunpod500ServerError,
            "call.in-progress.error-providerfault-runpod-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultRunpod503ServerOverloadedError,
            "call.in-progress.error-providerfault-runpod-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm400BadRequestValidationFailed,
            "pipeline-error-custom-llm-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm401Unauthorized,
            "pipeline-error-custom-llm-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm403ModelAccessDenied,
            "pipeline-error-custom-llm-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm429ExceededQuota,
            "pipeline-error-custom-llm-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm500ServerError,
            "pipeline-error-custom-llm-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlm503ServerOverloadedError,
            "pipeline-error-custom-llm-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomLlmLlmFailed,
            "pipeline-error-custom-llm-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCustomLlmLlmFailed,
            "call.in-progress.error-providerfault-custom-llm-llm-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-custom-llm-400-bad-request-validation-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomLlm401Unauthorized,
            "call.in-progress.error-vapifault-custom-llm-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied,
            "call.in-progress.error-vapifault-custom-llm-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomLlm429ExceededQuota,
            "call.in-progress.error-vapifault-custom-llm-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCustomLlm500ServerError,
            "call.in-progress.error-providerfault-custom-llm-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError,
            "call.in-progress.error-providerfault-custom-llm-503-server-overloaded-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorPipelineWsModelConnectionFailed,
            "call.in-progress.error-pipeline-ws-model-connection-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomVoiceFailed,
            "pipeline-error-custom-voice-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaSocketHangUp,
            "pipeline-error-cartesia-socket-hang-up"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesiaRequestedPayment,
            "pipeline-error-cartesia-requested-payment"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesia500ServerError,
            "pipeline-error-cartesia-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesia502ServerError,
            "pipeline-error-cartesia-502-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesia503ServerError,
            "pipeline-error-cartesia-503-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCartesia522ServerError,
            "pipeline-error-cartesia-522-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaSocketHangUp,
            "call.in-progress.error-vapifault-cartesia-socket-hang-up"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCartesiaRequestedPayment,
            "call.in-progress.error-vapifault-cartesia-requested-payment"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCartesia500ServerError,
            "call.in-progress.error-providerfault-cartesia-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCartesia502ServerError,
            "call.in-progress.error-providerfault-cartesia-502-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCartesia503ServerError,
            "call.in-progress.error-providerfault-cartesia-503-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultCartesia522ServerError,
            "call.in-progress.error-providerfault-cartesia-522-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceNotFound,
            "pipeline-error-eleven-labs-voice-not-found"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsQuotaExceeded,
            "pipeline-error-eleven-labs-quota-exceeded"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsUnauthorizedAccess,
            "pipeline-error-eleven-labs-unauthorized-access"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsUnauthorizedToAccessModel,
            "pipeline-error-eleven-labs-unauthorized-to-access-model"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus,
            "pipeline-error-eleven-labs-professional-voices-only-for-creator-plus"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade,
            "pipeline-error-eleven-labs-blocked-free-plan-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
            "pipeline-error-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
            "pipeline-error-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade,
            "pipeline-error-eleven-labs-system-busy-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceNotFineTuned,
            "pipeline-error-eleven-labs-voice-not-fine-tuned"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsInvalidApiKey,
            "pipeline-error-eleven-labs-invalid-api-key"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsInvalidVoiceSamples,
            "pipeline-error-eleven-labs-invalid-voice-samples"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceDisabledByOwner,
            "pipeline-error-eleven-labs-voice-disabled-by-owner"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVapiVoiceDisabledByOwner,
            "pipeline-error-eleven-labs-vapi-voice-disabled-by-owner"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedAccountInProbation,
            "pipeline-error-eleven-labs-blocked-account-in-probation"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy,
            "pipeline-error-eleven-labs-blocked-content-against-their-policy"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsMissingSamplesForVoiceClone,
            "pipeline-error-eleven-labs-missing-samples-for-voice-clone"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed,
            "pipeline-error-eleven-labs-voice-not-fine-tuned-and-cannot-be-used"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers,
            "pipeline-error-eleven-labs-voice-not-allowed-for-free-users"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsMaxCharacterLimitExceeded,
            "pipeline-error-eleven-labs-max-character-limit-exceeded"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
            "pipeline-error-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabsUnsupportedModel,
            "pipeline-error-eleven-labs-unsupported-model"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabs500ServerError,
            "pipeline-error-eleven-labs-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorElevenLabs503ServerError,
            "pipeline-error-eleven-labs-503-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFound,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-found"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsQuotaExceeded,
            "call.in-progress.error-vapifault-eleven-labs-quota-exceeded"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess,
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-access"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel,
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-to-access-model"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus,
            "call.in-progress.error-vapifault-eleven-labs-professional-voices-only-for-creator-plus"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-blocked-free-plan-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-system-busy-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsInvalidApiKey,
            "call.in-progress.error-vapifault-eleven-labs-invalid-api-key"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples,
            "call.in-progress.error-vapifault-eleven-labs-invalid-voice-samples"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner,
            "call.in-progress.error-vapifault-eleven-labs-voice-disabled-by-owner"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation,
            "call.in-progress.error-vapifault-eleven-labs-blocked-account-in-probation"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy,
            "call.in-progress.error-vapifault-eleven-labs-blocked-content-against-their-policy"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone,
            "call.in-progress.error-vapifault-eleven-labs-missing-samples-for-voice-clone"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned-and-cannot-be-used"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-allowed-for-free-users"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded,
            "call.in-progress.error-vapifault-eleven-labs-max-character-limit-exceeded"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
            "call.in-progress.error-vapifault-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultElevenLabsUnsupportedModel,
            "call.in-progress.error-vapifault-eleven-labs-unsupported-model"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade,
            "call.in-progress.error-providerfault-eleven-labs-system-busy-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
            "call.in-progress.error-providerfault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner,
            "call.in-progress.error-providerfault-eleven-labs-voice-disabled-by-owner"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner,
            "call.in-progress.error-providerfault-eleven-labs-vapi-voice-disabled-by-owner"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabs500ServerError,
            "call.in-progress.error-providerfault-eleven-labs-500-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultElevenLabs503ServerError,
            "call.in-progress.error-providerfault-eleven-labs-503-server-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtRequestTimedOut,
            "pipeline-error-playht-request-timed-out"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtInvalidVoice,
            "pipeline-error-playht-invalid-voice"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtUnexpectedError,
            "pipeline-error-playht-unexpected-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtOutOfCredits,
            "pipeline-error-playht-out-of-credits"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtInvalidEmotion,
            "pipeline-error-playht-invalid-emotion"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri,
            "pipeline-error-playht-voice-must-be-a-valid-voice-manifest-uri"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht401Unauthorized,
            "pipeline-error-playht-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht403ForbiddenOutOfCharacters,
            "pipeline-error-playht-403-forbidden-out-of-characters"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht403ForbiddenApiAccessNotAvailable,
            "pipeline-error-playht-403-forbidden-api-access-not-available"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht429ExceededQuota,
            "pipeline-error-playht-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht502GatewayError,
            "pipeline-error-playht-502-gateway-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorPlayht504GatewayError,
            "pipeline-error-playht-504-gateway-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtRequestTimedOut,
            "call.in-progress.error-vapifault-playht-request-timed-out"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtInvalidVoice,
            "call.in-progress.error-vapifault-playht-invalid-voice"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtUnexpectedError,
            "call.in-progress.error-vapifault-playht-unexpected-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtOutOfCredits,
            "call.in-progress.error-vapifault-playht-out-of-credits"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtInvalidEmotion,
            "call.in-progress.error-vapifault-playht-invalid-emotion"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri,
            "call.in-progress.error-vapifault-playht-voice-must-be-a-valid-voice-manifest-uri"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayht401Unauthorized,
            "call.in-progress.error-vapifault-playht-401-unauthorized"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters,
            "call.in-progress.error-vapifault-playht-403-forbidden-out-of-characters"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable,
            "call.in-progress.error-vapifault-playht-403-forbidden-api-access-not-available"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultPlayht429ExceededQuota,
            "call.in-progress.error-vapifault-playht-429-exceeded-quota"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPlayht502GatewayError,
            "call.in-progress.error-providerfault-playht-502-gateway-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultPlayht504GatewayError,
            "call.in-progress.error-providerfault-playht-504-gateway-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorCustomTranscriberFailed,
            "pipeline-error-custom-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultCustomTranscriberFailed,
            "call.in-progress.error-vapifault-custom-transcriber-failed"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination,
            "pipeline-error-deepgram-returning-400-no-such-model-language-tier-combination"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning401InvalidCredentials,
            "pipeline-error-deepgram-returning-401-invalid-credentials"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning403ModelAccessDenied,
            "pipeline-error-deepgram-returning-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning404NotFound,
            "pipeline-error-deepgram-returning-404-not-found"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning500InvalidJson,
            "pipeline-error-deepgram-returning-500-invalid-json"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning502NetworkError,
            "pipeline-error-deepgram-returning-502-network-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturning502BadGatewayEhostunreach,
            "pipeline-error-deepgram-returning-502-bad-gateway-ehostunreach"
        },
        {
            ServerMessageEndOfCallReportEndedReason.PipelineErrorDeepgramReturningEconnreset,
            "pipeline-error-deepgram-returning-econnreset"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination,
            "call.in-progress.error-vapifault-deepgram-returning-400-no-such-model-language-tier-combination"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials,
            "call.in-progress.error-vapifault-deepgram-returning-401-invalid-credentials"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramReturning404NotFound,
            "call.in-progress.error-vapifault-deepgram-returning-404-not-found"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied,
            "call.in-progress.error-vapifault-deepgram-returning-403-model-access-denied"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson,
            "call.in-progress.error-providerfault-deepgram-returning-500-invalid-json"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepgramReturning502NetworkError,
            "call.in-progress.error-providerfault-deepgram-returning-502-network-error"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach,
            "call.in-progress.error-providerfault-deepgram-returning-502-bad-gateway-ehostunreach"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorWarmTransferMaxDuration,
            "call.in-progress.error-warm-transfer-max-duration"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorWarmTransferAssistantCancelled,
            "call.in-progress.error-warm-transfer-assistant-cancelled"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorWarmTransferSilenceTimeout,
            "call.in-progress.error-warm-transfer-silence-timeout"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorWarmTransferMicrophoneTimeout,
            "call.in-progress.error-warm-transfer-microphone-timeout"
        },
        { ServerMessageEndOfCallReportEndedReason.AssistantEndedCall, "assistant-ended-call" },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantSaidEndCallPhrase,
            "assistant-said-end-call-phrase"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantEndedCallWithHangupTask,
            "assistant-ended-call-with-hangup-task"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantEndedCallAfterMessageSpoken,
            "assistant-ended-call-after-message-spoken"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantForwardedCall,
            "assistant-forwarded-call"
        },
        {
            ServerMessageEndOfCallReportEndedReason.AssistantJoinTimedOut,
            "assistant-join-timed-out"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorAssistantDidNotReceiveCustomerAudio,
            "call.in-progress.error-assistant-did-not-receive-customer-audio"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorTransferFailed,
            "call.in-progress.error-transfer-failed"
        },
        { ServerMessageEndOfCallReportEndedReason.CustomerBusy, "customer-busy" },
        { ServerMessageEndOfCallReportEndedReason.CustomerEndedCall, "customer-ended-call" },
        {
            ServerMessageEndOfCallReportEndedReason.CustomerEndedCallBeforeWarmTransfer,
            "customer-ended-call-before-warm-transfer"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CustomerEndedCallAfterWarmTransferAttempt,
            "customer-ended-call-after-warm-transfer-attempt"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CustomerEndedCallDuringTransfer,
            "customer-ended-call-during-transfer"
        },
        { ServerMessageEndOfCallReportEndedReason.CustomerDidNotAnswer, "customer-did-not-answer" },
        {
            ServerMessageEndOfCallReportEndedReason.CustomerDidNotGiveMicrophonePermission,
            "customer-did-not-give-microphone-permission"
        },
        { ServerMessageEndOfCallReportEndedReason.ExceededMaxDuration, "exceeded-max-duration" },
        { ServerMessageEndOfCallReportEndedReason.ManuallyCanceled, "manually-canceled" },
        {
            ServerMessageEndOfCallReportEndedReason.PhoneCallProviderClosedWebsocket,
            "phone-call-provider-closed-websocket"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallForwardingOperatorBusy,
            "call.forwarding.operator-busy"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallForwardingNoAnswer,
            "call.forwarding.no-answer"
        },
        { ServerMessageEndOfCallReportEndedReason.SilenceTimedOut, "silence-timed-out" },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip403Forbidden,
            "call.in-progress.error-providerfault-outbound-sip-403-forbidden"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired,
            "call.in-progress.error-providerfault-outbound-sip-407-proxy-authentication-required"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip408RequestTimeout,
            "call.in-progress.error-providerfault-outbound-sip-408-request-timeout"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable,
            "call.in-progress.error-providerfault-outbound-sip-480-temporarily-unavailable"
        },
        {
            ServerMessageEndOfCallReportEndedReason.SipOutboundUnallocatedNumber,
            "sip-outbound-unallocated-number"
        },
        {
            ServerMessageEndOfCallReportEndedReason.SipOutboundCarrierReleasedCall,
            "sip-outbound-carrier-released-call"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallRingingHookExecutedSay,
            "call.ringing.hook-executed-say"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallRingingHookExecutedTransfer,
            "call.ringing.hook-executed-transfer"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallEndingHookExecutedSay,
            "call.ending.hook-executed-say"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallEndingHookExecutedTransfer,
            "call.ending.hook-executed-transfer"
        },
        {
            ServerMessageEndOfCallReportEndedReason.CallRingingSipInboundCallerHungupBeforeCallConnect,
            "call.ringing.sip-inbound-caller-hungup-before-call-connect"
        },
        {
            ServerMessageEndOfCallReportEndedReason.TwilioFailedToConnectCall,
            "twilio-failed-to-connect-call"
        },
        {
            ServerMessageEndOfCallReportEndedReason.TwilioReportedCustomerMisdialed,
            "twilio-reported-customer-misdialed"
        },
        { ServerMessageEndOfCallReportEndedReason.VonageRejected, "vonage-rejected" },
        { ServerMessageEndOfCallReportEndedReason.Voicemail, "voicemail" },
        { ServerMessageEndOfCallReportEndedReason.CallDeleted, "call-deleted" },
    };

    public override ServerMessageEndOfCallReportEndedReason Read(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception("The JSON value could not be read as a string.");
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void Write(
        global::System.Text.Json.Utf8JsonWriter writer,
        ServerMessageEndOfCallReportEndedReason value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ServerMessageEndOfCallReportEndedReason ReadAsPropertyName(
        ref global::System.Text.Json.Utf8JsonReader reader,
        global::System.Type typeToConvert,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        var stringValue =
            reader.GetString()
            ?? throw new global::System.Exception(
                "The JSON property name could not be read as a string."
            );
        return _stringToEnum.TryGetValue(stringValue, out var enumValue) ? enumValue : default;
    }

    public override void WriteAsPropertyName(
        global::System.Text.Json.Utf8JsonWriter writer,
        ServerMessageEndOfCallReportEndedReason value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
