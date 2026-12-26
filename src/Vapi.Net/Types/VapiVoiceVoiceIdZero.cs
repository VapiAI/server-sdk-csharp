using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(VapiVoiceVoiceIdZeroSerializer))]
public enum VapiVoiceVoiceIdZero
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

internal class VapiVoiceVoiceIdZeroSerializer
    : global::System.Text.Json.Serialization.JsonConverter<VapiVoiceVoiceIdZero>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        VapiVoiceVoiceIdZero
    > _stringToEnum = new()
    {
        { "Clara", VapiVoiceVoiceIdZero.Clara },
        { "Godfrey", VapiVoiceVoiceIdZero.Godfrey },
        { "Elliot", VapiVoiceVoiceIdZero.Elliot },
        { "Savannah", VapiVoiceVoiceIdZero.Savannah },
        { "Nico", VapiVoiceVoiceIdZero.Nico },
        { "Kai", VapiVoiceVoiceIdZero.Kai },
        { "Emma", VapiVoiceVoiceIdZero.Emma },
        { "Sagar", VapiVoiceVoiceIdZero.Sagar },
        { "Neil", VapiVoiceVoiceIdZero.Neil },
        { "Layla", VapiVoiceVoiceIdZero.Layla },
        { "Sid", VapiVoiceVoiceIdZero.Sid },
        { "Gustavo", VapiVoiceVoiceIdZero.Gustavo },
        { "Kylie", VapiVoiceVoiceIdZero.Kylie },
        { "Rohan", VapiVoiceVoiceIdZero.Rohan },
        { "Lily", VapiVoiceVoiceIdZero.Lily },
        { "Hana", VapiVoiceVoiceIdZero.Hana },
        { "Neha", VapiVoiceVoiceIdZero.Neha },
        { "Cole", VapiVoiceVoiceIdZero.Cole },
        { "Harry", VapiVoiceVoiceIdZero.Harry },
        { "Paige", VapiVoiceVoiceIdZero.Paige },
        { "Spencer", VapiVoiceVoiceIdZero.Spencer },
        { "Naina", VapiVoiceVoiceIdZero.Naina },
        { "Leah", VapiVoiceVoiceIdZero.Leah },
        { "Tara", VapiVoiceVoiceIdZero.Tara },
        { "Jess", VapiVoiceVoiceIdZero.Jess },
        { "Leo", VapiVoiceVoiceIdZero.Leo },
        { "Dan", VapiVoiceVoiceIdZero.Dan },
        { "Mia", VapiVoiceVoiceIdZero.Mia },
        { "Zac", VapiVoiceVoiceIdZero.Zac },
        { "Zoe", VapiVoiceVoiceIdZero.Zoe },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        VapiVoiceVoiceIdZero,
        string
    > _enumToString = new()
    {
        { VapiVoiceVoiceIdZero.Clara, "Clara" },
        { VapiVoiceVoiceIdZero.Godfrey, "Godfrey" },
        { VapiVoiceVoiceIdZero.Elliot, "Elliot" },
        { VapiVoiceVoiceIdZero.Savannah, "Savannah" },
        { VapiVoiceVoiceIdZero.Nico, "Nico" },
        { VapiVoiceVoiceIdZero.Kai, "Kai" },
        { VapiVoiceVoiceIdZero.Emma, "Emma" },
        { VapiVoiceVoiceIdZero.Sagar, "Sagar" },
        { VapiVoiceVoiceIdZero.Neil, "Neil" },
        { VapiVoiceVoiceIdZero.Layla, "Layla" },
        { VapiVoiceVoiceIdZero.Sid, "Sid" },
        { VapiVoiceVoiceIdZero.Gustavo, "Gustavo" },
        { VapiVoiceVoiceIdZero.Kylie, "Kylie" },
        { VapiVoiceVoiceIdZero.Rohan, "Rohan" },
        { VapiVoiceVoiceIdZero.Lily, "Lily" },
        { VapiVoiceVoiceIdZero.Hana, "Hana" },
        { VapiVoiceVoiceIdZero.Neha, "Neha" },
        { VapiVoiceVoiceIdZero.Cole, "Cole" },
        { VapiVoiceVoiceIdZero.Harry, "Harry" },
        { VapiVoiceVoiceIdZero.Paige, "Paige" },
        { VapiVoiceVoiceIdZero.Spencer, "Spencer" },
        { VapiVoiceVoiceIdZero.Naina, "Naina" },
        { VapiVoiceVoiceIdZero.Leah, "Leah" },
        { VapiVoiceVoiceIdZero.Tara, "Tara" },
        { VapiVoiceVoiceIdZero.Jess, "Jess" },
        { VapiVoiceVoiceIdZero.Leo, "Leo" },
        { VapiVoiceVoiceIdZero.Dan, "Dan" },
        { VapiVoiceVoiceIdZero.Mia, "Mia" },
        { VapiVoiceVoiceIdZero.Zac, "Zac" },
        { VapiVoiceVoiceIdZero.Zoe, "Zoe" },
    };

    public override VapiVoiceVoiceIdZero Read(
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
        VapiVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override VapiVoiceVoiceIdZero ReadAsPropertyName(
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
        VapiVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
