using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(StripeCreditTaxPreviewResponseStatusSerializer))]
public enum StripeCreditTaxPreviewResponseStatus
{
    [EnumMember(Value = "disabled")]
    Disabled,

    [EnumMember(Value = "no_location")]
    NoLocation,

    [EnumMember(Value = "unavailable")]
    Unavailable,

    [EnumMember(Value = "complete")]
    Complete,
}

internal class StripeCreditTaxPreviewResponseStatusSerializer
    : global::System.Text.Json.Serialization.JsonConverter<StripeCreditTaxPreviewResponseStatus>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        StripeCreditTaxPreviewResponseStatus
    > _stringToEnum = new()
    {
        { "disabled", StripeCreditTaxPreviewResponseStatus.Disabled },
        { "no_location", StripeCreditTaxPreviewResponseStatus.NoLocation },
        { "unavailable", StripeCreditTaxPreviewResponseStatus.Unavailable },
        { "complete", StripeCreditTaxPreviewResponseStatus.Complete },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        StripeCreditTaxPreviewResponseStatus,
        string
    > _enumToString = new()
    {
        { StripeCreditTaxPreviewResponseStatus.Disabled, "disabled" },
        { StripeCreditTaxPreviewResponseStatus.NoLocation, "no_location" },
        { StripeCreditTaxPreviewResponseStatus.Unavailable, "unavailable" },
        { StripeCreditTaxPreviewResponseStatus.Complete, "complete" },
    };

    public override StripeCreditTaxPreviewResponseStatus Read(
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
        StripeCreditTaxPreviewResponseStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override StripeCreditTaxPreviewResponseStatus ReadAsPropertyName(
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
        StripeCreditTaxPreviewResponseStatus value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
