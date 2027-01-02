using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(CallHealthDashboardGoalCallDtoAssessmentStateSerializer))]
public enum CallHealthDashboardGoalCallDtoAssessmentState
{
    [EnumMember(Value = "pending")]
    Pending,

    [EnumMember(Value = "unavailable")]
    Unavailable,

    [EnumMember(Value = "skipped")]
    Skipped,

    [EnumMember(Value = "error")]
    Error,

    [EnumMember(Value = "excluded")]
    Excluded,

    [EnumMember(Value = "complete")]
    Complete,

    [EnumMember(Value = "partial")]
    Partial,
}

internal class CallHealthDashboardGoalCallDtoAssessmentStateSerializer
    : global::System.Text.Json.Serialization.JsonConverter<CallHealthDashboardGoalCallDtoAssessmentState>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        CallHealthDashboardGoalCallDtoAssessmentState
    > _stringToEnum = new()
    {
        { "pending", CallHealthDashboardGoalCallDtoAssessmentState.Pending },
        { "unavailable", CallHealthDashboardGoalCallDtoAssessmentState.Unavailable },
        { "skipped", CallHealthDashboardGoalCallDtoAssessmentState.Skipped },
        { "error", CallHealthDashboardGoalCallDtoAssessmentState.Error },
        { "excluded", CallHealthDashboardGoalCallDtoAssessmentState.Excluded },
        { "complete", CallHealthDashboardGoalCallDtoAssessmentState.Complete },
        { "partial", CallHealthDashboardGoalCallDtoAssessmentState.Partial },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        CallHealthDashboardGoalCallDtoAssessmentState,
        string
    > _enumToString = new()
    {
        { CallHealthDashboardGoalCallDtoAssessmentState.Pending, "pending" },
        { CallHealthDashboardGoalCallDtoAssessmentState.Unavailable, "unavailable" },
        { CallHealthDashboardGoalCallDtoAssessmentState.Skipped, "skipped" },
        { CallHealthDashboardGoalCallDtoAssessmentState.Error, "error" },
        { CallHealthDashboardGoalCallDtoAssessmentState.Excluded, "excluded" },
        { CallHealthDashboardGoalCallDtoAssessmentState.Complete, "complete" },
        { CallHealthDashboardGoalCallDtoAssessmentState.Partial, "partial" },
    };

    public override CallHealthDashboardGoalCallDtoAssessmentState Read(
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
        CallHealthDashboardGoalCallDtoAssessmentState value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override CallHealthDashboardGoalCallDtoAssessmentState ReadAsPropertyName(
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
        CallHealthDashboardGoalCallDtoAssessmentState value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
