using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ClientMessageStatusUpdateEndedReasonSerializer))]
public enum ClientMessageStatusUpdateEndedReason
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

internal class ClientMessageStatusUpdateEndedReasonSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ClientMessageStatusUpdateEndedReason>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ClientMessageStatusUpdateEndedReason
    > _stringToEnum = new()
    {
        {
            "call.in-progress.error-vapifault-guardrail-evaluation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGuardrailEvaluationFailed
        },
        {
            "call.in-progress.error-vapifault-guardrail-playback-timeout",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGuardrailPlaybackTimeout
        },
        {
            "call.in-progress.guardrail-blocked",
            ClientMessageStatusUpdateEndedReason.CallInProgressGuardrailBlocked
        },
        {
            "call.in-progress.error-vapifault-call-start-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCallStartFailed
        },
        {
            "call.in-progress.error-vapifault-assistant-handoff-start-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssistantHandoffStartFailed
        },
        {
            "call-start-error-neither-assistant-nor-server-set",
            ClientMessageStatusUpdateEndedReason.CallStartErrorNeitherAssistantNorServerSet
        },
        { "assistant-request-failed", ClientMessageStatusUpdateEndedReason.AssistantRequestFailed },
        {
            "assistant-request-returned-error",
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedError
        },
        {
            "assistant-request-returned-unspeakable-error",
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedUnspeakableError
        },
        {
            "assistant-request-returned-invalid-assistant",
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedInvalidAssistant
        },
        {
            "assistant-request-returned-no-assistant",
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedNoAssistant
        },
        {
            "assistant-request-returned-forwarding-phone-number",
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedForwardingPhoneNumber
        },
        { "scheduled-call-deleted", ClientMessageStatusUpdateEndedReason.ScheduledCallDeleted },
        {
            "call.start.error-vapifault-get-org",
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapifaultGetOrg
        },
        {
            "call.start.error-vapifault-get-subscription",
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapifaultGetSubscription
        },
        {
            "call.start.error-get-assistant",
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetAssistant
        },
        {
            "call.start.error-get-phone-number",
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetPhoneNumber
        },
        {
            "call.start.error-get-customer",
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetCustomer
        },
        {
            "call.start.error-get-resources-validation",
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetResourcesValidation
        },
        {
            "call.start.error-vapi-number-international",
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapiNumberInternational
        },
        {
            "call.start.error-vapi-number-outbound-daily-limit",
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapiNumberOutboundDailyLimit
        },
        {
            "call.start.error-get-transport",
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetTransport
        },
        {
            "call.start.error-twilio-credential-rejected",
            ClientMessageStatusUpdateEndedReason.CallStartErrorTwilioCredentialRejected
        },
        {
            "call.start.error-subscription-wallet-does-not-exist",
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionWalletDoesNotExist
        },
        {
            "call.start.error-fraud-check-failed",
            ClientMessageStatusUpdateEndedReason.CallStartErrorFraudCheckFailed
        },
        {
            "call.start.error-subscription-frozen",
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionFrozen
        },
        {
            "call.start.error-subscription-insufficient-credits",
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionInsufficientCredits
        },
        {
            "call.start.error-subscription-upgrade-failed",
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionUpgradeFailed
        },
        {
            "call.start.error-subscription-concurrency-limit-reached",
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionConcurrencyLimitReached
        },
        {
            "call.start.error-enterprise-feature-not-available-recording-consent",
            ClientMessageStatusUpdateEndedReason.CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent
        },
        {
            "call.start.assistant-version-error-validation",
            ClientMessageStatusUpdateEndedReason.CallStartAssistantVersionErrorValidation
        },
        {
            "call.start.squad-version-error-validation",
            ClientMessageStatusUpdateEndedReason.CallStartSquadVersionErrorValidation
        },
        { "assistant-not-valid", ClientMessageStatusUpdateEndedReason.AssistantNotValid },
        {
            "call.start.error-vapifault-database-error",
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapifaultDatabaseError
        },
        { "assistant-not-found", ClientMessageStatusUpdateEndedReason.AssistantNotFound },
        {
            "call.in-progress.error-vapifault-vapi-transcriber-retired-model",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapiTranscriberRetiredModel
        },
        {
            "pipeline-error-assembly-ai-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiVoiceFailed
        },
        {
            "pipeline-error-openai-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenaiVoiceFailed
        },
        {
            "pipeline-error-cartesia-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaVoiceFailed
        },
        {
            "pipeline-error-cartesia-voice-invalid-config",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaVoiceInvalidConfig
        },
        {
            "pipeline-error-deepgram-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramVoiceFailed
        },
        {
            "pipeline-error-deepgram-voice-invalid-config",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramVoiceInvalidConfig
        },
        {
            "pipeline-error-eleven-labs-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceFailed
        },
        {
            "pipeline-error-playht-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtVoiceFailed
        },
        {
            "pipeline-error-lmnt-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorLmntVoiceFailed
        },
        {
            "pipeline-error-azure-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureVoiceFailed
        },
        {
            "pipeline-error-rime-ai-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorRimeAiVoiceFailed
        },
        {
            "pipeline-error-smallest-ai-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorSmallestAiVoiceFailed
        },
        {
            "pipeline-error-vapi-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapiVoiceFailed
        },
        {
            "pipeline-error-neuphonic-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorNeuphonicVoiceFailed
        },
        {
            "pipeline-error-hume-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorHumeVoiceFailed
        },
        {
            "pipeline-error-sesame-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorSesameVoiceFailed
        },
        {
            "pipeline-error-inworld-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorInworldVoiceFailed
        },
        {
            "pipeline-error-minimax-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimaxVoiceFailed
        },
        {
            "pipeline-error-wellsaid-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorWellsaidVoiceFailed
        },
        {
            "pipeline-error-xai-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiVoiceFailed
        },
        {
            "pipeline-error-microsoft-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMicrosoftVoiceFailed
        },
        {
            "pipeline-error-microsoft-voice-request-canceled",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMicrosoftVoiceRequestCanceled
        },
        {
            "pipeline-error-tavus-video-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorTavusVideoFailed
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-openai-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenaiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-cartesia-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-cartesia-voice-invalid-config",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaVoiceInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-deepgram-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-deepgram-voice-invalid-config",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramVoiceInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-playht-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-lmnt-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultLmntVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-azure-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-rime-ai-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRimeAiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-smallest-ai-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSmallestAiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-neuphonic-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultNeuphonicVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-hume-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultHumeVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-sesame-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSesameVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-inworld-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInworldVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-minimax-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimaxVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-wellsaid-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultWellsaidVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-xai-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-microsoft-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMicrosoftVoiceFailed
        },
        {
            "call.in-progress.error-vapifault-tavus-video-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTavusVideoFailed
        },
        {
            "pipeline-error-vapi-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapiLlmFailed
        },
        {
            "pipeline-error-vapi-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi400BadRequestValidationFailed
        },
        {
            "pipeline-error-vapi-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi401Unauthorized
        },
        {
            "pipeline-error-vapi-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi403ModelAccessDenied
        },
        {
            "pipeline-error-vapi-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi429ExceededQuota
        },
        {
            "pipeline-error-vapi-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi500ServerError
        },
        {
            "pipeline-error-vapi-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi503ServerOverloadedError
        },
        {
            "call.in-progress.error-providerfault-vapi-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-vapi-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-vapi-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-vapi-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapi500ServerError
        },
        {
            "call.in-progress.error-providerfault-vapi-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapi503ServerOverloadedError
        },
        {
            "pipeline-error-vapi-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-vapi-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapiTranscriberFailed
        },
        {
            "call.in-progress.error-providerfault-vapi-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapiTranscriberFailed
        },
        {
            "call.in-progress.error-providerfault-vapi-voice-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapiVoiceFailed
        },
        {
            "pipeline-error-deepgram-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramTranscriberFailed
        },
        {
            "pipeline-error-deepgram-transcriber-api-key-missing",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramTranscriberApiKeyMissing
        },
        {
            "pipeline-error-deepgram-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-deepgram-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-deepgram-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramTranscriberInvalidConfig
        },
        {
            "pipeline-error-gladia-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGladiaTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-gladia-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGladiaTranscriberFailed
        },
        {
            "pipeline-error-speechmatics-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorSpeechmaticsTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-speechmatics-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed
        },
        {
            "pipeline-error-assembly-ai-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiTranscriberFailed
        },
        {
            "pipeline-error-assembly-ai-returning-400-insufficent-funds",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning400InsufficentFunds
        },
        {
            "pipeline-error-assembly-ai-returning-400-paid-only-feature",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning400PaidOnlyFeature
        },
        {
            "pipeline-error-assembly-ai-returning-401-invalid-credentials",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning401InvalidCredentials
        },
        {
            "pipeline-error-assembly-ai-returning-500-invalid-schema",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning500InvalidSchema
        },
        {
            "pipeline-error-assembly-ai-returning-500-word-boost-parsing-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning500WordBoostParsingFailed
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-400-insufficent-funds",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-400-paid-only-feature",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-401-invalid-credentials",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-500-invalid-schema",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema
        },
        {
            "call.in-progress.error-vapifault-assembly-ai-returning-500-word-boost-parsing-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed
        },
        {
            "pipeline-error-talkscriber-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorTalkscriberTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-talkscriber-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTalkscriberTranscriberFailed
        },
        {
            "pipeline-error-azure-speech-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureSpeechTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-azure-speech-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureSpeechTranscriberFailed
        },
        {
            "pipeline-error-eleven-labs-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsTranscriberFailed
        },
        {
            "pipeline-error-google-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogleTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-google-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogleTranscriberFailed
        },
        {
            "pipeline-error-openai-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenaiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-openai-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenaiTranscriberFailed
        },
        {
            "pipeline-error-soniox-transcriber-auth-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberAuthFailed
        },
        {
            "pipeline-error-soniox-transcriber-rate-limited",
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberRateLimited
        },
        {
            "pipeline-error-soniox-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberInvalidConfig
        },
        {
            "pipeline-error-soniox-transcriber-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberServerError
        },
        {
            "pipeline-error-soniox-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-auth-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberAuthFailed
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-rate-limited",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberRateLimited
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberServerError
        },
        {
            "call.in-progress.error-vapifault-soniox-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberFailed
        },
        {
            "pipeline-error-xai-transcriber-auth-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberAuthFailed
        },
        {
            "pipeline-error-xai-transcriber-rate-limited",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberRateLimited
        },
        {
            "pipeline-error-xai-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberInvalidConfig
        },
        {
            "pipeline-error-xai-transcriber-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberServerError
        },
        {
            "pipeline-error-xai-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-auth-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberAuthFailed
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-rate-limited",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberRateLimited
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberServerError
        },
        {
            "call.in-progress.error-vapifault-xai-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberFailed
        },
        {
            "pipeline-error-reson8-transcriber-auth-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberAuthFailed
        },
        {
            "pipeline-error-reson8-transcriber-rate-limited",
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberRateLimited
        },
        {
            "pipeline-error-reson8-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberInvalidConfig
        },
        {
            "pipeline-error-reson8-transcriber-closed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberClosed
        },
        {
            "pipeline-error-reson8-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-auth-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberAuthFailed
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-rate-limited",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberRateLimited
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-closed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberClosed
        },
        {
            "call.in-progress.error-vapifault-reson8-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberFailed
        },
        {
            "pipeline-error-cartesia-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaTranscriberFailed
        },
        {
            "pipeline-error-cartesia-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-vapifault-cartesia-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-cartesia-transcriber-invalid-config",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaTranscriberInvalidConfig
        },
        {
            "call.in-progress.error-pipeline-no-available-llm-model",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorPipelineNoAvailableLlmModel
        },
        { "worker-shutdown", ClientMessageStatusUpdateEndedReason.WorkerShutdown },
        { "vonage-disconnected", ClientMessageStatusUpdateEndedReason.VonageDisconnected },
        {
            "vonage-failed-to-connect-call",
            ClientMessageStatusUpdateEndedReason.VonageFailedToConnectCall
        },
        { "vonage-completed", ClientMessageStatusUpdateEndedReason.VonageCompleted },
        {
            "phone-call-provider-bypass-enabled-but-no-call-received",
            ClientMessageStatusUpdateEndedReason.PhoneCallProviderBypassEnabledButNoCallReceived
        },
        {
            "call.in-progress.error-providerfault-transport-never-connected",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultTransportNeverConnected
        },
        {
            "call.start.error-vapifault-worker-not-available",
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapifaultWorkerNotAvailable
        },
        {
            "call.in-progress.error-vapifault-worker-not-available",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultWorkerNotAvailable
        },
        {
            "call.in-progress.error-vapifault-transport-never-connected",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTransportNeverConnected
        },
        {
            "call.in-progress.error-vapifault-transport-connected-but-call-not-active",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTransportConnectedButCallNotActive
        },
        {
            "call.in-progress.error-vapifault-call-started-but-connection-to-transport-missing",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing
        },
        {
            "call.in-progress.error-vapifault-worker-died",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultWorkerDied
        },
        {
            "call.in-progress.twilio-completed-call",
            ClientMessageStatusUpdateEndedReason.CallInProgressTwilioCompletedCall
        },
        {
            "call.in-progress.sip-completed-call",
            ClientMessageStatusUpdateEndedReason.CallInProgressSipCompletedCall
        },
        {
            "call.in-progress.error-sip-inbound-call-failed-to-connect",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorSipInboundCallFailedToConnect
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-503-service-unavailable",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable
        },
        {
            "call.in-progress.error-sip-outbound-call-failed-to-connect",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorSipOutboundCallFailedToConnect
        },
        {
            "call.ringing.error-sip-inbound-call-failed-to-connect",
            ClientMessageStatusUpdateEndedReason.CallRingingErrorSipInboundCallFailedToConnect
        },
        {
            "call.in-progress.error-providerfault-openai-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenaiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-azure-openai-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAzureOpenaiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-groq-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGroqLlmFailed
        },
        {
            "call.in-progress.error-providerfault-google-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGoogleLlmFailed
        },
        {
            "call.in-progress.error-providerfault-xai-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultXaiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-rime-ai-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultRimeAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-mistral-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMistralLlmFailed
        },
        {
            "call.in-progress.error-providerfault-minimax-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMinimaxLlmFailed
        },
        {
            "call.in-progress.error-providerfault-inflection-ai-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultInflectionAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-cerebras-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCerebrasLlmFailed
        },
        {
            "call.in-progress.error-providerfault-deep-seek-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepSeekLlmFailed
        },
        {
            "call.in-progress.error-providerfault-baseten-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultBasetenLlmFailed
        },
        {
            "call.in-progress.error-vapifault-chat-pipeline-failed-to-start",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultChatPipelineFailedToStart
        },
        {
            "call.in-progress.error-configfault-model-unsupported-in-squad",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorConfigfaultModelUnsupportedInSquad
        },
        {
            "call.in-progress.error-configfault-transport-unsupported-for-model",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorConfigfaultTransportUnsupportedForModel
        },
        {
            "pipeline-error-openai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai400BadRequestValidationFailed
        },
        {
            "pipeline-error-openai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai401Unauthorized
        },
        {
            "pipeline-error-openai-401-incorrect-api-key",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai401IncorrectApiKey
        },
        {
            "pipeline-error-openai-401-account-not-in-organization",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai401AccountNotInOrganization
        },
        {
            "pipeline-error-openai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai403ModelAccessDenied
        },
        {
            "pipeline-error-openai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai429ExceededQuota
        },
        {
            "pipeline-error-openai-429-rate-limit-reached",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai429RateLimitReached
        },
        {
            "pipeline-error-openai-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai500ServerError
        },
        {
            "pipeline-error-openai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-openai-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenaiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-openai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-openai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-openai-401-incorrect-api-key",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai401IncorrectApiKey
        },
        {
            "call.in-progress.error-vapifault-openai-401-account-not-in-organization",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai401AccountNotInOrganization
        },
        {
            "call.in-progress.error-vapifault-openai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-openai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai429ExceededQuota
        },
        {
            "call.in-progress.error-vapifault-openai-429-rate-limit-reached",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai429RateLimitReached
        },
        {
            "call.in-progress.error-providerfault-openai-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenai500ServerError
        },
        {
            "call.in-progress.error-providerfault-openai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-azure-openai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai400BadRequestValidationFailed
        },
        {
            "pipeline-error-azure-openai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai401Unauthorized
        },
        {
            "pipeline-error-azure-openai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai403ModelAccessDenied
        },
        {
            "pipeline-error-azure-openai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai429ExceededQuota
        },
        {
            "pipeline-error-azure-openai-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai500ServerError
        },
        {
            "pipeline-error-azure-openai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-azure-openai-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenaiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-azure-openai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-azure-openai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureOpenai401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-azure-openai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-azure-openai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureOpenai429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-azure-openai-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAzureOpenai500ServerError
        },
        {
            "call.in-progress.error-providerfault-azure-openai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError
        },
        {
            "pipeline-error-google-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle400BadRequestValidationFailed
        },
        {
            "pipeline-error-google-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle401Unauthorized
        },
        {
            "pipeline-error-google-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle403ModelAccessDenied
        },
        {
            "pipeline-error-google-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle429ExceededQuota
        },
        {
            "pipeline-error-google-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle500ServerError
        },
        {
            "pipeline-error-google-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle503ServerOverloadedError
        },
        {
            "pipeline-error-google-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogleLlmFailed
        },
        {
            "pipeline-error-rime-ai-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorRimeAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-google-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-google-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogle401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-google-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogle403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-google-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogle429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-google-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGoogle500ServerError
        },
        {
            "call.in-progress.error-providerfault-google-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGoogle503ServerOverloadedError
        },
        {
            "call.in-progress.error-vapifault-phonic-not-available",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPhonicNotAvailable
        },
        {
            "call.in-progress.error-providerfault-phonic-realtime-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPhonicRealtimeFailed
        },
        {
            "pipeline-error-xai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai400BadRequestValidationFailed
        },
        {
            "pipeline-error-xai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai401Unauthorized
        },
        {
            "pipeline-error-xai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai403ModelAccessDenied
        },
        {
            "pipeline-error-xai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai429ExceededQuota
        },
        {
            "pipeline-error-xai-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai500ServerError
        },
        {
            "pipeline-error-xai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai503ServerOverloadedError
        },
        {
            "pipeline-error-xai-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-xai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXai400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-xai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXai401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-xai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXai403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-xai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXai429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-xai-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultXai500ServerError
        },
        {
            "call.in-progress.error-providerfault-xai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultXai503ServerOverloadedError
        },
        {
            "pipeline-error-baseten-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten400BadRequestValidationFailed
        },
        {
            "pipeline-error-baseten-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten401Unauthorized
        },
        {
            "pipeline-error-baseten-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten403ModelAccessDenied
        },
        {
            "pipeline-error-baseten-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten429ExceededQuota
        },
        {
            "pipeline-error-baseten-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten500ServerError
        },
        {
            "pipeline-error-baseten-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten503ServerOverloadedError
        },
        {
            "pipeline-error-baseten-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorBasetenLlmFailed
        },
        {
            "call.in-progress.error-vapifault-baseten-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-baseten-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultBaseten401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-baseten-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultBaseten403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-baseten-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultBaseten429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-baseten-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultBaseten500ServerError
        },
        {
            "call.in-progress.error-providerfault-baseten-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultBaseten503ServerOverloadedError
        },
        {
            "pipeline-error-mistral-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral400BadRequestValidationFailed
        },
        {
            "pipeline-error-mistral-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral401Unauthorized
        },
        {
            "pipeline-error-mistral-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral403ModelAccessDenied
        },
        {
            "pipeline-error-mistral-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral429ExceededQuota
        },
        {
            "pipeline-error-mistral-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral500ServerError
        },
        {
            "pipeline-error-mistral-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral503ServerOverloadedError
        },
        {
            "pipeline-error-mistral-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistralLlmFailed
        },
        {
            "call.in-progress.error-vapifault-mistral-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMistral400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-mistral-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMistral401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-mistral-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMistral403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-mistral-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMistral429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-mistral-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMistral500ServerError
        },
        {
            "call.in-progress.error-providerfault-mistral-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMistral503ServerOverloadedError
        },
        {
            "pipeline-error-minimax-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax400BadRequestValidationFailed
        },
        {
            "pipeline-error-minimax-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax401Unauthorized
        },
        {
            "pipeline-error-minimax-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax403ModelAccessDenied
        },
        {
            "pipeline-error-minimax-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax429ExceededQuota
        },
        {
            "pipeline-error-minimax-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax500ServerError
        },
        {
            "pipeline-error-minimax-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax503ServerOverloadedError
        },
        {
            "pipeline-error-minimax-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimaxLlmFailed
        },
        {
            "call.in-progress.error-vapifault-minimax-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-minimax-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimax401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-minimax-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimax403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-minimax-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimax429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-minimax-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMinimax500ServerError
        },
        {
            "call.in-progress.error-providerfault-minimax-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMinimax503ServerOverloadedError
        },
        {
            "pipeline-error-inflection-ai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi400BadRequestValidationFailed
        },
        {
            "pipeline-error-inflection-ai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi401Unauthorized
        },
        {
            "pipeline-error-inflection-ai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi403ModelAccessDenied
        },
        {
            "pipeline-error-inflection-ai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi429ExceededQuota
        },
        {
            "pipeline-error-inflection-ai-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi500ServerError
        },
        {
            "pipeline-error-inflection-ai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi503ServerOverloadedError
        },
        {
            "pipeline-error-inflection-ai-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInflectionAi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-inflection-ai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInflectionAi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-inflection-ai-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultInflectionAi500ServerError
        },
        {
            "call.in-progress.error-providerfault-inflection-ai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError
        },
        {
            "pipeline-error-deep-seek-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek400BadRequestValidationFailed
        },
        {
            "pipeline-error-deep-seek-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek401Unauthorized
        },
        {
            "pipeline-error-deep-seek-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek403ModelAccessDenied
        },
        {
            "pipeline-error-deep-seek-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek429ExceededQuota
        },
        {
            "pipeline-error-deep-seek-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek500ServerError
        },
        {
            "pipeline-error-deep-seek-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek503ServerOverloadedError
        },
        {
            "pipeline-error-deep-seek-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeekLlmFailed
        },
        {
            "call.in-progress.error-vapifault-deep-seek-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-deep-seek-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepSeek401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-deep-seek-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-deep-seek-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepSeek429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-deep-seek-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepSeek500ServerError
        },
        {
            "call.in-progress.error-providerfault-deep-seek-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError
        },
        {
            "pipeline-error-groq-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq400BadRequestValidationFailed
        },
        {
            "pipeline-error-groq-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq401Unauthorized
        },
        {
            "pipeline-error-groq-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq403ModelAccessDenied
        },
        {
            "pipeline-error-groq-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq429ExceededQuota
        },
        {
            "pipeline-error-groq-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq500ServerError
        },
        {
            "pipeline-error-groq-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq503ServerOverloadedError
        },
        {
            "pipeline-error-groq-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroqLlmFailed
        },
        {
            "call.in-progress.error-vapifault-groq-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGroq400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-groq-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGroq401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-groq-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGroq403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-groq-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGroq429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-groq-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGroq500ServerError
        },
        {
            "call.in-progress.error-providerfault-groq-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGroq503ServerOverloadedError
        },
        {
            "pipeline-error-cerebras-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras400BadRequestValidationFailed
        },
        {
            "pipeline-error-cerebras-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras401Unauthorized
        },
        {
            "pipeline-error-cerebras-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras403ModelAccessDenied
        },
        {
            "pipeline-error-cerebras-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras429ExceededQuota
        },
        {
            "pipeline-error-cerebras-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras500ServerError
        },
        {
            "pipeline-error-cerebras-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras503ServerOverloadedError
        },
        {
            "pipeline-error-cerebras-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebrasLlmFailed
        },
        {
            "call.in-progress.error-vapifault-cerebras-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-cerebras-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCerebras401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-cerebras-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCerebras403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-cerebras-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCerebras429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-cerebras-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCerebras500ServerError
        },
        {
            "call.in-progress.error-providerfault-cerebras-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCerebras503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic400BadRequestValidationFailed
        },
        {
            "pipeline-error-anthropic-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic401Unauthorized
        },
        {
            "pipeline-error-anthropic-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic403ModelAccessDenied
        },
        {
            "pipeline-error-anthropic-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic429ExceededQuota
        },
        {
            "pipeline-error-anthropic-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic500ServerError
        },
        {
            "pipeline-error-anthropic-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anthropic-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropic401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anthropic-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropic403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anthropic-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropic429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anthropic-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropic500ServerError
        },
        {
            "call.in-progress.error-providerfault-anthropic-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-bedrock-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock400BadRequestValidationFailed
        },
        {
            "pipeline-error-anthropic-bedrock-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock401Unauthorized
        },
        {
            "pipeline-error-anthropic-bedrock-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock403ModelAccessDenied
        },
        {
            "pipeline-error-anthropic-bedrock-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock429ExceededQuota
        },
        {
            "pipeline-error-anthropic-bedrock-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock500ServerError
        },
        {
            "pipeline-error-anthropic-bedrock-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-bedrock-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrockLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anthropic-bedrock-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anthropic-bedrock-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anthropic-bedrock-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicBedrock500ServerError
        },
        {
            "call.in-progress.error-providerfault-anthropic-bedrock-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-vertex-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex400BadRequestValidationFailed
        },
        {
            "pipeline-error-anthropic-vertex-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex401Unauthorized
        },
        {
            "pipeline-error-anthropic-vertex-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex403ModelAccessDenied
        },
        {
            "pipeline-error-anthropic-vertex-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex429ExceededQuota
        },
        {
            "pipeline-error-anthropic-vertex-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex500ServerError
        },
        {
            "pipeline-error-anthropic-vertex-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex503ServerOverloadedError
        },
        {
            "pipeline-error-anthropic-vertex-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertexLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anthropic-vertex-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicVertexLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicVertex401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anthropic-vertex-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anthropic-vertex-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicVertex500ServerError
        },
        {
            "call.in-progress.error-providerfault-anthropic-vertex-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError
        },
        {
            "pipeline-error-together-ai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi400BadRequestValidationFailed
        },
        {
            "pipeline-error-together-ai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi401Unauthorized
        },
        {
            "pipeline-error-together-ai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi403ModelAccessDenied
        },
        {
            "pipeline-error-together-ai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi429ExceededQuota
        },
        {
            "pipeline-error-together-ai-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi500ServerError
        },
        {
            "pipeline-error-together-ai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi503ServerOverloadedError
        },
        {
            "pipeline-error-together-ai-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-together-ai-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultTogetherAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-together-ai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-together-ai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTogetherAi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-together-ai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-together-ai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTogetherAi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-together-ai-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultTogetherAi500ServerError
        },
        {
            "call.in-progress.error-providerfault-together-ai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError
        },
        {
            "pipeline-error-anyscale-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale400BadRequestValidationFailed
        },
        {
            "pipeline-error-anyscale-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale401Unauthorized
        },
        {
            "pipeline-error-anyscale-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale403ModelAccessDenied
        },
        {
            "pipeline-error-anyscale-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale429ExceededQuota
        },
        {
            "pipeline-error-anyscale-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale500ServerError
        },
        {
            "pipeline-error-anyscale-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale503ServerOverloadedError
        },
        {
            "pipeline-error-anyscale-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscaleLlmFailed
        },
        {
            "call.in-progress.error-providerfault-anyscale-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnyscaleLlmFailed
        },
        {
            "call.in-progress.error-vapifault-anyscale-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-anyscale-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnyscale401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-anyscale-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnyscale403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-anyscale-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnyscale429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-anyscale-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnyscale500ServerError
        },
        {
            "call.in-progress.error-providerfault-anyscale-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError
        },
        {
            "pipeline-error-openrouter-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter400BadRequestValidationFailed
        },
        {
            "pipeline-error-openrouter-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter401Unauthorized
        },
        {
            "pipeline-error-openrouter-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter403ModelAccessDenied
        },
        {
            "pipeline-error-openrouter-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter429ExceededQuota
        },
        {
            "pipeline-error-openrouter-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter500ServerError
        },
        {
            "pipeline-error-openrouter-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter503ServerOverloadedError
        },
        {
            "pipeline-error-openrouter-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouterLlmFailed
        },
        {
            "call.in-progress.error-providerfault-openrouter-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenrouterLlmFailed
        },
        {
            "call.in-progress.error-vapifault-openrouter-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-openrouter-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenrouter401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-openrouter-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-openrouter-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenrouter429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-openrouter-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenrouter500ServerError
        },
        {
            "call.in-progress.error-providerfault-openrouter-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError
        },
        {
            "pipeline-error-perplexity-ai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi400BadRequestValidationFailed
        },
        {
            "pipeline-error-perplexity-ai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi401Unauthorized
        },
        {
            "pipeline-error-perplexity-ai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi403ModelAccessDenied
        },
        {
            "pipeline-error-perplexity-ai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi429ExceededQuota
        },
        {
            "pipeline-error-perplexity-ai-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi500ServerError
        },
        {
            "pipeline-error-perplexity-ai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi503ServerOverloadedError
        },
        {
            "pipeline-error-perplexity-ai-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAiLlmFailed
        },
        {
            "call.in-progress.error-providerfault-perplexity-ai-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPerplexityAiLlmFailed
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPerplexityAi401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-perplexity-ai-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPerplexityAi429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-perplexity-ai-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPerplexityAi500ServerError
        },
        {
            "call.in-progress.error-providerfault-perplexity-ai-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError
        },
        {
            "pipeline-error-deepinfra-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra400BadRequestValidationFailed
        },
        {
            "pipeline-error-deepinfra-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra401Unauthorized
        },
        {
            "pipeline-error-deepinfra-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra403ModelAccessDenied
        },
        {
            "pipeline-error-deepinfra-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra429ExceededQuota
        },
        {
            "pipeline-error-deepinfra-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra500ServerError
        },
        {
            "pipeline-error-deepinfra-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra503ServerOverloadedError
        },
        {
            "pipeline-error-deepinfra-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfraLlmFailed
        },
        {
            "call.in-progress.error-providerfault-deepinfra-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepinfraLlmFailed
        },
        {
            "call.in-progress.error-vapifault-deepinfra-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-deepinfra-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepinfra401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-deepinfra-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-deepinfra-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepinfra429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-deepinfra-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepinfra500ServerError
        },
        {
            "call.in-progress.error-providerfault-deepinfra-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError
        },
        {
            "pipeline-error-runpod-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod400BadRequestValidationFailed
        },
        {
            "pipeline-error-runpod-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod401Unauthorized
        },
        {
            "pipeline-error-runpod-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod403ModelAccessDenied
        },
        {
            "pipeline-error-runpod-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod429ExceededQuota
        },
        {
            "pipeline-error-runpod-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod500ServerError
        },
        {
            "pipeline-error-runpod-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod503ServerOverloadedError
        },
        {
            "pipeline-error-runpod-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpodLlmFailed
        },
        {
            "call.in-progress.error-providerfault-runpod-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultRunpodLlmFailed
        },
        {
            "call.in-progress.error-vapifault-runpod-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-runpod-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRunpod401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-runpod-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRunpod403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-runpod-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRunpod429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-runpod-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultRunpod500ServerError
        },
        {
            "call.in-progress.error-providerfault-runpod-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultRunpod503ServerOverloadedError
        },
        {
            "pipeline-error-custom-llm-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm400BadRequestValidationFailed
        },
        {
            "pipeline-error-custom-llm-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm401Unauthorized
        },
        {
            "pipeline-error-custom-llm-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm403ModelAccessDenied
        },
        {
            "pipeline-error-custom-llm-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm429ExceededQuota
        },
        {
            "pipeline-error-custom-llm-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm500ServerError
        },
        {
            "pipeline-error-custom-llm-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm503ServerOverloadedError
        },
        {
            "pipeline-error-custom-llm-llm-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlmLlmFailed
        },
        {
            "call.in-progress.error-providerfault-custom-llm-llm-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCustomLlmLlmFailed
        },
        {
            "call.in-progress.error-vapifault-custom-llm-400-bad-request-validation-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed
        },
        {
            "call.in-progress.error-vapifault-custom-llm-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomLlm401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-custom-llm-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied
        },
        {
            "call.in-progress.error-vapifault-custom-llm-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomLlm429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-custom-llm-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCustomLlm500ServerError
        },
        {
            "call.in-progress.error-providerfault-custom-llm-503-server-overloaded-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError
        },
        {
            "call.in-progress.error-pipeline-ws-model-connection-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorPipelineWsModelConnectionFailed
        },
        {
            "pipeline-error-custom-voice-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomVoiceFailed
        },
        {
            "pipeline-error-cartesia-socket-hang-up",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaSocketHangUp
        },
        {
            "pipeline-error-cartesia-requested-payment",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaRequestedPayment
        },
        {
            "pipeline-error-cartesia-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesia500ServerError
        },
        {
            "pipeline-error-cartesia-502-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesia502ServerError
        },
        {
            "pipeline-error-cartesia-503-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesia503ServerError
        },
        {
            "pipeline-error-cartesia-522-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesia522ServerError
        },
        {
            "call.in-progress.error-vapifault-cartesia-socket-hang-up",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaSocketHangUp
        },
        {
            "call.in-progress.error-vapifault-cartesia-requested-payment",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaRequestedPayment
        },
        {
            "call.in-progress.error-providerfault-cartesia-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCartesia500ServerError
        },
        {
            "call.in-progress.error-providerfault-cartesia-502-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCartesia502ServerError
        },
        {
            "call.in-progress.error-providerfault-cartesia-503-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCartesia503ServerError
        },
        {
            "call.in-progress.error-providerfault-cartesia-522-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCartesia522ServerError
        },
        {
            "pipeline-error-eleven-labs-voice-not-found",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceNotFound
        },
        {
            "pipeline-error-eleven-labs-quota-exceeded",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsQuotaExceeded
        },
        {
            "pipeline-error-eleven-labs-unauthorized-access",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsUnauthorizedAccess
        },
        {
            "pipeline-error-eleven-labs-unauthorized-to-access-model",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsUnauthorizedToAccessModel
        },
        {
            "pipeline-error-eleven-labs-professional-voices-only-for-creator-plus",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus
        },
        {
            "pipeline-error-eleven-labs-blocked-free-plan-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-system-busy-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade
        },
        {
            "pipeline-error-eleven-labs-voice-not-fine-tuned",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceNotFineTuned
        },
        {
            "pipeline-error-eleven-labs-invalid-api-key",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsInvalidApiKey
        },
        {
            "pipeline-error-eleven-labs-invalid-voice-samples",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsInvalidVoiceSamples
        },
        {
            "pipeline-error-eleven-labs-voice-disabled-by-owner",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceDisabledByOwner
        },
        {
            "pipeline-error-eleven-labs-vapi-voice-disabled-by-owner",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVapiVoiceDisabledByOwner
        },
        {
            "pipeline-error-eleven-labs-blocked-account-in-probation",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedAccountInProbation
        },
        {
            "pipeline-error-eleven-labs-blocked-content-against-their-policy",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy
        },
        {
            "pipeline-error-eleven-labs-missing-samples-for-voice-clone",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsMissingSamplesForVoiceClone
        },
        {
            "pipeline-error-eleven-labs-voice-not-fine-tuned-and-cannot-be-used",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed
        },
        {
            "pipeline-error-eleven-labs-voice-not-allowed-for-free-users",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers
        },
        {
            "pipeline-error-eleven-labs-max-character-limit-exceeded",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsMaxCharacterLimitExceeded
        },
        {
            "pipeline-error-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification
        },
        {
            "pipeline-error-eleven-labs-unsupported-model",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsUnsupportedModel
        },
        {
            "pipeline-error-eleven-labs-500-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabs500ServerError
        },
        {
            "pipeline-error-eleven-labs-503-server-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabs503ServerError
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-found",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFound
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-quota-exceeded",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsQuotaExceeded
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-access",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-to-access-model",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-professional-voices-only-for-creator-plus",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-free-plan-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-system-busy-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-invalid-api-key",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsInvalidApiKey
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-invalid-voice-samples",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-disabled-by-owner",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-account-in-probation",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-content-against-their-policy",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-missing-samples-for-voice-clone",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned-and-cannot-be-used",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-voice-not-allowed-for-free-users",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-max-character-limit-exceeded",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification
        },
        {
            "call.in-progress.error-vapifault-eleven-labs-unsupported-model",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsUnsupportedModel
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-system-busy-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-voice-disabled-by-owner",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-vapi-voice-disabled-by-owner",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-500-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabs500ServerError
        },
        {
            "call.in-progress.error-providerfault-eleven-labs-503-server-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabs503ServerError
        },
        {
            "pipeline-error-playht-request-timed-out",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtRequestTimedOut
        },
        {
            "pipeline-error-playht-invalid-voice",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtInvalidVoice
        },
        {
            "pipeline-error-playht-unexpected-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtUnexpectedError
        },
        {
            "pipeline-error-playht-out-of-credits",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtOutOfCredits
        },
        {
            "pipeline-error-playht-invalid-emotion",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtInvalidEmotion
        },
        {
            "pipeline-error-playht-voice-must-be-a-valid-voice-manifest-uri",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri
        },
        {
            "pipeline-error-playht-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht401Unauthorized
        },
        {
            "pipeline-error-playht-403-forbidden-out-of-characters",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht403ForbiddenOutOfCharacters
        },
        {
            "pipeline-error-playht-403-forbidden-api-access-not-available",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht403ForbiddenApiAccessNotAvailable
        },
        {
            "pipeline-error-playht-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht429ExceededQuota
        },
        {
            "pipeline-error-playht-502-gateway-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht502GatewayError
        },
        {
            "pipeline-error-playht-504-gateway-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht504GatewayError
        },
        {
            "call.in-progress.error-vapifault-playht-request-timed-out",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtRequestTimedOut
        },
        {
            "call.in-progress.error-vapifault-playht-invalid-voice",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtInvalidVoice
        },
        {
            "call.in-progress.error-vapifault-playht-unexpected-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtUnexpectedError
        },
        {
            "call.in-progress.error-vapifault-playht-out-of-credits",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtOutOfCredits
        },
        {
            "call.in-progress.error-vapifault-playht-invalid-emotion",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtInvalidEmotion
        },
        {
            "call.in-progress.error-vapifault-playht-voice-must-be-a-valid-voice-manifest-uri",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri
        },
        {
            "call.in-progress.error-vapifault-playht-401-unauthorized",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayht401Unauthorized
        },
        {
            "call.in-progress.error-vapifault-playht-403-forbidden-out-of-characters",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters
        },
        {
            "call.in-progress.error-vapifault-playht-403-forbidden-api-access-not-available",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable
        },
        {
            "call.in-progress.error-vapifault-playht-429-exceeded-quota",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayht429ExceededQuota
        },
        {
            "call.in-progress.error-providerfault-playht-502-gateway-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPlayht502GatewayError
        },
        {
            "call.in-progress.error-providerfault-playht-504-gateway-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPlayht504GatewayError
        },
        {
            "pipeline-error-custom-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomTranscriberFailed
        },
        {
            "call.in-progress.error-vapifault-custom-transcriber-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomTranscriberFailed
        },
        {
            "pipeline-error-deepgram-returning-400-no-such-model-language-tier-combination",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination
        },
        {
            "pipeline-error-deepgram-returning-401-invalid-credentials",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning401InvalidCredentials
        },
        {
            "pipeline-error-deepgram-returning-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning403ModelAccessDenied
        },
        {
            "pipeline-error-deepgram-returning-404-not-found",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning404NotFound
        },
        {
            "pipeline-error-deepgram-returning-500-invalid-json",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning500InvalidJson
        },
        {
            "pipeline-error-deepgram-returning-502-network-error",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning502NetworkError
        },
        {
            "pipeline-error-deepgram-returning-502-bad-gateway-ehostunreach",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning502BadGatewayEhostunreach
        },
        {
            "pipeline-error-deepgram-returning-econnreset",
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturningEconnreset
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-400-no-such-model-language-tier-combination",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-401-invalid-credentials",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-404-not-found",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramReturning404NotFound
        },
        {
            "call.in-progress.error-vapifault-deepgram-returning-403-model-access-denied",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied
        },
        {
            "call.in-progress.error-providerfault-deepgram-returning-500-invalid-json",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson
        },
        {
            "call.in-progress.error-providerfault-deepgram-returning-502-network-error",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepgramReturning502NetworkError
        },
        {
            "call.in-progress.error-providerfault-deepgram-returning-502-bad-gateway-ehostunreach",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach
        },
        {
            "call.in-progress.error-warm-transfer-max-duration",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorWarmTransferMaxDuration
        },
        {
            "call.in-progress.error-warm-transfer-assistant-cancelled",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorWarmTransferAssistantCancelled
        },
        {
            "call.in-progress.error-warm-transfer-silence-timeout",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorWarmTransferSilenceTimeout
        },
        {
            "call.in-progress.error-warm-transfer-microphone-timeout",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorWarmTransferMicrophoneTimeout
        },
        { "assistant-ended-call", ClientMessageStatusUpdateEndedReason.AssistantEndedCall },
        {
            "assistant-said-end-call-phrase",
            ClientMessageStatusUpdateEndedReason.AssistantSaidEndCallPhrase
        },
        {
            "assistant-ended-call-with-hangup-task",
            ClientMessageStatusUpdateEndedReason.AssistantEndedCallWithHangupTask
        },
        {
            "assistant-ended-call-after-message-spoken",
            ClientMessageStatusUpdateEndedReason.AssistantEndedCallAfterMessageSpoken
        },
        { "assistant-forwarded-call", ClientMessageStatusUpdateEndedReason.AssistantForwardedCall },
        { "assistant-join-timed-out", ClientMessageStatusUpdateEndedReason.AssistantJoinTimedOut },
        {
            "call.in-progress.error-assistant-did-not-receive-customer-audio",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorAssistantDidNotReceiveCustomerAudio
        },
        {
            "call.in-progress.error-transfer-failed",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorTransferFailed
        },
        { "customer-busy", ClientMessageStatusUpdateEndedReason.CustomerBusy },
        { "customer-ended-call", ClientMessageStatusUpdateEndedReason.CustomerEndedCall },
        {
            "customer-ended-call-before-warm-transfer",
            ClientMessageStatusUpdateEndedReason.CustomerEndedCallBeforeWarmTransfer
        },
        {
            "customer-ended-call-after-warm-transfer-attempt",
            ClientMessageStatusUpdateEndedReason.CustomerEndedCallAfterWarmTransferAttempt
        },
        {
            "customer-ended-call-during-transfer",
            ClientMessageStatusUpdateEndedReason.CustomerEndedCallDuringTransfer
        },
        { "customer-did-not-answer", ClientMessageStatusUpdateEndedReason.CustomerDidNotAnswer },
        {
            "customer-did-not-give-microphone-permission",
            ClientMessageStatusUpdateEndedReason.CustomerDidNotGiveMicrophonePermission
        },
        { "exceeded-max-duration", ClientMessageStatusUpdateEndedReason.ExceededMaxDuration },
        { "manually-canceled", ClientMessageStatusUpdateEndedReason.ManuallyCanceled },
        {
            "phone-call-provider-closed-websocket",
            ClientMessageStatusUpdateEndedReason.PhoneCallProviderClosedWebsocket
        },
        {
            "call.forwarding.operator-busy",
            ClientMessageStatusUpdateEndedReason.CallForwardingOperatorBusy
        },
        {
            "call.forwarding.no-answer",
            ClientMessageStatusUpdateEndedReason.CallForwardingNoAnswer
        },
        { "silence-timed-out", ClientMessageStatusUpdateEndedReason.SilenceTimedOut },
        {
            "call.in-progress.error-providerfault-outbound-sip-403-forbidden",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip403Forbidden
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-407-proxy-authentication-required",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-408-request-timeout",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip408RequestTimeout
        },
        {
            "call.in-progress.error-providerfault-outbound-sip-480-temporarily-unavailable",
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable
        },
        {
            "sip-outbound-unallocated-number",
            ClientMessageStatusUpdateEndedReason.SipOutboundUnallocatedNumber
        },
        {
            "sip-outbound-carrier-released-call",
            ClientMessageStatusUpdateEndedReason.SipOutboundCarrierReleasedCall
        },
        {
            "call.ringing.hook-executed-say",
            ClientMessageStatusUpdateEndedReason.CallRingingHookExecutedSay
        },
        {
            "call.ringing.hook-executed-transfer",
            ClientMessageStatusUpdateEndedReason.CallRingingHookExecutedTransfer
        },
        {
            "call.ending.hook-executed-say",
            ClientMessageStatusUpdateEndedReason.CallEndingHookExecutedSay
        },
        {
            "call.ending.hook-executed-transfer",
            ClientMessageStatusUpdateEndedReason.CallEndingHookExecutedTransfer
        },
        {
            "call.ringing.sip-inbound-caller-hungup-before-call-connect",
            ClientMessageStatusUpdateEndedReason.CallRingingSipInboundCallerHungupBeforeCallConnect
        },
        {
            "twilio-failed-to-connect-call",
            ClientMessageStatusUpdateEndedReason.TwilioFailedToConnectCall
        },
        {
            "twilio-reported-customer-misdialed",
            ClientMessageStatusUpdateEndedReason.TwilioReportedCustomerMisdialed
        },
        { "vonage-rejected", ClientMessageStatusUpdateEndedReason.VonageRejected },
        { "voicemail", ClientMessageStatusUpdateEndedReason.Voicemail },
        { "call-deleted", ClientMessageStatusUpdateEndedReason.CallDeleted },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ClientMessageStatusUpdateEndedReason,
        string
    > _enumToString = new()
    {
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGuardrailEvaluationFailed,
            "call.in-progress.error-vapifault-guardrail-evaluation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGuardrailPlaybackTimeout,
            "call.in-progress.error-vapifault-guardrail-playback-timeout"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressGuardrailBlocked,
            "call.in-progress.guardrail-blocked"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCallStartFailed,
            "call.in-progress.error-vapifault-call-start-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssistantHandoffStartFailed,
            "call.in-progress.error-vapifault-assistant-handoff-start-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorNeitherAssistantNorServerSet,
            "call-start-error-neither-assistant-nor-server-set"
        },
        { ClientMessageStatusUpdateEndedReason.AssistantRequestFailed, "assistant-request-failed" },
        {
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedError,
            "assistant-request-returned-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedUnspeakableError,
            "assistant-request-returned-unspeakable-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedInvalidAssistant,
            "assistant-request-returned-invalid-assistant"
        },
        {
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedNoAssistant,
            "assistant-request-returned-no-assistant"
        },
        {
            ClientMessageStatusUpdateEndedReason.AssistantRequestReturnedForwardingPhoneNumber,
            "assistant-request-returned-forwarding-phone-number"
        },
        { ClientMessageStatusUpdateEndedReason.ScheduledCallDeleted, "scheduled-call-deleted" },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapifaultGetOrg,
            "call.start.error-vapifault-get-org"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapifaultGetSubscription,
            "call.start.error-vapifault-get-subscription"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetAssistant,
            "call.start.error-get-assistant"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetPhoneNumber,
            "call.start.error-get-phone-number"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetCustomer,
            "call.start.error-get-customer"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetResourcesValidation,
            "call.start.error-get-resources-validation"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapiNumberInternational,
            "call.start.error-vapi-number-international"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapiNumberOutboundDailyLimit,
            "call.start.error-vapi-number-outbound-daily-limit"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorGetTransport,
            "call.start.error-get-transport"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorTwilioCredentialRejected,
            "call.start.error-twilio-credential-rejected"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionWalletDoesNotExist,
            "call.start.error-subscription-wallet-does-not-exist"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorFraudCheckFailed,
            "call.start.error-fraud-check-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionFrozen,
            "call.start.error-subscription-frozen"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionInsufficientCredits,
            "call.start.error-subscription-insufficient-credits"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionUpgradeFailed,
            "call.start.error-subscription-upgrade-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorSubscriptionConcurrencyLimitReached,
            "call.start.error-subscription-concurrency-limit-reached"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorEnterpriseFeatureNotAvailableRecordingConsent,
            "call.start.error-enterprise-feature-not-available-recording-consent"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartAssistantVersionErrorValidation,
            "call.start.assistant-version-error-validation"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartSquadVersionErrorValidation,
            "call.start.squad-version-error-validation"
        },
        { ClientMessageStatusUpdateEndedReason.AssistantNotValid, "assistant-not-valid" },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapifaultDatabaseError,
            "call.start.error-vapifault-database-error"
        },
        { ClientMessageStatusUpdateEndedReason.AssistantNotFound, "assistant-not-found" },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapiTranscriberRetiredModel,
            "call.in-progress.error-vapifault-vapi-transcriber-retired-model"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiVoiceFailed,
            "pipeline-error-assembly-ai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenaiVoiceFailed,
            "pipeline-error-openai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaVoiceFailed,
            "pipeline-error-cartesia-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaVoiceInvalidConfig,
            "pipeline-error-cartesia-voice-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramVoiceFailed,
            "pipeline-error-deepgram-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramVoiceInvalidConfig,
            "pipeline-error-deepgram-voice-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceFailed,
            "pipeline-error-eleven-labs-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtVoiceFailed,
            "pipeline-error-playht-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorLmntVoiceFailed,
            "pipeline-error-lmnt-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureVoiceFailed,
            "pipeline-error-azure-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorRimeAiVoiceFailed,
            "pipeline-error-rime-ai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorSmallestAiVoiceFailed,
            "pipeline-error-smallest-ai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapiVoiceFailed,
            "pipeline-error-vapi-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorNeuphonicVoiceFailed,
            "pipeline-error-neuphonic-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorHumeVoiceFailed,
            "pipeline-error-hume-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorSesameVoiceFailed,
            "pipeline-error-sesame-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorInworldVoiceFailed,
            "pipeline-error-inworld-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimaxVoiceFailed,
            "pipeline-error-minimax-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorWellsaidVoiceFailed,
            "pipeline-error-wellsaid-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiVoiceFailed,
            "pipeline-error-xai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMicrosoftVoiceFailed,
            "pipeline-error-microsoft-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMicrosoftVoiceRequestCanceled,
            "pipeline-error-microsoft-voice-request-canceled"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorTavusVideoFailed,
            "pipeline-error-tavus-video-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiVoiceFailed,
            "call.in-progress.error-vapifault-assembly-ai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenaiVoiceFailed,
            "call.in-progress.error-vapifault-openai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaVoiceFailed,
            "call.in-progress.error-vapifault-cartesia-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaVoiceInvalidConfig,
            "call.in-progress.error-vapifault-cartesia-voice-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramVoiceFailed,
            "call.in-progress.error-vapifault-deepgram-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramVoiceInvalidConfig,
            "call.in-progress.error-vapifault-deepgram-voice-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceFailed,
            "call.in-progress.error-vapifault-eleven-labs-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtVoiceFailed,
            "call.in-progress.error-vapifault-playht-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultLmntVoiceFailed,
            "call.in-progress.error-vapifault-lmnt-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureVoiceFailed,
            "call.in-progress.error-vapifault-azure-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRimeAiVoiceFailed,
            "call.in-progress.error-vapifault-rime-ai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSmallestAiVoiceFailed,
            "call.in-progress.error-vapifault-smallest-ai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapiVoiceFailed,
            "call.in-progress.error-vapifault-vapi-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultNeuphonicVoiceFailed,
            "call.in-progress.error-vapifault-neuphonic-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultHumeVoiceFailed,
            "call.in-progress.error-vapifault-hume-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSesameVoiceFailed,
            "call.in-progress.error-vapifault-sesame-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInworldVoiceFailed,
            "call.in-progress.error-vapifault-inworld-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimaxVoiceFailed,
            "call.in-progress.error-vapifault-minimax-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultWellsaidVoiceFailed,
            "call.in-progress.error-vapifault-wellsaid-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiVoiceFailed,
            "call.in-progress.error-vapifault-xai-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMicrosoftVoiceFailed,
            "call.in-progress.error-vapifault-microsoft-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTavusVideoFailed,
            "call.in-progress.error-vapifault-tavus-video-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapiLlmFailed,
            "pipeline-error-vapi-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi400BadRequestValidationFailed,
            "pipeline-error-vapi-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi401Unauthorized,
            "pipeline-error-vapi-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi403ModelAccessDenied,
            "pipeline-error-vapi-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi429ExceededQuota,
            "pipeline-error-vapi-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi500ServerError,
            "pipeline-error-vapi-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapi503ServerOverloadedError,
            "pipeline-error-vapi-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapiLlmFailed,
            "call.in-progress.error-providerfault-vapi-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapiLlmFailed,
            "call.in-progress.error-vapifault-vapi-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-vapi-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapi401Unauthorized,
            "call.in-progress.error-vapifault-vapi-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapi403ModelAccessDenied,
            "call.in-progress.error-vapifault-vapi-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapi429ExceededQuota,
            "call.in-progress.error-vapifault-vapi-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapi500ServerError,
            "call.in-progress.error-providerfault-vapi-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapi503ServerOverloadedError,
            "call.in-progress.error-providerfault-vapi-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorVapiTranscriberFailed,
            "pipeline-error-vapi-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultVapiTranscriberFailed,
            "call.in-progress.error-vapifault-vapi-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapiTranscriberFailed,
            "call.in-progress.error-providerfault-vapi-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultVapiVoiceFailed,
            "call.in-progress.error-providerfault-vapi-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramTranscriberFailed,
            "pipeline-error-deepgram-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramTranscriberApiKeyMissing,
            "pipeline-error-deepgram-transcriber-api-key-missing"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramTranscriberInvalidConfig,
            "pipeline-error-deepgram-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramTranscriberFailed,
            "call.in-progress.error-vapifault-deepgram-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-deepgram-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGladiaTranscriberFailed,
            "pipeline-error-gladia-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGladiaTranscriberFailed,
            "call.in-progress.error-vapifault-gladia-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorSpeechmaticsTranscriberFailed,
            "pipeline-error-speechmatics-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSpeechmaticsTranscriberFailed,
            "call.in-progress.error-vapifault-speechmatics-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiTranscriberFailed,
            "pipeline-error-assembly-ai-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning400InsufficentFunds,
            "pipeline-error-assembly-ai-returning-400-insufficent-funds"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning400PaidOnlyFeature,
            "pipeline-error-assembly-ai-returning-400-paid-only-feature"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning401InvalidCredentials,
            "pipeline-error-assembly-ai-returning-401-invalid-credentials"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning500InvalidSchema,
            "pipeline-error-assembly-ai-returning-500-invalid-schema"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAssemblyAiReturning500WordBoostParsingFailed,
            "pipeline-error-assembly-ai-returning-500-word-boost-parsing-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiTranscriberFailed,
            "call.in-progress.error-vapifault-assembly-ai-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning400InsufficentFunds,
            "call.in-progress.error-vapifault-assembly-ai-returning-400-insufficent-funds"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning400PaidOnlyFeature,
            "call.in-progress.error-vapifault-assembly-ai-returning-400-paid-only-feature"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning401InvalidCredentials,
            "call.in-progress.error-vapifault-assembly-ai-returning-401-invalid-credentials"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning500InvalidSchema,
            "call.in-progress.error-vapifault-assembly-ai-returning-500-invalid-schema"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAssemblyAiReturning500WordBoostParsingFailed,
            "call.in-progress.error-vapifault-assembly-ai-returning-500-word-boost-parsing-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorTalkscriberTranscriberFailed,
            "pipeline-error-talkscriber-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTalkscriberTranscriberFailed,
            "call.in-progress.error-vapifault-talkscriber-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureSpeechTranscriberFailed,
            "pipeline-error-azure-speech-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureSpeechTranscriberFailed,
            "call.in-progress.error-vapifault-azure-speech-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsTranscriberFailed,
            "pipeline-error-eleven-labs-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsTranscriberFailed,
            "call.in-progress.error-vapifault-eleven-labs-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogleTranscriberFailed,
            "pipeline-error-google-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogleTranscriberFailed,
            "call.in-progress.error-vapifault-google-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenaiTranscriberFailed,
            "pipeline-error-openai-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenaiTranscriberFailed,
            "call.in-progress.error-vapifault-openai-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberAuthFailed,
            "pipeline-error-soniox-transcriber-auth-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberRateLimited,
            "pipeline-error-soniox-transcriber-rate-limited"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberInvalidConfig,
            "pipeline-error-soniox-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberServerError,
            "pipeline-error-soniox-transcriber-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorSonioxTranscriberFailed,
            "pipeline-error-soniox-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberAuthFailed,
            "call.in-progress.error-vapifault-soniox-transcriber-auth-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberRateLimited,
            "call.in-progress.error-vapifault-soniox-transcriber-rate-limited"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-soniox-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberServerError,
            "call.in-progress.error-vapifault-soniox-transcriber-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultSonioxTranscriberFailed,
            "call.in-progress.error-vapifault-soniox-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberAuthFailed,
            "pipeline-error-xai-transcriber-auth-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberRateLimited,
            "pipeline-error-xai-transcriber-rate-limited"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberInvalidConfig,
            "pipeline-error-xai-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberServerError,
            "pipeline-error-xai-transcriber-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiTranscriberFailed,
            "pipeline-error-xai-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberAuthFailed,
            "call.in-progress.error-vapifault-xai-transcriber-auth-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberRateLimited,
            "call.in-progress.error-vapifault-xai-transcriber-rate-limited"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-xai-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberServerError,
            "call.in-progress.error-vapifault-xai-transcriber-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXaiTranscriberFailed,
            "call.in-progress.error-vapifault-xai-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberAuthFailed,
            "pipeline-error-reson8-transcriber-auth-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberRateLimited,
            "pipeline-error-reson8-transcriber-rate-limited"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberInvalidConfig,
            "pipeline-error-reson8-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberClosed,
            "pipeline-error-reson8-transcriber-closed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorReson8TranscriberFailed,
            "pipeline-error-reson8-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberAuthFailed,
            "call.in-progress.error-vapifault-reson8-transcriber-auth-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberRateLimited,
            "call.in-progress.error-vapifault-reson8-transcriber-rate-limited"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberInvalidConfig,
            "call.in-progress.error-vapifault-reson8-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberClosed,
            "call.in-progress.error-vapifault-reson8-transcriber-closed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultReson8TranscriberFailed,
            "call.in-progress.error-vapifault-reson8-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaTranscriberFailed,
            "pipeline-error-cartesia-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaTranscriberInvalidConfig,
            "pipeline-error-cartesia-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaTranscriberFailed,
            "call.in-progress.error-vapifault-cartesia-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaTranscriberInvalidConfig,
            "call.in-progress.error-vapifault-cartesia-transcriber-invalid-config"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorPipelineNoAvailableLlmModel,
            "call.in-progress.error-pipeline-no-available-llm-model"
        },
        { ClientMessageStatusUpdateEndedReason.WorkerShutdown, "worker-shutdown" },
        { ClientMessageStatusUpdateEndedReason.VonageDisconnected, "vonage-disconnected" },
        {
            ClientMessageStatusUpdateEndedReason.VonageFailedToConnectCall,
            "vonage-failed-to-connect-call"
        },
        { ClientMessageStatusUpdateEndedReason.VonageCompleted, "vonage-completed" },
        {
            ClientMessageStatusUpdateEndedReason.PhoneCallProviderBypassEnabledButNoCallReceived,
            "phone-call-provider-bypass-enabled-but-no-call-received"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultTransportNeverConnected,
            "call.in-progress.error-providerfault-transport-never-connected"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallStartErrorVapifaultWorkerNotAvailable,
            "call.start.error-vapifault-worker-not-available"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultWorkerNotAvailable,
            "call.in-progress.error-vapifault-worker-not-available"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTransportNeverConnected,
            "call.in-progress.error-vapifault-transport-never-connected"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTransportConnectedButCallNotActive,
            "call.in-progress.error-vapifault-transport-connected-but-call-not-active"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCallStartedButConnectionToTransportMissing,
            "call.in-progress.error-vapifault-call-started-but-connection-to-transport-missing"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultWorkerDied,
            "call.in-progress.error-vapifault-worker-died"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressTwilioCompletedCall,
            "call.in-progress.twilio-completed-call"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressSipCompletedCall,
            "call.in-progress.sip-completed-call"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorSipInboundCallFailedToConnect,
            "call.in-progress.error-sip-inbound-call-failed-to-connect"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip503ServiceUnavailable,
            "call.in-progress.error-providerfault-outbound-sip-503-service-unavailable"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorSipOutboundCallFailedToConnect,
            "call.in-progress.error-sip-outbound-call-failed-to-connect"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallRingingErrorSipInboundCallFailedToConnect,
            "call.ringing.error-sip-inbound-call-failed-to-connect"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenaiLlmFailed,
            "call.in-progress.error-providerfault-openai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAzureOpenaiLlmFailed,
            "call.in-progress.error-providerfault-azure-openai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGroqLlmFailed,
            "call.in-progress.error-providerfault-groq-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGoogleLlmFailed,
            "call.in-progress.error-providerfault-google-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultXaiLlmFailed,
            "call.in-progress.error-providerfault-xai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultRimeAiLlmFailed,
            "call.in-progress.error-providerfault-rime-ai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMistralLlmFailed,
            "call.in-progress.error-providerfault-mistral-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMinimaxLlmFailed,
            "call.in-progress.error-providerfault-minimax-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultInflectionAiLlmFailed,
            "call.in-progress.error-providerfault-inflection-ai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCerebrasLlmFailed,
            "call.in-progress.error-providerfault-cerebras-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepSeekLlmFailed,
            "call.in-progress.error-providerfault-deep-seek-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultBasetenLlmFailed,
            "call.in-progress.error-providerfault-baseten-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultChatPipelineFailedToStart,
            "call.in-progress.error-vapifault-chat-pipeline-failed-to-start"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorConfigfaultModelUnsupportedInSquad,
            "call.in-progress.error-configfault-model-unsupported-in-squad"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorConfigfaultTransportUnsupportedForModel,
            "call.in-progress.error-configfault-transport-unsupported-for-model"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai400BadRequestValidationFailed,
            "pipeline-error-openai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai401Unauthorized,
            "pipeline-error-openai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai401IncorrectApiKey,
            "pipeline-error-openai-401-incorrect-api-key"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai401AccountNotInOrganization,
            "pipeline-error-openai-401-account-not-in-organization"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai403ModelAccessDenied,
            "pipeline-error-openai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai429ExceededQuota,
            "pipeline-error-openai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai429RateLimitReached,
            "pipeline-error-openai-429-rate-limit-reached"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai500ServerError,
            "pipeline-error-openai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenai503ServerOverloadedError,
            "pipeline-error-openai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenaiLlmFailed,
            "pipeline-error-openai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-openai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai401Unauthorized,
            "call.in-progress.error-vapifault-openai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai401IncorrectApiKey,
            "call.in-progress.error-vapifault-openai-401-incorrect-api-key"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai401AccountNotInOrganization,
            "call.in-progress.error-vapifault-openai-401-account-not-in-organization"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai403ModelAccessDenied,
            "call.in-progress.error-vapifault-openai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai429ExceededQuota,
            "call.in-progress.error-vapifault-openai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenai429RateLimitReached,
            "call.in-progress.error-vapifault-openai-429-rate-limit-reached"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenai500ServerError,
            "call.in-progress.error-providerfault-openai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenai503ServerOverloadedError,
            "call.in-progress.error-providerfault-openai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai400BadRequestValidationFailed,
            "pipeline-error-azure-openai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai401Unauthorized,
            "pipeline-error-azure-openai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai403ModelAccessDenied,
            "pipeline-error-azure-openai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai429ExceededQuota,
            "pipeline-error-azure-openai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai500ServerError,
            "pipeline-error-azure-openai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenai503ServerOverloadedError,
            "pipeline-error-azure-openai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAzureOpenaiLlmFailed,
            "pipeline-error-azure-openai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureOpenai400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-azure-openai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureOpenai401Unauthorized,
            "call.in-progress.error-vapifault-azure-openai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureOpenai403ModelAccessDenied,
            "call.in-progress.error-vapifault-azure-openai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAzureOpenai429ExceededQuota,
            "call.in-progress.error-vapifault-azure-openai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAzureOpenai500ServerError,
            "call.in-progress.error-providerfault-azure-openai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAzureOpenai503ServerOverloadedError,
            "call.in-progress.error-providerfault-azure-openai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle400BadRequestValidationFailed,
            "pipeline-error-google-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle401Unauthorized,
            "pipeline-error-google-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle403ModelAccessDenied,
            "pipeline-error-google-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle429ExceededQuota,
            "pipeline-error-google-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle500ServerError,
            "pipeline-error-google-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogle503ServerOverloadedError,
            "pipeline-error-google-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGoogleLlmFailed,
            "pipeline-error-google-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorRimeAiLlmFailed,
            "pipeline-error-rime-ai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogle400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-google-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogle401Unauthorized,
            "call.in-progress.error-vapifault-google-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogle403ModelAccessDenied,
            "call.in-progress.error-vapifault-google-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGoogle429ExceededQuota,
            "call.in-progress.error-vapifault-google-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGoogle500ServerError,
            "call.in-progress.error-providerfault-google-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGoogle503ServerOverloadedError,
            "call.in-progress.error-providerfault-google-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPhonicNotAvailable,
            "call.in-progress.error-vapifault-phonic-not-available"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPhonicRealtimeFailed,
            "call.in-progress.error-providerfault-phonic-realtime-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai400BadRequestValidationFailed,
            "pipeline-error-xai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai401Unauthorized,
            "pipeline-error-xai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai403ModelAccessDenied,
            "pipeline-error-xai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai429ExceededQuota,
            "pipeline-error-xai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai500ServerError,
            "pipeline-error-xai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXai503ServerOverloadedError,
            "pipeline-error-xai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorXaiLlmFailed,
            "pipeline-error-xai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXai400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-xai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXai401Unauthorized,
            "call.in-progress.error-vapifault-xai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXai403ModelAccessDenied,
            "call.in-progress.error-vapifault-xai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultXai429ExceededQuota,
            "call.in-progress.error-vapifault-xai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultXai500ServerError,
            "call.in-progress.error-providerfault-xai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultXai503ServerOverloadedError,
            "call.in-progress.error-providerfault-xai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten400BadRequestValidationFailed,
            "pipeline-error-baseten-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten401Unauthorized,
            "pipeline-error-baseten-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten403ModelAccessDenied,
            "pipeline-error-baseten-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten429ExceededQuota,
            "pipeline-error-baseten-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten500ServerError,
            "pipeline-error-baseten-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorBaseten503ServerOverloadedError,
            "pipeline-error-baseten-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorBasetenLlmFailed,
            "pipeline-error-baseten-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultBaseten400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-baseten-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultBaseten401Unauthorized,
            "call.in-progress.error-vapifault-baseten-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultBaseten403ModelAccessDenied,
            "call.in-progress.error-vapifault-baseten-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultBaseten429ExceededQuota,
            "call.in-progress.error-vapifault-baseten-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultBaseten500ServerError,
            "call.in-progress.error-providerfault-baseten-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultBaseten503ServerOverloadedError,
            "call.in-progress.error-providerfault-baseten-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral400BadRequestValidationFailed,
            "pipeline-error-mistral-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral401Unauthorized,
            "pipeline-error-mistral-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral403ModelAccessDenied,
            "pipeline-error-mistral-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral429ExceededQuota,
            "pipeline-error-mistral-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral500ServerError,
            "pipeline-error-mistral-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistral503ServerOverloadedError,
            "pipeline-error-mistral-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMistralLlmFailed,
            "pipeline-error-mistral-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMistral400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-mistral-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMistral401Unauthorized,
            "call.in-progress.error-vapifault-mistral-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMistral403ModelAccessDenied,
            "call.in-progress.error-vapifault-mistral-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMistral429ExceededQuota,
            "call.in-progress.error-vapifault-mistral-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMistral500ServerError,
            "call.in-progress.error-providerfault-mistral-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMistral503ServerOverloadedError,
            "call.in-progress.error-providerfault-mistral-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax400BadRequestValidationFailed,
            "pipeline-error-minimax-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax401Unauthorized,
            "pipeline-error-minimax-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax403ModelAccessDenied,
            "pipeline-error-minimax-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax429ExceededQuota,
            "pipeline-error-minimax-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax500ServerError,
            "pipeline-error-minimax-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimax503ServerOverloadedError,
            "pipeline-error-minimax-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorMinimaxLlmFailed,
            "pipeline-error-minimax-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimax400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-minimax-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimax401Unauthorized,
            "call.in-progress.error-vapifault-minimax-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimax403ModelAccessDenied,
            "call.in-progress.error-vapifault-minimax-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultMinimax429ExceededQuota,
            "call.in-progress.error-vapifault-minimax-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMinimax500ServerError,
            "call.in-progress.error-providerfault-minimax-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultMinimax503ServerOverloadedError,
            "call.in-progress.error-providerfault-minimax-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi400BadRequestValidationFailed,
            "pipeline-error-inflection-ai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi401Unauthorized,
            "pipeline-error-inflection-ai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi403ModelAccessDenied,
            "pipeline-error-inflection-ai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi429ExceededQuota,
            "pipeline-error-inflection-ai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi500ServerError,
            "pipeline-error-inflection-ai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAi503ServerOverloadedError,
            "pipeline-error-inflection-ai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorInflectionAiLlmFailed,
            "pipeline-error-inflection-ai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInflectionAi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-inflection-ai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInflectionAi401Unauthorized,
            "call.in-progress.error-vapifault-inflection-ai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInflectionAi403ModelAccessDenied,
            "call.in-progress.error-vapifault-inflection-ai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultInflectionAi429ExceededQuota,
            "call.in-progress.error-vapifault-inflection-ai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultInflectionAi500ServerError,
            "call.in-progress.error-providerfault-inflection-ai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultInflectionAi503ServerOverloadedError,
            "call.in-progress.error-providerfault-inflection-ai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek400BadRequestValidationFailed,
            "pipeline-error-deep-seek-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek401Unauthorized,
            "pipeline-error-deep-seek-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek403ModelAccessDenied,
            "pipeline-error-deep-seek-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek429ExceededQuota,
            "pipeline-error-deep-seek-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek500ServerError,
            "pipeline-error-deep-seek-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeek503ServerOverloadedError,
            "pipeline-error-deep-seek-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepSeekLlmFailed,
            "pipeline-error-deep-seek-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepSeek400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-deep-seek-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepSeek401Unauthorized,
            "call.in-progress.error-vapifault-deep-seek-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepSeek403ModelAccessDenied,
            "call.in-progress.error-vapifault-deep-seek-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepSeek429ExceededQuota,
            "call.in-progress.error-vapifault-deep-seek-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepSeek500ServerError,
            "call.in-progress.error-providerfault-deep-seek-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepSeek503ServerOverloadedError,
            "call.in-progress.error-providerfault-deep-seek-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq400BadRequestValidationFailed,
            "pipeline-error-groq-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq401Unauthorized,
            "pipeline-error-groq-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq403ModelAccessDenied,
            "pipeline-error-groq-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq429ExceededQuota,
            "pipeline-error-groq-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq500ServerError,
            "pipeline-error-groq-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroq503ServerOverloadedError,
            "pipeline-error-groq-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorGroqLlmFailed,
            "pipeline-error-groq-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGroq400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-groq-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGroq401Unauthorized,
            "call.in-progress.error-vapifault-groq-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGroq403ModelAccessDenied,
            "call.in-progress.error-vapifault-groq-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultGroq429ExceededQuota,
            "call.in-progress.error-vapifault-groq-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGroq500ServerError,
            "call.in-progress.error-providerfault-groq-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultGroq503ServerOverloadedError,
            "call.in-progress.error-providerfault-groq-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras400BadRequestValidationFailed,
            "pipeline-error-cerebras-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras401Unauthorized,
            "pipeline-error-cerebras-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras403ModelAccessDenied,
            "pipeline-error-cerebras-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras429ExceededQuota,
            "pipeline-error-cerebras-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras500ServerError,
            "pipeline-error-cerebras-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebras503ServerOverloadedError,
            "pipeline-error-cerebras-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCerebrasLlmFailed,
            "pipeline-error-cerebras-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCerebras400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-cerebras-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCerebras401Unauthorized,
            "call.in-progress.error-vapifault-cerebras-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCerebras403ModelAccessDenied,
            "call.in-progress.error-vapifault-cerebras-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCerebras429ExceededQuota,
            "call.in-progress.error-vapifault-cerebras-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCerebras500ServerError,
            "call.in-progress.error-providerfault-cerebras-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCerebras503ServerOverloadedError,
            "call.in-progress.error-providerfault-cerebras-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic400BadRequestValidationFailed,
            "pipeline-error-anthropic-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic401Unauthorized,
            "pipeline-error-anthropic-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic403ModelAccessDenied,
            "pipeline-error-anthropic-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic429ExceededQuota,
            "pipeline-error-anthropic-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic500ServerError,
            "pipeline-error-anthropic-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropic503ServerOverloadedError,
            "pipeline-error-anthropic-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicLlmFailed,
            "pipeline-error-anthropic-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicLlmFailed,
            "call.in-progress.error-providerfault-anthropic-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropic400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anthropic-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropic401Unauthorized,
            "call.in-progress.error-vapifault-anthropic-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropic403ModelAccessDenied,
            "call.in-progress.error-vapifault-anthropic-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropic429ExceededQuota,
            "call.in-progress.error-vapifault-anthropic-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropic500ServerError,
            "call.in-progress.error-providerfault-anthropic-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropic503ServerOverloadedError,
            "call.in-progress.error-providerfault-anthropic-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock400BadRequestValidationFailed,
            "pipeline-error-anthropic-bedrock-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock401Unauthorized,
            "pipeline-error-anthropic-bedrock-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock403ModelAccessDenied,
            "pipeline-error-anthropic-bedrock-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock429ExceededQuota,
            "pipeline-error-anthropic-bedrock-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock500ServerError,
            "pipeline-error-anthropic-bedrock-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrock503ServerOverloadedError,
            "pipeline-error-anthropic-bedrock-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicBedrockLlmFailed,
            "pipeline-error-anthropic-bedrock-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicBedrockLlmFailed,
            "call.in-progress.error-providerfault-anthropic-bedrock-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicBedrock400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anthropic-bedrock-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicBedrock401Unauthorized,
            "call.in-progress.error-vapifault-anthropic-bedrock-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicBedrock403ModelAccessDenied,
            "call.in-progress.error-vapifault-anthropic-bedrock-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicBedrock429ExceededQuota,
            "call.in-progress.error-vapifault-anthropic-bedrock-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicBedrock500ServerError,
            "call.in-progress.error-providerfault-anthropic-bedrock-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicBedrock503ServerOverloadedError,
            "call.in-progress.error-providerfault-anthropic-bedrock-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex400BadRequestValidationFailed,
            "pipeline-error-anthropic-vertex-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex401Unauthorized,
            "pipeline-error-anthropic-vertex-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex403ModelAccessDenied,
            "pipeline-error-anthropic-vertex-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex429ExceededQuota,
            "pipeline-error-anthropic-vertex-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex500ServerError,
            "pipeline-error-anthropic-vertex-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertex503ServerOverloadedError,
            "pipeline-error-anthropic-vertex-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnthropicVertexLlmFailed,
            "pipeline-error-anthropic-vertex-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicVertexLlmFailed,
            "call.in-progress.error-providerfault-anthropic-vertex-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicVertex400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anthropic-vertex-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicVertex401Unauthorized,
            "call.in-progress.error-vapifault-anthropic-vertex-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicVertex403ModelAccessDenied,
            "call.in-progress.error-vapifault-anthropic-vertex-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnthropicVertex429ExceededQuota,
            "call.in-progress.error-vapifault-anthropic-vertex-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicVertex500ServerError,
            "call.in-progress.error-providerfault-anthropic-vertex-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnthropicVertex503ServerOverloadedError,
            "call.in-progress.error-providerfault-anthropic-vertex-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi400BadRequestValidationFailed,
            "pipeline-error-together-ai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi401Unauthorized,
            "pipeline-error-together-ai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi403ModelAccessDenied,
            "pipeline-error-together-ai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi429ExceededQuota,
            "pipeline-error-together-ai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi500ServerError,
            "pipeline-error-together-ai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAi503ServerOverloadedError,
            "pipeline-error-together-ai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorTogetherAiLlmFailed,
            "pipeline-error-together-ai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultTogetherAiLlmFailed,
            "call.in-progress.error-providerfault-together-ai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTogetherAi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-together-ai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTogetherAi401Unauthorized,
            "call.in-progress.error-vapifault-together-ai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTogetherAi403ModelAccessDenied,
            "call.in-progress.error-vapifault-together-ai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultTogetherAi429ExceededQuota,
            "call.in-progress.error-vapifault-together-ai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultTogetherAi500ServerError,
            "call.in-progress.error-providerfault-together-ai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultTogetherAi503ServerOverloadedError,
            "call.in-progress.error-providerfault-together-ai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale400BadRequestValidationFailed,
            "pipeline-error-anyscale-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale401Unauthorized,
            "pipeline-error-anyscale-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale403ModelAccessDenied,
            "pipeline-error-anyscale-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale429ExceededQuota,
            "pipeline-error-anyscale-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale500ServerError,
            "pipeline-error-anyscale-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscale503ServerOverloadedError,
            "pipeline-error-anyscale-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorAnyscaleLlmFailed,
            "pipeline-error-anyscale-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnyscaleLlmFailed,
            "call.in-progress.error-providerfault-anyscale-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnyscale400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-anyscale-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnyscale401Unauthorized,
            "call.in-progress.error-vapifault-anyscale-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnyscale403ModelAccessDenied,
            "call.in-progress.error-vapifault-anyscale-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultAnyscale429ExceededQuota,
            "call.in-progress.error-vapifault-anyscale-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnyscale500ServerError,
            "call.in-progress.error-providerfault-anyscale-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultAnyscale503ServerOverloadedError,
            "call.in-progress.error-providerfault-anyscale-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter400BadRequestValidationFailed,
            "pipeline-error-openrouter-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter401Unauthorized,
            "pipeline-error-openrouter-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter403ModelAccessDenied,
            "pipeline-error-openrouter-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter429ExceededQuota,
            "pipeline-error-openrouter-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter500ServerError,
            "pipeline-error-openrouter-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouter503ServerOverloadedError,
            "pipeline-error-openrouter-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorOpenrouterLlmFailed,
            "pipeline-error-openrouter-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenrouterLlmFailed,
            "call.in-progress.error-providerfault-openrouter-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenrouter400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-openrouter-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenrouter401Unauthorized,
            "call.in-progress.error-vapifault-openrouter-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenrouter403ModelAccessDenied,
            "call.in-progress.error-vapifault-openrouter-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultOpenrouter429ExceededQuota,
            "call.in-progress.error-vapifault-openrouter-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenrouter500ServerError,
            "call.in-progress.error-providerfault-openrouter-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOpenrouter503ServerOverloadedError,
            "call.in-progress.error-providerfault-openrouter-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi400BadRequestValidationFailed,
            "pipeline-error-perplexity-ai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi401Unauthorized,
            "pipeline-error-perplexity-ai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi403ModelAccessDenied,
            "pipeline-error-perplexity-ai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi429ExceededQuota,
            "pipeline-error-perplexity-ai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi500ServerError,
            "pipeline-error-perplexity-ai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAi503ServerOverloadedError,
            "pipeline-error-perplexity-ai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPerplexityAiLlmFailed,
            "pipeline-error-perplexity-ai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPerplexityAiLlmFailed,
            "call.in-progress.error-providerfault-perplexity-ai-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPerplexityAi400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-perplexity-ai-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPerplexityAi401Unauthorized,
            "call.in-progress.error-vapifault-perplexity-ai-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPerplexityAi403ModelAccessDenied,
            "call.in-progress.error-vapifault-perplexity-ai-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPerplexityAi429ExceededQuota,
            "call.in-progress.error-vapifault-perplexity-ai-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPerplexityAi500ServerError,
            "call.in-progress.error-providerfault-perplexity-ai-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPerplexityAi503ServerOverloadedError,
            "call.in-progress.error-providerfault-perplexity-ai-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra400BadRequestValidationFailed,
            "pipeline-error-deepinfra-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra401Unauthorized,
            "pipeline-error-deepinfra-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra403ModelAccessDenied,
            "pipeline-error-deepinfra-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra429ExceededQuota,
            "pipeline-error-deepinfra-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra500ServerError,
            "pipeline-error-deepinfra-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfra503ServerOverloadedError,
            "pipeline-error-deepinfra-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepinfraLlmFailed,
            "pipeline-error-deepinfra-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepinfraLlmFailed,
            "call.in-progress.error-providerfault-deepinfra-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepinfra400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-deepinfra-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepinfra401Unauthorized,
            "call.in-progress.error-vapifault-deepinfra-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepinfra403ModelAccessDenied,
            "call.in-progress.error-vapifault-deepinfra-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepinfra429ExceededQuota,
            "call.in-progress.error-vapifault-deepinfra-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepinfra500ServerError,
            "call.in-progress.error-providerfault-deepinfra-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepinfra503ServerOverloadedError,
            "call.in-progress.error-providerfault-deepinfra-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod400BadRequestValidationFailed,
            "pipeline-error-runpod-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod401Unauthorized,
            "pipeline-error-runpod-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod403ModelAccessDenied,
            "pipeline-error-runpod-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod429ExceededQuota,
            "pipeline-error-runpod-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod500ServerError,
            "pipeline-error-runpod-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpod503ServerOverloadedError,
            "pipeline-error-runpod-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorRunpodLlmFailed,
            "pipeline-error-runpod-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultRunpodLlmFailed,
            "call.in-progress.error-providerfault-runpod-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRunpod400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-runpod-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRunpod401Unauthorized,
            "call.in-progress.error-vapifault-runpod-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRunpod403ModelAccessDenied,
            "call.in-progress.error-vapifault-runpod-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultRunpod429ExceededQuota,
            "call.in-progress.error-vapifault-runpod-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultRunpod500ServerError,
            "call.in-progress.error-providerfault-runpod-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultRunpod503ServerOverloadedError,
            "call.in-progress.error-providerfault-runpod-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm400BadRequestValidationFailed,
            "pipeline-error-custom-llm-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm401Unauthorized,
            "pipeline-error-custom-llm-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm403ModelAccessDenied,
            "pipeline-error-custom-llm-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm429ExceededQuota,
            "pipeline-error-custom-llm-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm500ServerError,
            "pipeline-error-custom-llm-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlm503ServerOverloadedError,
            "pipeline-error-custom-llm-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomLlmLlmFailed,
            "pipeline-error-custom-llm-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCustomLlmLlmFailed,
            "call.in-progress.error-providerfault-custom-llm-llm-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomLlm400BadRequestValidationFailed,
            "call.in-progress.error-vapifault-custom-llm-400-bad-request-validation-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomLlm401Unauthorized,
            "call.in-progress.error-vapifault-custom-llm-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomLlm403ModelAccessDenied,
            "call.in-progress.error-vapifault-custom-llm-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomLlm429ExceededQuota,
            "call.in-progress.error-vapifault-custom-llm-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCustomLlm500ServerError,
            "call.in-progress.error-providerfault-custom-llm-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCustomLlm503ServerOverloadedError,
            "call.in-progress.error-providerfault-custom-llm-503-server-overloaded-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorPipelineWsModelConnectionFailed,
            "call.in-progress.error-pipeline-ws-model-connection-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomVoiceFailed,
            "pipeline-error-custom-voice-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaSocketHangUp,
            "pipeline-error-cartesia-socket-hang-up"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesiaRequestedPayment,
            "pipeline-error-cartesia-requested-payment"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesia500ServerError,
            "pipeline-error-cartesia-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesia502ServerError,
            "pipeline-error-cartesia-502-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesia503ServerError,
            "pipeline-error-cartesia-503-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCartesia522ServerError,
            "pipeline-error-cartesia-522-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaSocketHangUp,
            "call.in-progress.error-vapifault-cartesia-socket-hang-up"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCartesiaRequestedPayment,
            "call.in-progress.error-vapifault-cartesia-requested-payment"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCartesia500ServerError,
            "call.in-progress.error-providerfault-cartesia-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCartesia502ServerError,
            "call.in-progress.error-providerfault-cartesia-502-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCartesia503ServerError,
            "call.in-progress.error-providerfault-cartesia-503-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultCartesia522ServerError,
            "call.in-progress.error-providerfault-cartesia-522-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceNotFound,
            "pipeline-error-eleven-labs-voice-not-found"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsQuotaExceeded,
            "pipeline-error-eleven-labs-quota-exceeded"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsUnauthorizedAccess,
            "pipeline-error-eleven-labs-unauthorized-access"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsUnauthorizedToAccessModel,
            "pipeline-error-eleven-labs-unauthorized-to-access-model"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsProfessionalVoicesOnlyForCreatorPlus,
            "pipeline-error-eleven-labs-professional-voices-only-for-creator-plus"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedFreePlanAndRequestedUpgrade,
            "pipeline-error-eleven-labs-blocked-free-plan-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
            "pipeline-error-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
            "pipeline-error-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsSystemBusyAndRequestedUpgrade,
            "pipeline-error-eleven-labs-system-busy-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceNotFineTuned,
            "pipeline-error-eleven-labs-voice-not-fine-tuned"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsInvalidApiKey,
            "pipeline-error-eleven-labs-invalid-api-key"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsInvalidVoiceSamples,
            "pipeline-error-eleven-labs-invalid-voice-samples"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceDisabledByOwner,
            "pipeline-error-eleven-labs-voice-disabled-by-owner"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVapiVoiceDisabledByOwner,
            "pipeline-error-eleven-labs-vapi-voice-disabled-by-owner"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedAccountInProbation,
            "pipeline-error-eleven-labs-blocked-account-in-probation"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedContentAgainstTheirPolicy,
            "pipeline-error-eleven-labs-blocked-content-against-their-policy"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsMissingSamplesForVoiceClone,
            "pipeline-error-eleven-labs-missing-samples-for-voice-clone"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceNotFineTunedAndCannotBeUsed,
            "pipeline-error-eleven-labs-voice-not-fine-tuned-and-cannot-be-used"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsVoiceNotAllowedForFreeUsers,
            "pipeline-error-eleven-labs-voice-not-allowed-for-free-users"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsMaxCharacterLimitExceeded,
            "pipeline-error-eleven-labs-max-character-limit-exceeded"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
            "pipeline-error-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabsUnsupportedModel,
            "pipeline-error-eleven-labs-unsupported-model"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabs500ServerError,
            "pipeline-error-eleven-labs-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorElevenLabs503ServerError,
            "pipeline-error-eleven-labs-503-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFound,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-found"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsQuotaExceeded,
            "call.in-progress.error-vapifault-eleven-labs-quota-exceeded"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedAccess,
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-access"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsUnauthorizedToAccessModel,
            "call.in-progress.error-vapifault-eleven-labs-unauthorized-to-access-model"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsProfessionalVoicesOnlyForCreatorPlus,
            "call.in-progress.error-vapifault-eleven-labs-professional-voices-only-for-creator-plus"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedFreePlanAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-blocked-free-plan-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedUsingInstantVoiceCloneAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-blocked-using-instant-voice-clone-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsSystemBusyAndRequestedUpgrade,
            "call.in-progress.error-vapifault-eleven-labs-system-busy-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTuned,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsInvalidApiKey,
            "call.in-progress.error-vapifault-eleven-labs-invalid-api-key"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsInvalidVoiceSamples,
            "call.in-progress.error-vapifault-eleven-labs-invalid-voice-samples"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceDisabledByOwner,
            "call.in-progress.error-vapifault-eleven-labs-voice-disabled-by-owner"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedAccountInProbation,
            "call.in-progress.error-vapifault-eleven-labs-blocked-account-in-probation"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedContentAgainstTheirPolicy,
            "call.in-progress.error-vapifault-eleven-labs-blocked-content-against-their-policy"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsMissingSamplesForVoiceClone,
            "call.in-progress.error-vapifault-eleven-labs-missing-samples-for-voice-clone"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotFineTunedAndCannotBeUsed,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-fine-tuned-and-cannot-be-used"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsVoiceNotAllowedForFreeUsers,
            "call.in-progress.error-vapifault-eleven-labs-voice-not-allowed-for-free-users"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsMaxCharacterLimitExceeded,
            "call.in-progress.error-vapifault-eleven-labs-max-character-limit-exceeded"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsBlockedVoicePotentiallyAgainstTermsOfServiceAndAwaitingVerification,
            "call.in-progress.error-vapifault-eleven-labs-blocked-voice-potentially-against-terms-of-service-and-awaiting-verification"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultElevenLabsUnsupportedModel,
            "call.in-progress.error-vapifault-eleven-labs-unsupported-model"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabsSystemBusyAndRequestedUpgrade,
            "call.in-progress.error-providerfault-eleven-labs-system-busy-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabsBlockedConcurrentRequestsAndRequestedUpgrade,
            "call.in-progress.error-providerfault-eleven-labs-blocked-concurrent-requests-and-requested-upgrade"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabsVoiceDisabledByOwner,
            "call.in-progress.error-providerfault-eleven-labs-voice-disabled-by-owner"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabsVapiVoiceDisabledByOwner,
            "call.in-progress.error-providerfault-eleven-labs-vapi-voice-disabled-by-owner"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabs500ServerError,
            "call.in-progress.error-providerfault-eleven-labs-500-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultElevenLabs503ServerError,
            "call.in-progress.error-providerfault-eleven-labs-503-server-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtRequestTimedOut,
            "pipeline-error-playht-request-timed-out"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtInvalidVoice,
            "pipeline-error-playht-invalid-voice"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtUnexpectedError,
            "pipeline-error-playht-unexpected-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtOutOfCredits,
            "pipeline-error-playht-out-of-credits"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtInvalidEmotion,
            "pipeline-error-playht-invalid-emotion"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayhtVoiceMustBeAValidVoiceManifestUri,
            "pipeline-error-playht-voice-must-be-a-valid-voice-manifest-uri"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht401Unauthorized,
            "pipeline-error-playht-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht403ForbiddenOutOfCharacters,
            "pipeline-error-playht-403-forbidden-out-of-characters"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht403ForbiddenApiAccessNotAvailable,
            "pipeline-error-playht-403-forbidden-api-access-not-available"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht429ExceededQuota,
            "pipeline-error-playht-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht502GatewayError,
            "pipeline-error-playht-502-gateway-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorPlayht504GatewayError,
            "pipeline-error-playht-504-gateway-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtRequestTimedOut,
            "call.in-progress.error-vapifault-playht-request-timed-out"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtInvalidVoice,
            "call.in-progress.error-vapifault-playht-invalid-voice"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtUnexpectedError,
            "call.in-progress.error-vapifault-playht-unexpected-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtOutOfCredits,
            "call.in-progress.error-vapifault-playht-out-of-credits"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtInvalidEmotion,
            "call.in-progress.error-vapifault-playht-invalid-emotion"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayhtVoiceMustBeAValidVoiceManifestUri,
            "call.in-progress.error-vapifault-playht-voice-must-be-a-valid-voice-manifest-uri"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayht401Unauthorized,
            "call.in-progress.error-vapifault-playht-401-unauthorized"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayht403ForbiddenOutOfCharacters,
            "call.in-progress.error-vapifault-playht-403-forbidden-out-of-characters"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayht403ForbiddenApiAccessNotAvailable,
            "call.in-progress.error-vapifault-playht-403-forbidden-api-access-not-available"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultPlayht429ExceededQuota,
            "call.in-progress.error-vapifault-playht-429-exceeded-quota"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPlayht502GatewayError,
            "call.in-progress.error-providerfault-playht-502-gateway-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultPlayht504GatewayError,
            "call.in-progress.error-providerfault-playht-504-gateway-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorCustomTranscriberFailed,
            "pipeline-error-custom-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultCustomTranscriberFailed,
            "call.in-progress.error-vapifault-custom-transcriber-failed"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning400NoSuchModelLanguageTierCombination,
            "pipeline-error-deepgram-returning-400-no-such-model-language-tier-combination"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning401InvalidCredentials,
            "pipeline-error-deepgram-returning-401-invalid-credentials"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning403ModelAccessDenied,
            "pipeline-error-deepgram-returning-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning404NotFound,
            "pipeline-error-deepgram-returning-404-not-found"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning500InvalidJson,
            "pipeline-error-deepgram-returning-500-invalid-json"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning502NetworkError,
            "pipeline-error-deepgram-returning-502-network-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturning502BadGatewayEhostunreach,
            "pipeline-error-deepgram-returning-502-bad-gateway-ehostunreach"
        },
        {
            ClientMessageStatusUpdateEndedReason.PipelineErrorDeepgramReturningEconnreset,
            "pipeline-error-deepgram-returning-econnreset"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramReturning400NoSuchModelLanguageTierCombination,
            "call.in-progress.error-vapifault-deepgram-returning-400-no-such-model-language-tier-combination"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramReturning401InvalidCredentials,
            "call.in-progress.error-vapifault-deepgram-returning-401-invalid-credentials"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramReturning404NotFound,
            "call.in-progress.error-vapifault-deepgram-returning-404-not-found"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorVapifaultDeepgramReturning403ModelAccessDenied,
            "call.in-progress.error-vapifault-deepgram-returning-403-model-access-denied"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepgramReturning500InvalidJson,
            "call.in-progress.error-providerfault-deepgram-returning-500-invalid-json"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepgramReturning502NetworkError,
            "call.in-progress.error-providerfault-deepgram-returning-502-network-error"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultDeepgramReturning502BadGatewayEhostunreach,
            "call.in-progress.error-providerfault-deepgram-returning-502-bad-gateway-ehostunreach"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorWarmTransferMaxDuration,
            "call.in-progress.error-warm-transfer-max-duration"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorWarmTransferAssistantCancelled,
            "call.in-progress.error-warm-transfer-assistant-cancelled"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorWarmTransferSilenceTimeout,
            "call.in-progress.error-warm-transfer-silence-timeout"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorWarmTransferMicrophoneTimeout,
            "call.in-progress.error-warm-transfer-microphone-timeout"
        },
        { ClientMessageStatusUpdateEndedReason.AssistantEndedCall, "assistant-ended-call" },
        {
            ClientMessageStatusUpdateEndedReason.AssistantSaidEndCallPhrase,
            "assistant-said-end-call-phrase"
        },
        {
            ClientMessageStatusUpdateEndedReason.AssistantEndedCallWithHangupTask,
            "assistant-ended-call-with-hangup-task"
        },
        {
            ClientMessageStatusUpdateEndedReason.AssistantEndedCallAfterMessageSpoken,
            "assistant-ended-call-after-message-spoken"
        },
        { ClientMessageStatusUpdateEndedReason.AssistantForwardedCall, "assistant-forwarded-call" },
        { ClientMessageStatusUpdateEndedReason.AssistantJoinTimedOut, "assistant-join-timed-out" },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorAssistantDidNotReceiveCustomerAudio,
            "call.in-progress.error-assistant-did-not-receive-customer-audio"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorTransferFailed,
            "call.in-progress.error-transfer-failed"
        },
        { ClientMessageStatusUpdateEndedReason.CustomerBusy, "customer-busy" },
        { ClientMessageStatusUpdateEndedReason.CustomerEndedCall, "customer-ended-call" },
        {
            ClientMessageStatusUpdateEndedReason.CustomerEndedCallBeforeWarmTransfer,
            "customer-ended-call-before-warm-transfer"
        },
        {
            ClientMessageStatusUpdateEndedReason.CustomerEndedCallAfterWarmTransferAttempt,
            "customer-ended-call-after-warm-transfer-attempt"
        },
        {
            ClientMessageStatusUpdateEndedReason.CustomerEndedCallDuringTransfer,
            "customer-ended-call-during-transfer"
        },
        { ClientMessageStatusUpdateEndedReason.CustomerDidNotAnswer, "customer-did-not-answer" },
        {
            ClientMessageStatusUpdateEndedReason.CustomerDidNotGiveMicrophonePermission,
            "customer-did-not-give-microphone-permission"
        },
        { ClientMessageStatusUpdateEndedReason.ExceededMaxDuration, "exceeded-max-duration" },
        { ClientMessageStatusUpdateEndedReason.ManuallyCanceled, "manually-canceled" },
        {
            ClientMessageStatusUpdateEndedReason.PhoneCallProviderClosedWebsocket,
            "phone-call-provider-closed-websocket"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallForwardingOperatorBusy,
            "call.forwarding.operator-busy"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallForwardingNoAnswer,
            "call.forwarding.no-answer"
        },
        { ClientMessageStatusUpdateEndedReason.SilenceTimedOut, "silence-timed-out" },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip403Forbidden,
            "call.in-progress.error-providerfault-outbound-sip-403-forbidden"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip407ProxyAuthenticationRequired,
            "call.in-progress.error-providerfault-outbound-sip-407-proxy-authentication-required"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip408RequestTimeout,
            "call.in-progress.error-providerfault-outbound-sip-408-request-timeout"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallInProgressErrorProviderfaultOutboundSip480TemporarilyUnavailable,
            "call.in-progress.error-providerfault-outbound-sip-480-temporarily-unavailable"
        },
        {
            ClientMessageStatusUpdateEndedReason.SipOutboundUnallocatedNumber,
            "sip-outbound-unallocated-number"
        },
        {
            ClientMessageStatusUpdateEndedReason.SipOutboundCarrierReleasedCall,
            "sip-outbound-carrier-released-call"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallRingingHookExecutedSay,
            "call.ringing.hook-executed-say"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallRingingHookExecutedTransfer,
            "call.ringing.hook-executed-transfer"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallEndingHookExecutedSay,
            "call.ending.hook-executed-say"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallEndingHookExecutedTransfer,
            "call.ending.hook-executed-transfer"
        },
        {
            ClientMessageStatusUpdateEndedReason.CallRingingSipInboundCallerHungupBeforeCallConnect,
            "call.ringing.sip-inbound-caller-hungup-before-call-connect"
        },
        {
            ClientMessageStatusUpdateEndedReason.TwilioFailedToConnectCall,
            "twilio-failed-to-connect-call"
        },
        {
            ClientMessageStatusUpdateEndedReason.TwilioReportedCustomerMisdialed,
            "twilio-reported-customer-misdialed"
        },
        { ClientMessageStatusUpdateEndedReason.VonageRejected, "vonage-rejected" },
        { ClientMessageStatusUpdateEndedReason.Voicemail, "voicemail" },
        { ClientMessageStatusUpdateEndedReason.CallDeleted, "call-deleted" },
    };

    public override ClientMessageStatusUpdateEndedReason Read(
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
        ClientMessageStatusUpdateEndedReason value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ClientMessageStatusUpdateEndedReason ReadAsPropertyName(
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
        ClientMessageStatusUpdateEndedReason value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
