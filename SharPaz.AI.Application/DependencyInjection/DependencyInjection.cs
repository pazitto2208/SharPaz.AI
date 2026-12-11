using Microsoft.Extensions.DependencyInjection;
using SharPaz.AI.Application.Abstractions.A2A;
using SharPaz.AI.Application.Services.A2A;
using SharPaz.AI.Application.Abstractions.AISearch;
using SharPaz.AI.Application.Services.AISearch;
using SharPaz.AI.Application.Abstractions.AIDocument;
using SharPaz.AI.Application.Services.AIDocument;
using SharPaz.AI.Application.Abstractions.AIAgent;
using SharPaz.AI.Application.Services.AIAgent;
using SharPaz.AI.Application.Abstractions.Conversation;
using SharPaz.AI.Application.Services.Conversation;
using SharPaz.AI.Storage.DependencyInjection;
using SharPaz.AI.DataAccess.DependencyInjection;
using SharPaz.AI.Search.DependencyInjection;
using SharPaz.AI.Document.DependencyInjection;
using SharPaz.AI.Agents.DependencyInjection;
using SharPaz.AI.Application.Agents;
using SharPaz.AI.Agents.Abstractions;
using SharPaz.AI.Application.Tools.AISearch;
using SharPaz.AI.Application.Tools.CodeInterpreter;

namespace SharPaz.AI.Application.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddStorage();
            services.AddDataAccess();
            services.AddAISearch();
            services.AddAIDocument();
            services.AddAgents();

            services.AddKeyedScoped<IAIAgent, GenericAgent>(nameof(GenericAgent));
            services.AddKeyedScoped<IAIAgent, EmbeddingAgent>(nameof(EmbeddingAgent));
            services.AddKeyedScoped<IAIAgent, ImageAgent>(nameof(ImageAgent));
            services.AddKeyedScoped<IAIAgent, ConversationTitleAgent>(nameof(ConversationTitleAgent));

            services.AddScoped<AISearchTool>();
            services.AddScoped<CodeInterpreterTool>();

            services.AddScoped<IA2AService, A2AService>();
            services.AddScoped<IAIAgentInstructionsService, AIAgentInstructionsService>();
            services.AddScoped<IAIAgentOpenApiToolService, AIAgentOpenApiToolService>();
            services.AddScoped<IAIAgentApiService, AIAgentApiService>();
            services.AddScoped<IAIAgentConfigurationService, AIAgentConfigurationService>();
            services.AddScoped<IConversationService, ConversationService>();

            services.AddScoped<IAISearchApiService, AISearchApiService>();
            services.AddScoped<IAISearchService, AISearchService>();
            services.AddScoped<IAISearchDocumentService, AISearchDocumentService>();
            services.AddScoped<IAISearchIndexingService, AISearchIndexingService>();
            services.AddScoped<IAIDocumentApiService, AIDocumentApiService>();

            return services;
        }
    }
}