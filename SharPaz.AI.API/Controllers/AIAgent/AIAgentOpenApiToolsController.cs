using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Dtos.AIAgent;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SharPaz.AI.API.Controllers.AIAgent;

[ApiController]
[Route("api/ai-agents/{agentName}/tools/openapi")]
public sealed class AIAgentOpenApiToolsController(IAIAgentOpenApiToolService toolService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List an agent's OpenAPI tools")]
    [EndpointDescription("Returns OpenAPI tool configuration without authentication secrets.")]
    [SwaggerOperation(
        OperationId = nameof(GetTools),
        Summary = "List an agent's OpenAPI tools",
        Description = "Returns OpenAPI tool configuration without authentication secrets.")]
    [ProducesResponseType(typeof(List<AIAgentOpenApiToolDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AIAgentOpenApiToolDto>>> GetTools(
        [FromRoute] string agentName,
        CancellationToken cancellationToken)
    {
        var tools = await toolService.GetByAgentNameAsync(agentName, cancellationToken);
        return Ok(tools);
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get an agent's OpenAPI tool")]
    [EndpointDescription("Returns one OpenAPI tool configuration without its authentication secret.")]
    [SwaggerOperation(
        OperationId = nameof(GetToolById),
        Summary = "Get an agent's OpenAPI tool",
        Description = "Returns one OpenAPI tool configuration without its authentication secret.")]
    [ProducesResponseType(typeof(AIAgentOpenApiToolDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIAgentOpenApiToolDto>> GetToolById(
        [FromRoute] string agentName,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var tool = await toolService.GetByIdAsync(agentName, id, cancellationToken);
        return tool is null ? NotFound() : Ok(tool);
    }

    [HttpPost]
    [EndpointSummary("Create an agent's OpenAPI tool")]
    [EndpointDescription("Creates an OpenAPI tool configuration. Authentication secrets are accepted only in the request and are never returned.")]
    [SwaggerOperation(
        OperationId = nameof(CreateTool),
        Summary = "Create an agent's OpenAPI tool",
        Description = "Creates an OpenAPI tool configuration. Authentication secrets are accepted only in the request and are never returned.")]
    [ProducesResponseType(typeof(AIAgentOpenApiToolDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AIAgentOpenApiToolDto>> CreateTool(
        [FromRoute] string agentName,
        [FromBody] AIAgentOpenApiToolDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (request.AgentName != agentName)
                return BadRequest("The agent name in the route must match the agent name in the request body.");

            var tool = await toolService.CreateAsync(agentName, request, cancellationToken);
            return CreatedAtAction(nameof(GetToolById), new { agentName, id = tool.Id }, tool);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid OpenAPI tool configuration",
                Detail = exception.Message,
            });
        }
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update an agent's OpenAPI tool")]
    [EndpointDescription("Updates an OpenAPI tool configuration. Leave the authentication secret empty to preserve it, or set authentication type to none to clear it.")]
    [SwaggerOperation(
        OperationId = nameof(UpdateTool),
        Summary = "Update an agent's OpenAPI tool",
        Description = "Updates an OpenAPI tool configuration. Leave the authentication secret empty to preserve it, or set authentication type to none to clear it.")]
    [ProducesResponseType(typeof(AIAgentOpenApiToolDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIAgentOpenApiToolDto>> UpdateTool(
        [FromRoute] string agentName,
        [FromRoute] Guid id,
        [FromBody] AIAgentOpenApiToolDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            if (request.Id != id)
                return BadRequest("The tool ID in the route must match the ID in the request body.");
            if (request.AgentName != agentName)
                return BadRequest("The agent name in the route must match the agent name in the request body.");

            var tool = await toolService.UpdateAsync(agentName, id, request, cancellationToken);
            return tool is null ? NotFound() : Ok(tool);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid OpenAPI tool configuration",
                Detail = exception.Message,
            });
        }
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete an agent's OpenAPI tool")]
    [EndpointDescription("Deletes one OpenAPI tool configuration.")]
    [SwaggerOperation(
        OperationId = nameof(DeleteTool),
        Summary = "Delete an agent's OpenAPI tool",
        Description = "Deletes one OpenAPI tool configuration.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTool(
        [FromRoute] string agentName,
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await toolService.DeleteAsync(agentName, id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
