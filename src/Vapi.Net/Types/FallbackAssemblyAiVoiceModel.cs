using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(FallbackAssemblyAiVoiceModelSerializer))]
public enum FallbackAssemblyAiVoiceModel
{
    [EnumMember(Value = "assemblyai-tts-1-1")]
    AssemblyaiTts11,

    [EnumMember(Value = "assemblyai-tts-1")]
    AssemblyaiTts1,
}

internal class FallbackAssemblyAiVoiceModelSerializer
    : global::System.Text.Json.Serialization.JsonConverter<FallbackAssemblyAiVoiceModel>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        FallbackAssemblyAiVoiceModel
    > _stringToEnum = new()
    {
        { "assemblyai-tts-1-1", FallbackAssemblyAiVoiceModel.AssemblyaiTts11 },
        { "assemblyai-tts-1", FallbackAssemblyAiVoiceModel.AssemblyaiTts1 },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        FallbackAssemblyAiVoiceModel,
        string
    > _enumToString = new()
    {
        { FallbackAssemblyAiVoiceModel.AssemblyaiTts11, "assemblyai-tts-1-1" },
        { FallbackAssemblyAiVoiceModel.AssemblyaiTts1, "assemblyai-tts-1" },
    };

    public override FallbackAssemblyAiVoiceModel Read(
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
        FallbackAssemblyAiVoiceModel value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override FallbackAssemblyAiVoiceModel ReadAsPropertyName(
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
        FallbackAssemblyAiVoiceModel value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
