using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using A2AShaPaz = SharPaz.AI.Application.Abstractions.A2A;
using A2ASdk = A2A;

namespace SharPaz.AI.API.Controllers.AIAgent;

[ApiController]
[Route("api/ai-agents/{agentName}")]
public class AIAgentController : ControllerBase
{
    private readonly A2AShaPaz.IA2AService _a2aService;

    public AIAgentController(A2AShaPaz.IA2AService a2aService)
    {
        _a2aService = a2aService;
    }

    [HttpGet]
    [EndpointSummary("Get an agent card")]
    [EndpointDescription("Returns the A2A agent card for the specified agent, including its identity, capabilities, and supported interfaces.")]
    [SwaggerOperation(
        OperationId = nameof(GetAgentCard),
        Summary = "Get an agent card",
        Description = "Returns the A2A agent card for the specified agent, including its identity, capabilities, and supported interfaces.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The agent card was retrieved successfully.", typeof(A2ASdk.AgentCard))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No agent card is configured for the specified agent.", typeof(string))]
    [ProducesResponseType(typeof(A2ASdk.AgentCard), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [Produces("application/json")]
    public async Task<IActionResult> GetAgentCard(
        [FromRoute, SwaggerParameter("Configured name of the agent whose card should be returned.", Required = true)] string agentName,
        CancellationToken cancellationToken)
    {
        var agentCard = await _a2aService.GetWellKnownAgentCardAsync(agentName, cancellationToken);
        if (agentCard is null)
        {
            return NotFound($"No agent card is configured for '{agentName}'.");
        }
        string agentCardJson = JsonSerializer.Serialize(agentCard, A2ASdk.A2AJsonUtilities.DefaultOptions);
        return Content(agentCardJson, "application/json");
    }

    [HttpPost("message:send")]
    [EndpointSummary("Send a message to an agent")]
    [EndpointDescription("Sends an A2A message to the specified agent and returns the completed response as application/a2a+json.")]
    [Consumes("application/a2a+json")]
    [Produces("application/a2a+json")]
    [SwaggerOperation(
        OperationId = nameof(SendMessage),
        Summary = "Send a message to an agent",
        Description = "Sends an A2A message to the specified agent and returns the completed response as application/a2a+json.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The A2A send-message response returned by the agent.", typeof(A2ASdk.SendMessageResponse))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The request body is missing or invalid, or the agent could not process the request.", typeof(string))]
    [ProducesResponseType(typeof(A2ASdk.SendMessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SendMessage(
        [FromRoute, SwaggerParameter("Configured name of the agent that will receive the message.", Required = true)] string agentName,
        [FromBody, SwaggerParameter("A2A message request. Use the application/a2a+json content type.", Required = true)] A2ASdk.SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return BadRequest("A message request body is required.");
        }

        try
        {
            A2ASdk.SendMessageResponse response = await _a2aService.SendMessageAsync(agentName, request, cancellationToken);
            string responseString = JsonSerializer.Serialize(response, A2ASdk.A2AJsonUtilities.DefaultOptions);
            return Content(responseString, "application/a2a+json");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "The agent could not process the message.");
        }
    }

    [HttpPost("message:stream")]
    [EndpointSummary("Send a message and stream the agent response")]
    [EndpointDescription("Sends an A2A message and streams response updates as Server-Sent Events (SSE). Each data event contains one JSON-serialized A2A stream response.")]
    [Consumes("application/a2a+json")]
    [Produces("text/event-stream")]
    [SwaggerOperation(
        OperationId = nameof(StreamMessage),
        Summary = "Send a message and stream the agent response",
        Description = "Sends an A2A message and streams response updates as Server-Sent Events (SSE). Each data event contains one JSON-serialized A2A stream response.")]
    [SwaggerResponse(StatusCodes.Status200OK, "The response stream, with each event encoded as JSON in a Server-Sent Events data field.")]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The request body is missing or invalid.", typeof(string))]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "The agent could not process the message.", typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> StreamMessage(
        [FromRoute, SwaggerParameter("Configured name of the agent that will receive the message.", Required = true)] string agentName,
        [FromBody, SwaggerParameter("A2A message request. Use the application/a2a+json content type.", Required = true)] A2ASdk.SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return BadRequest("A message request body is required.");
        }

        Response.Headers.CacheControl = "no-cache";
        Response.Headers.ContentType = "text/event-stream; charset=utf-8";

        try
        {
            await foreach (A2ASdk.StreamResponse streamResponse in _a2aService.SendMessageStreamingAsync(agentName, request, cancellationToken).WithCancellation(cancellationToken))
            {
                if (streamResponse.Message is null) continue;
                var payload = JsonSerializer.Serialize(streamResponse, A2ASdk.A2AJsonUtilities.DefaultOptions);
                await Response.WriteAsync($"data: {payload}\n\n", cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }

            return new EmptyResult();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            if (Response.HasStarted)
            {
                throw;
            }

            return Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "The agent could not process the message stream.");
        }
    }
}
