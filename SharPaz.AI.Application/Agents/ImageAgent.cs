using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Application.Abstractions.AIAgent;

namespace SharPaz.AI.Application.Agents
{
    public sealed class ImageAgent : BaseImageGeneratorAgent
    {
        public override string Name => nameof(ImageAgent);
        public override string Description => "An agent responsible for generating and editing images.";

        public ImageAgent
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
}