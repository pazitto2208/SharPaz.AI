using Microsoft.Extensions.DependencyInjection;
using SharPaz.AI.Agents.Models.AIAgent;
using SharPaz.AI.Agents.Factories;
using SharPaz.AI.Agents.Registries;
using SharPaz.AI.Agents.Abstractions;

namespace SharPaz.AI.Agents.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddAgents(this IServiceCollection services)
    {
        services.AddSingleton<LlamaModelRegistry>();

        services.AddKeyedScoped<IAIAgentFactory, MicrosoftFoundryFactory>(AIAgentApiType.MicrosoftFoundry.ServiceKey);
        services.AddKeyedScoped<IAIAgentFactory, OpenAIAgentFactory>(AIAgentApiType.OpenAI.ServiceKey);
        services.AddKeyedScoped<IAIAgentFactory, GoogleGeminiFactory>(AIAgentApiType.GoogleGemini.ServiceKey);
        services.AddKeyedScoped<IAIAgentFactory, LlamasharpFactory>(AIAgentApiType.Llamasharp.ServiceKey);

        services.AddScoped<IAIAgentFactory, AIAgentFactory>();

        return services;
    }
}