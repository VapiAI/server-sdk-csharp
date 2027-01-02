using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(DatadogCredentialSiteSerializer))]
public enum DatadogCredentialSite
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

internal class DatadogCredentialSiteSerializer
    : global::System.Text.Json.Serialization.JsonConverter<DatadogCredentialSite>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        DatadogCredentialSite
    > _stringToEnum = new()
    {
        { "US1", DatadogCredentialSite.Us1 },
        { "US3", DatadogCredentialSite.Us3 },
        { "US5", DatadogCredentialSite.Us5 },
        { "EU1", DatadogCredentialSite.Eu1 },
        { "US1-FED", DatadogCredentialSite.Us1Fed },
        { "US2-FED", DatadogCredentialSite.Us2Fed },
        { "AP1", DatadogCredentialSite.Ap1 },
        { "AP2", DatadogCredentialSite.Ap2 },
        { "UK1", DatadogCredentialSite.Uk1 },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        DatadogCredentialSite,
        string
    > _enumToString = new()
    {
        { DatadogCredentialSite.Us1, "US1" },
        { DatadogCredentialSite.Us3, "US3" },
        { DatadogCredentialSite.Us5, "US5" },
        { DatadogCredentialSite.Eu1, "EU1" },
        { DatadogCredentialSite.Us1Fed, "US1-FED" },
        { DatadogCredentialSite.Us2Fed, "US2-FED" },
        { DatadogCredentialSite.Ap1, "AP1" },
        { DatadogCredentialSite.Ap2, "AP2" },
        { DatadogCredentialSite.Uk1, "UK1" },
    };

    public override DatadogCredentialSite Read(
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
        DatadogCredentialSite value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override DatadogCredentialSite ReadAsPropertyName(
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
        DatadogCredentialSite value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
