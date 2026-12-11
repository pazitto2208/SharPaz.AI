using Microsoft.Extensions.DependencyInjection;
using SharPaz.AI.Search.Configurations;
using SharPaz.AI.Search.Services;
using SharPaz.AI.Search.Abstractions;

namespace SharPaz.AI.Search.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAISearch(this IServiceCollection services)
        {
            services.AddKeyedScoped<ISearchProvider, LocalLiteDBSearchProvider>(AISearchApiType.LocalLiteDBSearch.ServiceKey);
            
            services.AddScoped<ISearchClient, SearchClient>();

            return services;
        }
    }
}