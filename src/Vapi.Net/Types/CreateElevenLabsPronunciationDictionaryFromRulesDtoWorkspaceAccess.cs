using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(
    typeof(CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccessSerializer)
)]
public enum CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess
{
    [EnumMember(Value = "admin")]
    Admin,

    [EnumMember(Value = "editor")]
    Editor,

    [EnumMember(Value = "viewer")]
    Viewer,
}

internal class CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccessSerializer
    : global::System.Text.Json.Serialization.JsonConverter<CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess
    > _stringToEnum = new()
    {
        { "admin", CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess.Admin },
        { "editor", CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess.Editor },
        { "viewer", CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess.Viewer },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess,
        string
    > _enumToString = new()
    {
        { CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess.Admin, "admin" },
        { CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess.Editor, "editor" },
        { CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess.Viewer, "viewer" },
    };

    public override CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess Read(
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
        CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess ReadAsPropertyName(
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
        CreateElevenLabsPronunciationDictionaryFromRulesDtoWorkspaceAccess value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
