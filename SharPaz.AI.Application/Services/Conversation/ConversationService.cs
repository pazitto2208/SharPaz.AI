using System.Text.Json;
using Azure;
using SharPaz.AI.Application.Abstractions.Conversation;
using SharPaz.AI.Agents.Extensions;
using SharPaz.AI.Application.Configurations;
using SharPaz.AI.Application.Dtos.Conversation;
using SharPaz.AI.Application.Mappers.Conversation;
using SharPaz.AI.DataAccess.Abstractions.Repositories.Conversation;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.Storage.Abstractions;
using Microsoft.Extensions.Options;
using A2A;
using SharPaz.AI.DataAccess.Entities.Conversation;
using Microsoft.Extensions.AI;


namespace SharPaz.AI.Application.Services.Conversation
{
    public class ConversationService(
        IConversationRepository conversationRepository,
        IStorageClient storageClient,
        IOptions<ApplicationConfiguration> applicationConfiguration
    ) : IConversationService
    {
        private readonly DatabaseConfiguration _databaseConfiguration = applicationConfiguration.Value.DatabasesConfiguration.ConversationDatabaseConfiguration;
        private readonly StorageConfiguration _storageConfiguration = applicationConfiguration.Value.StoragesConfiguration.ConversationStorageConfiguration;

        public async Task<List<ConversationDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await conversationRepository.GetAllAsync(_databaseConfiguration, cancellationToken);
            return entities.Select(entity => entity.ToDto()).ToList();
        }

        public async Task<ConversationDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await conversationRepository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
            return entity?.ToDto();
        }

        public async Task<List<Message>> GetA2AMessagesAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var conversation = await conversationRepository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
            if (conversation is null) return [];
            var chatMessages = await GetChatMessagesAsync(id, cancellationToken);
            return chatMessages.Select(message => message.ToCustomA2AMessage()).ToList();
        }

        public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var conversation = await conversationRepository.GetByIdAsync(_databaseConfiguration, id, cancellationToken);
            if (conversation is null) return;

            await storageClient.DeleteAsync(
                _storageConfiguration.ApiConfiguration,
                conversation.BlobContainerName,
                conversation.BlobPath,
                cancellationToken);
            await conversationRepository.DeleteByIdAsync(_databaseConfiguration, id, cancellationToken);
        }

        public async Task<List<ConversationDto>> GetAllByAgentNameAsync(string agentName, CancellationToken cancellationToken = default)
        {
            var entities = await conversationRepository.GetAllByAgentNameAsync(_databaseConfiguration, agentName, cancellationToken);
            return entities.Select(entity => entity.ToDto()).ToList();
        }

        public async Task<List<ChatMessage>> GetChatMessagesAsync(Guid conversationId, CancellationToken cancellationToken)
        {
            var conversation = await conversationRepository.GetByIdAsync(_databaseConfiguration, conversationId, cancellationToken);
            if (conversation is null) return [];

            try
            {
                var conversationStream = await storageClient.DownloadAsync(
                    _storageConfiguration.ApiConfiguration,
                    conversation.BlobContainerName,
                    conversation.BlobPath,
                    cancellationToken);
                using var reader = new StreamReader(conversationStream);
                var conversationJson = await reader.ReadToEndAsync(cancellationToken);
                var chatMessages = JsonSerializer.Deserialize<List<ChatMessage>>(conversationJson) ?? [];
                return chatMessages;
            }
            catch (RequestFailedException)
            {
                return [];
            }
            catch (FileNotFoundException)
            {
                return [];
            }
            catch (DirectoryNotFoundException)
            {
                return [];
            }
            catch
            {
                throw;
            }
        }

        public async Task UploadChatMessagesAsync(Guid conversationId, List<ChatMessage> messages, CancellationToken cancellationToken = default)
        {
            var conversation = await conversationRepository.GetByIdAsync(_databaseConfiguration, conversationId, cancellationToken)
                ?? throw new InvalidOperationException("Conversation does not exist.");

            var conversationJson = JsonSerializer.Serialize(messages);
            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(conversationJson));
            await storageClient.UploadAsync(
                _storageConfiguration.ApiConfiguration,
                conversation.BlobContainerName,
                conversation.BlobPath,
                stream,
                cancellationToken);
        }

        public async Task InsertOneAsync(ConversationDto conversation, CancellationToken cancellationToken = default)
        {
            var existing = await conversationRepository.GetByIdAsync(_databaseConfiguration, conversation.Id, cancellationToken);
            if (existing is not null) throw new InvalidOperationException("Conversation already exists.");
            var entity = new ConversationEntity
            {
                Id = conversation.Id,
                Title = conversation.Title,
                AgentName = conversation.AgentName,
                BlobContainerName = _storageConfiguration.ContainerName,
                BlobPath = $"{conversation.Id}.json",
                UpdatedAt = DateTimeOffset.UtcNow,
                CreatedAt = DateTimeOffset.UtcNow,
            };
            await conversationRepository.InsertOneAsync(_databaseConfiguration, entity, cancellationToken);
        }

        public async Task UpdateOneAsync(ConversationDto conversation, CancellationToken cancellationToken = default)
        {
            var existing = await conversationRepository.GetByIdAsync(_databaseConfiguration, conversation.Id, cancellationToken)
                ?? throw new InvalidOperationException("Conversation does not exist.");

            var newEntity = new ConversationEntity
            {
                Id = existing.Id,
                Title = conversation.Title,
                AgentName = existing.AgentName,
                BlobContainerName = existing.BlobContainerName,
                BlobPath = existing.BlobPath,
                UpdatedAt = DateTimeOffset.UtcNow,
                CreatedAt = existing.CreatedAt,
            };

            await conversationRepository.UpdateOneAsync(_databaseConfiguration, newEntity, cancellationToken);
        }

        public async Task<ConversationDto> CreateOneAsync(Guid conversationId, string agentName, string? title = null, CancellationToken cancellationToken = default)
        {
            var dto = new ConversationDto
            {
                Id = conversationId,
                Title = title,
                AgentName = agentName,
                BlobContainerName = _storageConfiguration.ContainerName,
                BlobPath = $"{conversationId}.json",
                UpdatedAt = DateTimeOffset.UtcNow,
                CreatedAt = DateTimeOffset.UtcNow,
            };
            await InsertOneAsync(dto, cancellationToken);
            return dto;
        }
    }
}