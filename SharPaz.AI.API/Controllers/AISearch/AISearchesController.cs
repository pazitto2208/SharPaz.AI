using SharPaz.AI.Application.Abstractions.AISearch;
using SharPaz.AI.Application.Dtos.AISearch;
using SharPaz.AI.API.Requests.AISearch;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SharPaz.AI.API.Controllers.AISearch;

[ApiController]
[Route("api/ai-searches")]
public sealed class AISearchesController(IAISearchService searchService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List AI searches")]
    [EndpointDescription("Returns all configured AI search indexes.")]
    [ProducesResponseType(typeof(List<AISearchDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AISearchDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await searchService.GetAllAsync(cancellationToken));

    [HttpGet("{searchId:guid}")]
    [EndpointSummary("Get an AI search")]
    [EndpointDescription("Returns the AI search index identified by its ID.")]
    [ProducesResponseType(typeof(AISearchDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AISearchDto>> GetById(Guid searchId, CancellationToken cancellationToken)
    {
        var search = await searchService.GetByIdAsync(searchId, cancellationToken);
        return search is null ? NotFound() : Ok(search);
    }

    [HttpPost]
    [EndpointSummary("Create an AI search")]
    [EndpointDescription("Creates an AI search index.")]
    [ProducesResponseType(typeof(AISearchDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<AISearchDto>> Create(AISearchDto search, CancellationToken cancellationToken)
    {
        await searchService.InsertOneAsync(search, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { searchId = search.Id }, search);
    }

    [HttpPut("{searchId:guid}")]
    [EndpointSummary("Update an AI search")]
    [EndpointDescription("Updates the AI search index identified by its ID. The route and request body IDs must match.")]
    [ProducesResponseType(typeof(AISearchDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AISearchDto>> Update(Guid searchId, AISearchDto search, CancellationToken cancellationToken)
    {
        if (search.Id != searchId)
            return BadRequest("The search ID in the route must match the ID in the request body.");
        await searchService.UpdateOneAsync(search, cancellationToken);
        return Ok(search);
    }

    [HttpDelete("{searchId:guid}")]
    [EndpointSummary("Delete an AI search")]
    [EndpointDescription("Deletes the AI search index identified by its ID.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid searchId, CancellationToken cancellationToken)
    {
        await searchService.DeleteByIdAsync(searchId, cancellationToken);
        return NoContent();
    }

    [HttpPost("{searchId:guid}/query")]
    [EndpointSummary("Search an AI search index")]
    [EndpointDescription("Search the specified index using text, vector, or hybrid mode.")]
    [SwaggerOperation(Summary = "Search an AI search index", Description = "Search the specified index using text, vector, or hybrid mode.")]
    [ProducesResponseType(typeof(List<AISearchResultDto<AISearchDocumentDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AISearchResultDto<AISearchDocumentDto>>>> Query(
        Guid searchId,
        AISearchQueryRequest request,
        CancellationToken cancellationToken)
    {
        var results = await searchService.QueryAsync(searchId, request.Query, request.Top, request.SearchType, cancellationToken);
        return Ok(results);
    }
}
