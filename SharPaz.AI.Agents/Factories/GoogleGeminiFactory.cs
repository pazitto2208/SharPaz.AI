using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Agents.Models.AIAgent;
using Google.GenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace SharPaz.AI.Agents.Factories
{
#pragma warning disable MEAI001 // Image generation APIs are experimental in Microsoft.Extensions.AI.
    public class GoogleGeminiFactory : IAIAgentFactory
    {
        public AIAgent CreateChatAgent(ChatClientAgentOptions chatClientAgentOptions, AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(chatClientAgentOptions);
            ArgumentException.ThrowIfNullOrWhiteSpace(chatClientAgentOptions.ChatOptions?.ModelId);
            ArgumentException.ThrowIfNullOrWhiteSpace(aiAgentModelConfiguration.ApiKey);

            Client googleClient = new(
                vertexAI: false,
                apiKey: aiAgentModelConfiguration.ApiKey
            );

            IChatClient chatClient = googleClient.AsIChatClient(chatClientAgentOptions.ChatOptions.ModelId);

            return chatClient.AsAIAgent(
                options: chatClientAgentOptions
            );
        }

        public IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(aiAgentModelConfiguration.ModelId);
            ArgumentException.ThrowIfNullOrWhiteSpace(aiAgentModelConfiguration.ApiKey);

            Client googleClient = new(
                vertexAI: false,
                apiKey: aiAgentModelConfiguration.ApiKey
            );

            return googleClient.AsIEmbeddingGenerator(aiAgentModelConfiguration.ModelId);
        }

        public IImageGenerator CreateImageGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(aiAgentModelConfiguration.ModelId);
            ArgumentException.ThrowIfNullOrWhiteSpace(aiAgentModelConfiguration.ApiKey);

            Client googleClient = new(
                vertexAI: false,
                apiKey: aiAgentModelConfiguration.ApiKey
            );

            return googleClient.AsIImageGenerator(aiAgentModelConfiguration.ModelId);
        }
    }
#pragma warning restore MEAI001
}