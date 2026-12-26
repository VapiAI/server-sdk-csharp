using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(SesameVoiceVoiceIdZeroSerializer))]
public enum SesameVoiceVoiceIdZero
{
    [EnumMember(Value = "Elliot")]
    Elliot,

    [EnumMember(Value = "Cole")]
    Cole,

    [EnumMember(Value = "Hana")]
    Hana,

    [EnumMember(Value = "Harry")]
    Harry,

    [EnumMember(Value = "Lily")]
    Lily,

    [EnumMember(Value = "Neha")]
    Neha,

    [EnumMember(Value = "Paige")]
    Paige,

    [EnumMember(Value = "Rohan")]
    Rohan,

    [EnumMember(Value = "Savannah")]
    Savannah,

    [EnumMember(Value = "Spencer")]
    Spencer,
}

internal class SesameVoiceVoiceIdZeroSerializer
    : global::System.Text.Json.Serialization.JsonConverter<SesameVoiceVoiceIdZero>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        SesameVoiceVoiceIdZero
    > _stringToEnum = new()
    {
        { "Elliot", SesameVoiceVoiceIdZero.Elliot },
        { "Cole", SesameVoiceVoiceIdZero.Cole },
        { "Hana", SesameVoiceVoiceIdZero.Hana },
        { "Harry", SesameVoiceVoiceIdZero.Harry },
        { "Lily", SesameVoiceVoiceIdZero.Lily },
        { "Neha", SesameVoiceVoiceIdZero.Neha },
        { "Paige", SesameVoiceVoiceIdZero.Paige },
        { "Rohan", SesameVoiceVoiceIdZero.Rohan },
        { "Savannah", SesameVoiceVoiceIdZero.Savannah },
        { "Spencer", SesameVoiceVoiceIdZero.Spencer },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        SesameVoiceVoiceIdZero,
        string
    > _enumToString = new()
    {
        { SesameVoiceVoiceIdZero.Elliot, "Elliot" },
        { SesameVoiceVoiceIdZero.Cole, "Cole" },
        { SesameVoiceVoiceIdZero.Hana, "Hana" },
        { SesameVoiceVoiceIdZero.Harry, "Harry" },
        { SesameVoiceVoiceIdZero.Lily, "Lily" },
        { SesameVoiceVoiceIdZero.Neha, "Neha" },
        { SesameVoiceVoiceIdZero.Paige, "Paige" },
        { SesameVoiceVoiceIdZero.Rohan, "Rohan" },
        { SesameVoiceVoiceIdZero.Savannah, "Savannah" },
        { SesameVoiceVoiceIdZero.Spencer, "Spencer" },
    };

    public override SesameVoiceVoiceIdZero Read(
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
        SesameVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override SesameVoiceVoiceIdZero ReadAsPropertyName(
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
        SesameVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
