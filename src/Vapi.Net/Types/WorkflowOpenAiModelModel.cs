using global::System.Runtime.Serialization;
using global::System.Text.Json.Serialization;

namespace Vapi.Net;

[JsonConverter(typeof(WorkflowOpenAiModelModelSerializer))]
public enum WorkflowOpenAiModelModel
{
    [EnumMember(Value = "gpt-6.2-sol")]
    Gpt62Sol,

    [EnumMember(Value = "gpt-6.1-terra")]
    Gpt61Terra,

    [EnumMember(Value = "gpt-6-luna")]
    Gpt6Luna,

    [EnumMember(Value = "gpt-5.6-sol")]
    Gpt56Sol,

    [EnumMember(Value = "gpt-5.6-terra")]
    Gpt56Terra,

    [EnumMember(Value = "gpt-5.6-luna")]
    Gpt56Luna,

    [EnumMember(Value = "gpt-5.5")]
    Gpt55,

    [EnumMember(Value = "chat-latest")]
    ChatLatest,

    [EnumMember(Value = "gpt-5.4")]
    Gpt54,

    [EnumMember(Value = "gpt-5.4-mini")]
    Gpt54Mini,

    [EnumMember(Value = "gpt-5.4-nano")]
    Gpt54Nano,

    [EnumMember(Value = "gpt-5.2")]
    Gpt52,

    [EnumMember(Value = "gpt-5.2-chat-latest")]
    Gpt52ChatLatest,

    [EnumMember(Value = "gpt-5.1")]
    Gpt51,

    [EnumMember(Value = "gpt-5.1-chat-latest")]
    Gpt51ChatLatest,

    [EnumMember(Value = "gpt-5")]
    Gpt5,

    [EnumMember(Value = "gpt-5-chat-latest")]
    Gpt5ChatLatest,

    [EnumMember(Value = "gpt-5-mini")]
    Gpt5Mini,

    [EnumMember(Value = "gpt-5-nano")]
    Gpt5Nano,

    [EnumMember(Value = "gpt-4.1-2025-04-14")]
    Gpt4120250414,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14")]
    Gpt41Mini20250414,

    [EnumMember(Value = "gpt-4.1-nano-2025-04-14")]
    Gpt41Nano20250414,

    [EnumMember(Value = "gpt-4.1")]
    Gpt41,

    [EnumMember(Value = "gpt-4.1-mini")]
    Gpt41Mini,

    [EnumMember(Value = "gpt-4.1-nano")]
    Gpt41Nano,

    [EnumMember(Value = "chatgpt-4o-latest")]
    Chatgpt4OLatest,

    [EnumMember(Value = "o3")]
    O3,

    [EnumMember(Value = "o3-mini")]
    O3Mini,

    [EnumMember(Value = "o4-mini")]
    O4Mini,

    [EnumMember(Value = "o1-mini")]
    O1Mini,

    [EnumMember(Value = "o1-mini-2024-09-12")]
    O1Mini20240912,

    [EnumMember(Value = "gpt-4o-mini-2024-07-18")]
    Gpt4OMini20240718,

    [EnumMember(Value = "gpt-4o-mini")]
    Gpt4OMini,

    [EnumMember(Value = "gpt-4o")]
    Gpt4O,

    [EnumMember(Value = "gpt-4o-2024-05-13")]
    Gpt4O20240513,

    [EnumMember(Value = "gpt-4o-2024-08-06")]
    Gpt4O20240806,

    [EnumMember(Value = "gpt-4o-2024-11-20")]
    Gpt4O20241120,

    [EnumMember(Value = "gpt-4-turbo")]
    Gpt4Turbo,

    [EnumMember(Value = "gpt-4-turbo-2024-04-09")]
    Gpt4Turbo20240409,

    [EnumMember(Value = "gpt-4-turbo-preview")]
    Gpt4TurboPreview,

    [EnumMember(Value = "gpt-4-0125-preview")]
    Gpt40125Preview,

    [EnumMember(Value = "gpt-4-1106-preview")]
    Gpt41106Preview,

    [EnumMember(Value = "gpt-4")]
    Gpt4,

    [EnumMember(Value = "gpt-4-0613")]
    Gpt40613,

    [EnumMember(Value = "gpt-3.5-turbo")]
    Gpt35Turbo,

    [EnumMember(Value = "gpt-3.5-turbo-0125")]
    Gpt35Turbo0125,

    [EnumMember(Value = "gpt-3.5-turbo-1106")]
    Gpt35Turbo1106,

    [EnumMember(Value = "gpt-3.5-turbo-16k")]
    Gpt35Turbo16K,

    [EnumMember(Value = "gpt-3.5-turbo-0613")]
    Gpt35Turbo0613,

    [EnumMember(Value = "gpt-6.1-terra:westus3")]
    Gpt61TerraWestus3,

    [EnumMember(Value = "gpt-5.6-luna:westus3")]
    Gpt56LunaWestus3,

    [EnumMember(Value = "gpt-5.6-terra:westus3")]
    Gpt56TerraWestus3,

    [EnumMember(Value = "gpt-5.6-sol:westus3")]
    Gpt56SolWestus3,

    [EnumMember(Value = "gpt-5.4:eastus2")]
    Gpt54Eastus2,

    [EnumMember(Value = "gpt-5.4:swedencentral")]
    Gpt54Swedencentral,

    [EnumMember(Value = "gpt-5.4-mini:eastus2")]
    Gpt54MiniEastus2,

    [EnumMember(Value = "gpt-5.4-mini:swedencentral")]
    Gpt54MiniSwedencentral,

    [EnumMember(Value = "gpt-5.4-nano:eastus2")]
    Gpt54NanoEastus2,

    [EnumMember(Value = "gpt-5.4-nano:swedencentral")]
    Gpt54NanoSwedencentral,

    [EnumMember(Value = "gpt-5.2:eastus2")]
    Gpt52Eastus2,

    [EnumMember(Value = "gpt-5.2:swedencentral")]
    Gpt52Swedencentral,

    [EnumMember(Value = "gpt-5.1:eastus2")]
    Gpt51Eastus2,

    [EnumMember(Value = "gpt-5.1:swedencentral")]
    Gpt51Swedencentral,

    [EnumMember(Value = "gpt-5:eastus2")]
    Gpt5Eastus2,

    [EnumMember(Value = "gpt-5:swedencentral")]
    Gpt5Swedencentral,

    [EnumMember(Value = "gpt-5:canadaeast")]
    Gpt5Canadaeast,

    [EnumMember(Value = "gpt-5:eastus")]
    Gpt5Eastus,

    [EnumMember(Value = "gpt-5:westeurope")]
    Gpt5Westeurope,

    [EnumMember(Value = "gpt-5:germanywestcentral")]
    Gpt5Germanywestcentral,

    [EnumMember(Value = "gpt-5:polandcentral")]
    Gpt5Polandcentral,

    [EnumMember(Value = "gpt-5:spaincentral")]
    Gpt5Spaincentral,

    [EnumMember(Value = "gpt-5-mini:eastus2")]
    Gpt5MiniEastus2,

    [EnumMember(Value = "gpt-5-mini:swedencentral")]
    Gpt5MiniSwedencentral,

    [EnumMember(Value = "gpt-5-mini:westeurope")]
    Gpt5MiniWesteurope,

    [EnumMember(Value = "gpt-5-mini:germanywestcentral")]
    Gpt5MiniGermanywestcentral,

    [EnumMember(Value = "gpt-5-mini:polandcentral")]
    Gpt5MiniPolandcentral,

    [EnumMember(Value = "gpt-5-mini:spaincentral")]
    Gpt5MiniSpaincentral,

    [EnumMember(Value = "gpt-5-nano:eastus2")]
    Gpt5NanoEastus2,

    [EnumMember(Value = "gpt-5-nano:swedencentral")]
    Gpt5NanoSwedencentral,

    [EnumMember(Value = "gpt-4.1-2025-04-14:westus")]
    Gpt4120250414Westus,

    [EnumMember(Value = "gpt-4.1-2025-04-14:eastus2")]
    Gpt4120250414Eastus2,

    [EnumMember(Value = "gpt-4.1-2025-04-14:eastus")]
    Gpt4120250414Eastus,

    [EnumMember(Value = "gpt-4.1-2025-04-14:westus3")]
    Gpt4120250414Westus3,

    [EnumMember(Value = "gpt-4.1-2025-04-14:northcentralus")]
    Gpt4120250414Northcentralus,

    [EnumMember(Value = "gpt-4.1-2025-04-14:southcentralus")]
    Gpt4120250414Southcentralus,

    [EnumMember(Value = "gpt-4.1-2025-04-14:westeurope")]
    Gpt4120250414Westeurope,

    [EnumMember(Value = "gpt-4.1-2025-04-14:germanywestcentral")]
    Gpt4120250414Germanywestcentral,

    [EnumMember(Value = "gpt-4.1-2025-04-14:polandcentral")]
    Gpt4120250414Polandcentral,

    [EnumMember(Value = "gpt-4.1-2025-04-14:spaincentral")]
    Gpt4120250414Spaincentral,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:westus")]
    Gpt41Mini20250414Westus,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:eastus2")]
    Gpt41Mini20250414Eastus2,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:eastus")]
    Gpt41Mini20250414Eastus,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:westus3")]
    Gpt41Mini20250414Westus3,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:northcentralus")]
    Gpt41Mini20250414Northcentralus,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:southcentralus")]
    Gpt41Mini20250414Southcentralus,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:westeurope")]
    Gpt41Mini20250414Westeurope,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:germanywestcentral")]
    Gpt41Mini20250414Germanywestcentral,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:polandcentral")]
    Gpt41Mini20250414Polandcentral,

    [EnumMember(Value = "gpt-4.1-mini-2025-04-14:spaincentral")]
    Gpt41Mini20250414Spaincentral,

    [EnumMember(Value = "gpt-4.1-nano-2025-04-14:westus")]
    Gpt41Nano20250414Westus,

    [EnumMember(Value = "gpt-4.1-nano-2025-04-14:eastus2")]
    Gpt41Nano20250414Eastus2,

    [EnumMember(Value = "gpt-4.1-nano-2025-04-14:westus3")]
    Gpt41Nano20250414Westus3,

    [EnumMember(Value = "gpt-4.1-nano-2025-04-14:northcentralus")]
    Gpt41Nano20250414Northcentralus,

    [EnumMember(Value = "gpt-4.1-nano-2025-04-14:southcentralus")]
    Gpt41Nano20250414Southcentralus,

    [EnumMember(Value = "gpt-4o-2024-11-20:swedencentral")]
    Gpt4O20241120Swedencentral,

    [EnumMember(Value = "gpt-4o-2024-11-20:westus")]
    Gpt4O20241120Westus,

    [EnumMember(Value = "gpt-4o-2024-11-20:eastus2")]
    Gpt4O20241120Eastus2,

    [EnumMember(Value = "gpt-4o-2024-11-20:eastus")]
    Gpt4O20241120Eastus,

    [EnumMember(Value = "gpt-4o-2024-11-20:westus3")]
    Gpt4O20241120Westus3,

    [EnumMember(Value = "gpt-4o-2024-11-20:southcentralus")]
    Gpt4O20241120Southcentralus,

    [EnumMember(Value = "gpt-4o-2024-11-20:westeurope")]
    Gpt4O20241120Westeurope,

    [EnumMember(Value = "gpt-4o-2024-11-20:germanywestcentral")]
    Gpt4O20241120Germanywestcentral,

    [EnumMember(Value = "gpt-4o-2024-11-20:polandcentral")]
    Gpt4O20241120Polandcentral,

    [EnumMember(Value = "gpt-4o-2024-11-20:spaincentral")]
    Gpt4O20241120Spaincentral,

    [EnumMember(Value = "gpt-4o-2024-08-06:westus")]
    Gpt4O20240806Westus,

    [EnumMember(Value = "gpt-4o-2024-08-06:westus3")]
    Gpt4O20240806Westus3,

    [EnumMember(Value = "gpt-4o-2024-08-06:eastus")]
    Gpt4O20240806Eastus,

    [EnumMember(Value = "gpt-4o-2024-08-06:eastus2")]
    Gpt4O20240806Eastus2,

    [EnumMember(Value = "gpt-4o-2024-08-06:northcentralus")]
    Gpt4O20240806Northcentralus,

    [EnumMember(Value = "gpt-4o-2024-08-06:southcentralus")]
    Gpt4O20240806Southcentralus,

    [EnumMember(Value = "gpt-4o-mini-2024-07-18:westus")]
    Gpt4OMini20240718Westus,

    [EnumMember(Value = "gpt-4o-mini-2024-07-18:westus3")]
    Gpt4OMini20240718Westus3,

    [EnumMember(Value = "gpt-4o-mini-2024-07-18:eastus")]
    Gpt4OMini20240718Eastus,

    [EnumMember(Value = "gpt-4o-mini-2024-07-18:eastus2")]
    Gpt4OMini20240718Eastus2,

    [EnumMember(Value = "gpt-4o-mini-2024-07-18:northcentralus")]
    Gpt4OMini20240718Northcentralus,

    [EnumMember(Value = "gpt-4o-mini-2024-07-18:southcentralus")]
    Gpt4OMini20240718Southcentralus,

    [EnumMember(Value = "gpt-4o-2024-05-13:eastus2")]
    Gpt4O20240513Eastus2,

    [EnumMember(Value = "gpt-4o-2024-05-13:eastus")]
    Gpt4O20240513Eastus,

    [EnumMember(Value = "gpt-4o-2024-05-13:northcentralus")]
    Gpt4O20240513Northcentralus,

    [EnumMember(Value = "gpt-4o-2024-05-13:southcentralus")]
    Gpt4O20240513Southcentralus,

    [EnumMember(Value = "gpt-4o-2024-05-13:westus3")]
    Gpt4O20240513Westus3,

    [EnumMember(Value = "gpt-4o-2024-05-13:westus")]
    Gpt4O20240513Westus,

    [EnumMember(Value = "gpt-4-turbo-2024-04-09:eastus2")]
    Gpt4Turbo20240409Eastus2,

    [EnumMember(Value = "gpt-4-0125-preview:eastus")]
    Gpt40125PreviewEastus,

    [EnumMember(Value = "gpt-4-0125-preview:northcentralus")]
    Gpt40125PreviewNorthcentralus,

    [EnumMember(Value = "gpt-4-0125-preview:southcentralus")]
    Gpt40125PreviewSouthcentralus,

    [EnumMember(Value = "gpt-4-1106-preview:australiaeast")]
    Gpt41106PreviewAustraliaeast,

    [EnumMember(Value = "gpt-4-1106-preview:canadaeast")]
    Gpt41106PreviewCanadaeast,

    [EnumMember(Value = "gpt-4-1106-preview:france")]
    Gpt41106PreviewFrance,

    [EnumMember(Value = "gpt-4-1106-preview:india")]
    Gpt41106PreviewIndia,

    [EnumMember(Value = "gpt-4-1106-preview:norway")]
    Gpt41106PreviewNorway,

    [EnumMember(Value = "gpt-4-1106-preview:swedencentral")]
    Gpt41106PreviewSwedencentral,

    [EnumMember(Value = "gpt-4-1106-preview:uk")]
    Gpt41106PreviewUk,

    [EnumMember(Value = "gpt-4-1106-preview:westus")]
    Gpt41106PreviewWestus,

    [EnumMember(Value = "gpt-4-1106-preview:westus3")]
    Gpt41106PreviewWestus3,

    [EnumMember(Value = "gpt-4-0613:canadaeast")]
    Gpt40613Canadaeast,

    [EnumMember(Value = "gpt-3.5-turbo-0125:canadaeast")]
    Gpt35Turbo0125Canadaeast,

    [EnumMember(Value = "gpt-3.5-turbo-0125:northcentralus")]
    Gpt35Turbo0125Northcentralus,

    [EnumMember(Value = "gpt-3.5-turbo-0125:southcentralus")]
    Gpt35Turbo0125Southcentralus,

    [EnumMember(Value = "gpt-3.5-turbo-1106:canadaeast")]
    Gpt35Turbo1106Canadaeast,

    [EnumMember(Value = "gpt-3.5-turbo-1106:westus")]
    Gpt35Turbo1106Westus,

    [EnumMember(Value = "gpt-4.1:australiaeast")]
    Gpt41Australiaeast,

    [EnumMember(Value = "gpt-4o:australiaeast")]
    Gpt4OAustraliaeast,

    [EnumMember(Value = "gpt-5.4-mini:australiaeast")]
    Gpt54MiniAustraliaeast,

    [EnumMember(Value = "gpt-5.6-luna:australiaeast")]
    Gpt56LunaAustraliaeast,

    [EnumMember(Value = "gpt-6-luna:australiaeast")]
    Gpt6LunaAustraliaeast,
}

internal class WorkflowOpenAiModelModelSerializer
    : global::System.Text.Json.Serialization.JsonConverter<WorkflowOpenAiModelModel>
{
    private static readonly global::System.Collections.Generic.Dictionary<
        string,
        WorkflowOpenAiModelModel
    > _stringToEnum = new()
    {
        { "gpt-6.2-sol", WorkflowOpenAiModelModel.Gpt62Sol },
        { "gpt-6.1-terra", WorkflowOpenAiModelModel.Gpt61Terra },
        { "gpt-6-luna", WorkflowOpenAiModelModel.Gpt6Luna },
        { "gpt-5.6-sol", WorkflowOpenAiModelModel.Gpt56Sol },
        { "gpt-5.6-terra", WorkflowOpenAiModelModel.Gpt56Terra },
        { "gpt-5.6-luna", WorkflowOpenAiModelModel.Gpt56Luna },
        { "gpt-5.5", WorkflowOpenAiModelModel.Gpt55 },
        { "chat-latest", WorkflowOpenAiModelModel.ChatLatest },
        { "gpt-5.4", WorkflowOpenAiModelModel.Gpt54 },
        { "gpt-5.4-mini", WorkflowOpenAiModelModel.Gpt54Mini },
        { "gpt-5.4-nano", WorkflowOpenAiModelModel.Gpt54Nano },
        { "gpt-5.2", WorkflowOpenAiModelModel.Gpt52 },
        { "gpt-5.2-chat-latest", WorkflowOpenAiModelModel.Gpt52ChatLatest },
        { "gpt-5.1", WorkflowOpenAiModelModel.Gpt51 },
        { "gpt-5.1-chat-latest", WorkflowOpenAiModelModel.Gpt51ChatLatest },
        { "gpt-5", WorkflowOpenAiModelModel.Gpt5 },
        { "gpt-5-chat-latest", WorkflowOpenAiModelModel.Gpt5ChatLatest },
        { "gpt-5-mini", WorkflowOpenAiModelModel.Gpt5Mini },
        { "gpt-5-nano", WorkflowOpenAiModelModel.Gpt5Nano },
        { "gpt-4.1-2025-04-14", WorkflowOpenAiModelModel.Gpt4120250414 },
        { "gpt-4.1-mini-2025-04-14", WorkflowOpenAiModelModel.Gpt41Mini20250414 },
        { "gpt-4.1-nano-2025-04-14", WorkflowOpenAiModelModel.Gpt41Nano20250414 },
        { "gpt-4.1", WorkflowOpenAiModelModel.Gpt41 },
        { "gpt-4.1-mini", WorkflowOpenAiModelModel.Gpt41Mini },
        { "gpt-4.1-nano", WorkflowOpenAiModelModel.Gpt41Nano },
        { "chatgpt-4o-latest", WorkflowOpenAiModelModel.Chatgpt4OLatest },
        { "o3", WorkflowOpenAiModelModel.O3 },
        { "o3-mini", WorkflowOpenAiModelModel.O3Mini },
        { "o4-mini", WorkflowOpenAiModelModel.O4Mini },
        { "o1-mini", WorkflowOpenAiModelModel.O1Mini },
        { "o1-mini-2024-09-12", WorkflowOpenAiModelModel.O1Mini20240912 },
        { "gpt-4o-mini-2024-07-18", WorkflowOpenAiModelModel.Gpt4OMini20240718 },
        { "gpt-4o-mini", WorkflowOpenAiModelModel.Gpt4OMini },
        { "gpt-4o", WorkflowOpenAiModelModel.Gpt4O },
        { "gpt-4o-2024-05-13", WorkflowOpenAiModelModel.Gpt4O20240513 },
        { "gpt-4o-2024-08-06", WorkflowOpenAiModelModel.Gpt4O20240806 },
        { "gpt-4o-2024-11-20", WorkflowOpenAiModelModel.Gpt4O20241120 },
        { "gpt-4-turbo", WorkflowOpenAiModelModel.Gpt4Turbo },
        { "gpt-4-turbo-2024-04-09", WorkflowOpenAiModelModel.Gpt4Turbo20240409 },
        { "gpt-4-turbo-preview", WorkflowOpenAiModelModel.Gpt4TurboPreview },
        { "gpt-4-0125-preview", WorkflowOpenAiModelModel.Gpt40125Preview },
        { "gpt-4-1106-preview", WorkflowOpenAiModelModel.Gpt41106Preview },
        { "gpt-4", WorkflowOpenAiModelModel.Gpt4 },
        { "gpt-4-0613", WorkflowOpenAiModelModel.Gpt40613 },
        { "gpt-3.5-turbo", WorkflowOpenAiModelModel.Gpt35Turbo },
        { "gpt-3.5-turbo-0125", WorkflowOpenAiModelModel.Gpt35Turbo0125 },
        { "gpt-3.5-turbo-1106", WorkflowOpenAiModelModel.Gpt35Turbo1106 },
        { "gpt-3.5-turbo-16k", WorkflowOpenAiModelModel.Gpt35Turbo16K },
        { "gpt-3.5-turbo-0613", WorkflowOpenAiModelModel.Gpt35Turbo0613 },
        { "gpt-6.1-terra:westus3", WorkflowOpenAiModelModel.Gpt61TerraWestus3 },
        { "gpt-5.6-luna:westus3", WorkflowOpenAiModelModel.Gpt56LunaWestus3 },
        { "gpt-5.6-terra:westus3", WorkflowOpenAiModelModel.Gpt56TerraWestus3 },
        { "gpt-5.6-sol:westus3", WorkflowOpenAiModelModel.Gpt56SolWestus3 },
        { "gpt-5.4:eastus2", WorkflowOpenAiModelModel.Gpt54Eastus2 },
        { "gpt-5.4:swedencentral", WorkflowOpenAiModelModel.Gpt54Swedencentral },
        { "gpt-5.4-mini:eastus2", WorkflowOpenAiModelModel.Gpt54MiniEastus2 },
        { "gpt-5.4-mini:swedencentral", WorkflowOpenAiModelModel.Gpt54MiniSwedencentral },
        { "gpt-5.4-nano:eastus2", WorkflowOpenAiModelModel.Gpt54NanoEastus2 },
        { "gpt-5.4-nano:swedencentral", WorkflowOpenAiModelModel.Gpt54NanoSwedencentral },
        { "gpt-5.2:eastus2", WorkflowOpenAiModelModel.Gpt52Eastus2 },
        { "gpt-5.2:swedencentral", WorkflowOpenAiModelModel.Gpt52Swedencentral },
        { "gpt-5.1:eastus2", WorkflowOpenAiModelModel.Gpt51Eastus2 },
        { "gpt-5.1:swedencentral", WorkflowOpenAiModelModel.Gpt51Swedencentral },
        { "gpt-5:eastus2", WorkflowOpenAiModelModel.Gpt5Eastus2 },
        { "gpt-5:swedencentral", WorkflowOpenAiModelModel.Gpt5Swedencentral },
        { "gpt-5:canadaeast", WorkflowOpenAiModelModel.Gpt5Canadaeast },
        { "gpt-5:eastus", WorkflowOpenAiModelModel.Gpt5Eastus },
        { "gpt-5:westeurope", WorkflowOpenAiModelModel.Gpt5Westeurope },
        { "gpt-5:germanywestcentral", WorkflowOpenAiModelModel.Gpt5Germanywestcentral },
        { "gpt-5:polandcentral", WorkflowOpenAiModelModel.Gpt5Polandcentral },
        { "gpt-5:spaincentral", WorkflowOpenAiModelModel.Gpt5Spaincentral },
        { "gpt-5-mini:eastus2", WorkflowOpenAiModelModel.Gpt5MiniEastus2 },
        { "gpt-5-mini:swedencentral", WorkflowOpenAiModelModel.Gpt5MiniSwedencentral },
        { "gpt-5-mini:westeurope", WorkflowOpenAiModelModel.Gpt5MiniWesteurope },
        { "gpt-5-mini:germanywestcentral", WorkflowOpenAiModelModel.Gpt5MiniGermanywestcentral },
        { "gpt-5-mini:polandcentral", WorkflowOpenAiModelModel.Gpt5MiniPolandcentral },
        { "gpt-5-mini:spaincentral", WorkflowOpenAiModelModel.Gpt5MiniSpaincentral },
        { "gpt-5-nano:eastus2", WorkflowOpenAiModelModel.Gpt5NanoEastus2 },
        { "gpt-5-nano:swedencentral", WorkflowOpenAiModelModel.Gpt5NanoSwedencentral },
        { "gpt-4.1-2025-04-14:westus", WorkflowOpenAiModelModel.Gpt4120250414Westus },
        { "gpt-4.1-2025-04-14:eastus2", WorkflowOpenAiModelModel.Gpt4120250414Eastus2 },
        { "gpt-4.1-2025-04-14:eastus", WorkflowOpenAiModelModel.Gpt4120250414Eastus },
        { "gpt-4.1-2025-04-14:westus3", WorkflowOpenAiModelModel.Gpt4120250414Westus3 },
        {
            "gpt-4.1-2025-04-14:northcentralus",
            WorkflowOpenAiModelModel.Gpt4120250414Northcentralus
        },
        {
            "gpt-4.1-2025-04-14:southcentralus",
            WorkflowOpenAiModelModel.Gpt4120250414Southcentralus
        },
        { "gpt-4.1-2025-04-14:westeurope", WorkflowOpenAiModelModel.Gpt4120250414Westeurope },
        {
            "gpt-4.1-2025-04-14:germanywestcentral",
            WorkflowOpenAiModelModel.Gpt4120250414Germanywestcentral
        },
        { "gpt-4.1-2025-04-14:polandcentral", WorkflowOpenAiModelModel.Gpt4120250414Polandcentral },
        { "gpt-4.1-2025-04-14:spaincentral", WorkflowOpenAiModelModel.Gpt4120250414Spaincentral },
        { "gpt-4.1-mini-2025-04-14:westus", WorkflowOpenAiModelModel.Gpt41Mini20250414Westus },
        { "gpt-4.1-mini-2025-04-14:eastus2", WorkflowOpenAiModelModel.Gpt41Mini20250414Eastus2 },
        { "gpt-4.1-mini-2025-04-14:eastus", WorkflowOpenAiModelModel.Gpt41Mini20250414Eastus },
        { "gpt-4.1-mini-2025-04-14:westus3", WorkflowOpenAiModelModel.Gpt41Mini20250414Westus3 },
        {
            "gpt-4.1-mini-2025-04-14:northcentralus",
            WorkflowOpenAiModelModel.Gpt41Mini20250414Northcentralus
        },
        {
            "gpt-4.1-mini-2025-04-14:southcentralus",
            WorkflowOpenAiModelModel.Gpt41Mini20250414Southcentralus
        },
        {
            "gpt-4.1-mini-2025-04-14:westeurope",
            WorkflowOpenAiModelModel.Gpt41Mini20250414Westeurope
        },
        {
            "gpt-4.1-mini-2025-04-14:germanywestcentral",
            WorkflowOpenAiModelModel.Gpt41Mini20250414Germanywestcentral
        },
        {
            "gpt-4.1-mini-2025-04-14:polandcentral",
            WorkflowOpenAiModelModel.Gpt41Mini20250414Polandcentral
        },
        {
            "gpt-4.1-mini-2025-04-14:spaincentral",
            WorkflowOpenAiModelModel.Gpt41Mini20250414Spaincentral
        },
        { "gpt-4.1-nano-2025-04-14:westus", WorkflowOpenAiModelModel.Gpt41Nano20250414Westus },
        { "gpt-4.1-nano-2025-04-14:eastus2", WorkflowOpenAiModelModel.Gpt41Nano20250414Eastus2 },
        { "gpt-4.1-nano-2025-04-14:westus3", WorkflowOpenAiModelModel.Gpt41Nano20250414Westus3 },
        {
            "gpt-4.1-nano-2025-04-14:northcentralus",
            WorkflowOpenAiModelModel.Gpt41Nano20250414Northcentralus
        },
        {
            "gpt-4.1-nano-2025-04-14:southcentralus",
            WorkflowOpenAiModelModel.Gpt41Nano20250414Southcentralus
        },
        { "gpt-4o-2024-11-20:swedencentral", WorkflowOpenAiModelModel.Gpt4O20241120Swedencentral },
        { "gpt-4o-2024-11-20:westus", WorkflowOpenAiModelModel.Gpt4O20241120Westus },
        { "gpt-4o-2024-11-20:eastus2", WorkflowOpenAiModelModel.Gpt4O20241120Eastus2 },
        { "gpt-4o-2024-11-20:eastus", WorkflowOpenAiModelModel.Gpt4O20241120Eastus },
        { "gpt-4o-2024-11-20:westus3", WorkflowOpenAiModelModel.Gpt4O20241120Westus3 },
        {
            "gpt-4o-2024-11-20:southcentralus",
            WorkflowOpenAiModelModel.Gpt4O20241120Southcentralus
        },
        { "gpt-4o-2024-11-20:westeurope", WorkflowOpenAiModelModel.Gpt4O20241120Westeurope },
        {
            "gpt-4o-2024-11-20:germanywestcentral",
            WorkflowOpenAiModelModel.Gpt4O20241120Germanywestcentral
        },
        { "gpt-4o-2024-11-20:polandcentral", WorkflowOpenAiModelModel.Gpt4O20241120Polandcentral },
        { "gpt-4o-2024-11-20:spaincentral", WorkflowOpenAiModelModel.Gpt4O20241120Spaincentral },
        { "gpt-4o-2024-08-06:westus", WorkflowOpenAiModelModel.Gpt4O20240806Westus },
        { "gpt-4o-2024-08-06:westus3", WorkflowOpenAiModelModel.Gpt4O20240806Westus3 },
        { "gpt-4o-2024-08-06:eastus", WorkflowOpenAiModelModel.Gpt4O20240806Eastus },
        { "gpt-4o-2024-08-06:eastus2", WorkflowOpenAiModelModel.Gpt4O20240806Eastus2 },
        {
            "gpt-4o-2024-08-06:northcentralus",
            WorkflowOpenAiModelModel.Gpt4O20240806Northcentralus
        },
        {
            "gpt-4o-2024-08-06:southcentralus",
            WorkflowOpenAiModelModel.Gpt4O20240806Southcentralus
        },
        { "gpt-4o-mini-2024-07-18:westus", WorkflowOpenAiModelModel.Gpt4OMini20240718Westus },
        { "gpt-4o-mini-2024-07-18:westus3", WorkflowOpenAiModelModel.Gpt4OMini20240718Westus3 },
        { "gpt-4o-mini-2024-07-18:eastus", WorkflowOpenAiModelModel.Gpt4OMini20240718Eastus },
        { "gpt-4o-mini-2024-07-18:eastus2", WorkflowOpenAiModelModel.Gpt4OMini20240718Eastus2 },
        {
            "gpt-4o-mini-2024-07-18:northcentralus",
            WorkflowOpenAiModelModel.Gpt4OMini20240718Northcentralus
        },
        {
            "gpt-4o-mini-2024-07-18:southcentralus",
            WorkflowOpenAiModelModel.Gpt4OMini20240718Southcentralus
        },
        { "gpt-4o-2024-05-13:eastus2", WorkflowOpenAiModelModel.Gpt4O20240513Eastus2 },
        { "gpt-4o-2024-05-13:eastus", WorkflowOpenAiModelModel.Gpt4O20240513Eastus },
        {
            "gpt-4o-2024-05-13:northcentralus",
            WorkflowOpenAiModelModel.Gpt4O20240513Northcentralus
        },
        {
            "gpt-4o-2024-05-13:southcentralus",
            WorkflowOpenAiModelModel.Gpt4O20240513Southcentralus
        },
        { "gpt-4o-2024-05-13:westus3", WorkflowOpenAiModelModel.Gpt4O20240513Westus3 },
        { "gpt-4o-2024-05-13:westus", WorkflowOpenAiModelModel.Gpt4O20240513Westus },
        { "gpt-4-turbo-2024-04-09:eastus2", WorkflowOpenAiModelModel.Gpt4Turbo20240409Eastus2 },
        { "gpt-4-0125-preview:eastus", WorkflowOpenAiModelModel.Gpt40125PreviewEastus },
        {
            "gpt-4-0125-preview:northcentralus",
            WorkflowOpenAiModelModel.Gpt40125PreviewNorthcentralus
        },
        {
            "gpt-4-0125-preview:southcentralus",
            WorkflowOpenAiModelModel.Gpt40125PreviewSouthcentralus
        },
        {
            "gpt-4-1106-preview:australiaeast",
            WorkflowOpenAiModelModel.Gpt41106PreviewAustraliaeast
        },
        { "gpt-4-1106-preview:canadaeast", WorkflowOpenAiModelModel.Gpt41106PreviewCanadaeast },
        { "gpt-4-1106-preview:france", WorkflowOpenAiModelModel.Gpt41106PreviewFrance },
        { "gpt-4-1106-preview:india", WorkflowOpenAiModelModel.Gpt41106PreviewIndia },
        { "gpt-4-1106-preview:norway", WorkflowOpenAiModelModel.Gpt41106PreviewNorway },
        {
            "gpt-4-1106-preview:swedencentral",
            WorkflowOpenAiModelModel.Gpt41106PreviewSwedencentral
        },
        { "gpt-4-1106-preview:uk", WorkflowOpenAiModelModel.Gpt41106PreviewUk },
        { "gpt-4-1106-preview:westus", WorkflowOpenAiModelModel.Gpt41106PreviewWestus },
        { "gpt-4-1106-preview:westus3", WorkflowOpenAiModelModel.Gpt41106PreviewWestus3 },
        { "gpt-4-0613:canadaeast", WorkflowOpenAiModelModel.Gpt40613Canadaeast },
        { "gpt-3.5-turbo-0125:canadaeast", WorkflowOpenAiModelModel.Gpt35Turbo0125Canadaeast },
        {
            "gpt-3.5-turbo-0125:northcentralus",
            WorkflowOpenAiModelModel.Gpt35Turbo0125Northcentralus
        },
        {
            "gpt-3.5-turbo-0125:southcentralus",
            WorkflowOpenAiModelModel.Gpt35Turbo0125Southcentralus
        },
        { "gpt-3.5-turbo-1106:canadaeast", WorkflowOpenAiModelModel.Gpt35Turbo1106Canadaeast },
        { "gpt-3.5-turbo-1106:westus", WorkflowOpenAiModelModel.Gpt35Turbo1106Westus },
        { "gpt-4.1:australiaeast", WorkflowOpenAiModelModel.Gpt41Australiaeast },
        { "gpt-4o:australiaeast", WorkflowOpenAiModelModel.Gpt4OAustraliaeast },
        { "gpt-5.4-mini:australiaeast", WorkflowOpenAiModelModel.Gpt54MiniAustraliaeast },
        { "gpt-5.6-luna:australiaeast", WorkflowOpenAiModelModel.Gpt56LunaAustraliaeast },
        { "gpt-6-luna:australiaeast", WorkflowOpenAiModelModel.Gpt6LunaAustraliaeast },
    };

    private static readonly global::System.Collections.Generic.Dictionary<
        WorkflowOpenAiModelModel,
        string
    > _enumToString = new()
    {
        { WorkflowOpenAiModelModel.Gpt62Sol, "gpt-6.2-sol" },
        { WorkflowOpenAiModelModel.Gpt61Terra, "gpt-6.1-terra" },
        { WorkflowOpenAiModelModel.Gpt6Luna, "gpt-6-luna" },
        { WorkflowOpenAiModelModel.Gpt56Sol, "gpt-5.6-sol" },
        { WorkflowOpenAiModelModel.Gpt56Terra, "gpt-5.6-terra" },
        { WorkflowOpenAiModelModel.Gpt56Luna, "gpt-5.6-luna" },
        { WorkflowOpenAiModelModel.Gpt55, "gpt-5.5" },
        { WorkflowOpenAiModelModel.ChatLatest, "chat-latest" },
        { WorkflowOpenAiModelModel.Gpt54, "gpt-5.4" },
        { WorkflowOpenAiModelModel.Gpt54Mini, "gpt-5.4-mini" },
        { WorkflowOpenAiModelModel.Gpt54Nano, "gpt-5.4-nano" },
        { WorkflowOpenAiModelModel.Gpt52, "gpt-5.2" },
        { WorkflowOpenAiModelModel.Gpt52ChatLatest, "gpt-5.2-chat-latest" },
        { WorkflowOpenAiModelModel.Gpt51, "gpt-5.1" },
        { WorkflowOpenAiModelModel.Gpt51ChatLatest, "gpt-5.1-chat-latest" },
        { WorkflowOpenAiModelModel.Gpt5, "gpt-5" },
        { WorkflowOpenAiModelModel.Gpt5ChatLatest, "gpt-5-chat-latest" },
        { WorkflowOpenAiModelModel.Gpt5Mini, "gpt-5-mini" },
        { WorkflowOpenAiModelModel.Gpt5Nano, "gpt-5-nano" },
        { WorkflowOpenAiModelModel.Gpt4120250414, "gpt-4.1-2025-04-14" },
        { WorkflowOpenAiModelModel.Gpt41Mini20250414, "gpt-4.1-mini-2025-04-14" },
        { WorkflowOpenAiModelModel.Gpt41Nano20250414, "gpt-4.1-nano-2025-04-14" },
        { WorkflowOpenAiModelModel.Gpt41, "gpt-4.1" },
        { WorkflowOpenAiModelModel.Gpt41Mini, "gpt-4.1-mini" },
        { WorkflowOpenAiModelModel.Gpt41Nano, "gpt-4.1-nano" },
        { WorkflowOpenAiModelModel.Chatgpt4OLatest, "chatgpt-4o-latest" },
        { WorkflowOpenAiModelModel.O3, "o3" },
        { WorkflowOpenAiModelModel.O3Mini, "o3-mini" },
        { WorkflowOpenAiModelModel.O4Mini, "o4-mini" },
        { WorkflowOpenAiModelModel.O1Mini, "o1-mini" },
        { WorkflowOpenAiModelModel.O1Mini20240912, "o1-mini-2024-09-12" },
        { WorkflowOpenAiModelModel.Gpt4OMini20240718, "gpt-4o-mini-2024-07-18" },
        { WorkflowOpenAiModelModel.Gpt4OMini, "gpt-4o-mini" },
        { WorkflowOpenAiModelModel.Gpt4O, "gpt-4o" },
        { WorkflowOpenAiModelModel.Gpt4O20240513, "gpt-4o-2024-05-13" },
        { WorkflowOpenAiModelModel.Gpt4O20240806, "gpt-4o-2024-08-06" },
        { WorkflowOpenAiModelModel.Gpt4O20241120, "gpt-4o-2024-11-20" },
        { WorkflowOpenAiModelModel.Gpt4Turbo, "gpt-4-turbo" },
        { WorkflowOpenAiModelModel.Gpt4Turbo20240409, "gpt-4-turbo-2024-04-09" },
        { WorkflowOpenAiModelModel.Gpt4TurboPreview, "gpt-4-turbo-preview" },
        { WorkflowOpenAiModelModel.Gpt40125Preview, "gpt-4-0125-preview" },
        { WorkflowOpenAiModelModel.Gpt41106Preview, "gpt-4-1106-preview" },
        { WorkflowOpenAiModelModel.Gpt4, "gpt-4" },
        { WorkflowOpenAiModelModel.Gpt40613, "gpt-4-0613" },
        { WorkflowOpenAiModelModel.Gpt35Turbo, "gpt-3.5-turbo" },
        { WorkflowOpenAiModelModel.Gpt35Turbo0125, "gpt-3.5-turbo-0125" },
        { WorkflowOpenAiModelModel.Gpt35Turbo1106, "gpt-3.5-turbo-1106" },
        { WorkflowOpenAiModelModel.Gpt35Turbo16K, "gpt-3.5-turbo-16k" },
        { WorkflowOpenAiModelModel.Gpt35Turbo0613, "gpt-3.5-turbo-0613" },
        { WorkflowOpenAiModelModel.Gpt61TerraWestus3, "gpt-6.1-terra:westus3" },
        { WorkflowOpenAiModelModel.Gpt56LunaWestus3, "gpt-5.6-luna:westus3" },
        { WorkflowOpenAiModelModel.Gpt56TerraWestus3, "gpt-5.6-terra:westus3" },
        { WorkflowOpenAiModelModel.Gpt56SolWestus3, "gpt-5.6-sol:westus3" },
        { WorkflowOpenAiModelModel.Gpt54Eastus2, "gpt-5.4:eastus2" },
        { WorkflowOpenAiModelModel.Gpt54Swedencentral, "gpt-5.4:swedencentral" },
        { WorkflowOpenAiModelModel.Gpt54MiniEastus2, "gpt-5.4-mini:eastus2" },
        { WorkflowOpenAiModelModel.Gpt54MiniSwedencentral, "gpt-5.4-mini:swedencentral" },
        { WorkflowOpenAiModelModel.Gpt54NanoEastus2, "gpt-5.4-nano:eastus2" },
        { WorkflowOpenAiModelModel.Gpt54NanoSwedencentral, "gpt-5.4-nano:swedencentral" },
        { WorkflowOpenAiModelModel.Gpt52Eastus2, "gpt-5.2:eastus2" },
        { WorkflowOpenAiModelModel.Gpt52Swedencentral, "gpt-5.2:swedencentral" },
        { WorkflowOpenAiModelModel.Gpt51Eastus2, "gpt-5.1:eastus2" },
        { WorkflowOpenAiModelModel.Gpt51Swedencentral, "gpt-5.1:swedencentral" },
        { WorkflowOpenAiModelModel.Gpt5Eastus2, "gpt-5:eastus2" },
        { WorkflowOpenAiModelModel.Gpt5Swedencentral, "gpt-5:swedencentral" },
        { WorkflowOpenAiModelModel.Gpt5Canadaeast, "gpt-5:canadaeast" },
        { WorkflowOpenAiModelModel.Gpt5Eastus, "gpt-5:eastus" },
        { WorkflowOpenAiModelModel.Gpt5Westeurope, "gpt-5:westeurope" },
        { WorkflowOpenAiModelModel.Gpt5Germanywestcentral, "gpt-5:germanywestcentral" },
        { WorkflowOpenAiModelModel.Gpt5Polandcentral, "gpt-5:polandcentral" },
        { WorkflowOpenAiModelModel.Gpt5Spaincentral, "gpt-5:spaincentral" },
        { WorkflowOpenAiModelModel.Gpt5MiniEastus2, "gpt-5-mini:eastus2" },
        { WorkflowOpenAiModelModel.Gpt5MiniSwedencentral, "gpt-5-mini:swedencentral" },
        { WorkflowOpenAiModelModel.Gpt5MiniWesteurope, "gpt-5-mini:westeurope" },
        { WorkflowOpenAiModelModel.Gpt5MiniGermanywestcentral, "gpt-5-mini:germanywestcentral" },
        { WorkflowOpenAiModelModel.Gpt5MiniPolandcentral, "gpt-5-mini:polandcentral" },
        { WorkflowOpenAiModelModel.Gpt5MiniSpaincentral, "gpt-5-mini:spaincentral" },
        { WorkflowOpenAiModelModel.Gpt5NanoEastus2, "gpt-5-nano:eastus2" },
        { WorkflowOpenAiModelModel.Gpt5NanoSwedencentral, "gpt-5-nano:swedencentral" },
        { WorkflowOpenAiModelModel.Gpt4120250414Westus, "gpt-4.1-2025-04-14:westus" },
        { WorkflowOpenAiModelModel.Gpt4120250414Eastus2, "gpt-4.1-2025-04-14:eastus2" },
        { WorkflowOpenAiModelModel.Gpt4120250414Eastus, "gpt-4.1-2025-04-14:eastus" },
        { WorkflowOpenAiModelModel.Gpt4120250414Westus3, "gpt-4.1-2025-04-14:westus3" },
        {
            WorkflowOpenAiModelModel.Gpt4120250414Northcentralus,
            "gpt-4.1-2025-04-14:northcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt4120250414Southcentralus,
            "gpt-4.1-2025-04-14:southcentralus"
        },
        { WorkflowOpenAiModelModel.Gpt4120250414Westeurope, "gpt-4.1-2025-04-14:westeurope" },
        {
            WorkflowOpenAiModelModel.Gpt4120250414Germanywestcentral,
            "gpt-4.1-2025-04-14:germanywestcentral"
        },
        { WorkflowOpenAiModelModel.Gpt4120250414Polandcentral, "gpt-4.1-2025-04-14:polandcentral" },
        { WorkflowOpenAiModelModel.Gpt4120250414Spaincentral, "gpt-4.1-2025-04-14:spaincentral" },
        { WorkflowOpenAiModelModel.Gpt41Mini20250414Westus, "gpt-4.1-mini-2025-04-14:westus" },
        { WorkflowOpenAiModelModel.Gpt41Mini20250414Eastus2, "gpt-4.1-mini-2025-04-14:eastus2" },
        { WorkflowOpenAiModelModel.Gpt41Mini20250414Eastus, "gpt-4.1-mini-2025-04-14:eastus" },
        { WorkflowOpenAiModelModel.Gpt41Mini20250414Westus3, "gpt-4.1-mini-2025-04-14:westus3" },
        {
            WorkflowOpenAiModelModel.Gpt41Mini20250414Northcentralus,
            "gpt-4.1-mini-2025-04-14:northcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt41Mini20250414Southcentralus,
            "gpt-4.1-mini-2025-04-14:southcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt41Mini20250414Westeurope,
            "gpt-4.1-mini-2025-04-14:westeurope"
        },
        {
            WorkflowOpenAiModelModel.Gpt41Mini20250414Germanywestcentral,
            "gpt-4.1-mini-2025-04-14:germanywestcentral"
        },
        {
            WorkflowOpenAiModelModel.Gpt41Mini20250414Polandcentral,
            "gpt-4.1-mini-2025-04-14:polandcentral"
        },
        {
            WorkflowOpenAiModelModel.Gpt41Mini20250414Spaincentral,
            "gpt-4.1-mini-2025-04-14:spaincentral"
        },
        { WorkflowOpenAiModelModel.Gpt41Nano20250414Westus, "gpt-4.1-nano-2025-04-14:westus" },
        { WorkflowOpenAiModelModel.Gpt41Nano20250414Eastus2, "gpt-4.1-nano-2025-04-14:eastus2" },
        { WorkflowOpenAiModelModel.Gpt41Nano20250414Westus3, "gpt-4.1-nano-2025-04-14:westus3" },
        {
            WorkflowOpenAiModelModel.Gpt41Nano20250414Northcentralus,
            "gpt-4.1-nano-2025-04-14:northcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt41Nano20250414Southcentralus,
            "gpt-4.1-nano-2025-04-14:southcentralus"
        },
        { WorkflowOpenAiModelModel.Gpt4O20241120Swedencentral, "gpt-4o-2024-11-20:swedencentral" },
        { WorkflowOpenAiModelModel.Gpt4O20241120Westus, "gpt-4o-2024-11-20:westus" },
        { WorkflowOpenAiModelModel.Gpt4O20241120Eastus2, "gpt-4o-2024-11-20:eastus2" },
        { WorkflowOpenAiModelModel.Gpt4O20241120Eastus, "gpt-4o-2024-11-20:eastus" },
        { WorkflowOpenAiModelModel.Gpt4O20241120Westus3, "gpt-4o-2024-11-20:westus3" },
        {
            WorkflowOpenAiModelModel.Gpt4O20241120Southcentralus,
            "gpt-4o-2024-11-20:southcentralus"
        },
        { WorkflowOpenAiModelModel.Gpt4O20241120Westeurope, "gpt-4o-2024-11-20:westeurope" },
        {
            WorkflowOpenAiModelModel.Gpt4O20241120Germanywestcentral,
            "gpt-4o-2024-11-20:germanywestcentral"
        },
        { WorkflowOpenAiModelModel.Gpt4O20241120Polandcentral, "gpt-4o-2024-11-20:polandcentral" },
        { WorkflowOpenAiModelModel.Gpt4O20241120Spaincentral, "gpt-4o-2024-11-20:spaincentral" },
        { WorkflowOpenAiModelModel.Gpt4O20240806Westus, "gpt-4o-2024-08-06:westus" },
        { WorkflowOpenAiModelModel.Gpt4O20240806Westus3, "gpt-4o-2024-08-06:westus3" },
        { WorkflowOpenAiModelModel.Gpt4O20240806Eastus, "gpt-4o-2024-08-06:eastus" },
        { WorkflowOpenAiModelModel.Gpt4O20240806Eastus2, "gpt-4o-2024-08-06:eastus2" },
        {
            WorkflowOpenAiModelModel.Gpt4O20240806Northcentralus,
            "gpt-4o-2024-08-06:northcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt4O20240806Southcentralus,
            "gpt-4o-2024-08-06:southcentralus"
        },
        { WorkflowOpenAiModelModel.Gpt4OMini20240718Westus, "gpt-4o-mini-2024-07-18:westus" },
        { WorkflowOpenAiModelModel.Gpt4OMini20240718Westus3, "gpt-4o-mini-2024-07-18:westus3" },
        { WorkflowOpenAiModelModel.Gpt4OMini20240718Eastus, "gpt-4o-mini-2024-07-18:eastus" },
        { WorkflowOpenAiModelModel.Gpt4OMini20240718Eastus2, "gpt-4o-mini-2024-07-18:eastus2" },
        {
            WorkflowOpenAiModelModel.Gpt4OMini20240718Northcentralus,
            "gpt-4o-mini-2024-07-18:northcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt4OMini20240718Southcentralus,
            "gpt-4o-mini-2024-07-18:southcentralus"
        },
        { WorkflowOpenAiModelModel.Gpt4O20240513Eastus2, "gpt-4o-2024-05-13:eastus2" },
        { WorkflowOpenAiModelModel.Gpt4O20240513Eastus, "gpt-4o-2024-05-13:eastus" },
        {
            WorkflowOpenAiModelModel.Gpt4O20240513Northcentralus,
            "gpt-4o-2024-05-13:northcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt4O20240513Southcentralus,
            "gpt-4o-2024-05-13:southcentralus"
        },
        { WorkflowOpenAiModelModel.Gpt4O20240513Westus3, "gpt-4o-2024-05-13:westus3" },
        { WorkflowOpenAiModelModel.Gpt4O20240513Westus, "gpt-4o-2024-05-13:westus" },
        { WorkflowOpenAiModelModel.Gpt4Turbo20240409Eastus2, "gpt-4-turbo-2024-04-09:eastus2" },
        { WorkflowOpenAiModelModel.Gpt40125PreviewEastus, "gpt-4-0125-preview:eastus" },
        {
            WorkflowOpenAiModelModel.Gpt40125PreviewNorthcentralus,
            "gpt-4-0125-preview:northcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt40125PreviewSouthcentralus,
            "gpt-4-0125-preview:southcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt41106PreviewAustraliaeast,
            "gpt-4-1106-preview:australiaeast"
        },
        { WorkflowOpenAiModelModel.Gpt41106PreviewCanadaeast, "gpt-4-1106-preview:canadaeast" },
        { WorkflowOpenAiModelModel.Gpt41106PreviewFrance, "gpt-4-1106-preview:france" },
        { WorkflowOpenAiModelModel.Gpt41106PreviewIndia, "gpt-4-1106-preview:india" },
        { WorkflowOpenAiModelModel.Gpt41106PreviewNorway, "gpt-4-1106-preview:norway" },
        {
            WorkflowOpenAiModelModel.Gpt41106PreviewSwedencentral,
            "gpt-4-1106-preview:swedencentral"
        },
        { WorkflowOpenAiModelModel.Gpt41106PreviewUk, "gpt-4-1106-preview:uk" },
        { WorkflowOpenAiModelModel.Gpt41106PreviewWestus, "gpt-4-1106-preview:westus" },
        { WorkflowOpenAiModelModel.Gpt41106PreviewWestus3, "gpt-4-1106-preview:westus3" },
        { WorkflowOpenAiModelModel.Gpt40613Canadaeast, "gpt-4-0613:canadaeast" },
        { WorkflowOpenAiModelModel.Gpt35Turbo0125Canadaeast, "gpt-3.5-turbo-0125:canadaeast" },
        {
            WorkflowOpenAiModelModel.Gpt35Turbo0125Northcentralus,
            "gpt-3.5-turbo-0125:northcentralus"
        },
        {
            WorkflowOpenAiModelModel.Gpt35Turbo0125Southcentralus,
            "gpt-3.5-turbo-0125:southcentralus"
        },
        { WorkflowOpenAiModelModel.Gpt35Turbo1106Canadaeast, "gpt-3.5-turbo-1106:canadaeast" },
        { WorkflowOpenAiModelModel.Gpt35Turbo1106Westus, "gpt-3.5-turbo-1106:westus" },
        { WorkflowOpenAiModelModel.Gpt41Australiaeast, "gpt-4.1:australiaeast" },
        { WorkflowOpenAiModelModel.Gpt4OAustraliaeast, "gpt-4o:australiaeast" },
        { WorkflowOpenAiModelModel.Gpt54MiniAustraliaeast, "gpt-5.4-mini:australiaeast" },
        { WorkflowOpenAiModelModel.Gpt56LunaAustraliaeast, "gpt-5.6-luna:australiaeast" },
        { WorkflowOpenAiModelModel.Gpt6LunaAustraliaeast, "gpt-6-luna:australiaeast" },
    };

    public override WorkflowOpenAiModelModel Read(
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
        WorkflowOpenAiModelModel value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WriteStringValue(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : null
        );
    }

    public override WorkflowOpenAiModelModel ReadAsPropertyName(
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
        WorkflowOpenAiModelModel value,
        global::System.Text.Json.JsonSerializerOptions options
    )
    {
        writer.WritePropertyName(
            _enumToString.TryGetValue(value, out var stringValue) ? stringValue : value.ToString()
        );
    }
}
