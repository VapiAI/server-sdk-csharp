using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(CallHealthDashboardCallResponseDtoGoalOutcomeSerializer))]
public enum CallHealthDashboardCallResponseDtoGoalOutcome
{
    [EnumMember(Value = "goal_met")]
    GoalMet,

    [EnumMember(Value = "goal_not_met")]
    GoalNotMet,

    [EnumMember(Value = "not_applicable")]
    NotApplicable,
}

internal class CallHealthDashboardCallResponseDtoGoalOutcomeSerializer
    : global::System.Text.Json.Serialization.JsonConverter<CallHealthDashboardCallResponseDtoGoalOutcome>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        CallHealthDashboardCallResponseDtoGoalOutcome
    > _stringToEnum = new()
    {
        { "goal_met", CallHealthDashboardCallResponseDtoGoalOutcome.GoalMet },
        { "goal_not_met", CallHealthDashboardCallResponseDtoGoalOutcome.GoalNotMet },
        { "not_applicable", CallHealthDashboardCallResponseDtoGoalOutcome.NotApplicable },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        CallHealthDashboardCallResponseDtoGoalOutcome,
        string
    > _enumToString = new()
    {
        { CallHealthDashboardCallResponseDtoGoalOutcome.GoalMet, "goal_met" },
        { CallHealthDashboardCallResponseDtoGoalOutcome.GoalNotMet, "goal_not_met" },
        { CallHealthDashboardCallResponseDtoGoalOutcome.NotApplicable, "not_applicable" },
    };

    public override CallHealthDashboardCallResponseDtoGoalOutcome Read(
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
        CallHealthDashboardCallResponseDtoGoalOutcome value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override CallHealthDashboardCallResponseDtoGoalOutcome ReadAsPropertyName(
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
        CallHealthDashboardCallResponseDtoGoalOutcome value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
