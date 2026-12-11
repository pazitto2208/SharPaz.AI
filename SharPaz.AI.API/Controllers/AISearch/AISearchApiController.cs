using SharPaz.AI.Application.Abstractions.AISearch;
using SharPaz.AI.Application.Dtos.AISearch;
using Microsoft.AspNetCore.Mvc;

namespace SharPaz.AI.API.Controllers.AISearch;

[ApiController]
[Route("api/ai-searches/apis")]
public sealed class AISearchApiController(IAISearchApiService apiService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List search APIs")]
    [EndpointDescription("Returns all configured AI search API records.")]
    public async Task<ActionResult<List<AISearchApiDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await apiService.GetAllAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get a search API")]
    [EndpointDescription("Returns the AI search API record identified by its ID.")]
    public async Task<ActionResult<AISearchApiDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var api = await apiService.GetByIdAsync(id, cancellationToken);
        return api is null ? NotFound() : Ok(api);
    }

    [HttpPost]
    [EndpointSummary("Create a search API")]
    [EndpointDescription("Creates an AI search API record.")]
    public async Task<ActionResult<AISearchApiDto>> Create(AISearchApiDto api, CancellationToken cancellationToken)
    {
        await apiService.InsertOneAsync(api, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = api.Id }, api);
    }

    [HttpPut("{id:guid}")]
    [EndpointSummary("Update a search API")]
    [EndpointDescription("Updates the AI search API record identified by its ID. The route and request body IDs must match.")]
    public async Task<ActionResult<AISearchApiDto>> Update(Guid id, AISearchApiDto api, CancellationToken cancellationToken)
    {
        if (api.Id != id)
            return BadRequest("The API ID in the route must match the ID in the request body.");
        await apiService.UpdateOneAsync(api, cancellationToken);
        return Ok(api);
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete a search API")]
    [EndpointDescription("Deletes the AI search API record identified by its ID.")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await apiService.DeleteByIdAsync(id, cancellationToken);
        return NoContent();
    }
}
