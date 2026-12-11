using SharPaz.AI.Application.Abstractions.AIAgent;
using Microsoft.Agents.AI;

namespace SharPaz.AI.Application.AIContextProviders;

public sealed class RepositoryInstructionsProvider : AIContextProvider
{
    private readonly IAIAgentInstructionsService? _aiAgentInstructionsService;
    private readonly string _agentName;

    public RepositoryInstructionsProvider(
        IAIAgentInstructionsService? aiAgentInstructionsService,
        string agentName)
    {
        ArgumentNullException.ThrowIfNull(agentName);
        _aiAgentInstructionsService = aiAgentInstructionsService;
        _agentName = agentName;
    }

    protected override async ValueTask<AIContext> ProvideAIContextAsync(
        InvokingContext context,
        CancellationToken cancellationToken = default)
    {
        if (_aiAgentInstructionsService is null) return new();

        var instructions = await _aiAgentInstructionsService.GetActiveByAgentNameAsync(_agentName, cancellationToken);
        
        return new()
        {
            Instructions = instructions?.Text
        };
    }
}