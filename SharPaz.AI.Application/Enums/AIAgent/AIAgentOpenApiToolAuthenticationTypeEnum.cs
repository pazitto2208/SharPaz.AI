using System.Text.Json.Serialization;

namespace SharPaz.AI.Application.Enums.AIAgent;

[JsonConverter(typeof(JsonStringEnumConverter<AIAgentOpenApiToolAuthenticationTypeEnum>))]
public enum AIAgentOpenApiToolAuthenticationTypeEnum
{
    None,
    ApiKey,
    Bearer,
}
