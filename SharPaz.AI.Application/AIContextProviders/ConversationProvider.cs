using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using SharPaz.AI.Agents.Extensions;
using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Application.Abstractions.Conversation;
using SharPaz.AI.Application.Dtos.Conversation;

namespace SharPaz.AI.Application.AIContextProviders
{
    public class ConversationProvider : MessageAIContextProvider
    {
        private readonly Guid _conversationId;
        private readonly IAIAgent _agent;
        private readonly IAIAgent _conversationTitleAgent;
        private readonly IConversationService _conversationService;
        private readonly bool _generateTitle;

        public ConversationProvider
        (
            Guid conversationId,
            IAIAgent agent,
            IAIAgent conversationTitleAgent,
            IConversationService conversationService,
            bool generateTitle
        )
        {
            _conversationId = conversationId;
            _agent = agent;
            _conversationTitleAgent = conversationTitleAgent;
            _conversationService = conversationService;
            _generateTitle = generateTitle;
        }

        protected override async ValueTask<IEnumerable<ChatMessage>> InvokingCoreAsync(InvokingContext context, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            List<ChatMessage> requestMessages = context.RequestMessages
                .Where(message => message.Contents.Any())
                .ToList();

            if (requestMessages.Count == 0)
            {
                throw new InvalidOperationException("No valid chat messages found in the request.");
            }

            var conversationDto = await this.GetOrCreateConversationDtoAsync(cancellationToken);

            List<ChatMessage> conversationMessages = await _conversationService.GetChatMessagesAsync(_conversationId, cancellationToken);

            var updatedConversationMessages = UpdateConversationMessages(conversationMessages, requestMessages);

            string? conversationTitle = default;

            if (_generateTitle)
            {
                conversationTitle = conversationDto.Title ?? await GenerateConversationTitleAsync(updatedConversationMessages, cancellationToken);
            }

            ConversationDto updatedConversationDto = new()
            {
                Id = conversationDto.Id,
                AgentName = conversationDto.AgentName,
                Title = conversationTitle,
                BlobContainerName = conversationDto.BlobContainerName,
                BlobPath = conversationDto.BlobPath,
                CreatedAt = conversationDto.CreatedAt,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await _conversationService.UpdateOneAsync(updatedConversationDto, cancellationToken);

            await _conversationService.UploadChatMessagesAsync(conversationDto.Id, updatedConversationMessages, cancellationToken);

            var openAIChatMessages = updatedConversationMessages.AsSafeOpenAIChatMessages();
            return openAIChatMessages;
        }
        protected override async ValueTask StoreAIContextAsync(InvokedContext context, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var requestMessages = context.RequestMessages?.Where(message => message.Contents.Any()).ToList();
            var responseMessages = context.ResponseMessages?.Where(message => message.Contents.Any()).ToList();

            if (responseMessages is null || responseMessages.Count == 0)
            {
                throw new InvalidOperationException("No response messages available.");
            }

            if (requestMessages is null || requestMessages.Count == 0)
            {
                throw new InvalidOperationException("No request messages available.");
            }

            List<ChatMessage> chatMessages = [];

            var conversationDto = await _conversationService.GetByIdAsync(_conversationId, cancellationToken);

            string? conversationTitle = default;
            if (_generateTitle)
            {
                conversationTitle = conversationDto?.Title ?? await GenerateConversationTitleAsync([.. requestMessages, .. responseMessages], cancellationToken);
            }

            if (conversationDto is null)
            {
                chatMessages = UpdateConversationMessages([], requestMessages);
                chatMessages = UpdateConversationMessages(chatMessages, responseMessages);
                conversationDto = await _conversationService.CreateOneAsync(_conversationId, _agent.Name, conversationTitle, cancellationToken);
            }
            else
            {
                chatMessages = await _conversationService.GetChatMessagesAsync(_conversationId, cancellationToken);
                chatMessages = UpdateConversationMessages(chatMessages, responseMessages);

                ConversationDto updatedConversationDto = new()
                {
                    Id = conversationDto.Id,
                    AgentName = conversationDto.AgentName,
                    Title = conversationTitle,
                    BlobContainerName = conversationDto.BlobContainerName,
                    BlobPath = conversationDto.BlobPath,
                    CreatedAt = conversationDto.CreatedAt,
                    UpdatedAt = DateTimeOffset.UtcNow
                };

                await _conversationService.UpdateOneAsync(updatedConversationDto, cancellationToken);
            }

            await _conversationService.UploadChatMessagesAsync(conversationDto.Id, chatMessages, cancellationToken);
        }

        private async Task<string?> GenerateConversationTitleAsync(List<ChatMessage> chatMessages, CancellationToken cancellationToken = default)
        {
            var conversationTitleAgent = await _conversationTitleAgent.GetChatAgentAsync(cancellationToken);
            List<ChatMessage> textChatMessages = chatMessages
                .Select(message => new ChatMessage(
                    message.Role,
                    message.Contents.OfType<TextContent>().Cast<AIContent>().ToList()))
                .Where(m => m.Contents.Count != 0)
                .ToList();

            List<ChatMessage> agentTitleChatMessages = [
                .. textChatMessages,
                new(ChatRole.User, "Generate a concise title based on the previous messages.")
            ];

            var response = await conversationTitleAgent.RunAsync(messages: agentTitleChatMessages, cancellationToken: cancellationToken);
            return response.Messages
                .SelectMany(message => message.Contents)
                .OfType<TextContent>()
                .Select(content => content.Text.Trim())
                .FirstOrDefault(title => !string.IsNullOrWhiteSpace(title));
        }

        private async Task<ConversationDto> GetOrCreateConversationDtoAsync(CancellationToken cancellationToken)
        {
            return await _conversationService.GetByIdAsync(_conversationId, cancellationToken)
                ?? await _conversationService.CreateOneAsync(_conversationId, _agent.Name, cancellationToken: cancellationToken);
        }

        private static List<ChatMessage> UpdateConversationMessages(List<ChatMessage> oldMessages, List<ChatMessage> newMessages)
        {
            var incomingMessageIds = newMessages
                .Select(message => message.MessageId)
                .Where(messageId => messageId is not null)
                .ToHashSet(StringComparer.Ordinal);

            if (oldMessages.Any(message => message.MessageId is not null && incomingMessageIds.Contains(message.MessageId)))
            {
                throw new InvalidOperationException("A message with the same ID already exists in the conversation.");
            }

            return [
                .. oldMessages,
                .. newMessages
            ];
        }
    }
}