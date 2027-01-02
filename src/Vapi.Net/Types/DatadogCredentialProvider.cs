using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(DatadogCredentialProviderSerializer))]
public enum DatadogCredentialProvider
{
    [EnumMember(Value = "datadog")]
    Datadog,
}

internal class DatadogCredentialProviderSerializer
    : global::System.Text.Json.Serialization.JsonConverter<DatadogCredentialProvider>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        DatadogCredentialProvider
    > _stringToEnum = new() { { "datadog", DatadogCredentialProvider.Datadog } };

    private static readonly global::System.Collections.Generic.Dictionary<
        DatadogCredentialProvider,
        string
    > _enumToString = new() { { DatadogCredentialProvider.Datadog, "datadog" } };

    public override DatadogCredentialProvider Read(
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
        DatadogCredentialProvider value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override DatadogCredentialProvider ReadAsPropertyName(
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
        DatadogCredentialProvider value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
