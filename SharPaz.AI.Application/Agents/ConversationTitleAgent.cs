using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Application.Abstractions.AIAgent;

namespace SharPaz.AI.Application.Agents;

public sealed class ConversationTitleAgent : BaseChatAgent
{
    public override string Name => nameof(ConversationTitleAgent);
    public override string Description => "An agent responsible for creating a concise title that summarizes a conversation.";

    public ConversationTitleAgent
    (
        IAIAgentFactory aiAgentFactory,
        IAIAgentInstructionsService aiAgentInstructionsService,
        IAIAgentConfigurationService aiAgentConfigurationService,
        IAIAgentApiService aiAgentApiService
    ) : base(
        aiAgentFactory: aiAgentFactory,
        aiAgentInstructionsService: aiAgentInstructionsService,
        aiAgentConfigurationService: aiAgentConfigurationService,
        aiAgentApiService: aiAgentApiService
    )
    {

    }
}