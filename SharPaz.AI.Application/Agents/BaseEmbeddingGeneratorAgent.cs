#pragma warning disable MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Agents.Models.AIAgent;
using SharPaz.AI.Application.Abstractions.AIAgent;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace SharPaz.AI.Application.Agents
{
    public abstract class BaseEmbeddingGeneratorAgent : IAIAgent
    {
        public abstract string Name { get; }
        public abstract string Description { get; }
        private readonly IAIAgentFactory _aiAgentFactory;
        private readonly IAIAgentConfigurationService _aiAgentConfigurationService;
        private readonly IAIAgentApiService _aiAgentApiService;
        private IEmbeddingGenerator<string, Embedding<float>>? _embeddingGenerator;
        protected SemaphoreSlim InitializationLock { get; } = new(1, 1);
        public List<AITool>? Tools { get; }

        protected BaseEmbeddingGeneratorAgent(
            IAIAgentFactory aiAgentFactory,
            IAIAgentConfigurationService aiAgentConfigurationService,
            IAIAgentApiService aiAgentApiService)
        {
            ArgumentNullException.ThrowIfNull(aiAgentFactory);
            _aiAgentConfigurationService = aiAgentConfigurationService;
            _aiAgentApiService = aiAgentApiService;
            _aiAgentFactory = aiAgentFactory;
        }

        public async Task<IEmbeddingGenerator<string, Embedding<float>>> GetEmbeddingGeneratorAgentAsync(CancellationToken cancellationToken = default)
        {
            await InitializationLock.WaitAsync(cancellationToken);
            try
            {
                _embeddingGenerator ??= await GetEmbeddingGeneratorAgentCoreAsync(cancellationToken);
                return _embeddingGenerator;
            }
            finally
            {
                InitializationLock.Release();
            }
        }

        protected virtual async Task<IEmbeddingGenerator<string, Embedding<float>>> GetEmbeddingGeneratorAgentCoreAsync(CancellationToken cancellationToken = default)
        {
            var aiAgentConfiguration = await _aiAgentConfigurationService.GetActiveByAgentNameAsync(Name, cancellationToken);
            ArgumentNullException.ThrowIfNull(aiAgentConfiguration);

            var aiAgentApi = await _aiAgentApiService.GetByIdAsync(aiAgentConfiguration.AIAgentApiId, cancellationToken);
            ArgumentNullException.ThrowIfNull(aiAgentApi);

            AIAgentModelConfigurationModel aiAgentModelConfigurationModel = new()
            {
                ModelId = aiAgentConfiguration.ModelId,
                Endpoint = aiAgentApi.Endpoint,
                ApiKey = aiAgentApi.Key,
                ApiType = aiAgentApi.ApiType,
                ContextSize = aiAgentConfiguration.ContextSize,
            };

            return _aiAgentFactory.CreateEmbeddingGeneratorAgent(aiAgentModelConfigurationModel, cancellationToken);
        }

        public Task<AIAgent> GetChatAgentAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IImageGenerator> GetImageGeneratorAgentAsync(CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}

#pragma warning restore MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.