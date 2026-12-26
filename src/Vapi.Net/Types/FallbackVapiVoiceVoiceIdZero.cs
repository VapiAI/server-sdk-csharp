using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(FallbackVapiVoiceVoiceIdZeroSerializer))]
public enum FallbackVapiVoiceVoiceIdZero
{
    [EnumMember(Value = "Clara")]
    Clara,

    [EnumMember(Value = "Godfrey")]
    Godfrey,

    [EnumMember(Value = "Elliot")]
    Elliot,

    [EnumMember(Value = "Savannah")]
    Savannah,

    [EnumMember(Value = "Nico")]
    Nico,

    [EnumMember(Value = "Kai")]
    Kai,

    [EnumMember(Value = "Emma")]
    Emma,

    [EnumMember(Value = "Sagar")]
    Sagar,

    [EnumMember(Value = "Neil")]
    Neil,

    [EnumMember(Value = "Layla")]
    Layla,

    [EnumMember(Value = "Sid")]
    Sid,

    [EnumMember(Value = "Gustavo")]
    Gustavo,

    [EnumMember(Value = "Kylie")]
    Kylie,

    [EnumMember(Value = "Rohan")]
    Rohan,

    [EnumMember(Value = "Lily")]
    Lily,

    [EnumMember(Value = "Hana")]
    Hana,

    [EnumMember(Value = "Neha")]
    Neha,

    [EnumMember(Value = "Cole")]
    Cole,

    [EnumMember(Value = "Harry")]
    Harry,

    [EnumMember(Value = "Paige")]
    Paige,

    [EnumMember(Value = "Spencer")]
    Spencer,

    [EnumMember(Value = "Naina")]
    Naina,

    [EnumMember(Value = "Leah")]
    Leah,

    [EnumMember(Value = "Tara")]
    Tara,

    [EnumMember(Value = "Jess")]
    Jess,

    [EnumMember(Value = "Leo")]
    Leo,

    [EnumMember(Value = "Dan")]
    Dan,

    [EnumMember(Value = "Mia")]
    Mia,

    [EnumMember(Value = "Zac")]
    Zac,

    [EnumMember(Value = "Zoe")]
    Zoe,
}

internal class FallbackVapiVoiceVoiceIdZeroSerializer
    : global::System.Text.Json.Serialization.JsonConverter<FallbackVapiVoiceVoiceIdZero>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        FallbackVapiVoiceVoiceIdZero
    > _stringToEnum = new()
    {
        { "Clara", FallbackVapiVoiceVoiceIdZero.Clara },
        { "Godfrey", FallbackVapiVoiceVoiceIdZero.Godfrey },
        { "Elliot", FallbackVapiVoiceVoiceIdZero.Elliot },
        { "Savannah", FallbackVapiVoiceVoiceIdZero.Savannah },
        { "Nico", FallbackVapiVoiceVoiceIdZero.Nico },
        { "Kai", FallbackVapiVoiceVoiceIdZero.Kai },
        { "Emma", FallbackVapiVoiceVoiceIdZero.Emma },
        { "Sagar", FallbackVapiVoiceVoiceIdZero.Sagar },
        { "Neil", FallbackVapiVoiceVoiceIdZero.Neil },
        { "Layla", FallbackVapiVoiceVoiceIdZero.Layla },
        { "Sid", FallbackVapiVoiceVoiceIdZero.Sid },
        { "Gustavo", FallbackVapiVoiceVoiceIdZero.Gustavo },
        { "Kylie", FallbackVapiVoiceVoiceIdZero.Kylie },
        { "Rohan", FallbackVapiVoiceVoiceIdZero.Rohan },
        { "Lily", FallbackVapiVoiceVoiceIdZero.Lily },
        { "Hana", FallbackVapiVoiceVoiceIdZero.Hana },
        { "Neha", FallbackVapiVoiceVoiceIdZero.Neha },
        { "Cole", FallbackVapiVoiceVoiceIdZero.Cole },
        { "Harry", FallbackVapiVoiceVoiceIdZero.Harry },
        { "Paige", FallbackVapiVoiceVoiceIdZero.Paige },
        { "Spencer", FallbackVapiVoiceVoiceIdZero.Spencer },
        { "Naina", FallbackVapiVoiceVoiceIdZero.Naina },
        { "Leah", FallbackVapiVoiceVoiceIdZero.Leah },
        { "Tara", FallbackVapiVoiceVoiceIdZero.Tara },
        { "Jess", FallbackVapiVoiceVoiceIdZero.Jess },
        { "Leo", FallbackVapiVoiceVoiceIdZero.Leo },
        { "Dan", FallbackVapiVoiceVoiceIdZero.Dan },
        { "Mia", FallbackVapiVoiceVoiceIdZero.Mia },
        { "Zac", FallbackVapiVoiceVoiceIdZero.Zac },
        { "Zoe", FallbackVapiVoiceVoiceIdZero.Zoe },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        FallbackVapiVoiceVoiceIdZero,
        string
    > _enumToString = new()
    {
        { FallbackVapiVoiceVoiceIdZero.Clara, "Clara" },
        { FallbackVapiVoiceVoiceIdZero.Godfrey, "Godfrey" },
        { FallbackVapiVoiceVoiceIdZero.Elliot, "Elliot" },
        { FallbackVapiVoiceVoiceIdZero.Savannah, "Savannah" },
        { FallbackVapiVoiceVoiceIdZero.Nico, "Nico" },
        { FallbackVapiVoiceVoiceIdZero.Kai, "Kai" },
        { FallbackVapiVoiceVoiceIdZero.Emma, "Emma" },
        { FallbackVapiVoiceVoiceIdZero.Sagar, "Sagar" },
        { FallbackVapiVoiceVoiceIdZero.Neil, "Neil" },
        { FallbackVapiVoiceVoiceIdZero.Layla, "Layla" },
        { FallbackVapiVoiceVoiceIdZero.Sid, "Sid" },
        { FallbackVapiVoiceVoiceIdZero.Gustavo, "Gustavo" },
        { FallbackVapiVoiceVoiceIdZero.Kylie, "Kylie" },
        { FallbackVapiVoiceVoiceIdZero.Rohan, "Rohan" },
        { FallbackVapiVoiceVoiceIdZero.Lily, "Lily" },
        { FallbackVapiVoiceVoiceIdZero.Hana, "Hana" },
        { FallbackVapiVoiceVoiceIdZero.Neha, "Neha" },
        { FallbackVapiVoiceVoiceIdZero.Cole, "Cole" },
        { FallbackVapiVoiceVoiceIdZero.Harry, "Harry" },
        { FallbackVapiVoiceVoiceIdZero.Paige, "Paige" },
        { FallbackVapiVoiceVoiceIdZero.Spencer, "Spencer" },
        { FallbackVapiVoiceVoiceIdZero.Naina, "Naina" },
        { FallbackVapiVoiceVoiceIdZero.Leah, "Leah" },
        { FallbackVapiVoiceVoiceIdZero.Tara, "Tara" },
        { FallbackVapiVoiceVoiceIdZero.Jess, "Jess" },
        { FallbackVapiVoiceVoiceIdZero.Leo, "Leo" },
        { FallbackVapiVoiceVoiceIdZero.Dan, "Dan" },
        { FallbackVapiVoiceVoiceIdZero.Mia, "Mia" },
        { FallbackVapiVoiceVoiceIdZero.Zac, "Zac" },
        { FallbackVapiVoiceVoiceIdZero.Zoe, "Zoe" },
    };

    public override FallbackVapiVoiceVoiceIdZero Read(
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
        FallbackVapiVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override FallbackVapiVoiceVoiceIdZero ReadAsPropertyName(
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
        FallbackVapiVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
