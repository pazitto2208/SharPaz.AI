using SharPaz.AI.Application.Dtos.AIAgent;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SharPaz.AI.API.Controllers.AIAgent;

[ApiController]
[Route("api/ai-agents/{agentName}/instructions")]
public sealed class AIAgentInstructionsController(Application.Abstractions.AIAgent.IAIAgentInstructionsService instructionsService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List an agent's instructions")]
    [EndpointDescription("Returns all instruction records configured for the specified agent.")]
    [SwaggerOperation(
        OperationId = nameof(GetAgentInstructions),
        Summary = "List an agent's instructions",
        Description = "Returns all instruction records configured for the specified agent.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The agent's instruction records.", typeof(List<AIAgentInstructionsDto>))]
    [ProducesResponseType(typeof(List<AIAgentInstructionsDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AIAgentInstructionsDto>>> GetAgentInstructions(
        [FromRoute, SwaggerParameter("Configured name of the agent.", Required = true)] string agentName,
        CancellationToken cancellationToken)
    {
        var instructions = await instructionsService.GetByAgentNameAsync(agentName, cancellationToken);
        return Ok(instructions);
    }    
    
    [HttpGet("active")]
    [EndpointSummary("Get an agent's active instructions")]
    [EndpointDescription("Returns the active instruction record for the specified agent, if one is configured.")]
    [SwaggerOperation(
        OperationId = nameof(GetActiveInstructions),
        Summary = "Get an agent's active instructions",
        Description = "Returns the active instruction record for the specified agent, if one is configured.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The active instruction record.", typeof(AIAgentInstructionsDto))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No active instruction record is configured for the agent.")]
    [ProducesResponseType(typeof(AIAgentInstructionsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIAgentInstructionsDto>> GetActiveInstructions(
        [FromRoute, SwaggerParameter("Configured name of the agent.", Required = true)] string agentName,
        CancellationToken cancellationToken)
    {
        var instructions = await instructionsService.GetActiveByAgentNameAsync(agentName, cancellationToken);
        if (instructions is null) return NotFound();
        return Ok(instructions);
    }

    [HttpPost]
    [EndpointSummary("Create an agent instruction record")]
    [EndpointDescription("Creates an instruction record for the agent in the route. The request must include the record ID and creation timestamp.")]
    [SwaggerOperation(
        OperationId = nameof(CreateInstructions),
        Summary = "Create an agent instruction record",
        Description = "Creates an instruction record for the agent in the route. The request must include the record ID and creation timestamp.")]
    [SwaggerResponse(StatusCodes.Status201Created, "The instruction record was created.", typeof(AIAgentInstructionsDto))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The request body is invalid.", typeof(ValidationProblemDetails))]
    [ProducesResponseType(typeof(AIAgentInstructionsDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AIAgentInstructionsDto>> CreateInstructions(
        [FromRoute, SwaggerParameter("Configured name of the agent that owns these instructions.", Required = true)] string agentName,
        [FromBody, SwaggerParameter("Instruction record, including its ID, agent name, name, text, activation state, and creation timestamp.", Required = true)] AIAgentInstructionsDto instructions,
        CancellationToken cancellationToken)
    {
        if (instructions is null) return BadRequest("An instruction record is required.");
        if (instructions.AgentName != agentName) return BadRequest("The agent name in the route must match the agent name in the request body.");
        await instructionsService.InsertOneAsync(instructions, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, instructions);
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update an agent instruction record")]
    [EndpointDescription("Updates an existing instruction record. The route ID and agent name identify the record; its ID and creation timestamp are preserved.")]
    [SwaggerOperation(
        OperationId = nameof(UpdateInstructions),
        Summary = "Update an agent instruction record",
        Description = "Updates an existing instruction record. The route ID and agent name identify the record; its ID and creation timestamp are preserved.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The instruction record was updated.", typeof(AIAgentInstructionsDto))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The request body is invalid.", typeof(ValidationProblemDetails))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No instruction record exists with the specified ID.")]
    [ProducesResponseType(typeof(AIAgentInstructionsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIAgentInstructionsDto>> UpdateInstructions(
        [FromRoute, SwaggerParameter("Unique ID of the instruction record to update.", Required = true)] Guid id,
        [FromRoute, SwaggerParameter("Configured name of the agent that owns this instruction record.", Required = true)] string agentName,
        [FromBody, SwaggerParameter("Updated instruction name, text, and activation state, with the existing record ID and creation timestamp.", Required = true)] AIAgentInstructionsDto instructions,
        CancellationToken cancellationToken)
    {
        if (instructions is null) return BadRequest("An instruction record is required.");
        if (instructions.Id != id) return BadRequest("The instruction ID in the route must match the ID in the request body.");
        if (instructions.AgentName != agentName) return BadRequest("The agent name in the route must match the agent name in the request body.");
        await instructionsService.UpdateOneAsync(instructions, cancellationToken);
        return Ok(instructions);
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete an agent instruction record")]
    [EndpointDescription("Deletes the instruction record identified by its ID and agent name.")]
    [SwaggerOperation(
        OperationId = nameof(DeleteInstructions),
        Summary = "Delete an agent instruction record",
        Description = "Deletes the instruction record identified by its ID and agent name.")]
    [SwaggerResponse(StatusCodes.Status204NoContent, "The instruction record was deleted.")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No instruction record exists with the specified ID.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteInstructions(
        [FromRoute, SwaggerParameter("Unique ID of the instruction record to delete.", Required = true)] Guid id,
        [FromRoute, SwaggerParameter("Configured name of the agent that owns the instruction record.", Required = true)] string agentName,
        CancellationToken cancellationToken)
    {
        await instructionsService.DeleteByIdAsync(id, cancellationToken);
        return NoContent();
    }
}