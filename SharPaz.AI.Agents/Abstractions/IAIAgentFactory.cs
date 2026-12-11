#pragma warning disable MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
using SharPaz.AI.Agents.Models.AIAgent;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace SharPaz.AI.Agents.Abstractions
{
    public interface IAIAgentFactory
    {
        AIAgent CreateChatAgent(ChatClientAgentOptions chatClientAgentOptions, AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default);
        IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default);
        IImageGenerator CreateImageGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default);
    }
}
#pragma warning restore MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.