using Microsoft.Extensions.DependencyInjection;
using SharPaz.AI.DataAccess.Configurations;
using SharPaz.AI.DataAccess.Abstractions.Repositories.Conversation;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Repositories.AIAgent;
using SharPaz.AI.DataAccess.Repositories.Conversation;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AISearch;
using SharPaz.AI.DataAccess.Repositories.AISearch;
using SharPaz.AI.DataAccess.Abstractions.Repositories.AIDocument;
using SharPaz.AI.DataAccess.Repositories.AIDocument;

namespace SharPaz.AI.DataAccess.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services)
        {
            services.AddKeyedScoped<IConversationRepository, LDBConversationRepository>(DatabaseApiType.LocalLiteDB.ServiceKey);
            services.AddKeyedScoped<IAIAgentInstructionsRepository, LDBAIAgentInstructionsRepository>(DatabaseApiType.LocalLiteDB.ServiceKey);
            services.AddKeyedScoped<IAIAgentOpenApiToolRepository, LDBAIAgentOpenApiToolRepository>(DatabaseApiType.LocalLiteDB.ServiceKey);
            services.AddKeyedScoped<IAIAgentApiRepository, LDBAIAgentApiRepository>(DatabaseApiType.LocalLiteDB.ServiceKey);
            services.AddKeyedScoped<IAIAgentConfigurationRepository, LDBAIAgentConfigurationRepository>(DatabaseApiType.LocalLiteDB.ServiceKey);
            services.AddKeyedScoped<IAISearchApiRepository, LDBAISearchApiRepository>(DatabaseApiType.LocalLiteDB.ServiceKey);
            services.AddKeyedScoped<IAISearchIndexingRepository, LDBAISearchIndexingRepository>(DatabaseApiType.LocalLiteDB.ServiceKey);
            services.AddKeyedScoped<IAISearchRepository, LDBAISearchRepository>(DatabaseApiType.LocalLiteDB.ServiceKey);
            services.AddKeyedScoped<IAIDocumentApiRepository, LDBAIDocumentApiRepository>(DatabaseApiType.LocalLiteDB.ServiceKey);
            
            services.AddScoped<IConversationRepository, ConversationRepository>();
            services.AddScoped<IAIAgentInstructionsRepository, AIAgentInstructionsRepository>();
            services.AddScoped<IAIAgentOpenApiToolRepository, AIAgentOpenApiToolRepository>();
            services.AddScoped<IAIAgentApiRepository, AIAgentApiRepository>();
            services.AddScoped<IAIAgentConfigurationRepository, AIAgentConfigurationRepository>();
            services.AddScoped<IAISearchApiRepository, AISearchApiRepository>();
            services.AddScoped<IAISearchIndexingRepository, AISearchIndexingRepository>();
            services.AddScoped<IAISearchRepository, AISearchRepository>();
            services.AddScoped<IAIDocumentApiRepository, AIDocumentApiRepository>();
            return services;
        }
    }
}