using SharPaz.AI.Application.Dtos.Conversation;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SharPaz.AI.API.Controllers.AIAgent;

[ApiController]
[Route("api/ai-agents/{agentName}")]
public class AIAgentConversationController(Application.Abstractions.Conversation.IConversationService conversationService) : ControllerBase
{
    [HttpGet("conversations")]
    [EndpointSummary("List conversations by agent name")]
    [EndpointDescription("Returns all conversations by agent.")]
    [SwaggerOperation(
        OperationId = nameof(GetAllByAgentName),
        Summary = "List conversations by agent name",
        Description = "Returns all conversations by agent.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The conversations.", typeof(List<ConversationDto>))]
    [ProducesResponseType(typeof(List<ConversationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ConversationDto>>> GetAllByAgentName(
        [FromRoute, SwaggerParameter("Configured name of the agent that conversation was created.", Required = true)] string agentName,
        CancellationToken cancellationToken
    )
    {
        var conversations = await conversationService.GetAllByAgentNameAsync(agentName, cancellationToken);
        return Ok(conversations);
    }
}
