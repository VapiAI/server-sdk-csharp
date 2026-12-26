using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(InworldVoiceVoiceIdZeroSerializer))]
public enum InworldVoiceVoiceIdZero
{
    [EnumMember(Value = "Alex")]
    Alex,

    [EnumMember(Value = "Ashley")]
    Ashley,

    [EnumMember(Value = "Craig")]
    Craig,

    [EnumMember(Value = "Deborah")]
    Deborah,

    [EnumMember(Value = "Dennis")]
    Dennis,

    [EnumMember(Value = "Edward")]
    Edward,

    [EnumMember(Value = "Elizabeth")]
    Elizabeth,

    [EnumMember(Value = "Hades")]
    Hades,

    [EnumMember(Value = "Julia")]
    Julia,

    [EnumMember(Value = "Pixie")]
    Pixie,

    [EnumMember(Value = "Mark")]
    Mark,

    [EnumMember(Value = "Olivia")]
    Olivia,

    [EnumMember(Value = "Priya")]
    Priya,

    [EnumMember(Value = "Ronald")]
    Ronald,

    [EnumMember(Value = "Sarah")]
    Sarah,

    [EnumMember(Value = "Shaun")]
    Shaun,

    [EnumMember(Value = "Theodore")]
    Theodore,

    [EnumMember(Value = "Timothy")]
    Timothy,

    [EnumMember(Value = "Wendy")]
    Wendy,

    [EnumMember(Value = "Dominus")]
    Dominus,

    [EnumMember(Value = "Hana")]
    Hana,

    [EnumMember(Value = "Clive")]
    Clive,

    [EnumMember(Value = "Carter")]
    Carter,

    [EnumMember(Value = "Blake")]
    Blake,

    [EnumMember(Value = "Luna")]
    Luna,

    [EnumMember(Value = "Yichen")]
    Yichen,

    [EnumMember(Value = "Xiaoyin")]
    Xiaoyin,

    [EnumMember(Value = "Xinyi")]
    Xinyi,

    [EnumMember(Value = "Jing")]
    Jing,

    [EnumMember(Value = "Erik")]
    Erik,

    [EnumMember(Value = "Katrien")]
    Katrien,

    [EnumMember(Value = "Lennart")]
    Lennart,

    [EnumMember(Value = "Lore")]
    Lore,

    [EnumMember(Value = "Alain")]
    Alain,

    [EnumMember(Value = "Hélène")]
    Helene,

    [EnumMember(Value = "Mathieu")]
    Mathieu,

    [EnumMember(Value = "Étienne")]
    Etienne,

    [EnumMember(Value = "Johanna")]
    Johanna,

    [EnumMember(Value = "Josef")]
    Josef,

    [EnumMember(Value = "Gianni")]
    Gianni,

    [EnumMember(Value = "Orietta")]
    Orietta,

    [EnumMember(Value = "Asuka")]
    Asuka,

    [EnumMember(Value = "Satoshi")]
    Satoshi,

    [EnumMember(Value = "Hyunwoo")]
    Hyunwoo,

    [EnumMember(Value = "Minji")]
    Minji,

    [EnumMember(Value = "Seojun")]
    Seojun,

    [EnumMember(Value = "Yoona")]
    Yoona,

    [EnumMember(Value = "Szymon")]
    Szymon,

    [EnumMember(Value = "Wojciech")]
    Wojciech,

    [EnumMember(Value = "Heitor")]
    Heitor,

    [EnumMember(Value = "Maitê")]
    Maite,

    [EnumMember(Value = "Diego")]
    Diego,

    [EnumMember(Value = "Lupita")]
    Lupita,

    [EnumMember(Value = "Miguel")]
    Miguel,

    [EnumMember(Value = "Rafael")]
    Rafael,

    [EnumMember(Value = "Svetlana")]
    Svetlana,

    [EnumMember(Value = "Elena")]
    Elena,

    [EnumMember(Value = "Dmitry")]
    Dmitry,

    [EnumMember(Value = "Nikolai")]
    Nikolai,

    [EnumMember(Value = "Riya")]
    Riya,

    [EnumMember(Value = "Manoj")]
    Manoj,

    [EnumMember(Value = "Yael")]
    Yael,

    [EnumMember(Value = "Oren")]
    Oren,

    [EnumMember(Value = "Nour")]
    Nour,

    [EnumMember(Value = "Omar")]
    Omar,
}

internal class InworldVoiceVoiceIdZeroSerializer
    : global::System.Text.Json.Serialization.JsonConverter<InworldVoiceVoiceIdZero>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        InworldVoiceVoiceIdZero
    > _stringToEnum = new()
    {
        { "Alex", InworldVoiceVoiceIdZero.Alex },
        { "Ashley", InworldVoiceVoiceIdZero.Ashley },
        { "Craig", InworldVoiceVoiceIdZero.Craig },
        { "Deborah", InworldVoiceVoiceIdZero.Deborah },
        { "Dennis", InworldVoiceVoiceIdZero.Dennis },
        { "Edward", InworldVoiceVoiceIdZero.Edward },
        { "Elizabeth", InworldVoiceVoiceIdZero.Elizabeth },
        { "Hades", InworldVoiceVoiceIdZero.Hades },
        { "Julia", InworldVoiceVoiceIdZero.Julia },
        { "Pixie", InworldVoiceVoiceIdZero.Pixie },
        { "Mark", InworldVoiceVoiceIdZero.Mark },
        { "Olivia", InworldVoiceVoiceIdZero.Olivia },
        { "Priya", InworldVoiceVoiceIdZero.Priya },
        { "Ronald", InworldVoiceVoiceIdZero.Ronald },
        { "Sarah", InworldVoiceVoiceIdZero.Sarah },
        { "Shaun", InworldVoiceVoiceIdZero.Shaun },
        { "Theodore", InworldVoiceVoiceIdZero.Theodore },
        { "Timothy", InworldVoiceVoiceIdZero.Timothy },
        { "Wendy", InworldVoiceVoiceIdZero.Wendy },
        { "Dominus", InworldVoiceVoiceIdZero.Dominus },
        { "Hana", InworldVoiceVoiceIdZero.Hana },
        { "Clive", InworldVoiceVoiceIdZero.Clive },
        { "Carter", InworldVoiceVoiceIdZero.Carter },
        { "Blake", InworldVoiceVoiceIdZero.Blake },
        { "Luna", InworldVoiceVoiceIdZero.Luna },
        { "Yichen", InworldVoiceVoiceIdZero.Yichen },
        { "Xiaoyin", InworldVoiceVoiceIdZero.Xiaoyin },
        { "Xinyi", InworldVoiceVoiceIdZero.Xinyi },
        { "Jing", InworldVoiceVoiceIdZero.Jing },
        { "Erik", InworldVoiceVoiceIdZero.Erik },
        { "Katrien", InworldVoiceVoiceIdZero.Katrien },
        { "Lennart", InworldVoiceVoiceIdZero.Lennart },
        { "Lore", InworldVoiceVoiceIdZero.Lore },
        { "Alain", InworldVoiceVoiceIdZero.Alain },
        { "Hélène", InworldVoiceVoiceIdZero.Helene },
        { "Mathieu", InworldVoiceVoiceIdZero.Mathieu },
        { "Étienne", InworldVoiceVoiceIdZero.Etienne },
        { "Johanna", InworldVoiceVoiceIdZero.Johanna },
        { "Josef", InworldVoiceVoiceIdZero.Josef },
        { "Gianni", InworldVoiceVoiceIdZero.Gianni },
        { "Orietta", InworldVoiceVoiceIdZero.Orietta },
        { "Asuka", InworldVoiceVoiceIdZero.Asuka },
        { "Satoshi", InworldVoiceVoiceIdZero.Satoshi },
        { "Hyunwoo", InworldVoiceVoiceIdZero.Hyunwoo },
        { "Minji", InworldVoiceVoiceIdZero.Minji },
        { "Seojun", InworldVoiceVoiceIdZero.Seojun },
        { "Yoona", InworldVoiceVoiceIdZero.Yoona },
        { "Szymon", InworldVoiceVoiceIdZero.Szymon },
        { "Wojciech", InworldVoiceVoiceIdZero.Wojciech },
        { "Heitor", InworldVoiceVoiceIdZero.Heitor },
        { "Maitê", InworldVoiceVoiceIdZero.Maite },
        { "Diego", InworldVoiceVoiceIdZero.Diego },
        { "Lupita", InworldVoiceVoiceIdZero.Lupita },
        { "Miguel", InworldVoiceVoiceIdZero.Miguel },
        { "Rafael", InworldVoiceVoiceIdZero.Rafael },
        { "Svetlana", InworldVoiceVoiceIdZero.Svetlana },
        { "Elena", InworldVoiceVoiceIdZero.Elena },
        { "Dmitry", InworldVoiceVoiceIdZero.Dmitry },
        { "Nikolai", InworldVoiceVoiceIdZero.Nikolai },
        { "Riya", InworldVoiceVoiceIdZero.Riya },
        { "Manoj", InworldVoiceVoiceIdZero.Manoj },
        { "Yael", InworldVoiceVoiceIdZero.Yael },
        { "Oren", InworldVoiceVoiceIdZero.Oren },
        { "Nour", InworldVoiceVoiceIdZero.Nour },
        { "Omar", InworldVoiceVoiceIdZero.Omar },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        InworldVoiceVoiceIdZero,
        string
    > _enumToString = new()
    {
        { InworldVoiceVoiceIdZero.Alex, "Alex" },
        { InworldVoiceVoiceIdZero.Ashley, "Ashley" },
        { InworldVoiceVoiceIdZero.Craig, "Craig" },
        { InworldVoiceVoiceIdZero.Deborah, "Deborah" },
        { InworldVoiceVoiceIdZero.Dennis, "Dennis" },
        { InworldVoiceVoiceIdZero.Edward, "Edward" },
        { InworldVoiceVoiceIdZero.Elizabeth, "Elizabeth" },
        { InworldVoiceVoiceIdZero.Hades, "Hades" },
        { InworldVoiceVoiceIdZero.Julia, "Julia" },
        { InworldVoiceVoiceIdZero.Pixie, "Pixie" },
        { InworldVoiceVoiceIdZero.Mark, "Mark" },
        { InworldVoiceVoiceIdZero.Olivia, "Olivia" },
        { InworldVoiceVoiceIdZero.Priya, "Priya" },
        { InworldVoiceVoiceIdZero.Ronald, "Ronald" },
        { InworldVoiceVoiceIdZero.Sarah, "Sarah" },
        { InworldVoiceVoiceIdZero.Shaun, "Shaun" },
        { InworldVoiceVoiceIdZero.Theodore, "Theodore" },
        { InworldVoiceVoiceIdZero.Timothy, "Timothy" },
        { InworldVoiceVoiceIdZero.Wendy, "Wendy" },
        { InworldVoiceVoiceIdZero.Dominus, "Dominus" },
        { InworldVoiceVoiceIdZero.Hana, "Hana" },
        { InworldVoiceVoiceIdZero.Clive, "Clive" },
        { InworldVoiceVoiceIdZero.Carter, "Carter" },
        { InworldVoiceVoiceIdZero.Blake, "Blake" },
        { InworldVoiceVoiceIdZero.Luna, "Luna" },
        { InworldVoiceVoiceIdZero.Yichen, "Yichen" },
        { InworldVoiceVoiceIdZero.Xiaoyin, "Xiaoyin" },
        { InworldVoiceVoiceIdZero.Xinyi, "Xinyi" },
        { InworldVoiceVoiceIdZero.Jing, "Jing" },
        { InworldVoiceVoiceIdZero.Erik, "Erik" },
        { InworldVoiceVoiceIdZero.Katrien, "Katrien" },
        { InworldVoiceVoiceIdZero.Lennart, "Lennart" },
        { InworldVoiceVoiceIdZero.Lore, "Lore" },
        { InworldVoiceVoiceIdZero.Alain, "Alain" },
        { InworldVoiceVoiceIdZero.Helene, "Hélène" },
        { InworldVoiceVoiceIdZero.Mathieu, "Mathieu" },
        { InworldVoiceVoiceIdZero.Etienne, "Étienne" },
        { InworldVoiceVoiceIdZero.Johanna, "Johanna" },
        { InworldVoiceVoiceIdZero.Josef, "Josef" },
        { InworldVoiceVoiceIdZero.Gianni, "Gianni" },
        { InworldVoiceVoiceIdZero.Orietta, "Orietta" },
        { InworldVoiceVoiceIdZero.Asuka, "Asuka" },
        { InworldVoiceVoiceIdZero.Satoshi, "Satoshi" },
        { InworldVoiceVoiceIdZero.Hyunwoo, "Hyunwoo" },
        { InworldVoiceVoiceIdZero.Minji, "Minji" },
        { InworldVoiceVoiceIdZero.Seojun, "Seojun" },
        { InworldVoiceVoiceIdZero.Yoona, "Yoona" },
        { InworldVoiceVoiceIdZero.Szymon, "Szymon" },
        { InworldVoiceVoiceIdZero.Wojciech, "Wojciech" },
        { InworldVoiceVoiceIdZero.Heitor, "Heitor" },
        { InworldVoiceVoiceIdZero.Maite, "Maitê" },
        { InworldVoiceVoiceIdZero.Diego, "Diego" },
        { InworldVoiceVoiceIdZero.Lupita, "Lupita" },
        { InworldVoiceVoiceIdZero.Miguel, "Miguel" },
        { InworldVoiceVoiceIdZero.Rafael, "Rafael" },
        { InworldVoiceVoiceIdZero.Svetlana, "Svetlana" },
        { InworldVoiceVoiceIdZero.Elena, "Elena" },
        { InworldVoiceVoiceIdZero.Dmitry, "Dmitry" },
        { InworldVoiceVoiceIdZero.Nikolai, "Nikolai" },
        { InworldVoiceVoiceIdZero.Riya, "Riya" },
        { InworldVoiceVoiceIdZero.Manoj, "Manoj" },
        { InworldVoiceVoiceIdZero.Yael, "Yael" },
        { InworldVoiceVoiceIdZero.Oren, "Oren" },
        { InworldVoiceVoiceIdZero.Nour, "Nour" },
        { InworldVoiceVoiceIdZero.Omar, "Omar" },
    };

    public override InworldVoiceVoiceIdZero Read(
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
        InworldVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override InworldVoiceVoiceIdZero ReadAsPropertyName(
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
        InworldVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
