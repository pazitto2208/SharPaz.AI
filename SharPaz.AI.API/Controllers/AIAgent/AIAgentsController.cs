using SharPaz.AI.Application.Abstractions.A2A;
using A2ASdk = A2A;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace SharPaz.AI.API.Controllers.AIAgent;

[ApiController]
[Route("api/ai-agents")]
public sealed class AIAgentsController(IA2AService a2aService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List configured agent cards")]
    [EndpointDescription("Returns the A2A agent cards for all configured agents using the A2A JSON representation.")]
    [SwaggerOperation(
        OperationId = nameof(GetAgentCards),
        Summary = "List configured agent cards",
        Description = "Returns the A2A agent cards for all configured agents using the A2A JSON representation.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The configured A2A agent cards.", typeof(List<A2ASdk.AgentCard>))]
    [ProducesResponseType(typeof(List<A2ASdk.AgentCard>), StatusCodes.Status200OK)]
    [Produces("application/json")]
    public async Task<ActionResult<List<A2ASdk.AgentCard>>> GetAgentCards(CancellationToken cancellationToken)
    {
        var agentCards = await a2aService.GetWellKnownAgentCardsAsync(cancellationToken);
        string agentCardsJson = System.Text.Json.JsonSerializer.Serialize(agentCards, A2ASdk.A2AJsonUtilities.DefaultOptions);
        return Content(agentCardsJson, "application/json");
    }
}