using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ProviderFailedFallbackSourceSerializer))]
public enum ProviderFailedFallbackSource
{
    [EnumMember(Value = "customer")]
    Customer,

    [EnumMember(Value = "vapi")]
    Vapi,
}

internal class ProviderFailedFallbackSourceSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ProviderFailedFallbackSource>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ProviderFailedFallbackSource
    > _stringToEnum = new()
    {
        { "customer", ProviderFailedFallbackSource.Customer },
        { "vapi", ProviderFailedFallbackSource.Vapi },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ProviderFailedFallbackSource,
        string
    > _enumToString = new()
    {
        { ProviderFailedFallbackSource.Customer, "customer" },
        { ProviderFailedFallbackSource.Vapi, "vapi" },
    };

    public override ProviderFailedFallbackSource Read(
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
        ProviderFailedFallbackSource value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ProviderFailedFallbackSource ReadAsPropertyName(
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
        ProviderFailedFallbackSource value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
