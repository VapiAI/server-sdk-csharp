using global::System.Text.Json;
using global::System.Text.Json.Serialization;
using Vapi.Net.Core;

namespace Vapi.Net;

/// <summary>
/// An assistant-authored entry in the call message history, including content, timing, source, and duration.
/// </summary>
[Serializable]
public record BotMessage : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Largest individual gap in merged playback. Null means timing was incomplete.
    /// </summary>
    [JsonPropertyName("botPause")]
    public BotSpeechPause? BotPause { get; set; }

    /// <summary>
    /// Elapsed FullDuplex span in milliseconds, including pauses. May differ from speech duration.
    /// </summary>
    [JsonPropertyName("durationMs")]
    public double? DurationMs { get; set; }

    /// <summary>
    /// The role of the bot in the conversation.
    /// </summary>
    [JsonPropertyName("role")]
    public required string Role { get; set; }

    /// <summary>
    /// The message content from the bot.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; set; }

    /// <summary>
    /// The assistant was interrupted. Some of this text may not have been played.
    /// </summary>
    [JsonPropertyName("interrupted")]
    public bool? Interrupted { get; set; }

    /// <summary>
    /// The timestamp when the message was sent.
    /// </summary>
    [JsonPropertyName("time")]
    public required double Time { get; set; }

    /// <summary>
    /// The timestamp when the message ended.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required double EndTime { get; set; }

    /// <summary>
    /// The number of seconds from the start of the conversation.
    /// </summary>
    [JsonPropertyName("secondsFromStart")]
    public required double SecondsFromStart { get; set; }

    /// <summary>
    /// The source of the message.
    /// </summary>
    [JsonPropertyName("source")]
    public string? Source { get; set; }

    /// <summary>
    /// The duration of the message in seconds.
    /// </summary>
    [JsonPropertyName("duration")]
    public double? Duration { get; set; }

    /// <summary>
    /// The name of the assistant that produced this message. In a squad or
    /// handoff call this is the specific sub-agent active when the message was
    /// spoken, letting the transcript label each message by speaker.
    /// </summary>
    [JsonPropertyName("assistantName")]
    public string? AssistantName { get; set; }

    /// <summary>
    /// The ID of the assistant that produced this message. Stable reference for
    /// the assistant named in `assistantName`.
    /// </summary>
    [JsonPropertyName("assistantId")]
    public string? AssistantId { get; set; }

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
