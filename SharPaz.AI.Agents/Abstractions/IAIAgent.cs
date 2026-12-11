#pragma warning disable MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
using Microsoft.Extensions.AI;

namespace SharPaz.AI.Agents.Abstractions;

public interface IAIAgent
{
    string Name { get; }
    string Description { get; }
    List<AITool>? Tools { get; }
    Task<Microsoft.Agents.AI.AIAgent> GetChatAgentAsync(CancellationToken cancellationToken = default);
    Task<IEmbeddingGenerator<string, Embedding<float>>> GetEmbeddingGeneratorAgentAsync(CancellationToken cancellationToken = default);
    Task<IImageGenerator> GetImageGeneratorAgentAsync(CancellationToken cancellationToken = default);
}
#pragma warning restore MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.