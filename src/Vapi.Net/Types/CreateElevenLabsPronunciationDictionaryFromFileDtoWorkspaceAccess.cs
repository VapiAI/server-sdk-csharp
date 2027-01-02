using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccessSerializer))]
public enum CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess
{
    [EnumMember(Value = "admin")]
    Admin,

    [EnumMember(Value = "editor")]
    Editor,

    [EnumMember(Value = "viewer")]
    Viewer,
}

internal class CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccessSerializer
    : global::System.Text.Json.Serialization.JsonConverter<CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess
    > _stringToEnum = new()
    {
        { "admin", CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess.Admin },
        { "editor", CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess.Editor },
        { "viewer", CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess.Viewer },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess,
        string
    > _enumToString = new()
    {
        { CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess.Admin, "admin" },
        { CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess.Editor, "editor" },
        { CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess.Viewer, "viewer" },
    };

    public override CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess Read(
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
        CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess ReadAsPropertyName(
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
        CreateElevenLabsPronunciationDictionaryFromFileDtoWorkspaceAccess value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
