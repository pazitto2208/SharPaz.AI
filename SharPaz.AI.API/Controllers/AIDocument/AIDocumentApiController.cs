using SharPaz.AI.Application.Abstractions.AIDocument;
using SharPaz.AI.Application.Dtos.AIDocument;
using Microsoft.AspNetCore.Mvc;

namespace SharPaz.AI.API.Controllers.AIDocument;

[ApiController]
[Route("api/ai-documents/apis")]
public sealed class AIDocumentApiController(IAIDocumentApiService apiService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List document APIs")]
    [EndpointDescription("Returns all configured document API records.")]
    [ProducesResponseType(typeof(List<AIDocumentApiDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AIDocumentApiDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await apiService.GetAllAsync(cancellationToken));

    [HttpGet("active")]
    [EndpointSummary("Get the active document API")]
    [EndpointDescription("Returns the currently active document API, if one is configured.")]
    [ProducesResponseType(typeof(AIDocumentApiDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIDocumentApiDto>> GetActive(CancellationToken cancellationToken)
    {
        var api = await apiService.GetActiveAsync(cancellationToken);
        return api is null ? NotFound() : Ok(api);
    }

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get a document API")]
    [EndpointDescription("Returns the document API record identified by its ID.")]
    [ProducesResponseType(typeof(AIDocumentApiDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIDocumentApiDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var api = await apiService.GetByIdAsync(id, cancellationToken);
        return api is null ? NotFound() : Ok(api);
    }

    [HttpPost]
    [EndpointSummary("Create a document API")]
    [EndpointDescription("Creates a document API record.")]
    [ProducesResponseType(typeof(AIDocumentApiDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<AIDocumentApiDto>> Create(AIDocumentApiDto api, CancellationToken cancellationToken)
    {
        await apiService.InsertOneAsync(api, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = api.Id }, api);
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update a document API")]
    [EndpointDescription("Updates the document API record identified by its ID. The route and request body IDs must match.")]
    [ProducesResponseType(typeof(AIDocumentApiDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AIDocumentApiDto>> Update(
        Guid id,
        AIDocumentApiDto api,
        CancellationToken cancellationToken)
    {
        if (api.Id != id)
            return BadRequest("The API ID in the route must match the ID in the request body.");

        await apiService.UpdateOneAsync(api, cancellationToken);
        return Ok(api);
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete a document API")]
    [EndpointDescription("Deletes the document API record identified by its ID.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await apiService.DeleteByIdAsync(id, cancellationToken);
        return NoContent();
    }
}
