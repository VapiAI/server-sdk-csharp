using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(PhonicModelModelSerializer))]
public enum PhonicModelModel
{
    [EnumMember(Value = "phonic-1.1")]
    Phonic11,

    [EnumMember(Value = "phonic-1")]
    Phonic1,
}

internal class PhonicModelModelSerializer
    : global::System.Text.Json.Serialization.JsonConverter<PhonicModelModel>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        PhonicModelModel
    > _stringToEnum = new()
    {
        { "phonic-1.1", PhonicModelModel.Phonic11 },
        { "phonic-1", PhonicModelModel.Phonic1 },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        PhonicModelModel,
        string
    > _enumToString = new()
    {
        { PhonicModelModel.Phonic11, "phonic-1.1" },
        { PhonicModelModel.Phonic1, "phonic-1" },
    };

    public override PhonicModelModel Read(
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
        PhonicModelModel value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override PhonicModelModel ReadAsPropertyName(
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
        PhonicModelModel value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
