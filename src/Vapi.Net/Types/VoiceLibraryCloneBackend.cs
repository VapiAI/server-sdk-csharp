using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(VoiceLibraryCloneBackendSerializer))]
public enum VoiceLibraryCloneBackend
{
    [EnumMember(Value = "xai")]
    Xai,

    [EnumMember(Value = "openai-prompt")]
    OpenaiPrompt,
}

internal class VoiceLibraryCloneBackendSerializer
    : global::System.Text.Json.Serialization.JsonConverter<VoiceLibraryCloneBackend>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        VoiceLibraryCloneBackend
    > _stringToEnum = new()
    {
        { "xai", VoiceLibraryCloneBackend.Xai },
        { "openai-prompt", VoiceLibraryCloneBackend.OpenaiPrompt },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        VoiceLibraryCloneBackend,
        string
    > _enumToString = new()
    {
        { VoiceLibraryCloneBackend.Xai, "xai" },
        { VoiceLibraryCloneBackend.OpenaiPrompt, "openai-prompt" },
    };

    public override VoiceLibraryCloneBackend Read(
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
        VoiceLibraryCloneBackend value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override VoiceLibraryCloneBackend ReadAsPropertyName(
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
        VoiceLibraryCloneBackend value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
