using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ProviderFailedDetailsReasonSerializer))]
public enum ProviderFailedDetailsReason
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

internal class ProviderFailedDetailsReasonSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ProviderFailedDetailsReason>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ProviderFailedDetailsReason
    > _stringToEnum = new()
    {
        {
            "call.in-progress.error-vapifault-guardrail-evaluation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGuardrailEvaluationFailed
        },
        {
            "call.in-progress.error-vapifault-guardrail-playback-timeout",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGuardrailPlaybackTimeout
        },
        {
            "call.in-progress.guardrail-blocked",
            ProviderFailedDetailsReason.CallInProgressGuardrailBlocked
        },
        {
            "call.in-progress.error-vapifault-call-start-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCallStartFailed
        },
        {
            "call.in-progress.error-vapifault-assistant-handoff-start-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssistantHandoffStartFailed
        },
        {
            "call-start-error-neither-assistant-nor-server-set",
            ProviderFailedDetailsReason.CallStartErrorNeitherAssistantNorServerSet
        },
        { "assistant-request-failed", ProviderFailedDetailsReason.AssistantRequestFailed },
        {
            "assistant-request-returned-error",
            ProviderFailedDetailsReason.AssistantRequestReturnedError
        },
        {
            "assistant-request-returned-unspeakable-error",
            ProviderFailedDetailsReason.AssistantRequestReturnedUnspeakableError
        },
        {
            "assistant-request-returned-invalid-assistant",
            ProviderFailedDetailsReason.AssistantRequestReturnedInvalidAssistant
        },
        {
            "assistant-request-returned-no-assistant",
            ProviderFailedDetailsReason.AssistantRequestReturnedNoAssistant
        },
        {
            "assistant-request-returned-forwarding-phone-number",
            ProviderFailedDetailsReason.AssistantRequestReturnedForwardingPhoneNumber
        },
        { "scheduled-call-deleted", ProviderFailedDetailsReason.ScheduledCallDeleted },
        {
            "call.start.error-vapifault-get-org",
            ProviderFailedDetailsReason.CallStartErrorVapifaultGetOrg
        },
        {
            "call.start.error-vapifault-get-subscription",
            ProviderFailedDetailsReason.CallStartErrorVapifaultGetSubscription
        },
        {
            "call.start.error-get-assistant",
            ProviderFailedDetailsReason.CallStartErrorGetAssistant
        },
        {
            "call.start.error-get-phone-number",
            ProviderFailedDetailsReason.CallStartErrorGetPhoneNumber
        },
        { "call.start.error-get-customer", ProviderFailedDetailsReason.CallStartErrorGetCustomer },
        {
            "call.start.error-get-resources-validation",
            ProviderFailedDetailsReason.CallStartErrorGetResourcesValidation
        },
        {
            "call.start.error-vapi-number-international",
            ProviderFailedDetailsReason.CallStartErrorVapiNumberInternational
        },
        {
            "call.start.error-vapi-number-outbound-daily-limit",
            ProviderFailedDetailsReason.CallStartErrorVapiNumberOutboundDailyLimit
        },
        {
            "call.start.error-get-transport",
            ProviderFailedDetailsReason.CallStartErrorGetTransport
        },
        {
            "call.start.error-twilio-credential-rejected",
            ProviderFailedDetailsReason.CallStartErrorTwilioCredentialRejected
        },
        {
            "call.start.error-subscription-wallet-does-not-exist",
            ProviderFailedDetailsReason.CallStartErrorSubscriptionWalletDoesNotExist
        },
        {
            "call.start.error-fraud-check-failed",
            ProviderFailedDetailsReason.CallStartErrorFraudCheckFailed
        },
        {
            "call.start.error-subscription-frozen",
            ProviderFailedDetailsReason.CallStartErrorSubscriptionFrozen
        },
        {
            "call.start.error-subscription-insufficient-credits",
            ProviderFailedDetailsReason.CallStartErrorSubscriptionInsufficientCredits
        },
        {
            "call.start.error-subscription-upgrade-failed",
            ProviderFailedDetailsReason.CallStartErrorSubscriptionUpgradeFailed
        },
        {
            "call.start.error-subscription-concurrency-limit-reached",
            ProviderFailedDetailsReason.CallStartErrorSubscriptionConcurrencyLimitReached
        },
        {
            "call.start.error-enterprise-feature-not-available-recording-consent",
            ProviderFailedDetailsReason.CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent
        },
        {
            "call.start.assistant-version-error-validation",
            ProviderFailedDetailsReason.CallStartAssistantVersionErrorValidation
        },
        {
            "call.start.squad-version-error-validation",
            ProviderFailedDetailsReason.CallStartSquadVersionErrorValidation
        },
        { "assistant-not-valid", ProviderFailedDetailsReason.AssistantNotValid },
        {
            "call.start.error-vapifault-database-error",
            ProviderFailedDetailsReason.CallStartErrorVapifaultDatabaseError
        },
        { "assistant-not-found", ProviderFailedDetailsReason.AssistantNotFound },
        {
            "call.in-progress.error-vapifault-vapi-transcriber-retired-model",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiTranscriberRetiredModel
        },
        {
            "pipeline-error-assembly-ai-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiVoiceFailed
        },
        {
            "pipeline-error-openai-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorOpenaiVoiceFailed
        },
        {
            "pipeline-error-cartesia-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorCartesiaVoiceFailed
        },
        {
            "pipeline-error-cartesia-voice-invalid-config",
            ProviderFailedDetailsReason.PipelineErrorCartesiaVoiceInvalidConfig
        },
        {
            "pipeline-error-deepgram-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorDeepgramVoiceFailed
        },
        {
            "pipeline-error-deepgram-voice-invalid-config",
            ProviderFailedDetailsReason.PipelineErrorDeepgramVoiceInvalidConfig
        },
        {
            "pipeline-error-eleven-labs-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceFailed
        },
        {
            "pipeline-error-playht-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorPlayhtVoiceFailed
        },
        {
            "pipeline-error-lmnt-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorLmntVoiceFailed
        },
        {
            "pipeline-error-azure-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorAzureVoiceFailed
        },
        {
            "pipeline-error-rime-ai-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorRimeAiVoiceFailed
        },
        {
            "pipeline-error-smallest-ai-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorSmallestAiVoiceFailed
        },
        {
            "pipeline-error-vapi-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorVapiVoiceFailed
        },
        {
            "pipeline-error-neuphonic-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorNeuphonicVoiceFailed
        },
        {
            "pipeline-error-hume-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorHumeVoiceFailed
        },
        {
            "pipeline-error-sesame-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorSesameVoiceFailed
        },
        {
            "pipeline-error-inworld-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorInworldVoiceFailed
        },
        {
            "pipeline-error-minimax-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorMinimaxVoiceFailed
        },
        {
            "pipeline-error-wellsaid-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorWellsaidVoiceFailed
        },
        {
            "pipeline-error-xai-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorXaiVoiceFailed
        },
        {
            "pipeline-error-microsoft-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorMicrosoftVoiceFailed
        },
        {
            "pipeline-error-microsoft-voice-request-canceled",
            ProviderFailedDetailsReason.PipelineErrorMicrosoftVoiceRequestCanceled
        },
        {
            "pipeline-error-tavus-video-failed",
            ProviderFailedDetailsReason.PipelineErrorTavusVideoFailed
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-openai-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenaiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-cartesia-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-cartesia-voice-invalid-config",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaVoiceInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-deepgram-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-deepgram-voice-invalid-config",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramVoiceInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-playht-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-lmnt-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultLmntVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-azure-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-rime-ai-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRimeAiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-smallest-ai-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSmallestAiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-neuphonic-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultNeuphonicVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-hume-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultHumeVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-sesame-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSesameVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-inworld-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInworldVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-minimax-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimaxVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-wellsaid-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultWellsaidVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-xai-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-microsoft-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMicrosoftVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-tavus-video-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTavusVideoFailed
        },
        {
            "pipeline-error-vapi-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorVapiLlmFailed
        },
        {
            "pipeline-error-vapi-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorVapi400BadRequestValidationFailed
        },
        {
            "pipeline-error-vapi-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorVapi401Unauthorized
        },
        {
            "pipeline-error-vapi-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorVapi403ModelAccessDenied
        },
        {
            "pipeline-error-vapi-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorVapi429ExceededQuota
        },
        {
            "pipeline-error-vapi-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorVapi500ServerError
        },
        {
            "pipeline-error-vapi-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorVapi503ServerOverloadedError
        },
        {
            "call.in-progress.error-providerfault-vapi-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-vapi-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-vapi-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-vapi-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapi500ServerError
        },
        {
            "call.in-progress.error-providerfault-vapi-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapi503ServerOverloadedError
        },
        {
            "pipeline-error-vapi-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorVapiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiTranscriberFailed
        },
        {
            "call.in-progress.error-providerfault-vapi-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiTranscriberFailed
        },
        {
            "call.in-progress.error-providerfault-vapi-voice-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiVoiceFailed
        },
        {
            "pipeline-error-deepgram-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberFailed
        },
        {
            "pipeline-error-deepgram-transcriber-api-key-missing",
            ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberApiKeyMissing
        },
        {
            "pipeline-error-deepgram-transcriber-invalid-config",
            ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-deepgram-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-deepgram-transcriber-invalid-config",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramTranscriberInvalidConfig
        },
        {
            "pipeline-error-gladia-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorGladiaTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-gladia-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGladiaTranscriberFailed
        },
        {
            "pipeline-error-speechmatics-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorSpeechmaticsTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-speechmatics-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed
        },
        {
            "pipeline-error-assembly-ai-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiTranscriberFailed
        },
        {
            "pipeline-error-assembly-ai-returning-400-insufficent-funds",
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning400InsufficentFunds
        },
        {
            "pipeline-error-assembly-ai-returning-400-paid-only-feature",
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning400PaidOnlyFeature
        },
        {
            "pipeline-error-assembly-ai-returning-401-invalid-credentials",
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning401InvalidCredentials
        },
        {
            "pipeline-error-assembly-ai-returning-500-invalid-schema",
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning500InvalidSchema
        },
        {
            "pipeline-error-assembly-ai-returning-500-word-boost-parsing-failed",
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning500WordBoostParsingFailed
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-400-insufficent-funds",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-400-paid-only-feature",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-401-invalid-credentials",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-500-invalid-schema",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-500-word-boost-parsing-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed
        },
        {
            "pipeline-error-talkscriber-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorTalkscriberTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-talkscriber-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTalkscriberTranscriberFailed
        },
        {
            "pipeline-error-azure-speech-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorAzureSpeechTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-azure-speech-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureSpeechTranscriberFailed
        },
        {
            "pipeline-error-eleven-labs-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsTranscriberFailed
        },
        {
            "pipeline-error-google-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorGoogleTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-google-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogleTranscriberFailed
        },
        {
            "pipeline-error-openai-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorOpenaiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-openai-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenaiTranscriberFailed
        },
        {
            "pipeline-error-soniox-transcriber-auth-failed",
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberAuthFailed
        },
        {
            "pipeline-error-soniox-transcriber-rate-limited",
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberRateLimited
        },
        {
            "pipeline-error-soniox-transcriber-invalid-config",
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberInvalidConfig
        },
        {
            "pipeline-error-soniox-transcriber-server-error",
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberServerError
        },
        {
            "pipeline-error-soniox-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-auth-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberAuthFailed
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-rate-limited",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberRateLimited
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-invalid-config",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberServerError
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberFailed
        },
        {
            "pipeline-error-xai-transcriber-auth-failed",
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberAuthFailed
        },
        {
            "pipeline-error-xai-transcriber-rate-limited",
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberRateLimited
        },
        {
            "pipeline-error-xai-transcriber-invalid-config",
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberInvalidConfig
        },
        {
            "pipeline-error-xai-transcriber-server-error",
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberServerError
        },
        {
            "pipeline-error-xai-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-auth-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberAuthFailed
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-rate-limited",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberRateLimited
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-invalid-config",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberServerError
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberFailed
        },
        {
            "pipeline-error-reson8-transcriber-auth-failed",
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberAuthFailed
        },
        {
            "pipeline-error-reson8-transcriber-rate-limited",
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberRateLimited
        },
        {
            "pipeline-error-reson8-transcriber-invalid-config",
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberInvalidConfig
        },
        {
            "pipeline-error-reson8-transcriber-closed",
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberClosed
        },
        {
            "pipeline-error-reson8-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-auth-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberAuthFailed
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-rate-limited",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberRateLimited
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-invalid-config",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-closed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberClosed
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberFailed
        },
        {
            "pipeline-error-cartesia-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorCartesiaTranscriberFailed
        },
        {
            "pipeline-error-cartesia-transcriber-invalid-config",
            ProviderFailedDetailsReason.PipelineErrorCartesiaTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-cartesia-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-cartesia-transcriber-invalid-config",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-pipeline-no-available-llm-model",
            ProviderFailedDetailsReason.CallInProgressErrorPipelineNoAvailableLlmModel
        },
        { "worker-shutdown", ProviderFailedDetailsReason.WorkerShutdown },
        { "vonage-disconnected", ProviderFailedDetailsReason.VonageDisconnected },
        { "vonage-failed-to-connect-call", ProviderFailedDetailsReason.VonageFailedToConnectCall },
        { "vonage-completed", ProviderFailedDetailsReason.VonageCompleted },
        {
            "phone-call-provider-bypass-enabled-but-no-call-received",
            ProviderFailedDetailsReason.PhoneCallProviderBypassEnabledButNoCallReceived
        },
        {
            "call.in-progress.error-providerfault-transport-never-connected",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTransportNeverConnected
        },
        {
            "call.start.error-vapifault-worker-not-available",
            ProviderFailedDetailsReason.CallStartErrorVapifaultWorkerNotAvailable
        },
        {
            "call.in-progress.error-vapifault-worker-not-available",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultWorkerNotAvailable
        },
        {
            "call.in-progress.error-vapifault-transport-never-connected",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTransportNeverConnected
        },
        {
            "call.in-progress.error-vapifault-transport-connected-but-call-not-active",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTransportConnectedButCallNotActive
        },
        {
            "call.in-progress.error-vapifault-call-started-but-connection-to-transport-missing",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing
        },
        {
            "call.in-progress.error-vapifault-worker-died",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultWorkerDied
        },
        {
            "call.in-progress.twilio-completed-call",
            ProviderFailedDetailsReason.CallInProgressTwilioCompletedCall
        },
        {
            "call.in-progress.sip-completed-call",
            ProviderFailedDetailsReason.CallInProgressSipCompletedCall
        },
        {
            "call.in-progress.error-sip-inbound-call-failed-to-connect",
            ProviderFailedDetailsReason.CallInProgressErrorSipInboundCallFailedToConnect
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-503-service-unavailable",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable
        },
        {
            "call.in-progress.error-sip-outbound-call-failed-to-connect",
            ProviderFailedDetailsReason.CallInProgressErrorSipOutboundCallFailedToConnect
        },
        {
            "call.ringing.error-sip-inbound-call-failed-to-connect",
            ProviderFailedDetailsReason.CallRingingErrorSipInboundCallFailedToConnect
        },
        {
            "call.in-progress.error-providerfault-openai-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenaiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-azure-openai-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenaiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-groq-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroqLlmFailed
        },
        {
            "call.in-progress.error-providerfault-google-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogleLlmFailed
        },
        {
            "call.in-progress.error-providerfault-xai-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXaiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-rime-ai-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRimeAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-mistral-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistralLlmFailed
        },
        {
            "call.in-progress.error-providerfault-minimax-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimaxLlmFailed
        },
        {
            "call.in-progress.error-providerfault-inflection-ai-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-cerebras-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebrasLlmFailed
        },
        {
            "call.in-progress.error-providerfault-deep-seek-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeekLlmFailed
        },
        {
            "call.in-progress.error-providerfault-baseten-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBasetenLlmFailed
        },
        {
            "call.in-progress.error-vapifault-chat-pipeline-failed-to-start",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultChatPipelineFailedToStart
        },
        {
            "call.in-progress.error-configfault-model-unsupported-in-squad",
            ProviderFailedDetailsReason.CallInProgressErrorConfigfaultModelUnsupportedInSquad
        },
        {
            "call.in-progress.error-configfault-transport-unsupported-for-model",
            ProviderFailedDetailsReason.CallInProgressErrorConfigfaultTransportUnsupportedForModel
        },
        {
            "pipeline-error-openai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorOpenai400BadRequestValidationFailed
        },
        {
            "pipeline-error-openai-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorOpenai401Unauthorized
        },
        {
            "pipeline-error-openai-401-incorrect-api-key",
            ProviderFailedDetailsReason.PipelineErrorOpenai401IncorrectApiKey
        },
        {
            "pipeline-error-openai-401-account-not-in-organization",
            ProviderFailedDetailsReason.PipelineErrorOpenai401AccountNotInOrganization
        },
        {
            "pipeline-error-openai-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorOpenai403ModelAccessDenied
        },
        {
            "pipeline-error-openai-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorOpenai429ExceededQuota
        },
        {
            "pipeline-error-openai-429-rate-limit-reached",
            ProviderFailedDetailsReason.PipelineErrorOpenai429RateLimitReached
        },
        {
            "pipeline-error-openai-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorOpenai500ServerError
        },
        {
            "pipeline-error-openai-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-openai-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorOpenaiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-openai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-openai-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-openai-401-incorrect-api-key",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401IncorrectApiKey
        },
        {
            "call.in-progress.error-vapifault-openai-401-account-not-in-organization",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401AccountNotInOrganization
        },
        {
            "call.in-progress.error-vapifault-openai-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-openai-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai429ExceededQuota
        },
        {
            "call.in-progress.error-vapifault-openai-429-rate-limit-reached",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai429RateLimitReached
        },
        {
            "call.in-progress.error-providerfault-openai-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenai500ServerError
        },
        {
            "call.in-progress.error-providerfault-openai-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-azure-openai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai400BadRequestValidationFailed
        },
        {
            "pipeline-error-azure-openai-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai401Unauthorized
        },
        {
            "pipeline-error-azure-openai-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai403ModelAccessDenied
        },
        {
            "pipeline-error-azure-openai-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai429ExceededQuota
        },
        {
            "pipeline-error-azure-openai-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai500ServerError
        },
        {
            "pipeline-error-azure-openai-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-azure-openai-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorAzureOpenaiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-azure-openai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-azure-openai-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-azure-openai-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-azure-openai-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-azure-openai-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenai500ServerError
        },
        {
            "call.in-progress.error-providerfault-azure-openai-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-google-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorGoogle400BadRequestValidationFailed
        },
        {
            "pipeline-error-google-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorGoogle401Unauthorized
        },
        {
            "pipeline-error-google-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorGoogle403ModelAccessDenied
        },
        {
            "pipeline-error-google-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorGoogle429ExceededQuota
        },
        {
            "pipeline-error-google-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorGoogle500ServerError
        },
        {
            "pipeline-error-google-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorGoogle503ServerOverloadedError
        },
        {
            "pipeline-error-google-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorGoogleLlmFailed
        },
        {
            "pipeline-error-rime-ai-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorRimeAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-google-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-google-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-google-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-google-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-google-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogle500ServerError
        },
        {
            "call.in-progress.error-providerfault-google-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogle503ServerOverloadedError
        },
        {
            "call.in-progress.error-vapifault-phonic-not-available",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPhonicNotAvailable
        },
        {
            "call.in-progress.error-providerfault-phonic-realtime-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPhonicRealtimeFailed
        },
        {
            "pipeline-error-xai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorXai400BadRequestValidationFailed
        },
        {
            "pipeline-error-xai-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorXai401Unauthorized
        },
        {
            "pipeline-error-xai-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorXai403ModelAccessDenied
        },
        {
            "pipeline-error-xai-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorXai429ExceededQuota
        },
        {
            "pipeline-error-xai-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorXai500ServerError
        },
        {
            "pipeline-error-xai-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorXai503ServerOverloadedError
        },
        { "pipeline-error-xai-llm-failed", ProviderFailedDetailsReason.PipelineErrorXaiLlmFailed },
        {
            "call.in-progress.error-vapifault-xai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-xai-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-xai-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-xai-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-xai-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXai500ServerError
        },
        {
            "call.in-progress.error-providerfault-xai-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXai503ServerOverloadedError
        },
        {
            "pipeline-error-baseten-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorBaseten400BadRequestValidationFailed
        },
        {
            "pipeline-error-baseten-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorBaseten401Unauthorized
        },
        {
            "pipeline-error-baseten-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorBaseten403ModelAccessDenied
        },
        {
            "pipeline-error-baseten-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorBaseten429ExceededQuota
        },
        {
            "pipeline-error-baseten-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorBaseten500ServerError
        },
        {
            "pipeline-error-baseten-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorBaseten503ServerOverloadedError
        },
        {
            "pipeline-error-baseten-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorBasetenLlmFailed
        },
        {
            "call.in-progress.error-vapifault-baseten-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-baseten-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-baseten-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-baseten-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-baseten-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBaseten500ServerError
        },
        {
            "call.in-progress.error-providerfault-baseten-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBaseten503ServerOverloadedError
        },
        {
            "pipeline-error-mistral-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorMistral400BadRequestValidationFailed
        },
        {
            "pipeline-error-mistral-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorMistral401Unauthorized
        },
        {
            "pipeline-error-mistral-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorMistral403ModelAccessDenied
        },
        {
            "pipeline-error-mistral-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorMistral429ExceededQuota
        },
        {
            "pipeline-error-mistral-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorMistral500ServerError
        },
        {
            "pipeline-error-mistral-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorMistral503ServerOverloadedError
        },
        {
            "pipeline-error-mistral-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorMistralLlmFailed
        },
        {
            "call.in-progress.error-vapifault-mistral-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-mistral-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-mistral-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-mistral-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-mistral-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistral500ServerError
        },
        {
            "call.in-progress.error-providerfault-mistral-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistral503ServerOverloadedError
        },
        {
            "pipeline-error-minimax-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorMinimax400BadRequestValidationFailed
        },
        {
            "pipeline-error-minimax-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorMinimax401Unauthorized
        },
        {
            "pipeline-error-minimax-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorMinimax403ModelAccessDenied
        },
        {
            "pipeline-error-minimax-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorMinimax429ExceededQuota
        },
        {
            "pipeline-error-minimax-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorMinimax500ServerError
        },
        {
            "pipeline-error-minimax-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorMinimax503ServerOverloadedError
        },
        {
            "pipeline-error-minimax-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorMinimaxLlmFailed
        },
        {
            "call.in-progress.error-vapifault-minimax-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-minimax-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-minimax-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-minimax-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-minimax-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimax500ServerError
        },
        {
            "call.in-progress.error-providerfault-minimax-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimax503ServerOverloadedError
        },
        {
            "pipeline-error-inflection-ai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorInflectionAi400BadRequestValidationFailed
        },
        {
            "pipeline-error-inflection-ai-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorInflectionAi401Unauthorized
        },
        {
            "pipeline-error-inflection-ai-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorInflectionAi403ModelAccessDenied
        },
        {
            "pipeline-error-inflection-ai-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorInflectionAi429ExceededQuota
        },
        {
            "pipeline-error-inflection-ai-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorInflectionAi500ServerError
        },
        {
            "pipeline-error-inflection-ai-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorInflectionAi503ServerOverloadedError
        },
        {
            "pipeline-error-inflection-ai-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorInflectionAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-inflection-ai-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAi500ServerError
        },
        {
            "call.in-progress.error-providerfault-inflection-ai-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError
        },
        {
            "pipeline-error-deep-seek-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorDeepSeek400BadRequestValidationFailed
        },
        {
            "pipeline-error-deep-seek-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorDeepSeek401Unauthorized
        },
        {
            "pipeline-error-deep-seek-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorDeepSeek403ModelAccessDenied
        },
        {
            "pipeline-error-deep-seek-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorDeepSeek429ExceededQuota
        },
        {
            "pipeline-error-deep-seek-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorDeepSeek500ServerError
        },
        {
            "pipeline-error-deep-seek-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorDeepSeek503ServerOverloadedError
        },
        {
            "pipeline-error-deep-seek-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorDeepSeekLlmFailed
        },
        {
            "call.in-progress.error-vapifault-deep-seek-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-deep-seek-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-deep-seek-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-deep-seek-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-deep-seek-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeek500ServerError
        },
        {
            "call.in-progress.error-providerfault-deep-seek-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError
        },
        {
            "pipeline-error-groq-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorGroq400BadRequestValidationFailed
        },
        {
            "pipeline-error-groq-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorGroq401Unauthorized
        },
        {
            "pipeline-error-groq-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorGroq403ModelAccessDenied
        },
        {
            "pipeline-error-groq-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorGroq429ExceededQuota
        },
        {
            "pipeline-error-groq-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorGroq500ServerError
        },
        {
            "pipeline-error-groq-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorGroq503ServerOverloadedError
        },
        {
            "pipeline-error-groq-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorGroqLlmFailed
        },
        {
            "call.in-progress.error-vapifault-groq-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-groq-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-groq-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-groq-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-groq-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroq500ServerError
        },
        {
            "call.in-progress.error-providerfault-groq-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroq503ServerOverloadedError
        },
        {
            "pipeline-error-cerebras-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorCerebras400BadRequestValidationFailed
        },
        {
            "pipeline-error-cerebras-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorCerebras401Unauthorized
        },
        {
            "pipeline-error-cerebras-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorCerebras403ModelAccessDenied
        },
        {
            "pipeline-error-cerebras-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorCerebras429ExceededQuota
        },
        {
            "pipeline-error-cerebras-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorCerebras500ServerError
        },
        {
            "pipeline-error-cerebras-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorCerebras503ServerOverloadedError
        },
        {
            "pipeline-error-cerebras-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorCerebrasLlmFailed
        },
        {
            "call.in-progress.error-vapifault-cerebras-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-cerebras-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-cerebras-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-cerebras-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-cerebras-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebras500ServerError
        },
        {
            "call.in-progress.error-providerfault-cerebras-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebras503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorAnthropic400BadRequestValidationFailed
        },
        {
            "pipeline-error-anthropic-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorAnthropic401Unauthorized
        },
        {
            "pipeline-error-anthropic-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorAnthropic403ModelAccessDenied
        },
        {
            "pipeline-error-anthropic-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorAnthropic429ExceededQuota
        },
        {
            "pipeline-error-anthropic-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorAnthropic500ServerError
        },
        {
            "pipeline-error-anthropic-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorAnthropic503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorAnthropicLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anthropic-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anthropic-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anthropic-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anthropic-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropic500ServerError
        },
        {
            "call.in-progress.error-providerfault-anthropic-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-bedrock-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock400BadRequestValidationFailed
        },
        {
            "pipeline-error-anthropic-bedrock-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock401Unauthorized
        },
        {
            "pipeline-error-anthropic-bedrock-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock403ModelAccessDenied
        },
        {
            "pipeline-error-anthropic-bedrock-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock429ExceededQuota
        },
        {
            "pipeline-error-anthropic-bedrock-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock500ServerError
        },
        {
            "pipeline-error-anthropic-bedrock-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-bedrock-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrockLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anthropic-bedrock-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anthropic-bedrock-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrock500ServerError
        },
        {
            "call.in-progress.error-providerfault-anthropic-bedrock-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-vertex-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex400BadRequestValidationFailed
        },
        {
            "pipeline-error-anthropic-vertex-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex401Unauthorized
        },
        {
            "pipeline-error-anthropic-vertex-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex403ModelAccessDenied
        },
        {
            "pipeline-error-anthropic-vertex-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex429ExceededQuota
        },
        {
            "pipeline-error-anthropic-vertex-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex500ServerError
        },
        {
            "pipeline-error-anthropic-vertex-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-vertex-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertexLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anthropic-vertex-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertexLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anthropic-vertex-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertex500ServerError
        },
        {
            "call.in-progress.error-providerfault-anthropic-vertex-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError
        },
        {
            "pipeline-error-together-ai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorTogetherAi400BadRequestValidationFailed
        },
        {
            "pipeline-error-together-ai-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorTogetherAi401Unauthorized
        },
        {
            "pipeline-error-together-ai-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorTogetherAi403ModelAccessDenied
        },
        {
            "pipeline-error-together-ai-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorTogetherAi429ExceededQuota
        },
        {
            "pipeline-error-together-ai-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorTogetherAi500ServerError
        },
        {
            "pipeline-error-together-ai-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorTogetherAi503ServerOverloadedError
        },
        {
            "pipeline-error-together-ai-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorTogetherAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-together-ai-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-together-ai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-together-ai-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-together-ai-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-together-ai-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-together-ai-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAi500ServerError
        },
        {
            "call.in-progress.error-providerfault-together-ai-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError
        },
        {
            "pipeline-error-anyscale-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorAnyscale400BadRequestValidationFailed
        },
        {
            "pipeline-error-anyscale-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorAnyscale401Unauthorized
        },
        {
            "pipeline-error-anyscale-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorAnyscale403ModelAccessDenied
        },
        {
            "pipeline-error-anyscale-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorAnyscale429ExceededQuota
        },
        {
            "pipeline-error-anyscale-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorAnyscale500ServerError
        },
        {
            "pipeline-error-anyscale-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorAnyscale503ServerOverloadedError
        },
        {
            "pipeline-error-anyscale-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorAnyscaleLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anyscale-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscaleLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anyscale-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anyscale-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anyscale-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anyscale-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anyscale-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscale500ServerError
        },
        {
            "call.in-progress.error-providerfault-anyscale-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError
        },
        {
            "pipeline-error-openrouter-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorOpenrouter400BadRequestValidationFailed
        },
        {
            "pipeline-error-openrouter-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorOpenrouter401Unauthorized
        },
        {
            "pipeline-error-openrouter-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorOpenrouter403ModelAccessDenied
        },
        {
            "pipeline-error-openrouter-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorOpenrouter429ExceededQuota
        },
        {
            "pipeline-error-openrouter-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorOpenrouter500ServerError
        },
        {
            "pipeline-error-openrouter-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorOpenrouter503ServerOverloadedError
        },
        {
            "pipeline-error-openrouter-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorOpenrouterLlmFailed
        },
        {
            "call.in-progress.error-providerfault-openrouter-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouterLlmFailed
        },
        {
            "call.in-progress.error-vapifault-openrouter-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-openrouter-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-openrouter-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-openrouter-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-openrouter-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouter500ServerError
        },
        {
            "call.in-progress.error-providerfault-openrouter-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError
        },
        {
            "pipeline-error-perplexity-ai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi400BadRequestValidationFailed
        },
        {
            "pipeline-error-perplexity-ai-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi401Unauthorized
        },
        {
            "pipeline-error-perplexity-ai-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi403ModelAccessDenied
        },
        {
            "pipeline-error-perplexity-ai-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi429ExceededQuota
        },
        {
            "pipeline-error-perplexity-ai-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi500ServerError
        },
        {
            "pipeline-error-perplexity-ai-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi503ServerOverloadedError
        },
        {
            "pipeline-error-perplexity-ai-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorPerplexityAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-perplexity-ai-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-perplexity-ai-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAi500ServerError
        },
        {
            "call.in-progress.error-providerfault-perplexity-ai-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError
        },
        {
            "pipeline-error-deepinfra-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorDeepinfra400BadRequestValidationFailed
        },
        {
            "pipeline-error-deepinfra-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorDeepinfra401Unauthorized
        },
        {
            "pipeline-error-deepinfra-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorDeepinfra403ModelAccessDenied
        },
        {
            "pipeline-error-deepinfra-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorDeepinfra429ExceededQuota
        },
        {
            "pipeline-error-deepinfra-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorDeepinfra500ServerError
        },
        {
            "pipeline-error-deepinfra-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorDeepinfra503ServerOverloadedError
        },
        {
            "pipeline-error-deepinfra-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorDeepinfraLlmFailed
        },
        {
            "call.in-progress.error-providerfault-deepinfra-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfraLlmFailed
        },
        {
            "call.in-progress.error-vapifault-deepinfra-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-deepinfra-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-deepinfra-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-deepinfra-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-deepinfra-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfra500ServerError
        },
        {
            "call.in-progress.error-providerfault-deepinfra-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError
        },
        {
            "pipeline-error-runpod-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorRunpod400BadRequestValidationFailed
        },
        {
            "pipeline-error-runpod-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorRunpod401Unauthorized
        },
        {
            "pipeline-error-runpod-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorRunpod403ModelAccessDenied
        },
        {
            "pipeline-error-runpod-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorRunpod429ExceededQuota
        },
        {
            "pipeline-error-runpod-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorRunpod500ServerError
        },
        {
            "pipeline-error-runpod-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorRunpod503ServerOverloadedError
        },
        {
            "pipeline-error-runpod-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorRunpodLlmFailed
        },
        {
            "call.in-progress.error-providerfault-runpod-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpodLlmFailed
        },
        {
            "call.in-progress.error-vapifault-runpod-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-runpod-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-runpod-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-runpod-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-runpod-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpod500ServerError
        },
        {
            "call.in-progress.error-providerfault-runpod-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpod503ServerOverloadedError
        },
        {
            "pipeline-error-custom-llm-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.PipelineErrorCustomLlm400BadRequestValidationFailed
        },
        {
            "pipeline-error-custom-llm-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorCustomLlm401Unauthorized
        },
        {
            "pipeline-error-custom-llm-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorCustomLlm403ModelAccessDenied
        },
        {
            "pipeline-error-custom-llm-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorCustomLlm429ExceededQuota
        },
        {
            "pipeline-error-custom-llm-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorCustomLlm500ServerError
        },
        {
            "pipeline-error-custom-llm-503-server-overloaded-error",
            ProviderFailedDetailsReason.PipelineErrorCustomLlm503ServerOverloadedError
        },
        {
            "pipeline-error-custom-llm-llm-failed",
            ProviderFailedDetailsReason.PipelineErrorCustomLlmLlmFailed
        },
        {
            "call.in-progress.error-providerfault-custom-llm-llm-failed",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlmLlmFailed
        },
        {
            "call.in-progress.error-vapifault-custom-llm-400-bad-request-validation-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-custom-llm-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-custom-llm-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-custom-llm-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-custom-llm-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlm500ServerError
        },
        {
            "call.in-progress.error-providerfault-custom-llm-503-server-overloaded-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError
        },
        {
            "call.in-progress.error-pipeline-ws-model-connection-failed",
            ProviderFailedDetailsReason.CallInProgressErrorPipelineWsModelConnectionFailed
        },
        {
            "pipeline-error-custom-voice-failed",
            ProviderFailedDetailsReason.PipelineErrorCustomVoiceFailed
        },
        {
            "pipeline-error-cartesia-socket-hang-up",
            ProviderFailedDetailsReason.PipelineErrorCartesiaSocketHangUp
        },
        {
            "pipeline-error-cartesia-requested-payment",
            ProviderFailedDetailsReason.PipelineErrorCartesiaRequestedPayment
        },
        {
            "pipeline-error-cartesia-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorCartesia500ServerError
        },
        {
            "pipeline-error-cartesia-502-server-error",
            ProviderFailedDetailsReason.PipelineErrorCartesia502ServerError
        },
        {
            "pipeline-error-cartesia-503-server-error",
            ProviderFailedDetailsReason.PipelineErrorCartesia503ServerError
        },
        {
            "pipeline-error-cartesia-522-server-error",
            ProviderFailedDetailsReason.PipelineErrorCartesia522ServerError
        },
        {
            "call.in-progress.error-vapifault-cartesia-socket-hang-up",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaSocketHangUp
        },
        {
            "call.in-progress.error-vapifault-cartesia-requested-payment",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaRequestedPayment
        },
        {
            "call.in-progress.error-providerfault-cartesia-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia500ServerError
        },
        {
            "call.in-progress.error-providerfault-cartesia-502-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia502ServerError
        },
        {
            "call.in-progress.error-providerfault-cartesia-503-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia503ServerError
        },
        {
            "call.in-progress.error-providerfault-cartesia-522-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia522ServerError
        },
        {
            "pipeline-error-eleven-labs-voice-not-found",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFound
        },
        {
            "pipeline-error-eleven-labs-quota-exceeded",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsQuotaExceeded
        },
        {
            "pipeline-error-eleven-labs-unauthorized-access",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsUnauthorizedAccess
        },
        {
            "pipeline-error-eleven-labs-unauthorized-to-access-model",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsUnauthorizedToAccessModel
        },
        {
            "pipeline-error-eleven-labs-professional-voices-only-for-creator-plus",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus
        },
        {
            "pipeline-error-eleven-labs-blocked-free-plan-and-requested-upgrade",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-system-busy-and-requested-upgrade",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-voice-not-fine-tuned",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFineTuned
        },
        {
            "pipeline-error-eleven-labs-invalid-api-key",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsInvalidApiKey
        },
        {
            "pipeline-error-eleven-labs-invalid-voice-samples",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsInvalidVoiceSamples
        },
        {
            "pipeline-error-eleven-labs-voice-disabled-by-owner",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceDisabledByOwner
        },
        {
            "pipeline-error-eleven-labs-vapi-voice-disabled-by-owner",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVapiVoiceDisabledByOwner
        },
        {
            "pipeline-error-eleven-labs-blocked-account-in-probation",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedAccountInProbation
        },
        {
            "pipeline-error-eleven-labs-blocked-content-against-their-policy",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy
        },
        {
            "pipeline-error-eleven-labs-missing-samples-for-voice-clone",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsMissingSamplesForVoiceClone
        },
        {
            "pipeline-error-eleven-labs-voice-not-fine-tuned-and-cannot-be-used",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed
        },
        {
            "pipeline-error-eleven-labs-voice-not-allowed-for-free-users",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers
        },
        {
            "pipeline-error-eleven-labs-max-character-limit-exceeded",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsMaxCharacterLimitExceeded
        },
        {
            "pipeline-error-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification
        },
        {
            "pipeline-error-eleven-labs-unsupported-model",
            ProviderFailedDetailsReason.PipelineErrorElevenLabsUnsupportedModel
        },
        {
            "pipeline-error-eleven-labs-500-server-error",
            ProviderFailedDetailsReason.PipelineErrorElevenLabs500ServerError
        },
        {
            "pipeline-error-eleven-labs-503-server-error",
            ProviderFailedDetailsReason.PipelineErrorElevenLabs503ServerError
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-found",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFound
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-quota-exceeded",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsQuotaExceeded
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-access",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-to-access-model",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-professional-voices-only-for-creator-plus",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-free-plan-and-requested-upgrade",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-system-busy-and-requested-upgrade",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-invalid-api-key",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsInvalidApiKey
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-invalid-voice-samples",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-disabled-by-owner",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-account-in-probation",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-content-against-their-policy",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-missing-samples-for-voice-clone",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned-and-cannot-be-used",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-allowed-for-free-users",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-max-character-limit-exceeded",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-unsupported-model",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnsupportedModel
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-system-busy-and-requested-upgrade",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-voice-disabled-by-owner",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-vapi-voice-disabled-by-owner",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-500-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabs500ServerError
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-503-server-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabs503ServerError
        },
        {
            "pipeline-error-playht-request-timed-out",
            ProviderFailedDetailsReason.PipelineErrorPlayhtRequestTimedOut
        },
        {
            "pipeline-error-playht-invalid-voice",
            ProviderFailedDetailsReason.PipelineErrorPlayhtInvalidVoice
        },
        {
            "pipeline-error-playht-unexpected-error",
            ProviderFailedDetailsReason.PipelineErrorPlayhtUnexpectedError
        },
        {
            "pipeline-error-playht-out-of-credits",
            ProviderFailedDetailsReason.PipelineErrorPlayhtOutOfCredits
        },
        {
            "pipeline-error-playht-invalid-emotion",
            ProviderFailedDetailsReason.PipelineErrorPlayhtInvalidEmotion
        },
        {
            "pipeline-error-playht-voice-must-be-a-valid-voice-manifest-uri",
            ProviderFailedDetailsReason.PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri
        },
        {
            "pipeline-error-playht-401-unauthorized",
            ProviderFailedDetailsReason.PipelineErrorPlayht401Unauthorized
        },
        {
            "pipeline-error-playht-403-forbidden-out-of-characters",
            ProviderFailedDetailsReason.PipelineErrorPlayht403ForbiddenOutOfCharacters
        },
        {
            "pipeline-error-playht-403-forbidden-api-access-not-available",
            ProviderFailedDetailsReason.PipelineErrorPlayht403ForbiddenApiAccessNotAvailable
        },
        {
            "pipeline-error-playht-429-exceeded-quota",
            ProviderFailedDetailsReason.PipelineErrorPlayht429ExceededQuota
        },
        {
            "pipeline-error-playht-502-gateway-error",
            ProviderFailedDetailsReason.PipelineErrorPlayht502GatewayError
        },
        {
            "pipeline-error-playht-504-gateway-error",
            ProviderFailedDetailsReason.PipelineErrorPlayht504GatewayError
        },
        {
            "call.in-progress.error-vapifault-playht-request-timed-out",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtRequestTimedOut
        },
        {
            "call.in-progress.error-vapifault-playht-invalid-voice",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtInvalidVoice
        },
        {
            "call.in-progress.error-vapifault-playht-unexpected-error",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtUnexpectedError
        },
        {
            "call.in-progress.error-vapifault-playht-out-of-credits",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtOutOfCredits
        },
        {
            "call.in-progress.error-vapifault-playht-invalid-emotion",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtInvalidEmotion
        },
        {
            "call.in-progress.error-vapifault-playht-voice-must-be-a-valid-voice-manifest-uri",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri
        },
        {
            "call.in-progress.error-vapifault-playht-401-unauthorized",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-playht-403-forbidden-out-of-characters",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters
        },
        {
            "call.in-progress.error-vapifault-playht-403-forbidden-api-access-not-available",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable
        },
        {
            "call.in-progress.error-vapifault-playht-429-exceeded-quota",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-playht-502-gateway-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPlayht502GatewayError
        },
        {
            "call.in-progress.error-providerfault-playht-504-gateway-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPlayht504GatewayError
        },
        {
            "pipeline-error-custom-transcriber-failed",
            ProviderFailedDetailsReason.PipelineErrorCustomTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-custom-transcriber-failed",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomTranscriberFailed
        },
        {
            "pipeline-error-deepgram-returning-400-no-such-model-language-tier-combination",
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination
        },
        {
            "pipeline-error-deepgram-returning-401-invalid-credentials",
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning401InvalidCredentials
        },
        {
            "pipeline-error-deepgram-returning-403-model-access-denied",
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning403ModelAccessDenied
        },
        {
            "pipeline-error-deepgram-returning-404-not-found",
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning404NotFound
        },
        {
            "pipeline-error-deepgram-returning-500-invalid-json",
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning500InvalidJson
        },
        {
            "pipeline-error-deepgram-returning-502-network-error",
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning502NetworkError
        },
        {
            "pipeline-error-deepgram-returning-502-bad-gateway-ehostunreach",
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning502BadGatewayEhostunreach
        },
        {
            "pipeline-error-deepgram-returning-econnreset",
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturningEconnreset
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-400-no-such-model-language-tier-combination",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-401-invalid-credentials",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-404-not-found",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning404NotFound
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-403-model-access-denied",
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied
        },
        {
            "call.in-progress.error-providerfault-deepgram-returning-500-invalid-json",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson
        },
        {
            "call.in-progress.error-providerfault-deepgram-returning-502-network-error",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning502NetworkError
        },
        {
            "call.in-progress.error-providerfault-deepgram-returning-502-bad-gateway-ehostunreach",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach
        },
        {
            "call.in-progress.error-warm-transfer-max-duration",
            ProviderFailedDetailsReason.CallInProgressErrorWarmTransferMaxDuration
        },
        {
            "call.in-progress.error-warm-transfer-assistant-cancelled",
            ProviderFailedDetailsReason.CallInProgressErrorWarmTransferAssistantCancelled
        },
        {
            "call.in-progress.error-warm-transfer-silence-timeout",
            ProviderFailedDetailsReason.CallInProgressErrorWarmTransferSilenceTimeout
        },
        {
            "call.in-progress.error-warm-transfer-microphone-timeout",
            ProviderFailedDetailsReason.CallInProgressErrorWarmTransferMicrophoneTimeout
        },
        { "assistant-ended-call", ProviderFailedDetailsReason.AssistantEndedCall },
        {
            "assistant-said-end-call-phrase",
            ProviderFailedDetailsReason.AssistantSaidEndCallPhrase
        },
        {
            "assistant-ended-call-with-hangup-task",
            ProviderFailedDetailsReason.AssistantEndedCallWithHangupTask
        },
        {
            "assistant-ended-call-after-message-spoken",
            ProviderFailedDetailsReason.AssistantEndedCallAfterMessageSpoken
        },
        { "assistant-forwarded-call", ProviderFailedDetailsReason.AssistantForwardedCall },
        { "assistant-join-timed-out", ProviderFailedDetailsReason.AssistantJoinTimedOut },
        {
            "call.in-progress.error-assistant-did-not-receive-customer-audio",
            ProviderFailedDetailsReason.CallInProgressErrorAssistantDidNotReceiveCustomerAudio
        },
        {
            "call.in-progress.error-transfer-failed",
            ProviderFailedDetailsReason.CallInProgressErrorTransferFailed
        },
        { "customer-busy", ProviderFailedDetailsReason.CustomerBusy },
        { "customer-ended-call", ProviderFailedDetailsReason.CustomerEndedCall },
        {
            "customer-ended-call-before-warm-transfer",
            ProviderFailedDetailsReason.CustomerEndedCallBeforeWarmTransfer
        },
        {
            "customer-ended-call-after-warm-transfer-attempt",
            ProviderFailedDetailsReason.CustomerEndedCallAfterWarmTransferAttempt
        },
        {
            "customer-ended-call-during-transfer",
            ProviderFailedDetailsReason.CustomerEndedCallDuringTransfer
        },
        { "customer-did-not-answer", ProviderFailedDetailsReason.CustomerDidNotAnswer },
        {
            "customer-did-not-give-microphone-permission",
            ProviderFailedDetailsReason.CustomerDidNotGiveMicrophonePermission
        },
        { "exceeded-max-duration", ProviderFailedDetailsReason.ExceededMaxDuration },
        { "manually-canceled", ProviderFailedDetailsReason.ManuallyCanceled },
        {
            "phone-call-provider-closed-websocket",
            ProviderFailedDetailsReason.PhoneCallProviderClosedWebsocket
        },
        { "call.forwarding.operator-busy", ProviderFailedDetailsReason.CallForwardingOperatorBusy },
        { "call.forwarding.no-answer", ProviderFailedDetailsReason.CallForwardingNoAnswer },
        { "silence-timed-out", ProviderFailedDetailsReason.SilenceTimedOut },
        {
            "call.in-progress.error-providerfault-outbound-sip-403-forbidden",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip403Forbidden
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-407-proxy-authentication-required",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-408-request-timeout",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip408RequestTimeout
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-480-temporarily-unavailable",
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable
        },
        {
            "sip-outbound-unallocated-number",
            ProviderFailedDetailsReason.SipOutboundUnallocatedNumber
        },
        {
            "sip-outbound-carrier-released-call",
            ProviderFailedDetailsReason.SipOutboundCarrierReleasedCall
        },
        {
            "call.ringing.hook-executed-say",
            ProviderFailedDetailsReason.CallRingingHookExecutedSay
        },
        {
            "call.ringing.hook-executed-transfer",
            ProviderFailedDetailsReason.CallRingingHookExecutedTransfer
        },
        { "call.ending.hook-executed-say", ProviderFailedDetailsReason.CallEndingHookExecutedSay },
        {
            "call.ending.hook-executed-transfer",
            ProviderFailedDetailsReason.CallEndingHookExecutedTransfer
        },
        {
            "call.ringing.sip-inbound-caller-hungup-before-call-connect",
            ProviderFailedDetailsReason.CallRingingSipInboundCallerHungupBeforeCallConnect
        },
        { "twilio-failed-to-connect-call", ProviderFailedDetailsReason.TwilioFailedToConnectCall },
        {
            "twilio-reported-customer-misdialed",
            ProviderFailedDetailsReason.TwilioReportedCustomerMisdialed
        },
        { "vonage-rejected", ProviderFailedDetailsReason.VonageRejected },
        { "voicemail", ProviderFailedDetailsReason.Voicemail },
        { "call-deleted", ProviderFailedDetailsReason.CallDeleted },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ProviderFailedDetailsReason,
        string
    > _enumToString = new()
    {
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGuardrailEvaluationFailed,
            "call.in-progress.error-vapifault-guardrail-evaluation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGuardrailPlaybackTimeout,
            "call.in-progress.error-vapifault-guardrail-playback-timeout"
        },
        {
            ProviderFailedDetailsReason.CallInProgressGuardrailBlocked,
            "call.in-progress.guardrail-blocked"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCallStartFailed,
            "call.in-progress.error-vapifault-call-start-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssistantHandoffStartFailed,
            "call.in-progress.error-vapifault-assistant-handoff-start-failed"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorNeitherAssistantNorServerSet,
            "call-start-error-neither-assistant-nor-server-set"
        },
        { ProviderFailedDetailsReason.AssistantRequestFailed, "assistant-request-failed" },
        {
            ProviderFailedDetailsReason.AssistantRequestReturnedError,
            "assistant-request-returned-error"
        },
        {
            ProviderFailedDetailsReason.AssistantRequestReturnedUnspeakableError,
            "assistant-request-returned-unspeakable-error"
        },
        {
            ProviderFailedDetailsReason.AssistantRequestReturnedInvalidAssistant,
            "assistant-request-returned-invalid-assistant"
        },
        {
            ProviderFailedDetailsReason.AssistantRequestReturnedNoAssistant,
            "assistant-request-returned-no-assistant"
        },
        {
            ProviderFailedDetailsReason.AssistantRequestReturnedForwardingPhoneNumber,
            "assistant-request-returned-forwarding-phone-number"
        },
        { ProviderFailedDetailsReason.ScheduledCallDeleted, "scheduled-call-deleted" },
        {
            ProviderFailedDetailsReason.CallStartErrorVapifaultGetOrg,
            "call.start.error-vapifault-get-org"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorVapifaultGetSubscription,
            "call.start.error-vapifault-get-subscription"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorGetAssistant,
            "call.start.error-get-assistant"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorGetPhoneNumber,
            "call.start.error-get-phone-number"
        },
        { ProviderFailedDetailsReason.CallStartErrorGetCustomer, "call.start.error-get-customer" },
        {
            ProviderFailedDetailsReason.CallStartErrorGetResourcesValidation,
            "call.start.error-get-resources-validation"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorVapiNumberInternational,
            "call.start.error-vapi-number-international"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorVapiNumberOutboundDailyLimit,
            "call.start.error-vapi-number-outbound-daily-limit"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorGetTransport,
            "call.start.error-get-transport"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorTwilioCredentialRejected,
            "call.start.error-twilio-credential-rejected"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorSubscriptionWalletDoesNotExist,
            "call.start.error-subscription-wallet-does-not-exist"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorFraudCheckFailed,
            "call.start.error-fraud-check-failed"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorSubscriptionFrozen,
            "call.start.error-subscription-frozen"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorSubscriptionInsufficientCredits,
            "call.start.error-subscription-insufficient-credits"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorSubscriptionUpgradeFailed,
            "call.start.error-subscription-upgrade-failed"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorSubscriptionConcurrencyLimitReached,
            "call.start.error-subscription-concurrency-limit-reached"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent,
            "call.start.error-enterprise-feature-not-available-recording-consent"
        },
        {
            ProviderFailedDetailsReason.CallStartAssistantVersionErrorValidation,
            "call.start.assistant-version-error-validation"
        },
        {
            ProviderFailedDetailsReason.CallStartSquadVersionErrorValidation,
            "call.start.squad-version-error-validation"
        },
        { ProviderFailedDetailsReason.AssistantNotValid, "assistant-not-valid" },
        {
            ProviderFailedDetailsReason.CallStartErrorVapifaultDatabaseError,
            "call.start.error-vapifault-database-error"
        },
        { ProviderFailedDetailsReason.AssistantNotFound, "assistant-not-found" },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiTranscriberRetiredModel,
            "call.in-progress.error-vapifault-vapi-transcriber-retired-model"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiVoiceFailed,
            "pipeline-error-assembly-ai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenaiVoiceFailed,
            "pipeline-error-openai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesiaVoiceFailed,
            "pipeline-error-cartesia-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesiaVoiceInvalidConfig,
            "pipeline-error-cartesia-voice-invalid-config"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramVoiceFailed,
            "pipeline-error-deepgram-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramVoiceInvalidConfig,
            "pipeline-error-deepgram-voice-invalid-config"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceFailed,
            "pipeline-error-eleven-labs-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayhtVoiceFailed,
            "pipeline-error-playht-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorLmntVoiceFailed,
            "pipeline-error-lmnt-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAzureVoiceFailed,
            "pipeline-error-azure-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorRimeAiVoiceFailed,
            "pipeline-error-rime-ai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorSmallestAiVoiceFailed,
            "pipeline-error-smallest-ai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorVapiVoiceFailed,
            "pipeline-error-vapi-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorNeuphonicVoiceFailed,
            "pipeline-error-neuphonic-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorHumeVoiceFailed,
            "pipeline-error-hume-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorSesameVoiceFailed,
            "pipeline-error-sesame-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorInworldVoiceFailed,
            "pipeline-error-inworld-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMinimaxVoiceFailed,
            "pipeline-error-minimax-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorWellsaidVoiceFailed,
            "pipeline-error-wellsaid-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXaiVoiceFailed,
            "pipeline-error-xai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMicrosoftVoiceFailed,
            "pipeline-error-microsoft-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMicrosoftVoiceRequestCanceled,
            "pipeline-error-microsoft-voice-request-canceled"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorTavusVideoFailed,
            "pipeline-error-tavus-video-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiVoiceFailed,
            "call.in-progress.error-vapifault-assembly-ai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenaiVoiceFailed,
            "call.in-progress.error-vapifault-openai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaVoiceFailed,
            "call.in-progress.error-vapifault-cartesia-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaVoiceInvalidConfig,
            "call.in-progress.error-vapifault-cartesia-voice-invalid-config"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramVoiceFailed,
            "call.in-progress.error-vapifault-deepgram-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramVoiceInvalidConfig,
            "call.in-progress.error-vapifault-deepgram-voice-invalid-config"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceFailed,
            "call.in-progress.error-vapifault-eleven-labs-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtVoiceFailed,
            "call.in-progress.error-vapifault-playht-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultLmntVoiceFailed,
            "call.in-progress.error-vapifault-lmnt-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureVoiceFailed,
            "call.in-progress.error-vapifault-azure-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRimeAiVoiceFailed,
            "call.in-progress.error-vapifault-rime-ai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSmallestAiVoiceFailed,
            "call.in-progress.error-vapifault-smallest-ai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiVoiceFailed,
            "call.in-progress.error-vapifault-vapi-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultNeuphonicVoiceFailed,
            "call.in-progress.error-vapifault-neuphonic-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultHumeVoiceFailed,
            "call.in-progress.error-vapifault-hume-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSesameVoiceFailed,
            "call.in-progress.error-vapifault-sesame-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInworldVoiceFailed,
            "call.in-progress.error-vapifault-inworld-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimaxVoiceFailed,
            "call.in-progress.error-vapifault-minimax-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultWellsaidVoiceFailed,
            "call.in-progress.error-vapifault-wellsaid-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiVoiceFailed,
            "call.in-progress.error-vapifault-xai-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMicrosoftVoiceFailed,
            "call.in-progress.error-vapifault-microsoft-voice-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTavusVideoFailed,
            "call.in-progress.error-vapifault-tavus-video-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorVapiLlmFailed,
            "pipeline-error-vapi-llm-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorVapi400BadRequestValidationFailed,
            "pipeline-error-vapi-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorVapi401Unauthorized,
            "pipeline-error-vapi-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorVapi403ModelAccessDenied,
            "pipeline-error-vapi-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorVapi429ExceededQuota,
            "pipeline-error-vapi-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorVapi500ServerError,
            "pipeline-error-vapi-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorVapi503ServerOverloadedError,
            "pipeline-error-vapi-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiLlmFailed,
            "call.in-progress.error-providerfault-vapi-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiLlmFailed,
            "call.in-progress.error-vapifault-vapi-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-vapi-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi401Unauthorized,
            "call.in-progress.error-vapifault-vapi-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi403ModelAccessDenied,
            "call.in-progress.error-vapifault-vapi-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapi429ExceededQuota,
            "call.in-progress.error-vapifault-vapi-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapi500ServerError,
            "call.in-progress.error-providerfault-vapi-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapi503ServerOverloadedError,
            "call.in-progress.error-providerfault-vapi-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorVapiTranscriberFailed,
            "pipeline-error-vapi-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultVapiTranscriberFailed,
            "call.in-progress.error-vapifault-vapi-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiTranscriberFailed,
            "call.in-progress.error-providerfault-vapi-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultVapiVoiceFailed,
            "call.in-progress.error-providerfault-vapi-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberFailed,
            "pipeline-error-deepgram-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberApiKeyMissing,
            "pipeline-error-deepgram-transcriber-api-key-missing"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramTranscriberInvalidConfig,
            "pipeline-error-deepgram-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramTranscriberFailed,
            "call.in-progress.error-vapifault-deepgram-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-deepgram-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGladiaTranscriberFailed,
            "pipeline-error-gladia-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGladiaTranscriberFailed,
            "call.in-progress.error-vapifault-gladia-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorSpeechmaticsTranscriberFailed,
            "pipeline-error-speechmatics-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed,
            "call.in-progress.error-vapifault-speechmatics-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiTranscriberFailed,
            "pipeline-error-assembly-ai-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning400InsufficentFunds,
            "pipeline-error-assembly-ai-returning-400-insufficent-funds"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning400PaidOnlyFeature,
            "pipeline-error-assembly-ai-returning-400-paid-only-feature"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning401InvalidCredentials,
            "pipeline-error-assembly-ai-returning-401-invalid-credentials"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning500InvalidSchema,
            "pipeline-error-assembly-ai-returning-500-invalid-schema"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAssemblyAiReturning500WordBoostParsingFailed,
            "pipeline-error-assembly-ai-returning-500-word-boost-parsing-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiTranscriberFailed,
            "call.in-progress.error-vapifault-assembly-ai-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds,
            "call.in-progress.error-vapifault-assembly-ai-returning-400-insufficent-funds"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature,
            "call.in-progress.error-vapifault-assembly-ai-returning-400-paid-only-feature"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials,
            "call.in-progress.error-vapifault-assembly-ai-returning-401-invalid-credentials"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema,
            "call.in-progress.error-vapifault-assembly-ai-returning-500-invalid-schema"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed,
            "call.in-progress.error-vapifault-assembly-ai-returning-500-word-boost-parsing-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorTalkscriberTranscriberFailed,
            "pipeline-error-talkscriber-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTalkscriberTranscriberFailed,
            "call.in-progress.error-vapifault-talkscriber-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAzureSpeechTranscriberFailed,
            "pipeline-error-azure-speech-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureSpeechTranscriberFailed,
            "call.in-progress.error-vapifault-azure-speech-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsTranscriberFailed,
            "pipeline-error-eleven-labs-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsTranscriberFailed,
            "call.in-progress.error-vapifault-eleven-labs-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGoogleTranscriberFailed,
            "pipeline-error-google-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogleTranscriberFailed,
            "call.in-progress.error-vapifault-google-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenaiTranscriberFailed,
            "pipeline-error-openai-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenaiTranscriberFailed,
            "call.in-progress.error-vapifault-openai-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberAuthFailed,
            "pipeline-error-soniox-transcriber-auth-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberRateLimited,
            "pipeline-error-soniox-transcriber-rate-limited"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberInvalidConfig,
            "pipeline-error-soniox-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberServerError,
            "pipeline-error-soniox-transcriber-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorSonioxTranscriberFailed,
            "pipeline-error-soniox-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberAuthFailed,
            "call.in-progress.error-vapifault-soniox-transcriber-auth-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberRateLimited,
            "call.in-progress.error-vapifault-soniox-transcriber-rate-limited"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-soniox-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberServerError,
            "call.in-progress.error-vapifault-soniox-transcriber-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultSonioxTranscriberFailed,
            "call.in-progress.error-vapifault-soniox-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberAuthFailed,
            "pipeline-error-xai-transcriber-auth-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberRateLimited,
            "pipeline-error-xai-transcriber-rate-limited"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberInvalidConfig,
            "pipeline-error-xai-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberServerError,
            "pipeline-error-xai-transcriber-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXaiTranscriberFailed,
            "pipeline-error-xai-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberAuthFailed,
            "call.in-progress.error-vapifault-xai-transcriber-auth-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberRateLimited,
            "call.in-progress.error-vapifault-xai-transcriber-rate-limited"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-xai-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberServerError,
            "call.in-progress.error-vapifault-xai-transcriber-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXaiTranscriberFailed,
            "call.in-progress.error-vapifault-xai-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberAuthFailed,
            "pipeline-error-reson8-transcriber-auth-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberRateLimited,
            "pipeline-error-reson8-transcriber-rate-limited"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberInvalidConfig,
            "pipeline-error-reson8-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberClosed,
            "pipeline-error-reson8-transcriber-closed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorReson8TranscriberFailed,
            "pipeline-error-reson8-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberAuthFailed,
            "call.in-progress.error-vapifault-reson8-transcriber-auth-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberRateLimited,
            "call.in-progress.error-vapifault-reson8-transcriber-rate-limited"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberInvalidConfig,
            "call.in-progress.error-vapifault-reson8-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberClosed,
            "call.in-progress.error-vapifault-reson8-transcriber-closed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultReson8TranscriberFailed,
            "call.in-progress.error-vapifault-reson8-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesiaTranscriberFailed,
            "pipeline-error-cartesia-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesiaTranscriberInvalidConfig,
            "pipeline-error-cartesia-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaTranscriberFailed,
            "call.in-progress.error-vapifault-cartesia-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-cartesia-transcriber-invalid-config"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorPipelineNoAvailableLlmModel,
            "call.in-progress.error-pipeline-no-available-llm-model"
        },
        { ProviderFailedDetailsReason.WorkerShutdown, "worker-shutdown" },
        { ProviderFailedDetailsReason.VonageDisconnected, "vonage-disconnected" },
        { ProviderFailedDetailsReason.VonageFailedToConnectCall, "vonage-failed-to-connect-call" },
        { ProviderFailedDetailsReason.VonageCompleted, "vonage-completed" },
        {
            ProviderFailedDetailsReason.PhoneCallProviderBypassEnabledButNoCallReceived,
            "phone-call-provider-bypass-enabled-but-no-call-received"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTransportNeverConnected,
            "call.in-progress.error-providerfault-transport-never-connected"
        },
        {
            ProviderFailedDetailsReason.CallStartErrorVapifaultWorkerNotAvailable,
            "call.start.error-vapifault-worker-not-available"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultWorkerNotAvailable,
            "call.in-progress.error-vapifault-worker-not-available"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTransportNeverConnected,
            "call.in-progress.error-vapifault-transport-never-connected"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTransportConnectedButCallNotActive,
            "call.in-progress.error-vapifault-transport-connected-but-call-not-active"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing,
            "call.in-progress.error-vapifault-call-started-but-connection-to-transport-missing"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultWorkerDied,
            "call.in-progress.error-vapifault-worker-died"
        },
        {
            ProviderFailedDetailsReason.CallInProgressTwilioCompletedCall,
            "call.in-progress.twilio-completed-call"
        },
        {
            ProviderFailedDetailsReason.CallInProgressSipCompletedCall,
            "call.in-progress.sip-completed-call"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorSipInboundCallFailedToConnect,
            "call.in-progress.error-sip-inbound-call-failed-to-connect"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable,
            "call.in-progress.error-providerfault-outbound-sip-503-service-unavailable"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorSipOutboundCallFailedToConnect,
            "call.in-progress.error-sip-outbound-call-failed-to-connect"
        },
        {
            ProviderFailedDetailsReason.CallRingingErrorSipInboundCallFailedToConnect,
            "call.ringing.error-sip-inbound-call-failed-to-connect"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenaiLlmFailed,
            "call.in-progress.error-providerfault-openai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenaiLlmFailed,
            "call.in-progress.error-providerfault-azure-openai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroqLlmFailed,
            "call.in-progress.error-providerfault-groq-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogleLlmFailed,
            "call.in-progress.error-providerfault-google-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXaiLlmFailed,
            "call.in-progress.error-providerfault-xai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRimeAiLlmFailed,
            "call.in-progress.error-providerfault-rime-ai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistralLlmFailed,
            "call.in-progress.error-providerfault-mistral-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimaxLlmFailed,
            "call.in-progress.error-providerfault-minimax-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAiLlmFailed,
            "call.in-progress.error-providerfault-inflection-ai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebrasLlmFailed,
            "call.in-progress.error-providerfault-cerebras-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeekLlmFailed,
            "call.in-progress.error-providerfault-deep-seek-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBasetenLlmFailed,
            "call.in-progress.error-providerfault-baseten-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultChatPipelineFailedToStart,
            "call.in-progress.error-vapifault-chat-pipeline-failed-to-start"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorConfigfaultModelUnsupportedInSquad,
            "call.in-progress.error-configfault-model-unsupported-in-squad"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorConfigfaultTransportUnsupportedForModel,
            "call.in-progress.error-configfault-transport-unsupported-for-model"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenai400BadRequestValidationFailed,
            "pipeline-error-openai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenai401Unauthorized,
            "pipeline-error-openai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenai401IncorrectApiKey,
            "pipeline-error-openai-401-incorrect-api-key"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenai401AccountNotInOrganization,
            "pipeline-error-openai-401-account-not-in-organization"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenai403ModelAccessDenied,
            "pipeline-error-openai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenai429ExceededQuota,
            "pipeline-error-openai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenai429RateLimitReached,
            "pipeline-error-openai-429-rate-limit-reached"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenai500ServerError,
            "pipeline-error-openai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenai503ServerOverloadedError,
            "pipeline-error-openai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenaiLlmFailed,
            "pipeline-error-openai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-openai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401Unauthorized,
            "call.in-progress.error-vapifault-openai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401IncorrectApiKey,
            "call.in-progress.error-vapifault-openai-401-incorrect-api-key"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai401AccountNotInOrganization,
            "call.in-progress.error-vapifault-openai-401-account-not-in-organization"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai403ModelAccessDenied,
            "call.in-progress.error-vapifault-openai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai429ExceededQuota,
            "call.in-progress.error-vapifault-openai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenai429RateLimitReached,
            "call.in-progress.error-vapifault-openai-429-rate-limit-reached"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenai500ServerError,
            "call.in-progress.error-providerfault-openai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenai503ServerOverloadedError,
            "call.in-progress.error-providerfault-openai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai400BadRequestValidationFailed,
            "pipeline-error-azure-openai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai401Unauthorized,
            "pipeline-error-azure-openai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai403ModelAccessDenied,
            "pipeline-error-azure-openai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai429ExceededQuota,
            "pipeline-error-azure-openai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai500ServerError,
            "pipeline-error-azure-openai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAzureOpenai503ServerOverloadedError,
            "pipeline-error-azure-openai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAzureOpenaiLlmFailed,
            "pipeline-error-azure-openai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-azure-openai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai401Unauthorized,
            "call.in-progress.error-vapifault-azure-openai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied,
            "call.in-progress.error-vapifault-azure-openai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAzureOpenai429ExceededQuota,
            "call.in-progress.error-vapifault-azure-openai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenai500ServerError,
            "call.in-progress.error-providerfault-azure-openai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError,
            "call.in-progress.error-providerfault-azure-openai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGoogle400BadRequestValidationFailed,
            "pipeline-error-google-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGoogle401Unauthorized,
            "pipeline-error-google-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGoogle403ModelAccessDenied,
            "pipeline-error-google-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGoogle429ExceededQuota,
            "pipeline-error-google-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGoogle500ServerError,
            "pipeline-error-google-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGoogle503ServerOverloadedError,
            "pipeline-error-google-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGoogleLlmFailed,
            "pipeline-error-google-llm-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorRimeAiLlmFailed,
            "pipeline-error-rime-ai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-google-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle401Unauthorized,
            "call.in-progress.error-vapifault-google-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle403ModelAccessDenied,
            "call.in-progress.error-vapifault-google-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGoogle429ExceededQuota,
            "call.in-progress.error-vapifault-google-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogle500ServerError,
            "call.in-progress.error-providerfault-google-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGoogle503ServerOverloadedError,
            "call.in-progress.error-providerfault-google-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPhonicNotAvailable,
            "call.in-progress.error-vapifault-phonic-not-available"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPhonicRealtimeFailed,
            "call.in-progress.error-providerfault-phonic-realtime-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXai400BadRequestValidationFailed,
            "pipeline-error-xai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXai401Unauthorized,
            "pipeline-error-xai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXai403ModelAccessDenied,
            "pipeline-error-xai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXai429ExceededQuota,
            "pipeline-error-xai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXai500ServerError,
            "pipeline-error-xai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorXai503ServerOverloadedError,
            "pipeline-error-xai-503-server-overloaded-error"
        },
        { ProviderFailedDetailsReason.PipelineErrorXaiLlmFailed, "pipeline-error-xai-llm-failed" },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-xai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai401Unauthorized,
            "call.in-progress.error-vapifault-xai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai403ModelAccessDenied,
            "call.in-progress.error-vapifault-xai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultXai429ExceededQuota,
            "call.in-progress.error-vapifault-xai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXai500ServerError,
            "call.in-progress.error-providerfault-xai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultXai503ServerOverloadedError,
            "call.in-progress.error-providerfault-xai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorBaseten400BadRequestValidationFailed,
            "pipeline-error-baseten-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorBaseten401Unauthorized,
            "pipeline-error-baseten-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorBaseten403ModelAccessDenied,
            "pipeline-error-baseten-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorBaseten429ExceededQuota,
            "pipeline-error-baseten-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorBaseten500ServerError,
            "pipeline-error-baseten-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorBaseten503ServerOverloadedError,
            "pipeline-error-baseten-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorBasetenLlmFailed,
            "pipeline-error-baseten-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-baseten-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten401Unauthorized,
            "call.in-progress.error-vapifault-baseten-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten403ModelAccessDenied,
            "call.in-progress.error-vapifault-baseten-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultBaseten429ExceededQuota,
            "call.in-progress.error-vapifault-baseten-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBaseten500ServerError,
            "call.in-progress.error-providerfault-baseten-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultBaseten503ServerOverloadedError,
            "call.in-progress.error-providerfault-baseten-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMistral400BadRequestValidationFailed,
            "pipeline-error-mistral-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMistral401Unauthorized,
            "pipeline-error-mistral-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMistral403ModelAccessDenied,
            "pipeline-error-mistral-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMistral429ExceededQuota,
            "pipeline-error-mistral-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMistral500ServerError,
            "pipeline-error-mistral-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMistral503ServerOverloadedError,
            "pipeline-error-mistral-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMistralLlmFailed,
            "pipeline-error-mistral-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-mistral-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral401Unauthorized,
            "call.in-progress.error-vapifault-mistral-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral403ModelAccessDenied,
            "call.in-progress.error-vapifault-mistral-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMistral429ExceededQuota,
            "call.in-progress.error-vapifault-mistral-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistral500ServerError,
            "call.in-progress.error-providerfault-mistral-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMistral503ServerOverloadedError,
            "call.in-progress.error-providerfault-mistral-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMinimax400BadRequestValidationFailed,
            "pipeline-error-minimax-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMinimax401Unauthorized,
            "pipeline-error-minimax-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMinimax403ModelAccessDenied,
            "pipeline-error-minimax-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMinimax429ExceededQuota,
            "pipeline-error-minimax-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMinimax500ServerError,
            "pipeline-error-minimax-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMinimax503ServerOverloadedError,
            "pipeline-error-minimax-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorMinimaxLlmFailed,
            "pipeline-error-minimax-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-minimax-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax401Unauthorized,
            "call.in-progress.error-vapifault-minimax-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax403ModelAccessDenied,
            "call.in-progress.error-vapifault-minimax-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultMinimax429ExceededQuota,
            "call.in-progress.error-vapifault-minimax-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimax500ServerError,
            "call.in-progress.error-providerfault-minimax-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultMinimax503ServerOverloadedError,
            "call.in-progress.error-providerfault-minimax-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorInflectionAi400BadRequestValidationFailed,
            "pipeline-error-inflection-ai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorInflectionAi401Unauthorized,
            "pipeline-error-inflection-ai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorInflectionAi403ModelAccessDenied,
            "pipeline-error-inflection-ai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorInflectionAi429ExceededQuota,
            "pipeline-error-inflection-ai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorInflectionAi500ServerError,
            "pipeline-error-inflection-ai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorInflectionAi503ServerOverloadedError,
            "pipeline-error-inflection-ai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorInflectionAiLlmFailed,
            "pipeline-error-inflection-ai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-inflection-ai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi401Unauthorized,
            "call.in-progress.error-vapifault-inflection-ai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied,
            "call.in-progress.error-vapifault-inflection-ai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultInflectionAi429ExceededQuota,
            "call.in-progress.error-vapifault-inflection-ai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAi500ServerError,
            "call.in-progress.error-providerfault-inflection-ai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError,
            "call.in-progress.error-providerfault-inflection-ai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepSeek400BadRequestValidationFailed,
            "pipeline-error-deep-seek-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepSeek401Unauthorized,
            "pipeline-error-deep-seek-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepSeek403ModelAccessDenied,
            "pipeline-error-deep-seek-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepSeek429ExceededQuota,
            "pipeline-error-deep-seek-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepSeek500ServerError,
            "pipeline-error-deep-seek-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepSeek503ServerOverloadedError,
            "pipeline-error-deep-seek-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepSeekLlmFailed,
            "pipeline-error-deep-seek-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-deep-seek-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek401Unauthorized,
            "call.in-progress.error-vapifault-deep-seek-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied,
            "call.in-progress.error-vapifault-deep-seek-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepSeek429ExceededQuota,
            "call.in-progress.error-vapifault-deep-seek-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeek500ServerError,
            "call.in-progress.error-providerfault-deep-seek-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError,
            "call.in-progress.error-providerfault-deep-seek-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGroq400BadRequestValidationFailed,
            "pipeline-error-groq-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGroq401Unauthorized,
            "pipeline-error-groq-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGroq403ModelAccessDenied,
            "pipeline-error-groq-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGroq429ExceededQuota,
            "pipeline-error-groq-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGroq500ServerError,
            "pipeline-error-groq-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGroq503ServerOverloadedError,
            "pipeline-error-groq-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorGroqLlmFailed,
            "pipeline-error-groq-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-groq-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq401Unauthorized,
            "call.in-progress.error-vapifault-groq-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq403ModelAccessDenied,
            "call.in-progress.error-vapifault-groq-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultGroq429ExceededQuota,
            "call.in-progress.error-vapifault-groq-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroq500ServerError,
            "call.in-progress.error-providerfault-groq-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultGroq503ServerOverloadedError,
            "call.in-progress.error-providerfault-groq-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCerebras400BadRequestValidationFailed,
            "pipeline-error-cerebras-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCerebras401Unauthorized,
            "pipeline-error-cerebras-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCerebras403ModelAccessDenied,
            "pipeline-error-cerebras-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCerebras429ExceededQuota,
            "pipeline-error-cerebras-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCerebras500ServerError,
            "pipeline-error-cerebras-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCerebras503ServerOverloadedError,
            "pipeline-error-cerebras-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCerebrasLlmFailed,
            "pipeline-error-cerebras-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-cerebras-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras401Unauthorized,
            "call.in-progress.error-vapifault-cerebras-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras403ModelAccessDenied,
            "call.in-progress.error-vapifault-cerebras-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCerebras429ExceededQuota,
            "call.in-progress.error-vapifault-cerebras-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebras500ServerError,
            "call.in-progress.error-providerfault-cerebras-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCerebras503ServerOverloadedError,
            "call.in-progress.error-providerfault-cerebras-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropic400BadRequestValidationFailed,
            "pipeline-error-anthropic-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropic401Unauthorized,
            "pipeline-error-anthropic-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropic403ModelAccessDenied,
            "pipeline-error-anthropic-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropic429ExceededQuota,
            "pipeline-error-anthropic-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropic500ServerError,
            "pipeline-error-anthropic-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropic503ServerOverloadedError,
            "pipeline-error-anthropic-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicLlmFailed,
            "pipeline-error-anthropic-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicLlmFailed,
            "call.in-progress.error-providerfault-anthropic-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anthropic-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic401Unauthorized,
            "call.in-progress.error-vapifault-anthropic-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic403ModelAccessDenied,
            "call.in-progress.error-vapifault-anthropic-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropic429ExceededQuota,
            "call.in-progress.error-vapifault-anthropic-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropic500ServerError,
            "call.in-progress.error-providerfault-anthropic-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError,
            "call.in-progress.error-providerfault-anthropic-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock400BadRequestValidationFailed,
            "pipeline-error-anthropic-bedrock-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock401Unauthorized,
            "pipeline-error-anthropic-bedrock-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock403ModelAccessDenied,
            "pipeline-error-anthropic-bedrock-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock429ExceededQuota,
            "pipeline-error-anthropic-bedrock-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock500ServerError,
            "pipeline-error-anthropic-bedrock-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrock503ServerOverloadedError,
            "pipeline-error-anthropic-bedrock-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicBedrockLlmFailed,
            "pipeline-error-anthropic-bedrock-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed,
            "call.in-progress.error-providerfault-anthropic-bedrock-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anthropic-bedrock-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized,
            "call.in-progress.error-vapifault-anthropic-bedrock-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied,
            "call.in-progress.error-vapifault-anthropic-bedrock-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota,
            "call.in-progress.error-vapifault-anthropic-bedrock-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrock500ServerError,
            "call.in-progress.error-providerfault-anthropic-bedrock-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError,
            "call.in-progress.error-providerfault-anthropic-bedrock-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex400BadRequestValidationFailed,
            "pipeline-error-anthropic-vertex-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex401Unauthorized,
            "pipeline-error-anthropic-vertex-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex403ModelAccessDenied,
            "pipeline-error-anthropic-vertex-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex429ExceededQuota,
            "pipeline-error-anthropic-vertex-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex500ServerError,
            "pipeline-error-anthropic-vertex-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertex503ServerOverloadedError,
            "pipeline-error-anthropic-vertex-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnthropicVertexLlmFailed,
            "pipeline-error-anthropic-vertex-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertexLlmFailed,
            "call.in-progress.error-providerfault-anthropic-vertex-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anthropic-vertex-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex401Unauthorized,
            "call.in-progress.error-vapifault-anthropic-vertex-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied,
            "call.in-progress.error-vapifault-anthropic-vertex-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota,
            "call.in-progress.error-vapifault-anthropic-vertex-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertex500ServerError,
            "call.in-progress.error-providerfault-anthropic-vertex-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError,
            "call.in-progress.error-providerfault-anthropic-vertex-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorTogetherAi400BadRequestValidationFailed,
            "pipeline-error-together-ai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorTogetherAi401Unauthorized,
            "pipeline-error-together-ai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorTogetherAi403ModelAccessDenied,
            "pipeline-error-together-ai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorTogetherAi429ExceededQuota,
            "pipeline-error-together-ai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorTogetherAi500ServerError,
            "pipeline-error-together-ai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorTogetherAi503ServerOverloadedError,
            "pipeline-error-together-ai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorTogetherAiLlmFailed,
            "pipeline-error-together-ai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAiLlmFailed,
            "call.in-progress.error-providerfault-together-ai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-together-ai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi401Unauthorized,
            "call.in-progress.error-vapifault-together-ai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied,
            "call.in-progress.error-vapifault-together-ai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultTogetherAi429ExceededQuota,
            "call.in-progress.error-vapifault-together-ai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAi500ServerError,
            "call.in-progress.error-providerfault-together-ai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError,
            "call.in-progress.error-providerfault-together-ai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnyscale400BadRequestValidationFailed,
            "pipeline-error-anyscale-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnyscale401Unauthorized,
            "pipeline-error-anyscale-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnyscale403ModelAccessDenied,
            "pipeline-error-anyscale-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnyscale429ExceededQuota,
            "pipeline-error-anyscale-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnyscale500ServerError,
            "pipeline-error-anyscale-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnyscale503ServerOverloadedError,
            "pipeline-error-anyscale-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorAnyscaleLlmFailed,
            "pipeline-error-anyscale-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscaleLlmFailed,
            "call.in-progress.error-providerfault-anyscale-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anyscale-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale401Unauthorized,
            "call.in-progress.error-vapifault-anyscale-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale403ModelAccessDenied,
            "call.in-progress.error-vapifault-anyscale-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultAnyscale429ExceededQuota,
            "call.in-progress.error-vapifault-anyscale-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscale500ServerError,
            "call.in-progress.error-providerfault-anyscale-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError,
            "call.in-progress.error-providerfault-anyscale-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenrouter400BadRequestValidationFailed,
            "pipeline-error-openrouter-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenrouter401Unauthorized,
            "pipeline-error-openrouter-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenrouter403ModelAccessDenied,
            "pipeline-error-openrouter-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenrouter429ExceededQuota,
            "pipeline-error-openrouter-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenrouter500ServerError,
            "pipeline-error-openrouter-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenrouter503ServerOverloadedError,
            "pipeline-error-openrouter-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorOpenrouterLlmFailed,
            "pipeline-error-openrouter-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouterLlmFailed,
            "call.in-progress.error-providerfault-openrouter-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-openrouter-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter401Unauthorized,
            "call.in-progress.error-vapifault-openrouter-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied,
            "call.in-progress.error-vapifault-openrouter-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultOpenrouter429ExceededQuota,
            "call.in-progress.error-vapifault-openrouter-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouter500ServerError,
            "call.in-progress.error-providerfault-openrouter-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError,
            "call.in-progress.error-providerfault-openrouter-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi400BadRequestValidationFailed,
            "pipeline-error-perplexity-ai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi401Unauthorized,
            "pipeline-error-perplexity-ai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi403ModelAccessDenied,
            "pipeline-error-perplexity-ai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi429ExceededQuota,
            "pipeline-error-perplexity-ai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi500ServerError,
            "pipeline-error-perplexity-ai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPerplexityAi503ServerOverloadedError,
            "pipeline-error-perplexity-ai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPerplexityAiLlmFailed,
            "pipeline-error-perplexity-ai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAiLlmFailed,
            "call.in-progress.error-providerfault-perplexity-ai-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-perplexity-ai-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi401Unauthorized,
            "call.in-progress.error-vapifault-perplexity-ai-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied,
            "call.in-progress.error-vapifault-perplexity-ai-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPerplexityAi429ExceededQuota,
            "call.in-progress.error-vapifault-perplexity-ai-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAi500ServerError,
            "call.in-progress.error-providerfault-perplexity-ai-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError,
            "call.in-progress.error-providerfault-perplexity-ai-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepinfra400BadRequestValidationFailed,
            "pipeline-error-deepinfra-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepinfra401Unauthorized,
            "pipeline-error-deepinfra-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepinfra403ModelAccessDenied,
            "pipeline-error-deepinfra-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepinfra429ExceededQuota,
            "pipeline-error-deepinfra-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepinfra500ServerError,
            "pipeline-error-deepinfra-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepinfra503ServerOverloadedError,
            "pipeline-error-deepinfra-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepinfraLlmFailed,
            "pipeline-error-deepinfra-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfraLlmFailed,
            "call.in-progress.error-providerfault-deepinfra-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-deepinfra-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra401Unauthorized,
            "call.in-progress.error-vapifault-deepinfra-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied,
            "call.in-progress.error-vapifault-deepinfra-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepinfra429ExceededQuota,
            "call.in-progress.error-vapifault-deepinfra-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfra500ServerError,
            "call.in-progress.error-providerfault-deepinfra-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError,
            "call.in-progress.error-providerfault-deepinfra-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorRunpod400BadRequestValidationFailed,
            "pipeline-error-runpod-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorRunpod401Unauthorized,
            "pipeline-error-runpod-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorRunpod403ModelAccessDenied,
            "pipeline-error-runpod-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorRunpod429ExceededQuota,
            "pipeline-error-runpod-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorRunpod500ServerError,
            "pipeline-error-runpod-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorRunpod503ServerOverloadedError,
            "pipeline-error-runpod-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorRunpodLlmFailed,
            "pipeline-error-runpod-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpodLlmFailed,
            "call.in-progress.error-providerfault-runpod-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-runpod-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod401Unauthorized,
            "call.in-progress.error-vapifault-runpod-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod403ModelAccessDenied,
            "call.in-progress.error-vapifault-runpod-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultRunpod429ExceededQuota,
            "call.in-progress.error-vapifault-runpod-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpod500ServerError,
            "call.in-progress.error-providerfault-runpod-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultRunpod503ServerOverloadedError,
            "call.in-progress.error-providerfault-runpod-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCustomLlm400BadRequestValidationFailed,
            "pipeline-error-custom-llm-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCustomLlm401Unauthorized,
            "pipeline-error-custom-llm-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCustomLlm403ModelAccessDenied,
            "pipeline-error-custom-llm-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCustomLlm429ExceededQuota,
            "pipeline-error-custom-llm-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCustomLlm500ServerError,
            "pipeline-error-custom-llm-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCustomLlm503ServerOverloadedError,
            "pipeline-error-custom-llm-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCustomLlmLlmFailed,
            "pipeline-error-custom-llm-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlmLlmFailed,
            "call.in-progress.error-providerfault-custom-llm-llm-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-custom-llm-400-bad-request-validation-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm401Unauthorized,
            "call.in-progress.error-vapifault-custom-llm-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied,
            "call.in-progress.error-vapifault-custom-llm-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomLlm429ExceededQuota,
            "call.in-progress.error-vapifault-custom-llm-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlm500ServerError,
            "call.in-progress.error-providerfault-custom-llm-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError,
            "call.in-progress.error-providerfault-custom-llm-503-server-overloaded-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorPipelineWsModelConnectionFailed,
            "call.in-progress.error-pipeline-ws-model-connection-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCustomVoiceFailed,
            "pipeline-error-custom-voice-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesiaSocketHangUp,
            "pipeline-error-cartesia-socket-hang-up"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesiaRequestedPayment,
            "pipeline-error-cartesia-requested-payment"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesia500ServerError,
            "pipeline-error-cartesia-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesia502ServerError,
            "pipeline-error-cartesia-502-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesia503ServerError,
            "pipeline-error-cartesia-503-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCartesia522ServerError,
            "pipeline-error-cartesia-522-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaSocketHangUp,
            "call.in-progress.error-vapifault-cartesia-socket-hang-up"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCartesiaRequestedPayment,
            "call.in-progress.error-vapifault-cartesia-requested-payment"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia500ServerError,
            "call.in-progress.error-providerfault-cartesia-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia502ServerError,
            "call.in-progress.error-providerfault-cartesia-502-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia503ServerError,
            "call.in-progress.error-providerfault-cartesia-503-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultCartesia522ServerError,
            "call.in-progress.error-providerfault-cartesia-522-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFound,
            "pipeline-error-eleven-labs-voice-not-found"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsQuotaExceeded,
            "pipeline-error-eleven-labs-quota-exceeded"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsUnauthorizedAccess,
            "pipeline-error-eleven-labs-unauthorized-access"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsUnauthorizedToAccessModel,
            "pipeline-error-eleven-labs-unauthorized-to-access-model"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus,
            "pipeline-error-eleven-labs-professional-voices-only-for-creator-plus"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade,
            "pipeline-error-eleven-labs-blocked-free-plan-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
            "pipeline-error-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
            "pipeline-error-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade,
            "pipeline-error-eleven-labs-system-busy-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFineTuned,
            "pipeline-error-eleven-labs-voice-not-fine-tuned"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsInvalidApiKey,
            "pipeline-error-eleven-labs-invalid-api-key"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsInvalidVoiceSamples,
            "pipeline-error-eleven-labs-invalid-voice-samples"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceDisabledByOwner,
            "pipeline-error-eleven-labs-voice-disabled-by-owner"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVapiVoiceDisabledByOwner,
            "pipeline-error-eleven-labs-vapi-voice-disabled-by-owner"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedAccountInProbation,
            "pipeline-error-eleven-labs-blocked-account-in-probation"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy,
            "pipeline-error-eleven-labs-blocked-content-against-their-policy"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsMissingSamplesForVoiceClone,
            "pipeline-error-eleven-labs-missing-samples-for-voice-clone"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed,
            "pipeline-error-eleven-labs-voice-not-fine-tuned-and-cannot-be-used"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers,
            "pipeline-error-eleven-labs-voice-not-allowed-for-free-users"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsMaxCharacterLimitExceeded,
            "pipeline-error-eleven-labs-max-character-limit-exceeded"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
            "pipeline-error-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabsUnsupportedModel,
            "pipeline-error-eleven-labs-unsupported-model"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabs500ServerError,
            "pipeline-error-eleven-labs-500-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorElevenLabs503ServerError,
            "pipeline-error-eleven-labs-503-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFound,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-found"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsQuotaExceeded,
            "call.in-progress.error-vapifault-eleven-labs-quota-exceeded"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess,
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-access"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel,
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-to-access-model"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus,
            "call.in-progress.error-vapifault-eleven-labs-professional-voices-only-for-creator-plus"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-blocked-free-plan-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-system-busy-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsInvalidApiKey,
            "call.in-progress.error-vapifault-eleven-labs-invalid-api-key"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples,
            "call.in-progress.error-vapifault-eleven-labs-invalid-voice-samples"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner,
            "call.in-progress.error-vapifault-eleven-labs-voice-disabled-by-owner"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation,
            "call.in-progress.error-vapifault-eleven-labs-blocked-account-in-probation"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy,
            "call.in-progress.error-vapifault-eleven-labs-blocked-content-against-their-policy"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone,
            "call.in-progress.error-vapifault-eleven-labs-missing-samples-for-voice-clone"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned-and-cannot-be-used"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-allowed-for-free-users"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded,
            "call.in-progress.error-vapifault-eleven-labs-max-character-limit-exceeded"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
            "call.in-progress.error-vapifault-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultElevenLabsUnsupportedModel,
            "call.in-progress.error-vapifault-eleven-labs-unsupported-model"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade,
            "call.in-progress.error-providerfault-eleven-labs-system-busy-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
            "call.in-progress.error-providerfault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner,
            "call.in-progress.error-providerfault-eleven-labs-voice-disabled-by-owner"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner,
            "call.in-progress.error-providerfault-eleven-labs-vapi-voice-disabled-by-owner"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabs500ServerError,
            "call.in-progress.error-providerfault-eleven-labs-500-server-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultElevenLabs503ServerError,
            "call.in-progress.error-providerfault-eleven-labs-503-server-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayhtRequestTimedOut,
            "pipeline-error-playht-request-timed-out"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayhtInvalidVoice,
            "pipeline-error-playht-invalid-voice"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayhtUnexpectedError,
            "pipeline-error-playht-unexpected-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayhtOutOfCredits,
            "pipeline-error-playht-out-of-credits"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayhtInvalidEmotion,
            "pipeline-error-playht-invalid-emotion"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri,
            "pipeline-error-playht-voice-must-be-a-valid-voice-manifest-uri"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayht401Unauthorized,
            "pipeline-error-playht-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayht403ForbiddenOutOfCharacters,
            "pipeline-error-playht-403-forbidden-out-of-characters"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayht403ForbiddenApiAccessNotAvailable,
            "pipeline-error-playht-403-forbidden-api-access-not-available"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayht429ExceededQuota,
            "pipeline-error-playht-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayht502GatewayError,
            "pipeline-error-playht-502-gateway-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorPlayht504GatewayError,
            "pipeline-error-playht-504-gateway-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtRequestTimedOut,
            "call.in-progress.error-vapifault-playht-request-timed-out"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtInvalidVoice,
            "call.in-progress.error-vapifault-playht-invalid-voice"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtUnexpectedError,
            "call.in-progress.error-vapifault-playht-unexpected-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtOutOfCredits,
            "call.in-progress.error-vapifault-playht-out-of-credits"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtInvalidEmotion,
            "call.in-progress.error-vapifault-playht-invalid-emotion"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri,
            "call.in-progress.error-vapifault-playht-voice-must-be-a-valid-voice-manifest-uri"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht401Unauthorized,
            "call.in-progress.error-vapifault-playht-401-unauthorized"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters,
            "call.in-progress.error-vapifault-playht-403-forbidden-out-of-characters"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable,
            "call.in-progress.error-vapifault-playht-403-forbidden-api-access-not-available"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultPlayht429ExceededQuota,
            "call.in-progress.error-vapifault-playht-429-exceeded-quota"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPlayht502GatewayError,
            "call.in-progress.error-providerfault-playht-502-gateway-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultPlayht504GatewayError,
            "call.in-progress.error-providerfault-playht-504-gateway-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorCustomTranscriberFailed,
            "pipeline-error-custom-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultCustomTranscriberFailed,
            "call.in-progress.error-vapifault-custom-transcriber-failed"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination,
            "pipeline-error-deepgram-returning-400-no-such-model-language-tier-combination"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning401InvalidCredentials,
            "pipeline-error-deepgram-returning-401-invalid-credentials"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning403ModelAccessDenied,
            "pipeline-error-deepgram-returning-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning404NotFound,
            "pipeline-error-deepgram-returning-404-not-found"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning500InvalidJson,
            "pipeline-error-deepgram-returning-500-invalid-json"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning502NetworkError,
            "pipeline-error-deepgram-returning-502-network-error"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturning502BadGatewayEhostunreach,
            "pipeline-error-deepgram-returning-502-bad-gateway-ehostunreach"
        },
        {
            ProviderFailedDetailsReason.PipelineErrorDeepgramReturningEconnreset,
            "pipeline-error-deepgram-returning-econnreset"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination,
            "call.in-progress.error-vapifault-deepgram-returning-400-no-such-model-language-tier-combination"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials,
            "call.in-progress.error-vapifault-deepgram-returning-401-invalid-credentials"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning404NotFound,
            "call.in-progress.error-vapifault-deepgram-returning-404-not-found"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied,
            "call.in-progress.error-vapifault-deepgram-returning-403-model-access-denied"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson,
            "call.in-progress.error-providerfault-deepgram-returning-500-invalid-json"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning502NetworkError,
            "call.in-progress.error-providerfault-deepgram-returning-502-network-error"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach,
            "call.in-progress.error-providerfault-deepgram-returning-502-bad-gateway-ehostunreach"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorWarmTransferMaxDuration,
            "call.in-progress.error-warm-transfer-max-duration"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorWarmTransferAssistantCancelled,
            "call.in-progress.error-warm-transfer-assistant-cancelled"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorWarmTransferSilenceTimeout,
            "call.in-progress.error-warm-transfer-silence-timeout"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorWarmTransferMicrophoneTimeout,
            "call.in-progress.error-warm-transfer-microphone-timeout"
        },
        { ProviderFailedDetailsReason.AssistantEndedCall, "assistant-ended-call" },
        {
            ProviderFailedDetailsReason.AssistantSaidEndCallPhrase,
            "assistant-said-end-call-phrase"
        },
        {
            ProviderFailedDetailsReason.AssistantEndedCallWithHangupTask,
            "assistant-ended-call-with-hangup-task"
        },
        {
            ProviderFailedDetailsReason.AssistantEndedCallAfterMessageSpoken,
            "assistant-ended-call-after-message-spoken"
        },
        { ProviderFailedDetailsReason.AssistantForwardedCall, "assistant-forwarded-call" },
        { ProviderFailedDetailsReason.AssistantJoinTimedOut, "assistant-join-timed-out" },
        {
            ProviderFailedDetailsReason.CallInProgressErrorAssistantDidNotReceiveCustomerAudio,
            "call.in-progress.error-assistant-did-not-receive-customer-audio"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorTransferFailed,
            "call.in-progress.error-transfer-failed"
        },
        { ProviderFailedDetailsReason.CustomerBusy, "customer-busy" },
        { ProviderFailedDetailsReason.CustomerEndedCall, "customer-ended-call" },
        {
            ProviderFailedDetailsReason.CustomerEndedCallBeforeWarmTransfer,
            "customer-ended-call-before-warm-transfer"
        },
        {
            ProviderFailedDetailsReason.CustomerEndedCallAfterWarmTransferAttempt,
            "customer-ended-call-after-warm-transfer-attempt"
        },
        {
            ProviderFailedDetailsReason.CustomerEndedCallDuringTransfer,
            "customer-ended-call-during-transfer"
        },
        { ProviderFailedDetailsReason.CustomerDidNotAnswer, "customer-did-not-answer" },
        {
            ProviderFailedDetailsReason.CustomerDidNotGiveMicrophonePermission,
            "customer-did-not-give-microphone-permission"
        },
        { ProviderFailedDetailsReason.ExceededMaxDuration, "exceeded-max-duration" },
        { ProviderFailedDetailsReason.ManuallyCanceled, "manually-canceled" },
        {
            ProviderFailedDetailsReason.PhoneCallProviderClosedWebsocket,
            "phone-call-provider-closed-websocket"
        },
        { ProviderFailedDetailsReason.CallForwardingOperatorBusy, "call.forwarding.operator-busy" },
        { ProviderFailedDetailsReason.CallForwardingNoAnswer, "call.forwarding.no-answer" },
        { ProviderFailedDetailsReason.SilenceTimedOut, "silence-timed-out" },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip403Forbidden,
            "call.in-progress.error-providerfault-outbound-sip-403-forbidden"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired,
            "call.in-progress.error-providerfault-outbound-sip-407-proxy-authentication-required"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip408RequestTimeout,
            "call.in-progress.error-providerfault-outbound-sip-408-request-timeout"
        },
        {
            ProviderFailedDetailsReason.CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable,
            "call.in-progress.error-providerfault-outbound-sip-480-temporarily-unavailable"
        },
        {
            ProviderFailedDetailsReason.SipOutboundUnallocatedNumber,
            "sip-outbound-unallocated-number"
        },
        {
            ProviderFailedDetailsReason.SipOutboundCarrierReleasedCall,
            "sip-outbound-carrier-released-call"
        },
        {
            ProviderFailedDetailsReason.CallRingingHookExecutedSay,
            "call.ringing.hook-executed-say"
        },
        {
            ProviderFailedDetailsReason.CallRingingHookExecutedTransfer,
            "call.ringing.hook-executed-transfer"
        },
        { ProviderFailedDetailsReason.CallEndingHookExecutedSay, "call.ending.hook-executed-say" },
        {
            ProviderFailedDetailsReason.CallEndingHookExecutedTransfer,
            "call.ending.hook-executed-transfer"
        },
        {
            ProviderFailedDetailsReason.CallRingingSipInboundCallerHungupBeforeCallConnect,
            "call.ringing.sip-inbound-caller-hungup-before-call-connect"
        },
        { ProviderFailedDetailsReason.TwilioFailedToConnectCall, "twilio-failed-to-connect-call" },
        {
            ProviderFailedDetailsReason.TwilioReportedCustomerMisdialed,
            "twilio-reported-customer-misdialed"
        },
        { ProviderFailedDetailsReason.VonageRejected, "vonage-rejected" },
        { ProviderFailedDetailsReason.Voicemail, "voicemail" },
        { ProviderFailedDetailsReason.CallDeleted, "call-deleted" },
    };

    public override ProviderFailedDetailsReason Read(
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
        ProviderFailedDetailsReason value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ProviderFailedDetailsReason ReadAsPropertyName(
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
        ProviderFailedDetailsReason value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
