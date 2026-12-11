using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Application.Abstractions.AIAgent;

namespace SharPaz.AI.Application.Agents;

public class EmbeddingAgent : BaseEmbeddingGeneratorAgent
{
    public override string Name => nameof(EmbeddingAgent);
    public override string Description => "An agent responsible for converting text into vector embeddings.";

    public EmbeddingAgent
    (
        IAIAgentFactory aiAgentFactory,
        IAIAgentConfigurationService aiAgentConfigurationService,
        IAIAgentApiService aiAgentApiService
    ) : base(
        aiAgentFactory: aiAgentFactory,
        aiAgentConfigurationService: aiAgentConfigurationService,
        aiAgentApiService: aiAgentApiService
    )
    {
    }
}