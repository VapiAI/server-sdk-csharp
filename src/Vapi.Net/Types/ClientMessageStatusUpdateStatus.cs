using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ClientMessageStatusUpdateStatusSerializer))]
public enum ClientMessageStatusUpdateStatus
{
    [EnumMember(Value = "scheduled")]
    Scheduled,

    [EnumMember(Value = "queued")]
    Queued,

    [EnumMember(Value = "ringing")]
    Ringing,

    [EnumMember(Value = "in-progress")]
    InProgress,

    [EnumMember(Value = "forwarding")]
    Forwarding,

    [EnumMember(Value = "ended")]
    Ended,

    [EnumMember(Value = "not-found")]
    NotFound,

    [EnumMember(Value = "deletion-failed")]
    DeletionFailed,
}

internal class ClientMessageStatusUpdateStatusSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ClientMessageStatusUpdateStatus>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ClientMessageStatusUpdateStatus
    > _stringToEnum = new()
    {
        { "scheduled", ClientMessageStatusUpdateStatus.Scheduled },
        { "queued", ClientMessageStatusUpdateStatus.Queued },
        { "ringing", ClientMessageStatusUpdateStatus.Ringing },
        { "in-progress", ClientMessageStatusUpdateStatus.InProgress },
        { "forwarding", ClientMessageStatusUpdateStatus.Forwarding },
        { "ended", ClientMessageStatusUpdateStatus.Ended },
        { "not-found", ClientMessageStatusUpdateStatus.NotFound },
        { "deletion-failed", ClientMessageStatusUpdateStatus.DeletionFailed },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ClientMessageStatusUpdateStatus,
        string
    > _enumToString = new()
    {
        { ClientMessageStatusUpdateStatus.Scheduled, "scheduled" },
        { ClientMessageStatusUpdateStatus.Queued, "queued" },
        { ClientMessageStatusUpdateStatus.Ringing, "ringing" },
        { ClientMessageStatusUpdateStatus.InProgress, "in-progress" },
        { ClientMessageStatusUpdateStatus.Forwarding, "forwarding" },
        { ClientMessageStatusUpdateStatus.Ended, "ended" },
        { ClientMessageStatusUpdateStatus.NotFound, "not-found" },
        { ClientMessageStatusUpdateStatus.DeletionFailed, "deletion-failed" },
    };

    public override ClientMessageStatusUpdateStatus Read(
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
        ClientMessageStatusUpdateStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ClientMessageStatusUpdateStatus ReadAsPropertyName(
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
        ClientMessageStatusUpdateStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
