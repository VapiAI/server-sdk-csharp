using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(XaiVoiceVoiceIdZeroSerializer))]
public enum XaiVoiceVoiceIdZero
{
    [EnumMember(Value = "eve")]
    Eve,

    [EnumMember(Value = "ara")]
    Ara,

    [EnumMember(Value = "rex")]
    Rex,

    [EnumMember(Value = "sal")]
    Sal,

    [EnumMember(Value = "leo")]
    Leo,
}

internal class XaiVoiceVoiceIdZeroSerializer
    : global::System.Text.Json.Serialization.JsonConverter<XaiVoiceVoiceIdZero>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        XaiVoiceVoiceIdZero
    > _stringToEnum = new()
    {
        { "eve", XaiVoiceVoiceIdZero.Eve },
        { "ara", XaiVoiceVoiceIdZero.Ara },
        { "rex", XaiVoiceVoiceIdZero.Rex },
        { "sal", XaiVoiceVoiceIdZero.Sal },
        { "leo", XaiVoiceVoiceIdZero.Leo },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        XaiVoiceVoiceIdZero,
        string
    > _enumToString = new()
    {
        { XaiVoiceVoiceIdZero.Eve, "eve" },
        { XaiVoiceVoiceIdZero.Ara, "ara" },
        { XaiVoiceVoiceIdZero.Rex, "rex" },
        { XaiVoiceVoiceIdZero.Sal, "sal" },
        { XaiVoiceVoiceIdZero.Leo, "leo" },
    };

    public override XaiVoiceVoiceIdZero Read(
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
        XaiVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override XaiVoiceVoiceIdZero ReadAsPropertyName(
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
        XaiVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
