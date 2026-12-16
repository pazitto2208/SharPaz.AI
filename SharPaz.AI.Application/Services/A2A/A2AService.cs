using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Agents.AI;
using SharPaz.AI.Agents.Extensions;
using A2ASdk = A2A;
using SharPaz.AI.Application.Abstractions.A2A;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;
using SharPaz.AI.Application.Agents;
using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Application.AIContextProviders;
using SharPaz.AI.Application.Abstractions.Conversation;

namespace SharPaz.AI.Application.Services.A2A
{
    public class A2AService : IA2AService
    {
        private readonly IEnumerable<IAIAgent> _aiAgents;
        private readonly IAIAgent _conversationTitleAgent;
        private readonly IConversationService _conversationService;
        private readonly ILogger<A2AService> _logger;
        public A2AService
        (
            IServiceProvider serviceProvider,
            [FromKeyedServices(nameof(ConversationTitleAgent))] IAIAgent conversationTitleAgent,
            IConversationService conversationService,
            ILogger<A2AService> logger
        )
        {
            _aiAgents = serviceProvider.GetKeyedServices<IAIAgent>(KeyedService.AnyKey);
            _conversationTitleAgent = conversationTitleAgent;
            _conversationService = conversationService ?? throw new ArgumentNullException(nameof(conversationService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task<A2ASdk.AgentCard> GetWellKnownAgentCardAsync(string agentName, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _logger.LogInformation("Getting well-known agent card for agent: {AgentName}", agentName);
            var agent = GetAgentByName(agentName);
            var agentCard = BuildAgentCard(agent);
            return Task.FromResult(agentCard);
        }

        public Task<List<A2ASdk.AgentCard>> GetWellKnownAgentCardsAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _logger.LogInformation("Getting all well-known agent cards.");
            var agentCards = _aiAgents.Select(BuildAgentCard).ToList();
            return Task.FromResult(agentCards);
        }

        public async Task<A2ASdk.SendMessageResponse> SendMessageAsync(string agentName, A2ASdk.SendMessageRequest sendMessageRequest, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var conversationId = ValidateConversationRequest(sendMessageRequest);
            var agent = GetAgentByName(agentName);
            var aiAgent = await BuildAIAgentAsync(agent, conversationId, cancellationToken);

            _logger.LogInformation("Sending message to agent: {AgentName} with conversation ID: {ConversationId}", agentName, conversationId);
            var mafResponse = await aiAgent.RunAsync(sendMessageRequest.Message.ToChatMessage(), cancellationToken: cancellationToken);
            _logger.LogInformation("Received response from the agent {AgentName}.", agentName);

            var responseId = mafResponse.Messages.FirstOrDefault(m => m != null)?.MessageId ?? Guid.NewGuid().ToString();
            
            ChatMessage responseMessage = new()
            {
                MessageId = responseId,
                AuthorName = aiAgent.Name,
                Role = ChatRole.Assistant,
                CreatedAt = DateTimeOffset.UtcNow,
                Contents = mafResponse.Messages.SelectMany(m => m.Contents).ToList()
            };

            A2ASdk.Message a2aResponseMessage = responseMessage.ToCustomA2AMessage();
            
            return new A2ASdk.SendMessageResponse
            {
                Message = a2aResponseMessage
            };
        }

        public async IAsyncEnumerable<A2ASdk.StreamResponse> SendMessageStreamingAsync(string agentName, A2ASdk.SendMessageRequest sendMessageRequest, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var conversationId = ValidateConversationRequest(sendMessageRequest);
            var agent = GetAgentByName(agentName);
            var aiAgent = await BuildAIAgentAsync(agent, conversationId, cancellationToken);

            _logger.LogInformation("Sending message to streaming agent: {AgentName} with conversation ID: {ConversationId}", agentName, conversationId);
            await foreach (AgentResponseUpdate responseUpdate in aiAgent.RunStreamingAsync(sendMessageRequest.Message.ToChatMessage(), cancellationToken: cancellationToken).WithCancellation(cancellationToken))
            {
                if (responseUpdate is null) continue;
                if (responseUpdate.MessageId is null) continue;
                if (responseUpdate.Contents.Count == 0) continue;

                A2ASdk.StreamResponse a2aStreamResponse = responseUpdate.ToCustomStreamResponse();

                yield return a2aStreamResponse;
            }
            _logger.LogInformation("Finished streaming messages for agent: {AgentName} with conversation ID: {ConversationId}", agentName, conversationId);
        }



        private IAIAgent GetAgentByName(string agentName)
        {
            if (string.IsNullOrWhiteSpace(agentName))
            {
                _logger.LogError("Agent name is null or empty.");
                throw new ArgumentException("Agent name cannot be null or empty.", nameof(agentName));
            }

            if (_aiAgents == null || !_aiAgents.Any())
            {
                _logger.LogError("No AI agents are available.");
                throw new InvalidOperationException("No AI agents are available.");
            }

            var agent = _aiAgents.FirstOrDefault(agent => agent.Name.Equals(agentName, StringComparison.OrdinalIgnoreCase));

            if (agent == null)
            {
                _logger.LogError("AI agent with name '{AgentName}' not found.", agentName);
                throw new InvalidOperationException($"AI agent with name '{agentName}' not found.");
            }

            return agent;
        }
        private static A2ASdk.AgentCard BuildAgentCard(IAIAgent agent)
        {
            ArgumentNullException.ThrowIfNull(agent);

            List<A2ASdk.AgentSkill> agentSkills = agent.Tools?
                .Select(tool => new A2ASdk.AgentSkill
                {
                    Name = tool.Name,
                    Description = tool.Description,
                })
                .ToList() ?? [];

            return new A2ASdk.AgentCard()
            {
                Name = agent.Name,
                Description = agent.Description,
                Version = "1.0.0",
                Capabilities = new()
                {
                    Streaming = true,
                },
                Skills = agentSkills,
            };
        }
        private async Task<Microsoft.Agents.AI.AIAgent> BuildAIAgentAsync(IAIAgent agent, Guid conversationId, CancellationToken cancellationToken)
        {
            var aiAgent = await agent.GetChatAgentAsync(cancellationToken);

            ConversationProvider conversationProvider = new(
                conversationId: conversationId, 
                agent: agent, 
                conversationTitleAgent: _conversationTitleAgent,
                conversationService: _conversationService,
                generateTitle: false);

            return aiAgent
                .AsBuilder()
                .UseAIContextProviders([conversationProvider])
                .Build();
        }
        private Guid ValidateConversationRequest(A2ASdk.SendMessageRequest sendMessageRequest)
        {
            ArgumentNullException.ThrowIfNull(sendMessageRequest);
            ArgumentNullException.ThrowIfNull(sendMessageRequest.Message);

            if (!Guid.TryParse(sendMessageRequest.Message.ContextId, out var conversationId) || conversationId == Guid.Empty)
            {
                _logger.LogError("Conversation ID is not a valid GUID.");
                throw new InvalidOperationException("Conversation ID is not a valid GUID.");
            }
            return conversationId;
        }
    }
}