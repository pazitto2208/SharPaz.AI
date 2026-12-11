#pragma warning disable MEAI001 // Image generation APIs are experimental in Microsoft.Extensions.AI.
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using SharPaz.AI.Agents.Models.AIAgent;
using SharPaz.AI.Agents.Abstractions;

namespace SharPaz.AI.Agents.Factories
{
    public class AIAgentFactory : IAIAgentFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public AIAgentFactory(
            IServiceProvider serviceProvider
        )
        {
            _serviceProvider = serviceProvider;
        }

        public AIAgent CreateChatAgent(ChatClientAgentOptions chatClientAgentOptions, AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(chatClientAgentOptions);
            cancellationToken.ThrowIfCancellationRequested();
            var factory = GetAgentFactory(aiAgentModelConfiguration.ApiType);
            return factory.CreateChatAgent(chatClientAgentOptions, aiAgentModelConfiguration, cancellationToken);
        }

        public IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var factory = GetAgentFactory(aiAgentModelConfiguration.ApiType);
            return factory.CreateEmbeddingGeneratorAgent(aiAgentModelConfiguration, cancellationToken);
        }

        public IImageGenerator CreateImageGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var factory = GetAgentFactory(aiAgentModelConfiguration.ApiType);
            return factory.CreateImageGeneratorAgent(aiAgentModelConfiguration, cancellationToken);
        }

        private IAIAgentFactory GetAgentFactory(string apiType)
        {
            var factory = _serviceProvider
                .GetKeyedServices<IAIAgentFactory>(apiType)
                .SingleOrDefault() 
                ?? throw new NotSupportedException($"The specified AI agent factory type '{apiType}' is not supported.");
            
            return factory;
        }
    }
}

#pragma warning restore MEAI001
