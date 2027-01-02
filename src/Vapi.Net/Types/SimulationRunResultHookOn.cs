using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(SimulationRunResultHookOnSerializer))]
public enum SimulationRunResultHookOn
{
    [EnumMember(Value = "simulation.run.result")]
    SimulationRunResult,
}

internal class SimulationRunResultHookOnSerializer
    : global::System.Text.Json.Serialization.JsonConverter<SimulationRunResultHookOn>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        SimulationRunResultHookOn
    > _stringToEnum = new()
    {
        { "simulation.run.result", SimulationRunResultHookOn.SimulationRunResult },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        SimulationRunResultHookOn,
        string
    > _enumToString = new()
    {
        { SimulationRunResultHookOn.SimulationRunResult, "simulation.run.result" },
    };

    public override SimulationRunResultHookOn Read(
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
        SimulationRunResultHookOn value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override SimulationRunResultHookOn ReadAsPropertyName(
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
        SimulationRunResultHookOn value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
