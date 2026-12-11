using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Agents.Extensions;
using SharPaz.AI.Agents.Models.AIAgent;
using SharPaz.AI.Agents.Registries;
using LLama;
using LLama.Abstractions;
using LLama.Common;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace SharPaz.AI.Agents.Factories;

public class LlamasharpFactory : IAIAgentFactory
{
    private readonly LlamaModelRegistry _llamaModelRegistry;

    public LlamasharpFactory(LlamaModelRegistry llamaModelRegistry)
    {
        _llamaModelRegistry = llamaModelRegistry;
    }

    public AIAgent CreateChatAgent(ChatClientAgentOptions chatClientAgentOptions, AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(chatClientAgentOptions);
        ArgumentNullException.ThrowIfNull(aiAgentModelConfiguration);

        cancellationToken.ThrowIfCancellationRequested();
        var model = _llamaModelRegistry.GetModel(aiAgentModelConfiguration.ModelId);
        cancellationToken.ThrowIfCancellationRequested();
        var modelParams = new ModelParams(model.ModelPath).WithDynamicContextSize(aiAgentModelConfiguration.ContextSize);
        cancellationToken.ThrowIfCancellationRequested();
        var context = model.Weights.CreateContext(modelParams);
        cancellationToken.ThrowIfCancellationRequested();
        ILLamaExecutor executor = model.VisionWeights is null
            ? new InteractiveExecutor(context)
            : new InteractiveExecutor(context, model.VisionWeights);

        IChatClient chatClient = executor
            .AsCustomChatClient(model.MediaMarker)
            .AsBuilder()
            .UseFunctionInvocation()
            .Build();
        cancellationToken.ThrowIfCancellationRequested();
        return chatClient.AsAIAgent(options: chatClientAgentOptions);
    }

    public IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(aiAgentModelConfiguration);
        cancellationToken.ThrowIfCancellationRequested();
        var model = _llamaModelRegistry.GetModel(aiAgentModelConfiguration.ModelId);
        cancellationToken.ThrowIfCancellationRequested();
        var modelParams = new ModelParams(model.ModelPath)
        {
            Embeddings = true,
        }.WithDynamicContextSize(aiAgentModelConfiguration.ContextSize);
        cancellationToken.ThrowIfCancellationRequested();
        LLamaEmbedder lLamaEmbedder = new(model.Weights, modelParams);
        return lLamaEmbedder.AsCustomEmbeddingGenerator(aiAgentModelConfiguration.ModelId);
    }

#pragma warning disable MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
    public IImageGenerator CreateImageGeneratorAgent(AIAgentModelConfigurationModel aiAgentModelConfiguration, CancellationToken cancellationToken = default)
#pragma warning restore MEAI001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
    {
        throw new NotImplementedException();
    }
}