using A2A;

namespace SharPaz.AI.Application.Abstractions.A2A
{
    public interface IA2AService
    {
        Task<List<AgentCard>> GetWellKnownAgentCardsAsync(CancellationToken cancellationToken = default);
        Task<AgentCard> GetWellKnownAgentCardAsync(string agentName, CancellationToken cancellationToken = default);
        Task<SendMessageResponse> SendMessageAsync(string agentName, SendMessageRequest sendMessageRequest, CancellationToken cancellationToken = default);
        IAsyncEnumerable<StreamResponse> SendMessageStreamingAsync(string agentName, SendMessageRequest sendMessageRequest, CancellationToken cancellationToken = default);
    }
}