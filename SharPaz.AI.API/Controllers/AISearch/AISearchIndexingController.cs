using SharPaz.AI.Application.Abstractions.AISearch;
using SharPaz.AI.Application.Dtos.AISearch;
using Microsoft.AspNetCore.Mvc;

namespace SharPaz.AI.API.Controllers.AISearch;

[ApiController]
[Route("api/ai-searches/{searchId:guid}/indexing")]
public sealed class AISearchIndexingController(IAISearchIndexingService indexingService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List latest document indexing records")]
    [EndpointDescription("Returns the latest indexing record for each document in the specified AI search index.")]
    [ProducesResponseType(typeof(List<AISearchIndexingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AISearchIndexingDto>>> GetAllLatest(
        Guid searchId,
        CancellationToken cancellationToken) =>
        Ok(await indexingService.GetAllLatestAsync(searchId, cancellationToken));

    [HttpGet("{id:guid}")]
    [EndpointSummary("Get an indexing record")]
    [EndpointDescription("Returns the AI search indexing record identified by its ID.")]
    [ProducesResponseType(typeof(AISearchIndexingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AISearchIndexingDto>> GetById(
        Guid searchId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var indexing = await indexingService.GetByIdAsync(id, cancellationToken);
        return indexing is null || indexing.AISearchId != searchId
            ? NotFound()
            : Ok(indexing);
    }

    [HttpGet("documents/{documentId:guid}")]
    [EndpointSummary("List document indexing records")]
    [EndpointDescription("Returns all indexing records for a document in the specified AI search index.")]
    [ProducesResponseType(typeof(List<AISearchIndexingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AISearchIndexingDto>>> GetAllByDocumentId(
        Guid searchId,
        Guid documentId,
        CancellationToken cancellationToken) =>
        Ok(await indexingService.GetAllByDocumentIdAsync(searchId, documentId, cancellationToken));

    [HttpGet("documents/{documentId:guid}/latest")]
    [EndpointSummary("Get latest document indexing record")]
    [EndpointDescription("Returns the latest indexing record for a document in the specified AI search index.")]
    [ProducesResponseType(typeof(List<AISearchIndexingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AISearchIndexingDto>>> GetLatestByDocumentId(
        Guid searchId,
        Guid documentId,
        CancellationToken cancellationToken) =>
        Ok(await indexingService.GetLatestByDocumentIdAsync(searchId, documentId, cancellationToken));

    [HttpDelete("documents/{documentId:guid}")]
    [EndpointSummary("Delete document indexing records")]
    [EndpointDescription("Deletes all indexing records for a document in the specified AI search index.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteByDocumentId(
        Guid searchId,
        Guid documentId,
        CancellationToken cancellationToken)
    {
        await indexingService.DeleteByDocumentIdAsync(searchId, documentId, cancellationToken);
        return NoContent();
    }
}
