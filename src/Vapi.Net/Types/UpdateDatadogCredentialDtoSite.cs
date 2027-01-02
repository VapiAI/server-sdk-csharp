using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(UpdateDatadogCredentialDtoSiteSerializer))]
public enum UpdateDatadogCredentialDtoSite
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

internal class UpdateDatadogCredentialDtoSiteSerializer
    : global::System.Text.Json.Serialization.JsonConverter<UpdateDatadogCredentialDtoSite>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        UpdateDatadogCredentialDtoSite
    > _stringToEnum = new()
    {
        { "US1", UpdateDatadogCredentialDtoSite.Us1 },
        { "US3", UpdateDatadogCredentialDtoSite.Us3 },
        { "US5", UpdateDatadogCredentialDtoSite.Us5 },
        { "EU1", UpdateDatadogCredentialDtoSite.Eu1 },
        { "US1-FED", UpdateDatadogCredentialDtoSite.Us1Fed },
        { "US2-FED", UpdateDatadogCredentialDtoSite.Us2Fed },
        { "AP1", UpdateDatadogCredentialDtoSite.Ap1 },
        { "AP2", UpdateDatadogCredentialDtoSite.Ap2 },
        { "UK1", UpdateDatadogCredentialDtoSite.Uk1 },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        UpdateDatadogCredentialDtoSite,
        string
    > _enumToString = new()
    {
        { UpdateDatadogCredentialDtoSite.Us1, "US1" },
        { UpdateDatadogCredentialDtoSite.Us3, "US3" },
        { UpdateDatadogCredentialDtoSite.Us5, "US5" },
        { UpdateDatadogCredentialDtoSite.Eu1, "EU1" },
        { UpdateDatadogCredentialDtoSite.Us1Fed, "US1-FED" },
        { UpdateDatadogCredentialDtoSite.Us2Fed, "US2-FED" },
        { UpdateDatadogCredentialDtoSite.Ap1, "AP1" },
        { UpdateDatadogCredentialDtoSite.Ap2, "AP2" },
        { UpdateDatadogCredentialDtoSite.Uk1, "UK1" },
    };

    public override UpdateDatadogCredentialDtoSite Read(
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
        UpdateDatadogCredentialDtoSite value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override UpdateDatadogCredentialDtoSite ReadAsPropertyName(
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
        UpdateDatadogCredentialDtoSite value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
