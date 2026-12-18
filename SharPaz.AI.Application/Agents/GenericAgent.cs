using Microsoft.Extensions.AI;
using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Application.AIContextProviders;
using SharPaz.AI.Application.Tools.AISearch;
using SharPaz.AI.Application.Tools.CodeInterpreter;
using SharPaz.AI.Application.Abstractions.AIAgent;
using Microsoft.Extensions.Logging;

namespace SharPaz.AI.Application.Agents;

public class GenericAgent : BaseChatAgent
{
    public override string Name => nameof(GenericAgent);
    public override string Description => "An agent responsible for answering user questions according to its assigned instructions.";
    public GenericAgent
    (
        IAIAgentFactory aiAgentFactory,
        IAIAgentInstructionsService aiAgentInstructionsService,
        IAIAgentConfigurationService aiAgentConfigurationService,
        IAIAgentApiService aiAgentApiService,
        AISearchTool aiSearchTool,
        CodeInterpreterTool codeInterpreterTool,
        IAIAgentOpenApiToolService aiAgentOpenApiToolService
    ) : base(
        aiAgentFactory: aiAgentFactory,
        aiAgentConfigurationService: aiAgentConfigurationService,
        aiAgentApiService: aiAgentApiService,
        aiAgentOpenApiToolService: aiAgentOpenApiToolService,
        chatOptions: new ChatOptions
        {
            Tools = [
                AIFunctionFactory.Create(aiSearchTool.ListAvailableSearchesAsync),
                AIFunctionFactory.Create(aiSearchTool.SearchDocumentsAsync),
                AIFunctionFactory.Create(codeInterpreterTool.ExecuteAsync),
            ]
        },
        aiContextProviders: [],
        aiAgentInstructionsService: aiAgentInstructionsService
    )
    {
    }
}