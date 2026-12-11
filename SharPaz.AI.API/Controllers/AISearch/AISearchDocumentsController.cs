using SharPaz.AI.Application.Abstractions.AISearch;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SharPaz.AI.API.Controllers.AISearch;

[ApiController]
[Route("api/ai-searches/{searchId:guid}/documents")]
public sealed class AISearchDocumentsController(IAISearchDocumentService searchDocumentService) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Upload documents to an AI search index")]
    [EndpointDescription("Uploads and indexes a document file for the specified AI search index.")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload(
        Guid searchId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest("A non-empty file is required.");

        var filename = Path.GetFileName(file.FileName);
        if (string.IsNullOrWhiteSpace(filename))
            return BadRequest("The uploaded file must have a name.");

        await using var stream = file.OpenReadStream();
        var parentId = await searchDocumentService.UploadAsync(searchId, filename, stream, cancellationToken);
        return Ok(new { parentId });
    }

    [HttpDelete("{parentId:guid}")]
    [EndpointSummary("Delete an indexed document")]
    [EndpointDescription("Deletes the indexed document identified by its parent ID from the specified AI search index.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteByParentIdAsync(
        Guid searchId,
        [FromRoute, SwaggerParameter("Id of the indexed document to delete.")] Guid parentId,
        CancellationToken cancellationToken)
    {
        await searchDocumentService.DeleteByParentIdAsync(searchId, parentId, cancellationToken);
        return NoContent();
    }
}
