using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(CreateDatadogCredentialDtoSiteSerializer))]
public enum CreateDatadogCredentialDtoSite
{
    [EnumMember(Value = "US1")]
    Us1,

    [EnumMember(Value = "US3")]
    Us3,

    [EnumMember(Value = "US5")]
    Us5,

    [EnumMember(Value = "EU1")]
    Eu1,

    [EnumMember(Value = "US1-FED")]
    Us1Fed,

    [EnumMember(Value = "US2-FED")]
    Us2Fed,

    [EnumMember(Value = "AP1")]
    Ap1,

    [EnumMember(Value = "AP2")]
    Ap2,

    [EnumMember(Value = "UK1")]
    Uk1,
}

internal class CreateDatadogCredentialDtoSiteSerializer
    : global::System.Text.Json.Serialization.JsonConverter<CreateDatadogCredentialDtoSite>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        CreateDatadogCredentialDtoSite
    > _stringToEnum = new()
    {
        { "US1", CreateDatadogCredentialDtoSite.Us1 },
        { "US3", CreateDatadogCredentialDtoSite.Us3 },
        { "US5", CreateDatadogCredentialDtoSite.Us5 },
        { "EU1", CreateDatadogCredentialDtoSite.Eu1 },
        { "US1-FED", CreateDatadogCredentialDtoSite.Us1Fed },
        { "US2-FED", CreateDatadogCredentialDtoSite.Us2Fed },
        { "AP1", CreateDatadogCredentialDtoSite.Ap1 },
        { "AP2", CreateDatadogCredentialDtoSite.Ap2 },
        { "UK1", CreateDatadogCredentialDtoSite.Uk1 },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        CreateDatadogCredentialDtoSite,
        string
    > _enumToString = new()
    {
        { CreateDatadogCredentialDtoSite.Us1, "US1" },
        { CreateDatadogCredentialDtoSite.Us3, "US3" },
        { CreateDatadogCredentialDtoSite.Us5, "US5" },
        { CreateDatadogCredentialDtoSite.Eu1, "EU1" },
        { CreateDatadogCredentialDtoSite.Us1Fed, "US1-FED" },
        { CreateDatadogCredentialDtoSite.Us2Fed, "US2-FED" },
        { CreateDatadogCredentialDtoSite.Ap1, "AP1" },
        { CreateDatadogCredentialDtoSite.Ap2, "AP2" },
        { CreateDatadogCredentialDtoSite.Uk1, "UK1" },
    };

    public override CreateDatadogCredentialDtoSite Read(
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
        CreateDatadogCredentialDtoSite value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override CreateDatadogCredentialDtoSite ReadAsPropertyName(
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
        CreateDatadogCredentialDtoSite value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
