using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(FallbackXaiVoiceVoiceIdZeroSerializer))]
public enum FallbackXaiVoiceVoiceIdZero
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

internal class FallbackXaiVoiceVoiceIdZeroSerializer
    : global::System.Text.Json.Serialization.JsonConverter<FallbackXaiVoiceVoiceIdZero>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        FallbackXaiVoiceVoiceIdZero
    > _stringToEnum = new()
    {
        { "eve", FallbackXaiVoiceVoiceIdZero.Eve },
        { "ara", FallbackXaiVoiceVoiceIdZero.Ara },
        { "rex", FallbackXaiVoiceVoiceIdZero.Rex },
        { "sal", FallbackXaiVoiceVoiceIdZero.Sal },
        { "leo", FallbackXaiVoiceVoiceIdZero.Leo },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        FallbackXaiVoiceVoiceIdZero,
        string
    > _enumToString = new()
    {
        { FallbackXaiVoiceVoiceIdZero.Eve, "eve" },
        { FallbackXaiVoiceVoiceIdZero.Ara, "ara" },
        { FallbackXaiVoiceVoiceIdZero.Rex, "rex" },
        { FallbackXaiVoiceVoiceIdZero.Sal, "sal" },
        { FallbackXaiVoiceVoiceIdZero.Leo, "leo" },
    };

    public override FallbackXaiVoiceVoiceIdZero Read(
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
        FallbackXaiVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override FallbackXaiVoiceVoiceIdZero ReadAsPropertyName(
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
        FallbackXaiVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
