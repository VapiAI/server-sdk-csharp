using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(SkillConflictResponseDtoErrorSerializer))]
public enum SkillConflictResponseDtoError
{
    [EnumMember(Value = "skill_name_conflict")]
    SkillNameConflict,

    [EnumMember(Value = "skill_write_conflict")]
    SkillWriteConflict,

    [EnumMember(Value = "version_pinned")]
    VersionPinned,

    [EnumMember(Value = "skill_in_use")]
    SkillInUse,
}

internal class SkillConflictResponseDtoErrorSerializer
    : global::System.Text.Json.Serialization.JsonConverter<SkillConflictResponseDtoError>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        SkillConflictResponseDtoError
    > _stringToEnum = new()
    {
        { "skill_name_conflict", SkillConflictResponseDtoError.SkillNameConflict },
        { "skill_write_conflict", SkillConflictResponseDtoError.SkillWriteConflict },
        { "version_pinned", SkillConflictResponseDtoError.VersionPinned },
        { "skill_in_use", SkillConflictResponseDtoError.SkillInUse },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        SkillConflictResponseDtoError,
        string
    > _enumToString = new()
    {
        { SkillConflictResponseDtoError.SkillNameConflict, "skill_name_conflict" },
        { SkillConflictResponseDtoError.SkillWriteConflict, "skill_write_conflict" },
        { SkillConflictResponseDtoError.VersionPinned, "version_pinned" },
        { SkillConflictResponseDtoError.SkillInUse, "skill_in_use" },
    };

    public override SkillConflictResponseDtoError Read(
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
        SkillConflictResponseDtoError value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override SkillConflictResponseDtoError ReadAsPropertyName(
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
        SkillConflictResponseDtoError value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
