using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(ArtifactPlanVideoRecordingResolutionSerializer))]
public enum ArtifactPlanVideoRecordingResolution
{
    [EnumMember(Value = "720p")]
    SevenHundredTwentyP,

    [EnumMember(Value = "1080p")]
    OneThousandEightyP,
}

internal class ArtifactPlanVideoRecordingResolutionSerializer
    : global::System.Text.Json.Serialization.JsonConverter<ArtifactPlanVideoRecordingResolution>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        ArtifactPlanVideoRecordingResolution
    > _stringToEnum = new()
    {
        { "720p", ArtifactPlanVideoRecordingResolution.SevenHundredTwentyP },
        { "1080p", ArtifactPlanVideoRecordingResolution.OneThousandEightyP },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        ArtifactPlanVideoRecordingResolution,
        string
    > _enumToString = new()
    {
        { ArtifactPlanVideoRecordingResolution.SevenHundredTwentyP, "720p" },
        { ArtifactPlanVideoRecordingResolution.OneThousandEightyP, "1080p" },
    };

    public override ArtifactPlanVideoRecordingResolution Read(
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
        ArtifactPlanVideoRecordingResolution value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override ArtifactPlanVideoRecordingResolution ReadAsPropertyName(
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
        ArtifactPlanVideoRecordingResolution value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
