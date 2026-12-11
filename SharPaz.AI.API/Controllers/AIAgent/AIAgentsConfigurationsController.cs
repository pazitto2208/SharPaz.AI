using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Dtos.AIAgent;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SharPaz.AI.API.Controllers.AIAgent;

[ApiController]
[Route("api/ai-agents/configurations")]
public sealed class AIAgentsConfigurationsController(IAIAgentConfigurationService configurationService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List AI agent configurations")]
    [EndpointDescription("Returns all configured agent-to-API and model associations.")]
    [SwaggerOperation(
        OperationId = nameof(GetConfigurations),
        Summary = "List AI agent configurations",
        Description = "Returns all configured agent-to-API and model associations.")]
    [ProducesResponseType(typeof(List<AIAgentConfigurationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AIAgentConfigurationDto>>> GetConfigurations(CancellationToken cancellationToken)
    {
        var configurations = await configurationService.GetAllAsync(cancellationToken);
        return Ok(configurations);
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get an AI agent configuration")]
    [EndpointDescription("Returns the agent configuration identified by its ID.")]
    [SwaggerOperation(
        OperationId = nameof(GetConfigurationById),
        Summary = "Get an AI agent configuration",
        Description = "Returns the agent configuration identified by its ID.")]
    [ProducesResponseType(typeof(AIAgentConfigurationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIAgentConfigurationDto>> GetConfigurationById(
        [FromRoute, SwaggerParameter("Unique ID of the configuration.", Required = true)] Guid id,
        CancellationToken cancellationToken)
    {
        var configuration = await configurationService.GetByIdAsync(id, cancellationToken);
        if (configuration is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Agent configuration not found.");

        return Ok(configuration);
    }

    [HttpPost]
    [EndpointSummary("Create an AI agent configuration")]
    [EndpointDescription("Associates an agent with an existing API record and a model. Include the configuration ID and creation timestamp.")]
    [SwaggerOperation(
        OperationId = nameof(CreateConfiguration),
        Summary = "Create an AI agent configuration",
        Description = "Associates an agent with an existing API record and a model. Include the configuration ID and creation timestamp.")]
    [ProducesResponseType(typeof(AIAgentConfigurationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AIAgentConfigurationDto>> CreateConfiguration(
        [FromBody, SwaggerParameter("Agent configuration referencing an existing API record.", Required = true)] AIAgentConfigurationDto configuration,
        CancellationToken cancellationToken)
    {
        await configurationService.InsertOneAsync(configuration, cancellationToken);
        return CreatedAtAction(nameof(GetConfigurationById), new { id = configuration.Id }, configuration);
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update an AI agent configuration")]
    [EndpointDescription("Updates an existing agent configuration. The route and body IDs must match.")]
    [SwaggerOperation(
        OperationId = nameof(UpdateConfiguration),
        Summary = "Update an AI agent configuration",
        Description = "Updates an existing agent configuration. The route and body IDs must match.")]
    [ProducesResponseType(typeof(AIAgentConfigurationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AIAgentConfigurationDto>> UpdateConfiguration(
        [FromRoute, SwaggerParameter("Unique ID of the configuration.", Required = true)] Guid id,
        [FromBody, SwaggerParameter("Updated agent configuration.", Required = true)] AIAgentConfigurationDto configuration,
        CancellationToken cancellationToken)
    {
        if (configuration.Id != id)
        {
            ModelState.AddModelError(nameof(configuration.Id), "The configuration ID in the route must match the ID in the request body.");
            return ValidationProblem(ModelState);
        }

        await configurationService.UpdateOneAsync(configuration, cancellationToken);
        return Ok(configuration);
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete an AI agent configuration")]
    [EndpointDescription("Deletes the agent configuration identified by its ID.")]
    [SwaggerOperation(
        OperationId = nameof(DeleteConfiguration),
        Summary = "Delete an AI agent configuration",
        Description = "Deletes the agent configuration identified by its ID.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteConfiguration(
        [FromRoute, SwaggerParameter("Unique ID of the configuration to delete.", Required = true)] Guid id,
        CancellationToken cancellationToken)
    {
        await configurationService.DeleteByIdAsync(id, cancellationToken);
        return NoContent();
    }
}
