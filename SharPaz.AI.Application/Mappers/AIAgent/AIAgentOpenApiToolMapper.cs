using SharPaz.AI.Application.Dtos.AIAgent;
using SharPaz.AI.Application.Enums.AIAgent;
using SharPaz.AI.DataAccess.Entities.AIAgent;

namespace SharPaz.AI.Application.Mappers.AIAgent;

public static class AIAgentOpenApiToolMapper
{
    public static AIAgentOpenApiToolDto ToDto(this AIAgentOpenApiToolEntity entity) => new()
    {
        Id = entity.Id,
        AgentName = entity.AgentName,
        Title = entity.Title,
        Description = entity.Description,
        OpenApiUrl = entity.OpenApiUrl,
        AuthenticationType = Enum.Parse<AIAgentOpenApiToolAuthenticationTypeEnum>(
            entity.AuthenticationType,
            ignoreCase: true),
        ApiKeyHeaderName = entity.ApiKeyHeaderName,
        AuthenticationSecret = entity.AuthenticationSecret,
        CreatedAt = entity.CreatedAt,
    };

    public static AIAgentOpenApiToolEntity ToEntity(this AIAgentOpenApiToolDto dto) => new()
    {
        Id = dto.Id,
        AgentName = dto.AgentName,
        Title = dto.Title,
        Description = dto.Description,
        OpenApiUrl = dto.OpenApiUrl,
        AuthenticationType = dto.AuthenticationType.ToString(),
        ApiKeyHeaderName = dto.ApiKeyHeaderName,
        AuthenticationSecret = dto.AuthenticationSecret,
        CreatedAt = dto.CreatedAt,
    };
}
