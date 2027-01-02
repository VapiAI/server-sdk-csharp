using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(FallbackInworldVoiceVoiceIdZeroSerializer))]
public enum FallbackInworldVoiceVoiceIdZero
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

internal class FallbackInworldVoiceVoiceIdZeroSerializer
    : global::System.Text.Json.Serialization.JsonConverter<FallbackInworldVoiceVoiceIdZero>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        FallbackInworldVoiceVoiceIdZero
    > _stringToEnum = new()
    {
        { "Alex", FallbackInworldVoiceVoiceIdZero.Alex },
        { "Ashley", FallbackInworldVoiceVoiceIdZero.Ashley },
        { "Craig", FallbackInworldVoiceVoiceIdZero.Craig },
        { "Deborah", FallbackInworldVoiceVoiceIdZero.Deborah },
        { "Dennis", FallbackInworldVoiceVoiceIdZero.Dennis },
        { "Edward", FallbackInworldVoiceVoiceIdZero.Edward },
        { "Elizabeth", FallbackInworldVoiceVoiceIdZero.Elizabeth },
        { "Hades", FallbackInworldVoiceVoiceIdZero.Hades },
        { "Julia", FallbackInworldVoiceVoiceIdZero.Julia },
        { "Pixie", FallbackInworldVoiceVoiceIdZero.Pixie },
        { "Mark", FallbackInworldVoiceVoiceIdZero.Mark },
        { "Olivia", FallbackInworldVoiceVoiceIdZero.Olivia },
        { "Priya", FallbackInworldVoiceVoiceIdZero.Priya },
        { "Ronald", FallbackInworldVoiceVoiceIdZero.Ronald },
        { "Sarah", FallbackInworldVoiceVoiceIdZero.Sarah },
        { "Shaun", FallbackInworldVoiceVoiceIdZero.Shaun },
        { "Theodore", FallbackInworldVoiceVoiceIdZero.Theodore },
        { "Timothy", FallbackInworldVoiceVoiceIdZero.Timothy },
        { "Wendy", FallbackInworldVoiceVoiceIdZero.Wendy },
        { "Dominus", FallbackInworldVoiceVoiceIdZero.Dominus },
        { "Hana", FallbackInworldVoiceVoiceIdZero.Hana },
        { "Clive", FallbackInworldVoiceVoiceIdZero.Clive },
        { "Carter", FallbackInworldVoiceVoiceIdZero.Carter },
        { "Blake", FallbackInworldVoiceVoiceIdZero.Blake },
        { "Luna", FallbackInworldVoiceVoiceIdZero.Luna },
        { "Yichen", FallbackInworldVoiceVoiceIdZero.Yichen },
        { "Xiaoyin", FallbackInworldVoiceVoiceIdZero.Xiaoyin },
        { "Xinyi", FallbackInworldVoiceVoiceIdZero.Xinyi },
        { "Jing", FallbackInworldVoiceVoiceIdZero.Jing },
        { "Erik", FallbackInworldVoiceVoiceIdZero.Erik },
        { "Katrien", FallbackInworldVoiceVoiceIdZero.Katrien },
        { "Lennart", FallbackInworldVoiceVoiceIdZero.Lennart },
        { "Lore", FallbackInworldVoiceVoiceIdZero.Lore },
        { "Alain", FallbackInworldVoiceVoiceIdZero.Alain },
        { "Hélène", FallbackInworldVoiceVoiceIdZero.Helene },
        { "Mathieu", FallbackInworldVoiceVoiceIdZero.Mathieu },
        { "Étienne", FallbackInworldVoiceVoiceIdZero.Etienne },
        { "Johanna", FallbackInworldVoiceVoiceIdZero.Johanna },
        { "Josef", FallbackInworldVoiceVoiceIdZero.Josef },
        { "Gianni", FallbackInworldVoiceVoiceIdZero.Gianni },
        { "Orietta", FallbackInworldVoiceVoiceIdZero.Orietta },
        { "Asuka", FallbackInworldVoiceVoiceIdZero.Asuka },
        { "Satoshi", FallbackInworldVoiceVoiceIdZero.Satoshi },
        { "Hyunwoo", FallbackInworldVoiceVoiceIdZero.Hyunwoo },
        { "Minji", FallbackInworldVoiceVoiceIdZero.Minji },
        { "Seojun", FallbackInworldVoiceVoiceIdZero.Seojun },
        { "Yoona", FallbackInworldVoiceVoiceIdZero.Yoona },
        { "Szymon", FallbackInworldVoiceVoiceIdZero.Szymon },
        { "Wojciech", FallbackInworldVoiceVoiceIdZero.Wojciech },
        { "Heitor", FallbackInworldVoiceVoiceIdZero.Heitor },
        { "Maitê", FallbackInworldVoiceVoiceIdZero.Maite },
        { "Diego", FallbackInworldVoiceVoiceIdZero.Diego },
        { "Lupita", FallbackInworldVoiceVoiceIdZero.Lupita },
        { "Miguel", FallbackInworldVoiceVoiceIdZero.Miguel },
        { "Rafael", FallbackInworldVoiceVoiceIdZero.Rafael },
        { "Svetlana", FallbackInworldVoiceVoiceIdZero.Svetlana },
        { "Elena", FallbackInworldVoiceVoiceIdZero.Elena },
        { "Dmitry", FallbackInworldVoiceVoiceIdZero.Dmitry },
        { "Nikolai", FallbackInworldVoiceVoiceIdZero.Nikolai },
        { "Riya", FallbackInworldVoiceVoiceIdZero.Riya },
        { "Manoj", FallbackInworldVoiceVoiceIdZero.Manoj },
        { "Yael", FallbackInworldVoiceVoiceIdZero.Yael },
        { "Oren", FallbackInworldVoiceVoiceIdZero.Oren },
        { "Nour", FallbackInworldVoiceVoiceIdZero.Nour },
        { "Omar", FallbackInworldVoiceVoiceIdZero.Omar },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        FallbackInworldVoiceVoiceIdZero,
        string
    > _enumToString = new()
    {
        { FallbackInworldVoiceVoiceIdZero.Alex, "Alex" },
        { FallbackInworldVoiceVoiceIdZero.Ashley, "Ashley" },
        { FallbackInworldVoiceVoiceIdZero.Craig, "Craig" },
        { FallbackInworldVoiceVoiceIdZero.Deborah, "Deborah" },
        { FallbackInworldVoiceVoiceIdZero.Dennis, "Dennis" },
        { FallbackInworldVoiceVoiceIdZero.Edward, "Edward" },
        { FallbackInworldVoiceVoiceIdZero.Elizabeth, "Elizabeth" },
        { FallbackInworldVoiceVoiceIdZero.Hades, "Hades" },
        { FallbackInworldVoiceVoiceIdZero.Julia, "Julia" },
        { FallbackInworldVoiceVoiceIdZero.Pixie, "Pixie" },
        { FallbackInworldVoiceVoiceIdZero.Mark, "Mark" },
        { FallbackInworldVoiceVoiceIdZero.Olivia, "Olivia" },
        { FallbackInworldVoiceVoiceIdZero.Priya, "Priya" },
        { FallbackInworldVoiceVoiceIdZero.Ronald, "Ronald" },
        { FallbackInworldVoiceVoiceIdZero.Sarah, "Sarah" },
        { FallbackInworldVoiceVoiceIdZero.Shaun, "Shaun" },
        { FallbackInworldVoiceVoiceIdZero.Theodore, "Theodore" },
        { FallbackInworldVoiceVoiceIdZero.Timothy, "Timothy" },
        { FallbackInworldVoiceVoiceIdZero.Wendy, "Wendy" },
        { FallbackInworldVoiceVoiceIdZero.Dominus, "Dominus" },
        { FallbackInworldVoiceVoiceIdZero.Hana, "Hana" },
        { FallbackInworldVoiceVoiceIdZero.Clive, "Clive" },
        { FallbackInworldVoiceVoiceIdZero.Carter, "Carter" },
        { FallbackInworldVoiceVoiceIdZero.Blake, "Blake" },
        { FallbackInworldVoiceVoiceIdZero.Luna, "Luna" },
        { FallbackInworldVoiceVoiceIdZero.Yichen, "Yichen" },
        { FallbackInworldVoiceVoiceIdZero.Xiaoyin, "Xiaoyin" },
        { FallbackInworldVoiceVoiceIdZero.Xinyi, "Xinyi" },
        { FallbackInworldVoiceVoiceIdZero.Jing, "Jing" },
        { FallbackInworldVoiceVoiceIdZero.Erik, "Erik" },
        { FallbackInworldVoiceVoiceIdZero.Katrien, "Katrien" },
        { FallbackInworldVoiceVoiceIdZero.Lennart, "Lennart" },
        { FallbackInworldVoiceVoiceIdZero.Lore, "Lore" },
        { FallbackInworldVoiceVoiceIdZero.Alain, "Alain" },
        { FallbackInworldVoiceVoiceIdZero.Helene, "Hélène" },
        { FallbackInworldVoiceVoiceIdZero.Mathieu, "Mathieu" },
        { FallbackInworldVoiceVoiceIdZero.Etienne, "Étienne" },
        { FallbackInworldVoiceVoiceIdZero.Johanna, "Johanna" },
        { FallbackInworldVoiceVoiceIdZero.Josef, "Josef" },
        { FallbackInworldVoiceVoiceIdZero.Gianni, "Gianni" },
        { FallbackInworldVoiceVoiceIdZero.Orietta, "Orietta" },
        { FallbackInworldVoiceVoiceIdZero.Asuka, "Asuka" },
        { FallbackInworldVoiceVoiceIdZero.Satoshi, "Satoshi" },
        { FallbackInworldVoiceVoiceIdZero.Hyunwoo, "Hyunwoo" },
        { FallbackInworldVoiceVoiceIdZero.Minji, "Minji" },
        { FallbackInworldVoiceVoiceIdZero.Seojun, "Seojun" },
        { FallbackInworldVoiceVoiceIdZero.Yoona, "Yoona" },
        { FallbackInworldVoiceVoiceIdZero.Szymon, "Szymon" },
        { FallbackInworldVoiceVoiceIdZero.Wojciech, "Wojciech" },
        { FallbackInworldVoiceVoiceIdZero.Heitor, "Heitor" },
        { FallbackInworldVoiceVoiceIdZero.Maite, "Maitê" },
        { FallbackInworldVoiceVoiceIdZero.Diego, "Diego" },
        { FallbackInworldVoiceVoiceIdZero.Lupita, "Lupita" },
        { FallbackInworldVoiceVoiceIdZero.Miguel, "Miguel" },
        { FallbackInworldVoiceVoiceIdZero.Rafael, "Rafael" },
        { FallbackInworldVoiceVoiceIdZero.Svetlana, "Svetlana" },
        { FallbackInworldVoiceVoiceIdZero.Elena, "Elena" },
        { FallbackInworldVoiceVoiceIdZero.Dmitry, "Dmitry" },
        { FallbackInworldVoiceVoiceIdZero.Nikolai, "Nikolai" },
        { FallbackInworldVoiceVoiceIdZero.Riya, "Riya" },
        { FallbackInworldVoiceVoiceIdZero.Manoj, "Manoj" },
        { FallbackInworldVoiceVoiceIdZero.Yael, "Yael" },
        { FallbackInworldVoiceVoiceIdZero.Oren, "Oren" },
        { FallbackInworldVoiceVoiceIdZero.Nour, "Nour" },
        { FallbackInworldVoiceVoiceIdZero.Omar, "Omar" },
    };

    public override FallbackInworldVoiceVoiceIdZero Read(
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
        FallbackInworldVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override FallbackInworldVoiceVoiceIdZero ReadAsPropertyName(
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
        FallbackInworldVoiceVoiceIdZero value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
