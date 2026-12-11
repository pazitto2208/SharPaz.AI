using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Dtos.AIAgent;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SharPaz.AI.API.Controllers.AIAgent;

[ApiController]
[Route("api/ai-agents/{agentName}/configurations")]
public sealed class AIAgentConfigurationsController(IAIAgentConfigurationService configurationService) : ControllerBase
{
    [HttpGet("active")]
    [EndpointSummary("Get an agent's active configuration")]
    [EndpointDescription("Returns the active configuration for the specified agent, if one is configured.")]
    [SwaggerOperation(
        OperationId = nameof(GetActiveConfigurationByAgentName),
        Summary = "Get an agent's active configuration",
        Description = "Returns the active configuration for the specified agent, if one is configured.")]
    [ProducesResponseType(typeof(AIAgentConfigurationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIAgentConfigurationDto>> GetActiveConfigurationByAgentName(
        [FromRoute, SwaggerParameter("Name of the configured agent.", Required = true)] string agentName,
        CancellationToken cancellationToken)
    {
        var configuration = await configurationService.GetActiveByAgentNameAsync(agentName, cancellationToken);
        if (configuration is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Agent configuration not found.");

        return Ok(configuration);
    }

    [HttpGet]
    [EndpointSummary("List an agent's configurations")]
    [EndpointDescription("Returns all saved configurations for the specified agent, including their activation state.")]
    [SwaggerOperation(
        OperationId = nameof(GetConfigurationsByAgentName),
        Summary = "List an agent's configurations",
        Description = "Returns all saved configurations for the specified agent, including their activation state.")]
    [ProducesResponseType(typeof(List<AIAgentConfigurationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AIAgentConfigurationDto>>> GetConfigurationsByAgentName(
        [FromRoute] string agentName,
        CancellationToken cancellationToken)
    {
        var configurations = await configurationService.GetAllByAgentNameAsync(agentName, cancellationToken);
        return Ok(configurations);
    }
}
