using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(FallbackSesameVoiceVoiceIdZeroSerializer))]
public enum FallbackSesameVoiceVoiceIdZero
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

internal class FallbackSesameVoiceVoiceIdZeroSerializer
    : global::System.Text.Json.Serialization.JsonConverter<FallbackSesameVoiceVoiceIdZero>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        FallbackSesameVoiceVoiceIdZero
    > _stringToEnum = new()
    {
        { "Elliot", FallbackSesameVoiceVoiceIdZero.Elliot },
        { "Cole", FallbackSesameVoiceVoiceIdZero.Cole },
        { "Hana", FallbackSesameVoiceVoiceIdZero.Hana },
        { "Harry", FallbackSesameVoiceVoiceIdZero.Harry },
        { "Lily", FallbackSesameVoiceVoiceIdZero.Lily },
        { "Neha", FallbackSesameVoiceVoiceIdZero.Neha },
        { "Paige", FallbackSesameVoiceVoiceIdZero.Paige },
        { "Rohan", FallbackSesameVoiceVoiceIdZero.Rohan },
        { "Savannah", FallbackSesameVoiceVoiceIdZero.Savannah },
        { "Spencer", FallbackSesameVoiceVoiceIdZero.Spencer },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        FallbackSesameVoiceVoiceIdZero,
        string
    > _enumToString = new()
    {
        { FallbackSesameVoiceVoiceIdZero.Elliot, "Elliot" },
        { FallbackSesameVoiceVoiceIdZero.Cole, "Cole" },
        { FallbackSesameVoiceVoiceIdZero.Hana, "Hana" },
        { FallbackSesameVoiceVoiceIdZero.Harry, "Harry" },
        { FallbackSesameVoiceVoiceIdZero.Lily, "Lily" },
        { FallbackSesameVoiceVoiceIdZero.Neha, "Neha" },
        { FallbackSesameVoiceVoiceIdZero.Paige, "Paige" },
        { FallbackSesameVoiceVoiceIdZero.Rohan, "Rohan" },
        { FallbackSesameVoiceVoiceIdZero.Savannah, "Savannah" },
        { FallbackSesameVoiceVoiceIdZero.Spencer, "Spencer" },
    };

    public override FallbackSesameVoiceVoiceIdZero Read(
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
        FallbackSesameVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override FallbackSesameVoiceVoiceIdZero ReadAsPropertyName(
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
        FallbackSesameVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
