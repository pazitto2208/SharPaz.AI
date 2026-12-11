using System.Text.Json.Serialization;
using SharPaz.AI.Application.Enums.AIAgent;

namespace SharPaz.AI.Application.Dtos.AIAgent;

public sealed class AIAgentOpenApiToolDto
{
    public required Guid Id { get; set; }
    public required string AgentName { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string OpenApiUrl { get; set; }
    public required AIAgentOpenApiToolAuthenticationTypeEnum AuthenticationType { get; set; }
    public string? ApiKeyHeaderName { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
    public string? AuthenticationSecret { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
