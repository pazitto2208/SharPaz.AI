using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Dtos.AIAgent;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SharPaz.AI.API.Controllers.AIAgent;

[ApiController]
[Route("api/ai-agents/apis")]
public sealed class AIAgentApiController(IAIAgentApiService apiService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List AI agent APIs")]
    [EndpointDescription("Returns all configured AI agent API records.")]
    [SwaggerOperation(
        OperationId = nameof(GetApis),
        Summary = "List AI agent APIs",
        Description = "Returns all configured AI agent API records.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The API records.", typeof(List<AIAgentApiDto>))]
    [ProducesResponseType(typeof(List<AIAgentApiDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AIAgentApiDto>>> GetApis(CancellationToken cancellationToken)
    {
        var apis = await apiService.GetAllAsync(cancellationToken);
        return Ok(apis);
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get an AI agent API")]
    [EndpointDescription("Returns the API record identified by its ID.")]
    [SwaggerOperation(
        OperationId = nameof(GetApiById),
        Summary = "Get an AI agent API",
        Description = "Returns the API record identified by its ID.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The API record.", typeof(AIAgentApiDto))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No API record exists with the specified ID.")]
    [ProducesResponseType(typeof(AIAgentApiDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIAgentApiDto>> GetApiById(
        [FromRoute, SwaggerParameter("Unique ID of the API record.", Required = true)] Guid id,
        CancellationToken cancellationToken)
    {
        var api = await apiService.GetByIdAsync(id, cancellationToken);
        if (api is null) return NotFound();
        return Ok(api);
    }

    [HttpPost]
    [EndpointSummary("Create an AI agent API")]
    [EndpointDescription("Creates an API record. The request must include the record ID and creation timestamp.")]
    [SwaggerOperation(
        OperationId = nameof(CreateApi),
        Summary = "Create an AI agent API",
        Description = "Creates an API record. The request must include the record ID and creation timestamp.")]
    [SwaggerResponse(StatusCodes.Status201Created, "The API record was created.", typeof(AIAgentApiDto))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The request body is invalid.", typeof(ValidationProblemDetails))]
    [ProducesResponseType(typeof(AIAgentApiDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AIAgentApiDto>> CreateApi(
        [FromBody, SwaggerParameter("API record, including its ID, name, API type, optional endpoint and key, and creation timestamp.", Required = true)] AIAgentApiDto api,
        CancellationToken cancellationToken)
    {
        if (api is null) return BadRequest("An API record is required.");
        await apiService.InsertOneAsync(api, cancellationToken);
        return CreatedAtAction(nameof(GetApiById), new { id = api.Id }, api);
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update an AI agent API")]
    [EndpointDescription("Updates an existing API record. Its ID and creation timestamp are preserved.")]
    [SwaggerOperation(
        OperationId = nameof(UpdateApi),
        Summary = "Update an AI agent API",
        Description = "Updates an existing API record. Its ID and creation timestamp are preserved.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The API record was updated.", typeof(AIAgentApiDto))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The request body is invalid.", typeof(ValidationProblemDetails))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No API record exists with the specified ID.")]
    [ProducesResponseType(typeof(AIAgentApiDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIAgentApiDto>> UpdateApi(
        [FromRoute, SwaggerParameter("Unique ID of the API record to update.", Required = true)] Guid id,
        [FromBody, SwaggerParameter("Updated API record, with the existing record ID.", Required = true)] AIAgentApiDto api,
        CancellationToken cancellationToken)
    {
        if (api is null) return BadRequest("An API record is required.");
        if (api.Id != id) return BadRequest("The API ID in the route must match the ID in the request body.");
        await apiService.UpdateOneAsync(api, cancellationToken);
        return Ok(api);
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete an AI agent API")]
    [EndpointDescription("Deletes the API record identified by its ID.")]
    [SwaggerOperation(
        OperationId = nameof(DeleteApi),
        Summary = "Delete an AI agent API",
        Description = "Deletes the API record identified by its ID.")]
    [SwaggerResponse(StatusCodes.Status204NoContent, "The API record was deleted.")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No API record exists with the specified ID.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteApi(
        [FromRoute, SwaggerParameter("Unique ID of the API record to delete.", Required = true)] Guid id,
        CancellationToken cancellationToken)
    {
        await apiService.DeleteByIdAsync(id, cancellationToken);
        return NoContent();
    }
}