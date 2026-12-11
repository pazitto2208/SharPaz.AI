using System.Text.Json;
using SharPaz.AI.Application.Dtos.Conversation;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using A2ASdk = A2A;

namespace SharPaz.AI.API.Controllers.Conversation;

[ApiController]
[Route("api/conversations")]
public sealed class ConversationController(Application.Abstractions.Conversation.IConversationService conversationService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List conversations")]
    [EndpointDescription("Returns all conversations.")]
    [SwaggerOperation(
        OperationId = nameof(GetAll),
        Summary = "List conversations",
        Description = "Returns all conversations.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The conversations.", typeof(List<ConversationDto>))]
    [ProducesResponseType(typeof(List<ConversationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ConversationDto>>> GetAll(CancellationToken cancellationToken)
    {
        var conversations = await conversationService.GetAllAsync(cancellationToken);
        return Ok(conversations);
    }

    [HttpGet("{id:guid}/messages")]
    [EndpointSummary("Download conversation messages")]
    [EndpointDescription("Returns all messages in the conversation using the A2A message format.")]
    [Produces("application/a2a+json")]
    [SwaggerOperation(
        OperationId = nameof(GetChatMessages),
        Summary = "Download conversation messages",
        Description = "Returns all messages in the conversation using the A2A message format.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The conversation messages in A2A format.", typeof(List<A2ASdk.Message>))]
    [ProducesResponseType(typeof(List<A2ASdk.Message>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetChatMessages(
        [FromRoute, SwaggerParameter("Unique ID of the conversation.", Required = true)] Guid id,
        CancellationToken cancellationToken)
    {
        var messages = await conversationService.GetA2AMessagesAsync(id, cancellationToken);
        var response = JsonSerializer.Serialize(messages, A2ASdk.A2AJsonUtilities.DefaultOptions);
        return Content(response, "application/a2a+json");
    }

    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete a conversation")]
    [EndpointDescription("Deletes the conversation identified by its ID.")]
    [SwaggerOperation(
        OperationId = nameof(Delete),
        Summary = "Delete a conversation",
        Description = "Deletes the conversation identified by its ID.")]
    [SwaggerResponse(StatusCodes.Status204NoContent, "The conversation was deleted.")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No conversation exists with the specified ID.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromRoute, SwaggerParameter("Unique ID of the conversation to delete.", Required = true)] Guid id,
        CancellationToken cancellationToken)
    {
        await conversationService.DeleteByIdAsync(id, cancellationToken);
        return NoContent();
    }
}