using SharPaz.AI.Application.Dtos.Conversation;
using Microsoft.Extensions.AI;
using A2ASdk = A2A;

namespace SharPaz.AI.Application.Abstractions.Conversation
{
    public interface IConversationService
    {
        Task<List<ConversationDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<ConversationDto>> GetAllByAgentNameAsync(string agentName, CancellationToken cancellationToken = default);
        Task<ConversationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<A2ASdk.Message>> GetA2AMessagesAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<ChatMessage>> GetChatMessagesAsync(Guid id, CancellationToken cancellationToken = default);
        Task UpdateOneAsync(ConversationDto conversation, CancellationToken cancellationToken = default);
        Task InsertOneAsync(ConversationDto conversation, CancellationToken cancellationToken = default);
        Task<ConversationDto> CreateOneAsync(Guid conversationId, string agentName, string? title = default, CancellationToken cancellationToken = default);
        Task UploadChatMessagesAsync(Guid conversationId, List<ChatMessage> messages, CancellationToken cancellationToken = default);
        Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}