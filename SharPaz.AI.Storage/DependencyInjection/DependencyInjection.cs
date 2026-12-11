using SharPaz.AI.Storage.Abstractions;
using SharPaz.AI.Storage.Configurations;
using SharPaz.AI.Storage.Services;
using Microsoft.Extensions.DependencyInjection;

namespace SharPaz.AI.Storage.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddStorage(this IServiceCollection services)
        {
            services.AddKeyedScoped<IStorageProvider, LocalStorageProvider>(StorageApiType.Local.ServiceKey);

            services.AddScoped<IStorageClient, StorageClient>();

            return services;
        }
    }
}