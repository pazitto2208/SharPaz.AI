namespace SharPaz.AI.DataAccess.Entities.AIAgent;

public sealed class AIAgentOpenApiToolEntity : BaseEntity
{
    public required string AgentName { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string OpenApiUrl { get; set; }
    public required string AuthenticationType { get; set; }
    public string? ApiKeyHeaderName { get; set; }
    public string? AuthenticationSecret { get; set; }
}
